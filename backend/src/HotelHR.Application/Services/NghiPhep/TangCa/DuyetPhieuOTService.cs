using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.NghiPhep.NghiBu;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.TangCa;

/// <summary>
/// Duyệt / từ chối / hủy / xác nhận giờ phiếu OT (module-4/02 §5.1, §5.4 bước 2, 3, 5). Mutation riêng của phiếu OT
/// (quyết định 2026-12-25); quyền theo cấp và không tự duyệt dùng chung <see cref="QuyenDonNghi"/> với đơn nghỉ.
/// Đợt 4E: xác nhận giờ phiếu nghỉ bù ghi <c>QuyDoiOT</c>; hủy phiếu đã quy đổi đảo nguồn (E7020 nếu đã dùng); đổi sang nghỉ bù.
/// </summary>
public interface IDuyetPhieuOTService
{
    Task<KetQuaPhieuOTDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default);
    Task<KetQuaPhieuOTDto> TuChoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);
    Task<KetQuaPhieuOTDto> HuyAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);
    /// <summary>
    /// Module-5/02 §6.2: đối chiếu giờ quét – lệch &gt; 5' ⇒ W8020 (bắt buộc <paramref name="ghiChu"/>, thiếu ⇒ E8022),
    /// không có giờ quét ⇒ W8021.
    /// </summary>
    Task<KetQuaPhieuOTDto> XacNhanGioAsync(int id, string rowVersion, TimeOnly gioBatDau, TimeOnly gioKetThuc,
        string? ghiChu = null, CancellationToken ct = default);
    /// <summary>FR-NB-01: đổi phiếu trả tiền sang nghỉ bù khi chưa xác nhận giờ – NV của phiếu hoặc người duyệt.</summary>
    Task<KetQuaPhieuOTDto> DoiSangNghiBuAsync(int id, string rowVersion, CancellationToken ct = default);
}

