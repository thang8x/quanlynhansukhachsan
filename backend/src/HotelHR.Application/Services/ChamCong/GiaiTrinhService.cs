using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>
/// Giải trình chấm công (module-5/02 §8): NV gửi → TBP / HR duyệt (ghi log nguồn <c>GiaiTrinh</c>, tính lại ngày công)
/// hoặc từ chối; NV hủy khi còn chờ. Đơn nghỉ được duyệt ⇒ giải trình chờ cùng ngày tự hủy (Q-M5-29).
/// </summary>
public interface IGiaiTrinhService
{
    Task<DonGiaiTrinhDto> GuiAsync(GuiGiaiTrinhLenh lenh, CancellationToken ct = default);
    Task<DonGiaiTrinhDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default);
    Task<DonGiaiTrinhDto> TuChoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);
    Task<DonGiaiTrinhDto> HuyAsync(int id, string rowVersion, CancellationToken ct = default);
}

public sealed class GiaiTrinhService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, IThamSoService thamSo,
    INgayCongService ngayCong, GiaiTrinhTruyVanService doc, TimeProvider time) : IGiaiTrinhService
{
    public const int DoDaiLyDo = 500;
    /// <summary>Ghi chú lịch sử khi hệ thống tự hủy (đơn nghỉ cùng ngày được duyệt).</summary>
    public const string GhiChuTuHuy = "TU_HUY_DON_NGHI_DUOC_DUYET";

    public async Task<DonGiaiTrinhDto> GuiAsync(GuiGiaiTrinhLenh lenh, CancellationToken ct = default)
    {
        if (!user.CoQuyen(DanhSachQuyen.DonTao) || user.NhanVienId is not int me) throw KhongDuQuyen();
        var nc = await db.NgayCong.AsNoTracking().FirstOrDefaultAsync(n => n.Id == lenh.NgayCongId, ct);
        if (nc is null || nc.NhanVienId != me) throw KhongDuQuyen();
        if (!DungNgayCongDto.DuocGiaiTrinh.Contains(nc.TrangThai))
            throw new LoiNghiepVuException(MaLoiChamCong.NgayCongKhongCanGiaiTrinh, "Ngày công này không cần giải trình.");
        var han = await thamSo.LaySoNguyenAsync(MaThamSo.CcGiaiTrinhHanNgay, ct: ct);
        if (time.HomNay() > nc.Ngay.AddDays(han))
            throw new LoiNghiepVuException(MaLoiChamCong.QuaHanGiaiTrinh, $"Đã quá hạn giải trình ({han} ngày).", [$"{han}"]);
        await db.DamBaoKyMoAsync(nc.Ngay, nc.Ngay, ct);
        if (await db.DonGiaiTrinhChamCong.AnyAsync(d => d.NgayCongId == nc.Id && d.TrangThai == TrangThaiDon.ChoDuyet, ct))
            throw new LoiNghiepVuException(MaLoiChamCong.DaCoGiaiTrinhCho, "Ngày công này đã có giải trình đang chờ duyệt.");
        if (lenh.GioVaoDeNghi is null && lenh.GioRaDeNghi is null)
            throw new LoiNghiepVuException(MaLoiChamCong.ThieuGioDeNghi, "Phải nhập giờ vào hoặc giờ ra đề nghị.");
        var vao = SangUtc(lenh.GioVaoDeNghi);
        var ra = SangUtc(lenh.GioRaDeNghi);
        if (vao is { } v && ra is { } r && r <= v)
            throw new LoiNghiepVuException(MaLoiChamCong.GioRaTruocGioVao, "Giờ ra phải sau giờ vào.");
        if (string.IsNullOrWhiteSpace(lenh.LyDo)) throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Phải nhập lý do.");

        var don = new DonGiaiTrinhChamCong
        {
            Loai = LoaiDon.GiaiTrinhChamCong, NhanVienId = me, TrangThai = TrangThaiDon.ChoDuyet, NgayGui = BayGio(),
            LyDo = KiemTra.BatBuoc(lenh.LyDo, "lý do", DoDaiLyDo), NgayCongId = nc.Id, GioVaoDeNghi = vao, GioRaDeNghi = ra,
        };
        db.DonGiaiTrinhChamCong.Add(don);
        GhiLichSu(don, HanhDongDuyet.Gui, null, null);
        await db.LuuCoKiemTraAsync(ct);
        return await DocAsync(don.Id, ct);
    }

    public async Task<DonGiaiTrinhDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default)
    {
        NgayCong? nc = null;
        var kq = await XuLyAsync(id, rowVersion, async (don, c) =>
        {
            await DamBaoNguoiDuyetAsync(don, c);
            nc = await db.NgayCong.AsNoTracking().SingleAsync(n => n.Id == don.NgayCongId, c);
            await db.DamBaoKyMoAsync(nc.Ngay, nc.Ngay, c);
            // Thay log giải trình cũ cùng ngày (nếu đã duyệt lần trước) rồi ghi log mới.
            var cu = await db.LogChamCong.Where(l => l.NhanVienId == don.NhanVienId && l.Nguon == NguonChamCong.GiaiTrinh
                && l.NgayGhiNhan == nc.Ngay).ToListAsync(c);
            db.LogChamCong.RemoveRange(cu);
            foreach (var t in new[] { don.GioVaoDeNghi, don.GioRaDeNghi }.OfType<DateTime>())
                db.LogChamCong.Add(new LogChamCong
                {
                    NhanVienId = don.NhanVienId, ThoiDiem = t, Nguon = NguonChamCong.GiaiTrinh, NgayGhiNhan = nc.Ngay, LyDo = don.LyDo,
                });
            ChuyenTrangThai(don, TrangThaiDon.DaDuyet, HanhDongDuyet.Duyet, KiemTra.TuyChon(yKien, "ý kiến", DoDaiLyDo));
        }, ct);
        await ngayCong.TinhLaiAsync([nc!.NhanVienId], nc.Ngay.AddDays(-1), nc.Ngay.AddDays(1), ct);
        return kq;
    }

    public Task<DonGiaiTrinhDto> TuChoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default) =>
        XuLyAsync(id, rowVersion, async (don, c) =>
        {
            await DamBaoNguoiDuyetAsync(don, c);
            if (string.IsNullOrWhiteSpace(lyDo)) throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Phải nhập lý do.");
            ChuyenTrangThai(don, TrangThaiDon.TuChoi, HanhDongDuyet.TuChoi, KiemTra.BatBuoc(lyDo, "lý do", DoDaiLyDo));
        }, ct);

    public Task<DonGiaiTrinhDto> HuyAsync(int id, string rowVersion, CancellationToken ct = default) =>
        XuLyAsync(id, rowVersion, (don, _) =>
        {
            if (user.NhanVienId != don.NhanVienId) throw KhongDuQuyen();
            ChuyenTrangThai(don, TrangThaiDon.DaHuy, HanhDongDuyet.Huy, null);
            return Task.CompletedTask;
        }, ct);

    /// <summary>
    /// Q-M5-29: hủy giải trình chờ của NV trong khoảng ngày (gọi trong transaction duyệt đơn nghỉ, chưa lưu).
    /// Trả số đơn bị hủy.
    /// </summary>
    public static async Task<int> TuHuyChoTrongKhoangAsync(IAppDbContext db, int nhanVienId, DateOnly tu, DateOnly den,
        int nguoiThucHienId, DateTime bayGio, CancellationToken ct)
    {
        var ds = await db.DonGiaiTrinhChamCong
            .Where(d => d.NhanVienId == nhanVienId && d.TrangThai == TrangThaiDon.ChoDuyet && d.NgayCong.Ngay >= tu && d.NgayCong.Ngay <= den)
            .ToListAsync(ct);
        foreach (var don in ds)
        {
            don.TrangThai = TrangThaiDon.DaHuy;
            DonNghiAnhXa.GhiLichSu(don, HanhDongDuyet.Huy, TrangThaiDon.ChoDuyet, nguoiThucHienId, bayGio, GhiChuTuHuy);
        }
        return ds.Count;
    }

    private async Task DamBaoNguoiDuyetAsync(DonGiaiTrinhChamCong don, CancellationToken ct)
    {
        if (!user.CoQuyen(DanhSachQuyen.DonDuyet) || !await phamVi.CoTrongPhamViAsync(don.NhanVienId, DanhSachQuyen.DonDuyet, ct))
            throw KhongDuQuyen();
        if (user.NhanVienId == don.NhanVienId)
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTuDuyetDon, "Bạn không thể tự duyệt đơn này.");
    }

    private async Task<DonGiaiTrinhDto> XuLyAsync(int id, string rowVersion, Func<DonGiaiTrinhChamCong, CancellationToken, Task> thaoTac,
        CancellationToken ct) =>
        await db.TrongTransactionAsync(async c =>
        {
            var don = await db.DonGiaiTrinhChamCong.FirstOrDefaultAsync(d => d.Id == id, c) ?? throw KhongDuQuyen();
            db.KiemTra(don, rowVersion);
            if (don.TrangThai != TrangThaiDon.ChoDuyet)
                throw new LoiNghiepVuException(MaLoiNghiPhep.DonSaiTrangThai, "Trạng thái hiện tại của đơn không cho thao tác này.");
            await thaoTac(don, c);
            await db.LuuCoKiemTraAsync(c);
            return await DocAsync(don.Id, c);
        }, ct);

    private void ChuyenTrangThai(DonGiaiTrinhChamCong don, TrangThaiDon moi, HanhDongDuyet hanhDong, string? ghiChu)
    {
        var truoc = don.TrangThai;
        don.TrangThai = moi;
        GhiLichSu(don, hanhDong, truoc, ghiChu);
    }

    private void GhiLichSu(DonGiaiTrinhChamCong don, HanhDongDuyet hanhDong, TrangThaiDon? truoc, string? ghiChu) =>
        DonNghiAnhXa.GhiLichSu(don, hanhDong, truoc, user.Id ?? throw KhongDuQuyen(), BayGio(), ghiChu);

    private async Task<DonGiaiTrinhDto> DocAsync(int id, CancellationToken ct) =>
        (await doc.SangDtoAsync([await db.DonGiaiTrinhChamCong.AsNoTracking().SingleAsync(d => d.Id == id, ct)], ct))[0];

    private DateTime BayGio() => time.GetUtcNow().UtcDateTime;
    private static DateTime? SangUtc(DateTime? d) => d is { } x ? DateTime.SpecifyKind(x, DateTimeKind.Utc).ToUniversalTime() : null;
    private static LoiNghiepVuException KhongDuQuyen() =>
        new(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
}
