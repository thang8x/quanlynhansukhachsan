using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelHR.Application.Services.NghiPhep.CapPhep;

/// <summary>Kết quả cấp phép một năm: số NV có bút toán mới, số NV không phát sinh gì (đã cấp / chưa đến hạn).</summary>
public sealed record KetQuaCapPhepDto(int Nam, int SoNhanVienDuocCap, int SoNhanVienBoQua, decimal TongSoNgay);

/// <summary>Cấp phép năm (module-4/02 §9 bước 1–3) – dùng cho job hằng ngày và mutation <c>capPhepNam</c>.</summary>
public interface ICapPhepService
{
    /// <summary>Ghi các bút toán cấp năm <paramref name="nam"/> đã đến hạn hôm nay; chạy lại không trùng (khóa nguồn).</summary>
    Task<KetQuaCapPhepDto> CapPhepAsync(int nam, int? nhanVienId = null, CancellationToken ct = default);
    /// <summary>Tạo <c>KyPhepNam</c> năm <paramref name="nam"/> nếu chưa có (hạn tồn theo <c>PHEP_TON_HAN</c>).</summary>
    Task<KyPhepNam> DamBaoKyPhepNamAsync(int nam, CancellationToken ct = default);
    /// <summary>Định mức năm (cơ bản + thâm niên, đã làm tròn) của NV.</summary>
    Task<decimal> DinhMucAsync(int nhanVienId, int nam, CancellationToken ct = default);
}