public sealed class DuyetPhieuOTService(
    IAppDbContext db, ICurrentUser user, QuyenDonNghi quyen, ISoDuNghiService soDu, TinhPhieuOT tinh,
    ChuyenDoiPhieuOT chuyenDoi, INghiBuService nghiBu, IGioThucTeNguon gioThucTe, INgayCongThayDoi ngayCong,
    TimeProvider time) : IDuyetPhieuOTService
{
    private const int DoDaiYKien = 1000;

    public Task<KetQuaPhieuOTDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default) =>
        ThucHienAsync(id, rowVersion, async (p, bc, tt, canhBao, c) =>
        {
            DamBaoQuyenCapHienTai(bc, tt);
            if (!bc.KyMo(tt)) throw KyChot();
            var ghiChu = KiemTra.TuyChon(yKien, "ý kiến", DoDaiYKien);
            var truoc = p.TrangThai;
            if (truoc == TrangThaiDon.ChoDuyet && p.CanDuyetCap2) p.TrangThai = TrangThaiDon.ChoGMDuyet;
            else
            {
                // Duyệt cuối: phân đoạn lại theo lịch / tham số hiện hành, kiểm trần lại, chốt hệ số snapshot.
                var kq = await TinhLaiAsync(p, c);
                if (kq.Tran.MaLoi is string ma) throw new LoiNghiepVuException(ma, "Vượt trần OT.");
                tinh.GanPhanDoan(p, kq.Doan, false);
                canhBao.AddRange(kq.CanhBao);
                p.TrangThai = TrangThaiDon.DaDuyet;
            }
            Ghi(p, HanhDongDuyet.Duyet, truoc, ghiChu);
        }, ct);

    public Task<KetQuaPhieuOTDto> TuChoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default) =>
        ThucHienAsync(id, rowVersion, async (p, bc, tt, _, c) =>
        {
            DamBaoQuyenCapHienTai(bc, tt);
            var ly = LyDoBatBuoc(lyDo);
            var truoc = p.TrangThai;
            p.TrangThai = TrangThaiDon.TuChoi;
            Ghi(p, HanhDongDuyet.TuChoi, truoc, ly);
            await TinhLaiPhieuDemSauKhiBoAsync(p, c);
        }, ct);

    public Task<KetQuaPhieuOTDto> HuyAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default) =>
        ThucHienAsync(id, rowVersion, async (p, bc, tt, _, c) =>
        {
            var cuaToi = bc.LaNguoiGui(tt) || bc.LaNguoiLap(tt);
            var ly = KiemTra.TuyChon(lyDo, "lý do", DoDaiYKien);
            var truoc = p.TrangThai;
            if (truoc is TrangThaiDon.ChoDuyet or TrangThaiDon.ChoGMDuyet)
            {
                if (!cuaToi) throw KhongDuQuyen();
            }
            else if (truoc == TrangThaiDon.DaDuyet)
            {
                if (p.DaXacNhanGio)
                {
                    if (!bc.DuyetToanKs || bc.LaNguoiGui(tt)) throw KhongDuQuyen();
                    ly = LyDoBatBuoc(lyDo);
                }
                else if (!cuaToi && !bc.CoQuyenDuyetNv(tt)) throw KhongDuQuyen();
            }
            else throw SaiTrangThai();
            if (!bc.KyMo(tt)) throw KyChot();
            if (p.DaXacNhanGio && p.HinhThucBu == HinhThucBuOT.NghiBu) await nghiBu.DaoQuyDoiOTAsync(p, bc.HomNay, c);
            p.TrangThai = TrangThaiDon.DaHuy;
            Ghi(p, HanhDongDuyet.Huy, truoc, ly);
            await TinhLaiPhieuDemSauKhiBoAsync(p, c);
        }, ct, tinhLaiNgayCong: true);

    public Task<KetQuaPhieuOTDto> XacNhanGioAsync(int id, string rowVersion, TimeOnly gioBatDau, TimeOnly gioKetThuc,
        string? ghiChu = null, CancellationToken ct = default) =>
        ThucHienAsync(id, rowVersion, async (p, bc, tt, canhBao, c) =>
        {
            if (p.TrangThai != TrangThaiDon.DaDuyet || p.DaXacNhanGio) throw SaiTrangThai();
            if (!bc.CoQuyenDuyetNv(tt) || bc.LaNguoiGui(tt)) throw KhongDuQuyen();
            if (p.NgayOT > bc.HomNay)
                throw new LoiNghiepVuException(MaLoiNghiPhep.DonSaiTrangThai, "Chưa tới ngày OT.");
            if (!bc.KyMo(tt)) throw KyChot();
            var (tuDuyet, denDuyet) = (tinh.SangDiaPhuong(p.ThoiDiemBatDau), tinh.SangDiaPhuong(p.ThoiDiemKetThuc));
            var (tu, den) = KhoangThucTe(tuDuyet, denDuyet, gioBatDau, gioKetThuc);
            var ghiChuLech = KiemTra.TuyChon(ghiChu, "ghi chú", DoDaiYKien);
            if (DoiChieuGioOT.CanhBao(tu, den, await gioThucTe.LayGioThucTeAsync(p.NhanVienId, p.NgayOT, c)) is string cb)
            {
                if (cb == DoiChieuGioOT.LechGioQuet && ghiChuLech is null)
                    throw new LoiNghiepVuException(ChamCong.MaLoiChamCong.ThieuGhiChuLechGio, "Giờ xác nhận lệch giờ quét – phải nhập ghi chú.");
                canhBao.Add(cb);
            }

            var nhom = await db.NhanVien.AsNoTracking().Where(n => n.Id == p.NhanVienId).Select(n => n.NhomLaoDong).FirstAsync(c);
            var kq = await tinh.TinhAsync(p.NhanVienId, nhom, tu, den, p.LaLamLeTrongCa, p.Id, c);
            tinh.GanPhanDoan(p, kq.Doan, true);
            var bayGio = time.GetUtcNow().UtcDateTime;
            p.ThoiDiemBatDauThucTe = tinh.SangUtc(tu);
            p.ThoiDiemKetThucThucTe = tinh.SangUtc(den);
            p.GioCongNhan = p.SoGio;
            p.DaXacNhanGio = true;
            p.NguoiXacNhanId = user.NhanVienId;
            p.ThoiDiemXacNhan = bayGio;
            await nghiBu.GhiQuyDoiOTAsync(p, c);
            Ghi(p, HanhDongDuyet.XacNhanGio, p.TrangThai,
                $"{tu:HH:mm}–{den:HH:mm} ({p.GioCongNhan:0.##}h)" + (ghiChuLech is null ? "" : $": {ghiChuLech}"));
        }, ct, tinhLaiNgayCong: true);

    public Task<KetQuaPhieuOTDto> DoiSangNghiBuAsync(int id, string rowVersion, CancellationToken ct = default) =>
        ThucHienAsync(id, rowVersion, (p, bc, tt, _, _) =>
        {
            if (p.HinhThucBu == HinhThucBuOT.NghiBu || p.DaXacNhanGio
                || p.TrangThai is not (TrangThaiDon.ChoDuyet or TrangThaiDon.ChoGMDuyet or TrangThaiDon.DaDuyet))
                throw SaiTrangThai();
            if (!bc.LaNguoiGui(tt) && !bc.CoQuyenDuyetNv(tt)) throw KhongDuQuyen();
            if (!bc.KyMo(tt)) throw KyChot();
            p.HinhThucBu = HinhThucBuOT.NghiBu;
            Ghi(p, HanhDongDuyet.DoiNghiBu, p.TrangThai, null);
            return Task.CompletedTask;
        }, ct);

    /// <summary>
    /// Giờ thực tế (giờ địa phương) đặt vào khoảng đã duyệt: thử ngày bắt đầu duyệt rồi ngày kế tiếp (phiếu qua đêm);
    /// ra ngoài khoảng duyệt hoặc rỗng ⇒ E7017.
    /// </summary>
    public static (DateTime Tu, DateTime Den) KhoangThucTe(DateTime tuDuyet, DateTime denDuyet, TimeOnly gioBatDau,
        TimeOnly gioKetThuc)
    {
        var ngay = DateOnly.FromDateTime(tuDuyet);
        DateTime? tu = new[] { ngay.ToDateTime(gioBatDau), ngay.AddDays(1).ToDateTime(gioBatDau) }
            .Cast<DateTime?>().FirstOrDefault(x => x >= tuDuyet && x < denDuyet);
        if (tu is not DateTime t) throw VuotPhieu();
        var den = DateOnly.FromDateTime(t).ToDateTime(gioKetThuc);
        if (den <= t) den = den.AddDays(1);
        if (den > denDuyet || PhanDoanOT.SoGio(t, den) <= 0) throw VuotPhieu();
        return (t, den);
    }

    /// <summary>
    /// Khung chung: nạp phiếu + ngữ cảnh quyền, kiểm rowVersion, khóa NV, chạy thao tác, lưu, trả DTO mới.
    /// <paramref name="tinhLaiNgayCong"/>: sau commit báo M5 tính lại ngày công ngày OT ± 1 (module-5/02 §4.6).
    /// </summary>
    private async Task<KetQuaPhieuOTDto> ThucHienAsync(int id, string rowVersion,
        Func<PhieuOT, BoiCanhQuyenDon, DonThongTin, List<string>, CancellationToken, Task> thaoTac, CancellationToken ct,
        bool tinhLaiNgayCong = false)
    {
        (int Nv, DateOnly Ngay) muc = default;
        var kq = await db.TrongTransactionAsync(async c =>
        {
            var p = await db.PhieuOT.Include(x => x.PhanDoan).FirstOrDefaultAsync(x => x.Id == id, c)
                ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Phiếu OT không tồn tại.");
            db.KiemTra(p, rowVersion);
            muc = (p.NhanVienId, p.NgayOT);
            await soDu.KhoaNhanVienAsync(p.NhanVienId, c);
            var tt = chuyenDoi.ThongTin(p);
            var bc = await quyen.TaiAsync([tt], c);
            var canhBao = new List<string>();
            await thaoTac(p, bc, tt, canhBao, c);
            await db.LuuCoKiemTraAsync(c);
            return new KetQuaPhieuOTDto(await chuyenDoi.SangDtoAsync(p, c), canhBao.Distinct().ToList());
        }, ct);
        if (tinhLaiNgayCong) await ngayCong.DanhDauAsync([muc.Nv], muc.Ngay, muc.Ngay, ct);
        return kq;
    }

    private async Task<KetQuaTinhPhieu> TinhLaiAsync(PhieuOT p, CancellationToken ct)
    {
        var nhom = await db.NhanVien.AsNoTracking().Where(n => n.Id == p.NhanVienId).Select(n => n.NhomLaoDong).FirstAsync(ct);
        return await tinh.TinhAsync(p.NhanVienId, nhom, tinh.SangDiaPhuong(p.ThoiDiemBatDau),
            tinh.SangDiaPhuong(p.ThoiDiemKetThuc), p.LaLamLeTrongCa, p.Id, ct);
    }

    /// <summary>Phiếu bị bỏ có OT ban ngày ngày thường ⇒ tính lại phiếu đêm cùng ngày chưa xác nhận (02 §5.2).</summary>
    private async Task TinhLaiPhieuDemSauKhiBoAsync(PhieuOT p, CancellationToken ct)
    {
        var ngay = p.PhanDoan.Where(d => !d.DaXoa && !d.LaDem && d.LoaiNgay == LoaiOT.NgayThuong)
            .Select(d => d.NgayLich).Distinct().ToList();
        if (ngay.Count == 0) return;
        await db.SaveChangesAsync(ct);
        await tinh.TinhLaiPhieuDemAsync(p.NhanVienId, ngay, p.Id, ct);
    }

    private static void DamBaoQuyenCapHienTai(BoiCanhQuyenDon bc, DonThongTin tt)
    {
        if (tt.TrangThai is not (TrangThaiDon.ChoDuyet or TrangThaiDon.ChoGMDuyet)) throw SaiTrangThai();
        if (bc.TuDuyet(tt)) throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTuDuyetDon, "Không được tự duyệt phiếu này.");
        if (!bc.CoQuyenCapHienTai(tt)) throw KhongDuQuyen();
    }

    private void Ghi(PhieuOT p, HanhDongDuyet hanhDong, TrangThaiDon truoc, string? ghiChu) =>
        DonNghiAnhXa.GhiLichSu(p, hanhDong, truoc, user.Id ?? throw KhongDuQuyen(), time.GetUtcNow().UtcDateTime, ghiChu);

    private static string LyDoBatBuoc(string? lyDo) => string.IsNullOrWhiteSpace(lyDo)
        ? throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Phải nhập lý do.")
        : KiemTra.BatBuoc(lyDo, "lý do", DoDaiYKien);

    private static LoiNghiepVuException VuotPhieu() =>
        new(MaLoiNghiPhep.GioXacNhanVuotPhieu, "Giờ thực tế nằm ngoài khoảng đã duyệt.");
    private static LoiNghiepVuException SaiTrangThai() =>
        new(MaLoiNghiPhep.DonSaiTrangThai, "Trạng thái phiếu không cho thao tác này.");
    private static LoiNghiepVuException KyChot() => new(MaLoiNghiPhep.KyDonTuDaChot, "Ngày OT thuộc kỳ đơn từ đã chốt.");
    private static LoiNghiepVuException KhongDuQuyen() => new(MaLoiNghiPhep.KhongDuQuyen, "Bạn không có quyền thao tác phiếu này.");
}
