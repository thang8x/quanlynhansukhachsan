using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.CapPhep;
using HotelHR.Application.Services.NghiPhep.NghiBu;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelHR.Infrastructure.Data.Seed.DuLieuMau;

/// <summary>
/// D4F.1 – dữ liệu mẫu Module 4 (chỉ khi bật <c>Seed:DuLieuMau</c>, ngoài Production): ngày lễ năm nay + năm sau,
/// số dư đầu kỳ cho NV <c>DEMO</c>, khai báo nghỉ tuần cho NV xoay ca, một đơn nghỉ và hai phiếu OT đã xong ở tháng trước.
/// Idempotent theo từng phần (MaNguon <c>DEMO:</c>, ngày lễ theo ngày, khai báo / đơn theo NV). Ghi trạng thái cuối, không qua quy trình.
/// </summary>
public sealed class NghiPhepMauSeeder(AppDbContext db, ICapPhepService capPhep, TimeProvider time, ILogger<NghiPhepMauSeeder> logger)
{
    private const string GhiChuMau = "Dữ liệu mẫu (DEMO)";
    private const decimal PhepDauKy = 12m;
    private const decimal TonNamTruoc = 3m;

    public async Task SeedAsync(CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        await NgayLeAsync(homNay, ct);
        await KyLuongAsync(homNay, ct);
        var nv =await db.NhanVien.AsNoTracking()
            .Where(n => n.MaNhanVien.StartsWith(KichBanDuLieuMau.TienTo) && n.TrangThai != TrangThaiNhanVien.DaNghiViec)
            .ToDictionaryAsync(n => n.MaNhanVien, n => n.Id, ct);
        if (nv.Count == 0) return;

        await SoDuDauKyAsync(nv.Values, homNay, ct);
        if (nv.TryGetValue("DEMO03", out var xoayCa)) await NghiTuanAsync(xoayCa, homNay, ct);
        if (nv.TryGetValue("DEMO04", out var bp) && nv.TryGetValue("DEMO02", out var nh)) await DonVaPhieuAsync(bp, nh, homNay, ct);
        logger.LogInformation("Đã seed dữ liệu mẫu nghỉ phép / tăng ca cho {SoNhanVien} NV DEMO.", nv.Count);
    }

    private async Task NgayLeAsync(DateOnly homNay, CancellationToken ct)
    {
        var ds = NgayLeMau.CuaNam(homNay.Year).Concat(NgayLeMau.CuaNam(homNay.Year + 1)).ToList();
        var daCo = (await db.NgayLe.Select(x => x.Ngay).ToListAsync(ct)).ToHashSet();
        foreach (var (ngay, ten, loai) in ds.Where(x => !daCo.Contains(x.Ngay)).DistinctBy(x => x.Ngay))
            db.NgayLe.Add(new NgayLe { Ngay = ngay, Ten = ten, Loai = loai });
        await db.SaveChangesAsync(ct);
    }

    /// <summary>Kỳ lương tháng trước và tháng này ở trạng thái Mở (chốt tồn phép cần một kỳ lương mở nhận khoản quy đổi).</summary>
    private async Task KyLuongAsync(DateOnly homNay, CancellationToken ct)
    {
        foreach (var dau in new[] { new DateOnly(homNay.Year, homNay.Month, 1).AddMonths(-1), new DateOnly(homNay.Year, homNay.Month, 1) })
        {
            if (await db.KyLuong.AnyAsync(k => k.Nam == dau.Year && k.Thang == dau.Month, ct)) continue;
            db.KyLuong.Add(new KyLuong { Nam = dau.Year, Thang = dau.Month, TuNgay = dau, DenNgay = dau.AddMonths(1).AddDays(-1) });
        }
        await db.SaveChangesAsync(ct);
    }