public sealed class CapPhepService(
    IAppDbContext db, ISoDuNghiService soDu, IThamSoService thamSo, ILichLamViecNguon lich, TimeProvider time,
    ILogger<CapPhepService> logger) : ICapPhepService
{
    private sealed record NhanVienCap(int Id, DateOnly NgayVaoLam, NhomLaoDong Nhom, int CoBan);

    public async Task<KetQuaCapPhepDto> CapPhepAsync(int nam, int? nhanVienId = null, CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        if (homNay < new DateOnly(nam, 1, 1)) return new KetQuaCapPhepDto(nam, 0, 0, 0);
        if (nhanVienId is int id && !await db.NhanVien.AnyAsync(n => n.Id == id, ct))
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Nhân viên không tồn tại.");

        var ky = await DamBaoKyPhepNamAsync(nam, ct);
        var chuKy = await thamSo.LaySoNguyenAsync(MaThamSo.PhepThamNienSoNam, ct: ct);
        var tyLe = await thamSo.LaySoThapPhanAsync(MaThamSo.PhepThangDuDieuKienTyLe, ct: ct);
        var cuoiNam = new DateOnly(nam, 12, 31);
        var dsNv = await db.NhanVien.AsNoTracking()
            .Where(n => n.TrangThai != TrangThaiNhanVien.DaNghiViec && n.NgayVaoLam <= cuoiNam && n.NgayVaoLam <= homNay)
            .Where(n => nhanVienId == null || n.Id == nhanVienId)
            .OrderBy(n => n.Id)
            .Select(n => new NhanVienCap(n.Id, n.NgayVaoLam, n.NhomLaoDong,
                n.SoNgayPhepNamRieng ?? n.ChucDanh.SoNgayPhepNamCoBan))
            .ToListAsync(ct);

        int duocCap = 0, boQua = 0;
        var tong = 0m;
        foreach (var nv in dsNv)
        {
            try
            {
                var dinhMuc = KeHoachCapPhep.DinhMucNam(nv.CoBan, nv.NgayVaoLam, nam, chuKy);
                var duDieuKien = await ThangVaoLamDuDieuKienAsync(nv, nam, tyLe, ct);
                var keHoach = KeHoachCapPhep.LapKeHoach(nv.NgayVaoLam, dinhMuc, nam, homNay, duDieuKien);
                var daGhi = keHoach.Count == 0 ? 0m : await GhiAsync(nv.Id, nam, ky.HanTon, keHoach, ct);
                if (daGhi != 0) { duocCap++; tong += daGhi; } else boQua++;
            }
            catch (Exception ex) when (ex is not OperationCanceledException && nhanVienId == null)
            {
                // Toàn KS: lỗi một NV ghi log rồi chạy tiếp NV khác (02 §9).
                logger.LogError(ex, "Cấp phép năm {Nam} lỗi với NV {NhanVienId}", nam, nv.Id);
                boQua++;
            }
        }
        return new KetQuaCapPhepDto(nam, duocCap, boQua, tong);
    }

    public async Task<KyPhepNam> DamBaoKyPhepNamAsync(int nam, CancellationToken ct = default)
    {
        var ky = await db.KyPhepNam.AsNoTracking().FirstOrDefaultAsync(k => k.Nam == nam, ct);
        if (ky is not null) return ky;
        var hanTon = await soDu.HanTonMacDinhAsync(nam, ct);
        ky = new KyPhepNam { Nam = nam, TrangThai = TrangThaiKyPhep.Mo, HanTon = hanTon };
        db.KyPhepNam.Add(ky);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            db.KyPhepNam.Entry(ky).State = EntityState.Detached;
            return await db.KyPhepNam.AsNoTracking().FirstAsync(k => k.Nam == nam, ct);
        }
        return ky;
    }

    public async Task<decimal> DinhMucAsync(int nhanVienId, int nam, CancellationToken ct = default)
    {
        var nv = await db.NhanVien.AsNoTracking().Where(n => n.Id == nhanVienId)
            .Select(n => new { n.NgayVaoLam, CoBan = n.SoNgayPhepNamRieng ?? n.ChucDanh.SoNgayPhepNamCoBan })
            .FirstOrDefaultAsync(ct)
            ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Nhân viên không tồn tại.");
        var chuKy = await thamSo.LaySoNguyenAsync(MaThamSo.PhepThamNienSoNam, ct: ct);
        return KeHoachCapPhep.DinhMucNam(nv.CoBan, nv.NgayVaoLam, nam, chuKy);
    }

    /// <summary>Tháng vào làm (nếu thuộc năm N, vào sau ngày 1) đủ điều kiện khi ngày làm việc ≥ tỷ lệ × ngày làm việc cả tháng.</summary>
    private async Task<bool> ThangVaoLamDuDieuKienAsync(NhanVienCap nv, int nam, decimal tyLe, CancellationToken ct)
    {
        if (nv.NgayVaoLam.Year != nam || nv.NgayVaoLam.Day == 1) return true;
        var dauThang = new DateOnly(nam, nv.NgayVaoLam.Month, 1);
        var cuoiThang = dauThang.AddMonths(1).AddDays(-1);
        var lichNv = await lich.LayLichAsync([nv.Id], dauThang, cuoiThang, ct);
        var soNgayLam = lichNv.TryGetValue(nv.Id, out var ds) ? ds.Count(d => d.Loai == LoaiNgayLich.LamViec) : 0;
        var ngayLe = await db.NgayLe.AsNoTracking().Where(x => x.Ngay >= dauThang && x.Ngay <= cuoiThang)
            .ToDictionaryAsync(x => x.Ngay, x => x.Loai, ct);
        var caThang = 0;
        for (var d = dauThang; d <= cuoiThang; d = d.AddDays(1))
        {
            LoaiNgayLe? le = ngayLe.TryGetValue(d, out var l) ? l : null;
            if (LichQuyUoc.PhanLoai(nv.Nhom, DateOnly.MinValue, null, d, le, null) == LoaiNgayLich.LamViec) caThang++;
        }
        return caThang > 0 && soNgayLam >= tyLe * caThang;
    }

    /// <summary>Một NV một giao dịch, khóa theo NV; trả tổng số ngày vừa ghi.</summary>
    private Task<decimal> GhiAsync(int nhanVienId, int nam, DateOnly hanTon, IReadOnlyList<ButToanCapDuKien> keHoach,
        CancellationToken ct) =>
        db.TrongTransactionAsync(async c =>
        {
            await soDu.KhoaNhanVienAsync(nhanVienId, c);
            var tong = 0m;
            foreach (var bt in keHoach)
            {
                var moi = await soDu.GhiNeuChuaCoAsync(new SoDuNghi
                {
                    NhanVienId = nhanVienId, LoaiQuy = LoaiQuyNghi.PhepNam, LoaiButToan = bt.Loai, SoLuong = bt.SoLuong,
                    NamPhep = nam, NgayHieuLuc = bt.NgayHieuLuc, NgayHetHan = hanTon, MaNguon = bt.MaNguon,
                    GhiChu = bt.GhiChu,
                }, c);
                if (moi) tong += bt.SoLuong;
            }
            await db.SaveChangesAsync(c);
            return tong;
        }, ct);
}
