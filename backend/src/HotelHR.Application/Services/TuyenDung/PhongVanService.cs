using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Lịch & kết quả phỏng vấn (FR-TD-07, FR-TD-17; module-2/02 §8.2).</summary>
public interface IPhongVanService
{
    /// <summary>HR. Hồ sơ mới / sàng lọc tự chuyển sang phỏng vấn.</summary>
    Task<PhongVanDto> DatLichAsync(DatLichPhongVanLenh lenh, CancellationToken ct = default);
    Task<PhongVanDto> HuyLichAsync(int id, string? lyDo, CancellationToken ct = default);
    /// <summary>Chỉ người được phân công – điểm 1–5 theo tiêu chí đang hoạt động (giữ được tiêu chí đã chấm trước khi ngừng).</summary>
    Task<PhongVanDto> GhiKetQuaAsync(GhiKetQuaPhongVanLenh lenh, CancellationToken ct = default);
    Task<IReadOnlyList<PhongVanDto>> TheoHoSoAsync(int hoSoId, CancellationToken ct = default);
    /// <summary>Lịch của NV liên kết tài khoản (mặc định từ hôm nay); chưa liên kết ⇒ rỗng.</summary>
    Task<IReadOnlyList<PhongVanDto>> LichCuaToiAsync(DateOnly? tuNgay, DateOnly? denNgay, CancellationToken ct = default);
}