    /// <summary>Phép năm nay + phép tồn năm trước (hạn tồn theo kỳ phép năm trước) – dạng bút toán điều chỉnh đầu kỳ.</summary>
    private async Task SoDuDauKyAsync(IEnumerable<int> dsNv, DateOnly homNay, CancellationToken ct)
    {
        var kyNay = await capPhep.DamBaoKyPhepNamAsync(homNay.Year, ct);
        var kyTruoc = await capPhep.DamBaoKyPhepNamAsync(homNay.Year - 1, ct);
        if (kyTruoc.TrangThai == TrangThaiKyPhep.Mo)
        {
            // E2E-50: kỳ năm trước đã chốt năm ⇒ HR chốt tồn được sau hạn tồn (chốt tồn tự lập ảnh chụp NV còn thiếu).
            var theoDoi = await db.KyPhepNam.SingleAsync(k => k.Id == kyTruoc.Id, ct);
            theoDoi.TrangThai = TrangThaiKyPhep.DaChotNam;
            theoDoi.ThoiDiemChotNam = time.GetUtcNow().UtcDateTime;
            theoDoi.GhiChu = GhiChuMau;
        }
        var daCo = (await db.SoDuNghi.Where(x => x.MaNguon != null && x.MaNguon.StartsWith("DEMO:"))
            .Select(x => new { x.NhanVienId, x.MaNguon }).ToListAsync(ct)).Select(x => (x.NhanVienId, x.MaNguon!)).ToHashSet();
        foreach (var id in dsNv)
        {
            Them(id, homNay.Year, PhepDauKy, new DateOnly(homNay.Year, 1, 1), kyNay.HanTon);
            Them(id, homNay.Year - 1, TonNamTruoc, new DateOnly(homNay.Year - 1, 12, 31), kyTruoc.HanTon);
        }
        await db.SaveChangesAsync(ct);

        void Them(int id, int nam, decimal soLuong, DateOnly ngay, DateOnly han)
        {
            var ma = $"DEMO:DAUKY:{nam}";
            if (daCo.Contains((id, ma))) return;
            db.SoDuNghi.Add(new SoDuNghi
            {
                NhanVienId = id, LoaiQuy = LoaiQuyNghi.PhepNam, LoaiButToan = LoaiButToanNghi.DieuChinh, SoLuong = soLuong,
                NamPhep = nam, NgayHieuLuc = ngay, NgayHetHan = han, MaNguon = ma, GhiChu = $"Số dư đầu kỳ – {GhiChuMau}",
            });
        }
    }

