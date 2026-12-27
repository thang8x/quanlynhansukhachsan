using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>
/// Đơn đổi / nhường ca (module-5/02 §5, D-M5-07): A gửi → B đồng ý → TBP duyệt (hoán đổi lịch, kiểm lại ràng buộc).
/// Chỉ cùng bộ phận, lịch đã công bố, ngày ≥ hôm nay, kỳ mở; không nhả ca trống; không duyệt cấp 2.
/// </summary>
public interface IDoiCaService
{
    Task<DonDoiCaDto> GuiAsync(GuiDoiCaLenh lenh, CancellationToken ct = default);
    Task<DonDoiCaDto> DongYAsync(int id, string rowVersion, CancellationToken ct = default);
    Task<DonDoiCaDto> TuChoiNhanAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);
    Task<DonDoiCaDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default);
    Task<DonDoiCaDto> TuChoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);
    Task<DonDoiCaDto> HuyAsync(int id, string rowVersion, CancellationToken ct = default);
}

public sealed class DoiCaService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, NapRangBuocLich nap, DoiCaTruyVanService doc,
    ChamCong.INgayCongService ngayCong, TimeProvider time) : IDoiCaService
{
    public const int DoDaiLyDo = 500;

    public async Task<DonDoiCaDto> GuiAsync(GuiDoiCaLenh lenh, CancellationToken ct = default)
    {
        var me = user.NhanVienId ?? throw KhongDuQuyen();
        var homNay = time.HomNay();
        var a = await db.LichLamViec.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lenh.LichLamViecId, ct);
        if (a is null || a.NhanVienId != me || a.TrangThai != TrangThaiLich.DaCongBo || a.Ngay < homNay) throw LichKhongHopLe();
        var nvA = await db.NhanVien.AsNoTracking().SingleAsync(n => n.Id == me, ct);
        var nvB = await db.NhanVien.AsNoTracking().FirstOrDefaultAsync(n => n.Id == lenh.NhanVienNhanId, ct);
        if (nvB is null || nvB.Id == me || nvB.BoPhanId != nvA.BoPhanId || nvB.TrangThai == TrangThaiNhanVien.DaNghiViec)
            throw NguoiNhanKhongHopLe();
        if (nvA.NhomLaoDong == NhomLaoDong.BO || nvB.NhomLaoDong == NhomLaoDong.BO)
            throw new LoiNghiepVuException(MaLoiCaLich.DoiCaNhanVienBo, "Nhân viên khối hành chính không đổi / nhường ca.");

        LichLamViec? b = null;
        if (lenh.LichLamViecDoiId is int idB)
        {
            b = await db.LichLamViec.AsNoTracking().FirstOrDefaultAsync(l => l.Id == idB, ct);
            if (b is null || b.NhanVienId != nvB.Id || b.TrangThai != TrangThaiLich.DaCongBo || b.Ngay < homNay) throw LichKhongHopLe();
        }
        else if (await db.LichLamViec.AnyAsync(l => l.NhanVienId == nvB.Id && l.Ngay == a.Ngay && !l.Ca.LaCaNghi, ct))
            throw NguoiNhanKhongHopLe();
        await db.DamBaoKyMoAsync(Min(a.Ngay, b?.Ngay), Max(a.Ngay, b?.Ngay), ct);
        var lichIds = new[] { a.Id, b?.Id ?? 0 };
        if (await db.DonDoiCa.AnyAsync(d => d.TrangThai == TrangThaiDon.ChoDuyet
                && (lichIds.Contains(d.LichLamViecId) || (d.LichLamViecDoiId != null && lichIds.Contains(d.LichLamViecDoiId.Value))), ct))
            throw new LoiNghiepVuException(MaLoiCaLich.DaCoDonDoiCaCho, "Ca này đang có đơn đổi ca chờ xử lý.");
        await KiemRangBuocAsync(a, b, nvB.Id, nvA.BoPhanId, ct);

        var don = new DonDoiCa
        {
            Loai = LoaiDon.DoiCa, NhanVienId = me, TrangThai = TrangThaiDon.ChoDuyet, NgayGui = time.GetUtcNow().UtcDateTime,
            LyDo = KiemTra.TuyChon(lenh.LyDo, "lý do", DoDaiLyDo), LichLamViecId = a.Id, NhanVienNhanId = nvB.Id, LichLamViecDoiId = b?.Id,
        };
        db.DonDoiCa.Add(don);
        GhiLichSu(don, HanhDongDuyet.Gui, null, null);
        await db.LuuCoKiemTraAsync(ct);
        return await DocAsync(don.Id, ct);
    }

    public Task<DonDoiCaDto> DongYAsync(int id, string rowVersion, CancellationToken ct = default) =>
        XuLyAsync(id, rowVersion, async (don, c) =>
        {
            if (don.ThoiDiemNguoiNhanDongY is not null) throw SaiTrangThai();
            if (user.NhanVienId != don.NhanVienNhanId) throw KhongDuQuyen();
            var (a, b) = await TaiLichAsync(don, true, c);
            await KiemRangBuocAsync(a, b, don.NhanVienNhanId!.Value, null, c);
            don.ThoiDiemNguoiNhanDongY = time.GetUtcNow().UtcDateTime;
            GhiLichSu(don, HanhDongDuyet.DongY, don.TrangThai, null);
        }, ct);

    public Task<DonDoiCaDto> TuChoiNhanAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default) =>
        XuLyAsync(id, rowVersion, (don, _) =>
        {
            if (don.ThoiDiemNguoiNhanDongY is not null) throw SaiTrangThai();
            if (user.NhanVienId != don.NhanVienNhanId) throw KhongDuQuyen();
            ChuyenTrangThai(don, TrangThaiDon.TuChoi, HanhDongDuyet.TuChoi, KiemTra.TuyChon(lyDo, "lý do", DoDaiLyDo));
            return Task.CompletedTask;
        }, ct);

    public async Task<DonDoiCaDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default)
    {
        var kq = await DuyetTrongGiaoDichAsync(id, rowVersion, yKien, ct);
        // 02 §5: duyệt ⇒ tính lại ngày công cả hai NV trên các ngày đổi (± 1).
        var ngay = new[] { kq.LichA.Ngay, kq.LichB?.Ngay ?? kq.LichA.Ngay };
        await ngayCong.TinhLaiAsync([kq.NhanVienId, kq.NhanVienNhanId], ngay.Min().AddDays(-1), ngay.Max().AddDays(1), ct);
        return kq;
    }

    private Task<DonDoiCaDto> DuyetTrongGiaoDichAsync(int id, string rowVersion, string? yKien, CancellationToken ct) =>
        XuLyAsync(id, rowVersion, async (don, c) =>
        {
            await DamBaoNguoiDuyetAsync(don, c);
            if (don.ThoiDiemNguoiNhanDongY is null)
                throw new LoiNghiepVuException(MaLoiCaLich.ChuaCoNguoiNhanDongY, "Người nhận chưa đồng ý đổi ca.");
            var (a, b) = await TaiLichAsync(don, false, c);
            var nvB = don.NhanVienNhanId!.Value;
            await KiemRangBuocAsync(a, b, nvB, null, c);
            await HoanDoiAsync(a, b, nvB, c);
            ChuyenTrangThai(don, TrangThaiDon.DaDuyet, HanhDongDuyet.Duyet, KiemTra.TuyChon(yKien, "ý kiến", DoDaiLyDo));
        }, ct);

    public Task<DonDoiCaDto> TuChoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default) =>
        XuLyAsync(id, rowVersion, async (don, c) =>
        {
            await DamBaoNguoiDuyetAsync(don, c);
            if (string.IsNullOrWhiteSpace(lyDo)) throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Phải nhập lý do.");
            ChuyenTrangThai(don, TrangThaiDon.TuChoi, HanhDongDuyet.TuChoi, KiemTra.BatBuoc(lyDo, "lý do", DoDaiLyDo));
        }, ct);

    public Task<DonDoiCaDto> HuyAsync(int id, string rowVersion, CancellationToken ct = default) =>
        XuLyAsync(id, rowVersion, (don, _) =>
        {
            if (user.NhanVienId != don.NhanVienId) throw KhongDuQuyen();
            ChuyenTrangThai(don, TrangThaiDon.DaHuy, HanhDongDuyet.Huy, null);
            return Task.CompletedTask;
        }, ct);

    /// <summary>Đổi ca: hoán đổi ca của hai người trên ngày A và ngày B. Nhường ca: A ⇒ ca nghỉ, B ⇒ ca của A (tạo dòng nếu chưa có).</summary>
    private async Task HoanDoiAsync(LichLamViec a, LichLamViec? b, int nvB, CancellationToken ct)
    {
        var ngay = new[] { a.Ngay, b?.Ngay ?? a.Ngay }.Distinct().ToList();
        var dong = await db.LichLamViec.Where(l => (l.NhanVienId == a.NhanVienId || l.NhanVienId == nvB) && ngay.Contains(l.Ngay))
            .ToDictionaryAsync(l => (l.NhanVienId, l.Ngay), ct);
        var caNghi = await db.Ca.Where(c => c.LaCaNghi && c.BoPhanId == null && c.DangHoatDong).OrderBy(c => c.Id).Select(c => c.Id).FirstAsync(ct);
        var moi = new Dictionary<(int, DateOnly), int>();
        if (b is null)
        {
            moi[(a.NhanVienId, a.Ngay)] = caNghi;
            moi[(nvB, a.Ngay)] = a.CaId;
        }
        else
            foreach (var d in ngay)
            {
                moi[(a.NhanVienId, d)] = dong.TryGetValue((nvB, d), out var x) ? x.CaId : caNghi;
                moi[(nvB, d)] = dong.TryGetValue((a.NhanVienId, d), out var y) ? y.CaId : caNghi;
            }
        foreach (var ((nv, d), caId) in moi)
        {
            if (dong.TryGetValue((nv, d), out var l)) (l.CaId, l.Nguon, l.KipId, l.DaThayDoiSauCongBo) = (caId, NguonLich.DoiCa, null, true);
            else db.LichLamViec.Add(new LichLamViec
            {
                NhanVienId = nv, Ngay = d, CaId = caId, TrangThai = TrangThaiLich.DaCongBo, Nguon = NguonLich.DoiCa,
                DaThayDoiSauCongBo = true, ThoiDiemCongBo = time.GetUtcNow().UtcDateTime,
            });
        }
    }

    /// <summary>Trạng thái lịch sau đổi phải không có ⛔ cho các ô của A, B (E8016, <c>chiTiet</c> = mã TB).</summary>
    private async Task KiemRangBuocAsync(LichLamViec a, LichLamViec? b, int nvB, int? boPhanId, CancellationToken ct)
    {
        var tu = Min(a.Ngay, b?.Ngay);
        var den = Max(a.Ngay, b?.Ngay);
        var bp = boPhanId ?? await db.NhanVien.Where(n => n.Id == a.NhanVienId).Select(n => n.BoPhanId).SingleAsync(ct);
        var duLieu = await nap.NapAsync([bp], [a.NhanVienId, nvB], tu, den, ct);
        var caNghi = duLieu.Ca.Values.Where(c => c.LaCaNghi && c.BoPhanId == null).Select(c => c.Id).DefaultIfEmpty(0).Min();
        int CaCua(int nv, DateOnly d) => duLieu.Lich.TryGetValue((nv, d), out var o) ? o.CaId : caNghi;
        var doi = b is null
            ? new List<OLichDuKien> { new(a.NhanVienId, a.Ngay, caNghi), new(nvB, a.Ngay, a.CaId) }
            : [.. new[] { a.Ngay, b.Ngay }.Distinct().SelectMany(d => new[]
                { new OLichDuKien(a.NhanVienId, d, CaCua(nvB, d)), new OLichDuKien(nvB, d, CaCua(a.NhanVienId, d)) })];
        var chan = RangBuocLich.Kiem(duLieu, doi).Where(v => v.Muc == MucRangBuoc.Chan && v.NhanVienId is not null)
            .Select(v => v.MaThongBao).Distinct().ToList();
        if (chan.Count > 0)
            throw new LoiNghiepVuException(MaLoiCaLich.DoiCaViPhamRangBuoc, "Sau khi đổi ca, lịch vi phạm ràng buộc.", chan);
    }

    private async Task<(LichLamViec A, LichLamViec? B)> TaiLichAsync(DonDoiCa don, bool chiDoc, CancellationToken ct)
    {
        var homNay = time.HomNay();
        var a = await db.LichLamViec.AsNoTracking().FirstOrDefaultAsync(l => l.Id == don.LichLamViecId, ct);
        var b = don.LichLamViecDoiId is int idB ? await db.LichLamViec.AsNoTracking().FirstOrDefaultAsync(l => l.Id == idB, ct) : null;
        if (a is null || a.TrangThai != TrangThaiLich.DaCongBo || a.Ngay < homNay
            || don.LichLamViecDoiId is not null && (b is null || b.TrangThai != TrangThaiLich.DaCongBo || b.Ngay < homNay))
            throw LichKhongHopLe();
        if (!chiDoc) await db.DamBaoKyMoAsync(Min(a.Ngay, b?.Ngay), Max(a.Ngay, b?.Ngay), ct);
        return (a, b);
    }

    private async Task DamBaoNguoiDuyetAsync(DonDoiCa don, CancellationToken ct)
    {
        if (!user.CoQuyen(DanhSachQuyen.DonDuyet) || !await phamVi.CoTrongPhamViAsync(don.NhanVienId, DanhSachQuyen.DonDuyet, ct))
            throw KhongDuQuyen();
        if (user.NhanVienId is int me && (me == don.NhanVienId || me == don.NhanVienNhanId))
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTuDuyetDon, "Bạn không thể tự duyệt đơn này.");
    }

    private async Task<DonDoiCaDto> XuLyAsync(int id, string rowVersion, Func<DonDoiCa, CancellationToken, Task> thaoTac,
        CancellationToken ct) =>
        await db.TrongTransactionAsync(async c =>
        {
            var don = await db.DonDoiCa.FirstOrDefaultAsync(d => d.Id == id, c) ?? throw KhongDuQuyen();
            db.KiemTra(don, rowVersion);
            if (don.TrangThai != TrangThaiDon.ChoDuyet) throw SaiTrangThai();
            await thaoTac(don, c);
            await db.LuuCoKiemTraAsync(c);
            return await DocAsync(don.Id, c);
        }, ct);

    private void ChuyenTrangThai(DonDoiCa don, TrangThaiDon moi, HanhDongDuyet hanhDong, string? ghiChu)
    {
        var truoc = don.TrangThai;
        don.TrangThai = moi;
        GhiLichSu(don, hanhDong, truoc, ghiChu);
    }

    private void GhiLichSu(DonDoiCa don, HanhDongDuyet hanhDong, TrangThaiDon? truoc, string? ghiChu) =>
        DonNghiAnhXa.GhiLichSu(don, hanhDong, truoc, user.Id ?? throw KhongDuQuyen(), time.GetUtcNow().UtcDateTime, ghiChu);

    private async Task<DonDoiCaDto> DocAsync(int id, CancellationToken ct) =>
        (await doc.SangDtoAsync([await db.DonDoiCa.AsNoTracking().SingleAsync(d => d.Id == id, ct)], ct))[0];

    private static DateOnly Min(DateOnly a, DateOnly? b) => b is DateOnly x && x < a ? x : a;
    private static DateOnly Max(DateOnly a, DateOnly? b) => b is DateOnly x && x > a ? x : a;
    private static LoiNghiepVuException KhongDuQuyen() => new(PhamViCaLich.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
    private static LoiNghiepVuException SaiTrangThai() => new(MaLoiNghiPhep.DonSaiTrangThai, "Trạng thái hiện tại của đơn không cho thao tác này.");
    private static LoiNghiepVuException LichKhongHopLe() =>
        new(MaLoiCaLich.LichDoiCaKhongHopLe, "Ca không thuộc bạn / người nhận, chưa công bố hoặc đã qua.");
    private static LoiNghiepVuException NguoiNhanKhongHopLe() =>
        new(MaLoiCaLich.NguoiNhanKhongHopLe, "Người nhận không hợp lệ (cùng bộ phận, đang làm việc, nhường ca: chưa có ca ngày đó).");
}