public sealed class PhongVanService(
    IAppDbContext db, ICurrentUser user, TimeProvider time, LichSuTuyenDung lichSu) : IPhongVanService
{
    private const int DoDaiDiaDiem = 300;
    private const int DoDaiNhanXet = 2000;
    private const int DoDaiGhiChu = 500;

    public async Task<PhongVanDto> DatLichAsync(DatLichPhongVanLenh lenh, CancellationToken ct = default)
    {
        var h = await db.HoSoTuyenDung.FirstOrDefaultAsync(x => x.Id == lenh.HoSoTuyenDungId, ct)
            ?? throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoKhongTonTai, "Hồ sơ tuyển dụng không tồn tại.");
        var truoc = h.TrangThai;
        var moi = MayTrangThaiHoSoTuyenDung.NghiepVu.Chuyen(truoc, HanhDongTuyenDung.DatLichPhongVan);
        if (lenh.Vong < 1) throw new LoiNghiepVuException(KiemTra.MaLoi, "Vòng phỏng vấn phải từ 1.");
        if (!await db.NhanVien.AnyAsync(n => n.Id == lenh.NguoiPhongVanId && n.TrangThai != TrangThaiNhanVien.DaNghiViec, ct))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Người phỏng vấn không hợp lệ.");
        if (await db.PhongVanUngVien.AnyAsync(p => p.HoSoTuyenDungId == h.Id && p.Vong == lenh.Vong
                && p.NguoiPhongVanId == lenh.NguoiPhongVanId, ct))
            throw new LoiNghiepVuException(MaLoiTuyenDung.TrungLichPhongVan, "Người này đã có lịch phỏng vấn ở vòng này.");

        var pv = new PhongVanUngVien
        {
            HoSoTuyenDungId = h.Id, Vong = lenh.Vong, ThoiGian = DateTime.SpecifyKind(lenh.ThoiGian.ToUniversalTime(), DateTimeKind.Utc),
            HinhThuc = lenh.HinhThuc, DiaDiem = KiemTra.TuyChon(lenh.DiaDiem, "địa điểm", DoDaiDiaDiem),
            NguoiPhongVanId = lenh.NguoiPhongVanId,
        };
        db.PhongVanUngVien.Add(pv);
        if (moi != truoc)
        {
            h.TrangThai = moi;
            lichSu.HoSo(h, HanhDongTuyenDung.DatLichPhongVan, truoc, $"Vòng {lenh.Vong}");
        }
        await db.SaveChangesAsync(ct);
        return PhongVanDto.Tu(pv);
    }

    public async Task<PhongVanDto> HuyLichAsync(int id, string? lyDo, CancellationToken ct = default)
    {
        var pv = await TimAsync(id, ct);
        if (pv.TrangThai != TrangThaiPhongVan.DaLenLich)
            throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai, "Chỉ hủy được lịch chưa phỏng vấn.");
        pv.TrangThai = TrangThaiPhongVan.DaHuy;
        var h = await db.HoSoTuyenDung.FirstAsync(x => x.Id == pv.HoSoTuyenDungId, ct);
        var ghiChu = KiemTra.TuyChon(lyDo, "lý do hủy", DoDaiGhiChu);
        lichSu.HoSo(h, HanhDongTuyenDung.Huy, h.TrangThai, $"Hủy lịch phỏng vấn vòng {pv.Vong}" + (ghiChu is null ? "" : $": {ghiChu}"));
        await db.SaveChangesAsync(ct);
        return PhongVanDto.Tu(pv);
    }

    public async Task<PhongVanDto> GhiKetQuaAsync(GhiKetQuaPhongVanLenh lenh, CancellationToken ct = default)
    {
        var pv = await TimAsync(lenh.PhongVanId, ct);
        if (user.NhanVienId is not int nv || nv != pv.NguoiPhongVanId)
            throw new LoiNghiepVuException(MaLoiTuyenDung.KhongPhaiNguoiPhongVan, "Bạn không phải người phỏng vấn được phân công.");
        if (pv.TrangThai is not (TrangThaiPhongVan.DaLenLich or TrangThaiPhongVan.DaHoanThanh)
            || await db.HoSoTuyenDung.AnyAsync(h => h.Id == pv.HoSoTuyenDungId && h.DaAnDanh, ct))
            throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai, "Lịch phỏng vấn đã hủy – không ghi kết quả.");
        if (lenh.DanhGia.Count == 0 || lenh.DanhGia.Select(d => d.TieuChiId).Distinct().Count() != lenh.DanhGia.Count)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng chấm mỗi tiêu chí một lần.");

        var daCham = pv.DanhGia.Select(d => d.TieuChiId).ToHashSet();
        var hopLe = await db.DanhMuc.Where(d => d.LoaiDanhMuc.Ma == MaLoaiDanhMuc.TieuChiPhongVan
                && (d.DangHoatDong || daCham.Contains(d.Id)))
            .Select(d => d.Id).ToListAsync(ct);
        foreach (var d in lenh.DanhGia)
        {
            if (!hopLe.Contains(d.TieuChiId))
                throw new LoiNghiepVuException("DANH_MUC_SAI_LOAI", "Giá trị danh mục không hợp lệ.");
            if (d.Diem is < 1 or > 5)
                throw new LoiNghiepVuException(KiemTra.MaLoi, "Điểm mỗi tiêu chí từ 1 đến 5.");
        }

        foreach (var cu in pv.DanhGia.ToList()) pv.DanhGia.Remove(cu);
        foreach (var d in lenh.DanhGia)
            pv.DanhGia.Add(new PhongVanDanhGia
            {
                TieuChiId = d.TieuChiId, Diem = d.Diem, GhiChu = KiemTra.TuyChon(d.GhiChu, "ghi chú", DoDaiGhiChu),
            });
        pv.DiemTrungBinh = Math.Round((decimal)lenh.DanhGia.Average(d => d.Diem), 2, MidpointRounding.AwayFromZero);
        pv.KetQua = lenh.KetQua;
        pv.NhanXet = KiemTra.TuyChon(lenh.NhanXet, "nhận xét", DoDaiNhanXet);
        pv.TrangThai = TrangThaiPhongVan.DaHoanThanh;
        await db.SaveChangesAsync(ct);
        return PhongVanDto.Tu(pv);
    }

    public async Task<IReadOnlyList<PhongVanDto>> TheoHoSoAsync(int hoSoId, CancellationToken ct = default) =>
        [.. (await db.PhongVanUngVien.AsNoTracking().Include(p => p.DanhGia).Where(p => p.HoSoTuyenDungId == hoSoId)
            .OrderBy(p => p.Vong).ThenBy(p => p.ThoiGian).ToListAsync(ct)).Select(PhongVanDto.Tu)];

    public async Task<IReadOnlyList<PhongVanDto>> LichCuaToiAsync(DateOnly? tuNgay, DateOnly? denNgay, CancellationToken ct = default)
    {
        if (user.NhanVienId is not int nv) return [];
        var tu = DauNgayUtc(tuNgay ?? time.HomNay());
        var q = db.PhongVanUngVien.AsNoTracking().Include(p => p.DanhGia)
            .Where(p => p.NguoiPhongVanId == nv && p.TrangThai != TrangThaiPhongVan.DaHuy && p.ThoiGian >= tu
                && !p.HoSoTuyenDung.DaAnDanh);
        if (denNgay is { } den)
        {
            var het = DauNgayUtc(den.AddDays(1));
            q = q.Where(p => p.ThoiGian < het);
        }
        return [.. (await q.OrderBy(p => p.ThoiGian).ToListAsync(ct)).Select(PhongVanDto.Tu)];
    }

    /// <summary>00:00 giờ địa phương của ngày ⇒ UTC (lịch lưu UTC).</summary>
    private DateTime DauNgayUtc(DateOnly ngay) =>
        TimeZoneInfo.ConvertTimeToUtc(ngay.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified), time.LocalTimeZone);

    private async Task<PhongVanUngVien> TimAsync(int id, CancellationToken ct) =>
        await db.PhongVanUngVien.Include(p => p.DanhGia).FirstOrDefaultAsync(p => p.Id == id, ct)
        ?? throw new LoiNghiepVuException(MaLoiTuyenDung.PhongVanKhongTonTai, "Lịch phỏng vấn không tồn tại.");
}