    /// <summary>NV xoay ca nghỉ thứ Tư (đi làm Chủ nhật) từ 4 tuần trước đến 8 tuần sau.</summary>
    private async Task NghiTuanAsync(int nhanVienId, DateOnly homNay, CancellationToken ct)
    {
        if (await db.NgayNghiTuanKhaiBao.AnyAsync(x => x.NhanVienId == nhanVienId, ct)) return;
        for (var d = homNay.AddDays(-28); d <= homNay.AddDays(56); d = d.AddDays(1))
        {
            if (d.DayOfWeek is not (DayOfWeek.Wednesday or DayOfWeek.Sunday)) continue;
            db.NgayNghiTuanKhaiBao.Add(new NgayNghiTuanKhaiBao
            {
                NhanVienId = nhanVienId, Ngay = d, LaNgayNghi = d.DayOfWeek == DayOfWeek.Wednesday, GhiChu = GhiChuMau,
            });
        }
        await db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Tháng trước: DEMO04 nghỉ phép 1 ngày (đã duyệt); DEMO02 OT 18:00–20:00 trả tiền; DEMO04 OT 18:00–21:00 chọn nghỉ bù
    /// (đã xác nhận ⇒ quỹ nghỉ bù có nguồn, hạn theo tham số). Ngày chọn thứ Hai / thứ Ba, tránh ngày lễ.
    /// </summary>
    private async Task DonVaPhieuAsync(int nvPhong, int nvNhaHang, DateOnly homNay, CancellationToken ct)
    {
        if (await db.DonTu.AnyAsync(d => d.LyDo == GhiChuMau, ct)) return;
        var le = (await db.NgayLe.Select(x => x.Ngay).ToListAsync(ct)).ToHashSet();
        var dauThangTruoc = new DateOnly(homNay.Year, homNay.Month, 1).AddMonths(-1);
        var ngayDon = NgayThuong(dauThangTruoc.AddDays(9), le);
        var ngayOT = NgayThuong(dauThangTruoc.AddDays(14), le);
        var gui = DateTime.UtcNow;

        var don = new DonNghiPhep
        {
            Loai = LoaiDon.NghiPhep, NhanVienId = nvPhong, TrangThai = TrangThaiDon.DaDuyet, NgayGui = gui, LyDo = GhiChuMau,
            LoaiNghiPhepId = 1, LoaiNghi = LoaiNghi.PhepNam, TuNgay = ngayDon, DenNgay = ngayDon, SoNgay = 1,
            Ngay = [new DonNghiPhepNgay { Ngay = ngayDon, SoNgay = 1 }],
        };
        var traTien = Phieu(nvNhaHang, ngayOT, 18, 20, HinhThucBuOT.TraTien, gui);
        var nghiBu = Phieu(nvPhong, ngayOT, 18, 21, HinhThucBuOT.NghiBu, gui);
        db.DonTu.AddRange(don, traTien, nghiBu);
        await db.SaveChangesAsync(ct);

        db.SoDuNghi.Add(new SoDuNghi
        {
            NhanVienId = nvPhong, LoaiQuy = LoaiQuyNghi.PhepNam, LoaiButToan = LoaiButToanNghi.Tru, SoLuong = -1, NamPhep = ngayDon.Year,
            NgayHieuLuc = ngayDon, DonTuId = don.Id, GhiChu = GhiChuMau,
        });
        var han = ngayOT.AddMonths(3);
        db.SoDuNghi.Add(new SoDuNghi
        {
            NhanVienId = nvPhong, LoaiQuy = LoaiQuyNghi.NghiBu, LoaiButToan = LoaiButToanNghi.QuyDoiOT, SoLuong = 3, NgayHieuLuc = ngayOT,
            NgayHetHan = han, DonTuId = nghiBu.Id, MaNguon = NghiBuService.MaNguonOT(nghiBu.Id), GhiChu = GhiChuMau,
        });
        await db.SaveChangesAsync(ct);
    }

    private PhieuOT Phieu(int nhanVienId, DateOnly ngay, int tuGio, int denGio, HinhThucBuOT bu, DateTime gui)
    {
        var tu = Utc(ngay.ToDateTime(new TimeOnly(tuGio, 0)));
        var den = Utc(ngay.ToDateTime(new TimeOnly(denGio, 0)));
        decimal gio = denGio - tuGio;
        return new PhieuOT
        {
            Loai = LoaiDon.DangKyOT, NhanVienId = nhanVienId, TrangThai = TrangThaiDon.DaDuyet, NgayGui = gui, LyDo = GhiChuMau,
            NgayOT = ngay, ThoiDiemBatDau = tu, ThoiDiemKetThuc = den, SoGio = gio, LoaiOT = LoaiOT.NgayThuong, HinhThucBu = bu,
            ThoiDiemBatDauThucTe = tu, ThoiDiemKetThucThucTe = den, GioCongNhan = gio, DaXacNhanGio = true, ThoiDiemXacNhan = gui,
            PhanDoan =
            [
                new PhieuOTPhanDoan
                {
                    TuLuc = tu, DenLuc = den, NgayLich = ngay, LoaiNgay = LoaiOT.NgayThuong, SoGio = gio, HeSo = 1.5m, LaTheoGioCongNhan = true,
                },
            ],
        };
    }

    private DateTime Utc(DateTime diaPhuong) =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(diaPhuong, DateTimeKind.Unspecified), time.LocalTimeZone);

    /// <summary>Ngày thứ Hai / thứ Ba gần nhất từ <paramref name="tu"/> trở đi, không phải ngày lễ.</summary>
    private static DateOnly NgayThuong(DateOnly tu, HashSet<DateOnly> le)
    {
        var d = tu;
        while (d.DayOfWeek is not (DayOfWeek.Monday or DayOfWeek.Tuesday) || le.Contains(d)) d = d.AddDays(1);
        return d;
    }
}
