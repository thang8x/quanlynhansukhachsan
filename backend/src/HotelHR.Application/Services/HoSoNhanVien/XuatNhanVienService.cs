using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>Bộ lọc xuất – cùng ý nghĩa với bộ lọc màn hình danh sách (05 §3.2).</summary>
public sealed record BoLocXuatNhanVien(
    string? TimKiem, int? BoPhanId, bool GomBoPhanCon, IReadOnlyList<TrangThaiNhanVien>? TrangThai,
    NhomLaoDong? NhomLaoDong, int? ChucDanhId, LoaiHinhLamViec? LoaiHinhLamViec);

/// <summary>Xuất danh sách NV đang lọc ra Excel (FR-NV-02): theo phạm vi, trường nhạy cảm che như màn hình (D4).</summary>
public interface IXuatNhanVienService
{
    Task<TepXuatDto> XuatAsync(BoLocXuatNhanVien boLoc, CancellationToken ct = default);
}

public sealed class XuatNhanVienService(
    INhanVienTruyVanService truyVan, KhoTepXuat kho, ICurrentUser user, TimeProvider time) : IXuatNhanVienService
{
    /// <summary>Giới hạn dòng một lần xuất – khách sạn ~500 NV (NFR M2).</summary>
    public const int SoDongToiDa = 5000;

    private static readonly string[] TieuDe =
    [
        "Mã NV", "Họ tên", "Giới tính", "Ngày sinh", "Bộ phận", "Chức danh", "Cấp bậc", "Nhóm lao động", "Loại hình",
        "Trạng thái", "Ngày vào làm", "Ngày nghỉ việc", "Số điện thoại", "Email", "Số CCCD", "Mã số thuế", "Mã số BHXH",
    ];

    public async Task<TepXuatDto> XuatAsync(BoLocXuatNhanVien boLoc, CancellationToken ct = default)
    {
        var nguoiDung = user.Id ?? throw new LoiNghiepVuException("KHONG_DU_QUYEN", "Bạn không có quyền với dữ liệu này.");
        var q = await truyVan.DanhSachAsync(new TieuChiNhanVien(boLoc.TimKiem, boLoc.BoPhanId, boLoc.GomBoPhanCon), ct);
        if (boLoc.TrangThai is { Count: > 0 } dsTrangThai) q = q.Where(nv => dsTrangThai.Contains(nv.TrangThai));
        if (boLoc.NhomLaoDong is { } nhom) q = q.Where(nv => nv.NhomLaoDong == nhom);
        if (boLoc.ChucDanhId is int chucDanh) q = q.Where(nv => nv.ChucDanhId == chucDanh);
        if (boLoc.LoaiHinhLamViec is { } loaiHinh) q = q.Where(nv => nv.LoaiHinhLamViec == loaiHinh);

        var ds = await q.OrderBy(nv => nv.MaNhanVien).Take(SoDongToiDa)
            .Select(nv => new
            {
                nv.Id, nv.MaNhanVien, nv.HoTen, nv.GioiTinh, nv.NgaySinh, BoPhan = nv.BoPhan.Ten, ChucDanh = nv.ChucDanh.Ten,
                CapBac = nv.CapBac != null ? nv.CapBac.Ten : null, nv.NhomLaoDong, nv.LoaiHinhLamViec, nv.TrangThai,
                nv.NgayVaoLam, nv.NgayNghiViec, nv.SoDienThoai, nv.Email, nv.SoCCCD, nv.MaSoThue, nv.MaSoBHXH,
            })
            .ToListAsync(ct);

        var dong = ds.Select(x =>
        {
            var duocXem = truyVan.DuocXemNhayCam(x.Id);
            string? Che(string? s) => duocXem ? s : CheThongTin.Che(s);
            return (IReadOnlyList<string?>)
            [
                x.MaNhanVien, x.HoTen, NhanHienThi.GioiTinh(x.GioiTinh), Ngay(x.NgaySinh), x.BoPhan, x.ChucDanh, x.CapBac,
                NhanHienThi.NhomLaoDong(x.NhomLaoDong), NhanHienThi.LoaiHinh(x.LoaiHinhLamViec),
                NhanHienThi.TrangThai(x.TrangThai), Ngay(x.NgayVaoLam), x.NgayNghiViec is { } n ? Ngay(n) : null,
                x.SoDienThoai, x.Email, Che(x.SoCCCD), Che(x.MaSoThue), Che(x.MaSoBHXH),
            ];
        });

        var noiDung = XlsxDonGian.Tao("Nhân viên", TieuDe, dong);
        var tenFile = $"nhan-vien-{time.GetLocalNow():yyyyMMdd-HHmm}.xlsx";
        return kho.Luu(nguoiDung, tenFile, XlsxDonGian.KieuNoiDung, noiDung);
    }

    private static string Ngay(DateOnly d) => d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
}

/// <summary>Nhãn tiếng Việt của enum hồ sơ (tệp xuất, thông điệp).</summary>
public static class NhanHienThi
{
    public static string GioiTinh(GioiTinh x) => x switch
    {
        Domain.Enums.GioiTinh.Nam => "Nam", Domain.Enums.GioiTinh.Nu => "Nữ", _ => "Khác",
    };

    public static string NhomLaoDong(NhomLaoDong x) => x == Domain.Enums.NhomLaoDong.BO ? "Văn phòng (BO)" : "Xoay ca";

    public static string LoaiHinh(LoaiHinhLamViec x) => x switch
    {
        LoaiHinhLamViec.ToanThoiGian => "Toàn thời gian", LoaiHinhLamViec.BanThoiGian => "Bán thời gian", _ => "Thời vụ",
    };

    public static string TrangThai(TrangThaiNhanVien x) => x switch
    {
        TrangThaiNhanVien.ThuViec => "Thử việc", TrangThaiNhanVien.ChinhThuc => "Chính thức",
        TrangThaiNhanVien.TamNghi => "Tạm nghỉ", _ => "Đã nghỉ việc",
    };
}
