using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.TangCa;

/// <summary>Phân đoạn + trần của một khoảng OT cho một NV, cùng lịch các ngày chạm tới.</summary>
public sealed record KetQuaTinhPhieu(IReadOnlyList<DoanOT> Doan, KetQuaTranOT Tran, IReadOnlyList<string> CanhBao);

/// <summary>
/// Tính phân đoạn / trần dựa trên dữ liệu (lịch NV, phiếu khác còn hiệu lực, tham số theo NgayOT) – dùng chung
/// cho xem trước, lập, duyệt, xác nhận giờ và tính lại phiếu đêm (module-4/02 §5.2–5.3).
/// </summary>
public sealed class TinhPhieuOT(IAppDbContext db, ILichLamViecNguon lich, IThamSoService thamSo, TimeProvider time)
{
    public static readonly TrangThaiDon[] ConHieuLuc =
        [TrangThaiDon.ChoDuyet, TrangThaiDon.TBPDaDuyet, TrangThaiDon.ChoGMDuyet, TrangThaiDon.DaDuyet];

    private static readonly TimeOnly HanhChinhTu = new(8, 0);
    private static readonly TimeOnly HanhChinhDen = new(17, 0);

    public DateTime SangUtc(DateTime diaPhuong) =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(diaPhuong, DateTimeKind.Unspecified), time.LocalTimeZone);

    public DateTime SangDiaPhuong(DateTime utc) => DateTime.SpecifyKind(
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), time.LocalTimeZone), DateTimeKind.Unspecified);

    /// <param name="boQuaPhieuId">Phiếu đang tính lại – không cộng chính nó vào giờ đã có.</param>
    public async Task<KetQuaTinhPhieu> TinhAsync(int nhanVienId, NhomLaoDong nhom, DateTime tu, DateTime den,
        bool laLamLeTrongCa, int? boQuaPhieuId, CancellationToken ct)
    {
        var ngayDau = DateOnly.FromDateTime(tu);
        var ngayCuoi = DateOnly.FromDateTime(den.AddTicks(-1));
        var hs = await HeSoAsync(ngayDau, ct);
        var ts = await TranAsync(ngayDau, ct);
        var lichNv = ((await lich.LayLichAsync([nhanVienId], ngayDau, ngayCuoi, ct)).GetValueOrDefault(nhanVienId) ?? [])
            .ToDictionary(x => x.Ngay);

        var namDau = new DateOnly(ngayDau.Year, 1, 1);
        var namCuoi = new DateOnly(ngayCuoi.Year, 12, 31);
        var khac = await db.PhieuOTPhanDoan.AsNoTracking()
            .Where(p => p.PhieuOT.NhanVienId == nhanVienId && ConHieuLuc.Contains(p.PhieuOT.TrangThai)
                && p.DonTuId != boQuaPhieuId && p.NgayLich >= namDau && p.NgayLich <= namCuoi)
            .Select(p => new { p.NgayLich, p.LoaiNgay, p.SoGio, p.LaDem, p.PhieuOT.LaLamLeTrongCa })
            .ToListAsync(ct);
        var banNgay = khac.Where(x => !x.LaDem && x.LoaiNgay == LoaiOT.NgayThuong).Select(x => x.NgayLich).ToHashSet();

        var doan = PhanDoanOT.Tinh(tu, den,
            d => lichNv.TryGetValue(d, out var l) ? PhanDoanOT.TuLoaiNgay(l.Loai) : LoaiOT.NgayThuong, banNgay, hs);
        var tran = TranOT.Kiem([.. khac.Select(x => new GioOTDaCo(x.NgayLich, x.LoaiNgay, x.SoGio, x.LaLamLeTrongCa))],
            doan, laLamLeTrongCa,
            d => lichNv.TryGetValue(d, out var l) && l.Loai == LoaiNgayLich.LamViec ? l.GioChuan : 0m, ts);

        var canhBao = new List<string>();
        if (tran.CanDuyetCap2) canhBao.Add(MaLoiNghiPhep.CanhBaoTranOT);
        if (nhom == NhomLaoDong.BO && doan.Any(d => d.LoaiNgay == LoaiOT.NgayThuong && TrungHanhChinh(d)))
            canhBao.Add(MaLoiNghiPhep.CanhBaoOTTrungGioHanhChinh);
        return new KetQuaTinhPhieu(doan, tran, canhBao);
    }

    /// <summary>Thay bộ phân đoạn của phiếu (xóa mềm bộ cũ) và cập nhật tổng.</summary>
    public void GanPhanDoan(PhieuOT phieu, IReadOnlyList<DoanOT> doan, bool theoGioCongNhan)
    {
        foreach (var cu in phieu.PhanDoan.Where(x => !x.DaXoa).ToList()) db.PhieuOTPhanDoan.Remove(cu);
        foreach (var d in doan)
            phieu.PhanDoan.Add(new PhieuOTPhanDoan
            {
                TuLuc = SangUtc(d.TuLuc), DenLuc = SangUtc(d.DenLuc), NgayLich = d.NgayLich, LoaiNgay = d.LoaiNgay,
                LaDem = d.LaDem, SoGio = d.SoGio, HeSo = d.HeSo, LaTheoGioCongNhan = theoGioCongNhan,
            });
        var tong = PhanDoanOT.Tong(doan);
        (phieu.SoGio, phieu.SoGioDem, phieu.LoaiOT) = (tong.SoGio, tong.SoGioDem, tong.LoaiOT);
    }

    /// <summary>
    /// BR-OT-09: sau khi lập / hủy phiếu có đoạn ban ngày ngày thường, tính lại hệ số đêm của các phiếu khác
    /// còn hiệu lực, chưa xác nhận giờ, có đoạn đêm cùng ngày lịch. Người gọi lưu.
    /// </summary>
    public async Task TinhLaiPhieuDemAsync(int nhanVienId, IReadOnlyCollection<DateOnly> ngay, int boQuaPhieuId,
        CancellationToken ct)
    {
        if (ngay.Count == 0) return;
        var ds = await db.PhieuOT.Include(p => p.PhanDoan)
            .Where(p => p.NhanVienId == nhanVienId && p.Id != boQuaPhieuId && !p.DaXacNhanGio
                && ConHieuLuc.Contains(p.TrangThai) && p.PhanDoan.Any(d => d.LaDem && ngay.Contains(d.NgayLich)))
            .ToListAsync(ct);
        if (ds.Count == 0) return;
        var nhom = await db.NhanVien.AsNoTracking().Where(n => n.Id == nhanVienId).Select(n => n.NhomLaoDong).FirstAsync(ct);
        foreach (var p in ds)
        {
            var kq = await TinhAsync(nhanVienId, nhom, SangDiaPhuong(p.ThoiDiemBatDau), SangDiaPhuong(p.ThoiDiemKetThuc),
                p.LaLamLeTrongCa, p.Id, ct);
            GanPhanDoan(p, kq.Doan, false);
        }
    }

    public async Task<HeSoOT> HeSoAsync(DateOnly ngay, CancellationToken ct) => new(
        await thamSo.LaySoThapPhanAsync(MaThamSo.OtHeSoNgayThuong, ngay, ct),
        await thamSo.LaySoThapPhanAsync(MaThamSo.OtHeSoNghiTuan, ngay, ct),
        await thamSo.LaySoThapPhanAsync(MaThamSo.OtHeSoLe, ngay, ct),
        await thamSo.LaySoThapPhanAsync(MaThamSo.OtPhuTroiDem, ngay, ct),
        await thamSo.LaySoThapPhanAsync(MaThamSo.OtPhuTroiDemOt, ngay, ct),
        await GioAsync(MaThamSo.OtDemTu, ngay, HeSoOT.MacDinh.DemTu, ct),
        await GioAsync(MaThamSo.OtDemDen, ngay, HeSoOT.MacDinh.DemDen, ct));

    public async Task<ThamSoTranOT> TranAsync(DateOnly ngay, CancellationToken ct) => new(
        await thamSo.LaySoThapPhanAsync(MaThamSo.OtTranThang, ngay, ct),
        await thamSo.LaySoThapPhanAsync(MaThamSo.OtTranNam, ngay, ct),
        await thamSo.LaySoThapPhanAsync(MaThamSo.OtTranNgayTyLe, ngay, ct),
        await thamSo.LaySoThapPhanAsync(MaThamSo.OtTranNgayGio, ngay, ct),
        await thamSo.LaySoThapPhanAsync(MaThamSo.OtCanhBaoTyLe, ngay, ct),
        !string.Equals(await thamSo.LayGiaTriAsync(MaThamSo.OtLeTrongCaTinhTran, ngay, ct), "false",
            StringComparison.OrdinalIgnoreCase));

    private async Task<TimeOnly> GioAsync(string ma, DateOnly ngay, TimeOnly macDinh, CancellationToken ct) =>
        TimeOnly.TryParse(await thamSo.LayGiaTriAsync(ma, ngay, ct), CultureInfo.InvariantCulture, out var t) ? t : macDinh;

    private static bool TrungHanhChinh(DoanOT d)
    {
        if (d.TuLuc.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) return false;
        var ngay = DateOnly.FromDateTime(d.TuLuc);
        return d.TuLuc < ngay.ToDateTime(HanhChinhDen) && d.DenLuc > ngay.ToDateTime(HanhChinhTu);
    }
}
