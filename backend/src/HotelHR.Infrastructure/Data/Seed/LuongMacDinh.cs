using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Infrastructure.Data.Seed;

/// <summary>
/// Khoản lương hệ thống và biểu thuế TNCN mặc định (module-6/03 §5–§6). Id cố định – CHỈ THÊM VÀO CUỐI.
/// Quy ước <see cref="CachTinhKhoanLuong"/>: <c>NhapTay</c> = nhập qua biến động; <c>TheoCong</c> = engine tính từ công / giờ;
/// <c>CoDinh</c> = engine / M7 sinh (BH, thuế, đoàn phí, quyết toán) – không nhập tay.
/// </summary>
internal static class LuongMacDinh
{
    private static readonly DateOnly NgayHieuLucBieuThue = new(2026, 1, 1);

    private const LoaiKhoanLuong TN = LoaiKhoanLuong.ThuNhap;
    private const LoaiKhoanLuong KT = LoaiKhoanLuong.KhauTru;
    private const CachTinhKhoanLuong Cong = CachTinhKhoanLuong.TheoCong;
    private const CachTinhKhoanLuong Tay = CachTinhKhoanLuong.NhapTay;
    private const CachTinhKhoanLuong He = CachTinhKhoanLuong.CoDinh;

    private static readonly (string Ma, string Ten, LoaiKhoanLuong Loai, bool ChiuThue, bool TinhBh, CachTinhKhoanLuong Cach, int ThuTu)[] Khoan =
    [
        ("LUONG_TG", "Lương thời gian", TN, true, false, Cong, 10),
        ("LUONG_HQ", "Lương hiệu quả", TN, true, false, Cong, 20),
        ("OT_150", "Làm thêm ngày thường", TN, true, false, Cong, 30),
        ("OT_200", "Làm thêm ngày nghỉ tuần", TN, true, false, Cong, 31),
        ("OT_300", "Làm thêm ngày lễ, Tết", TN, true, false, Cong, 32),
        ("OT_DEM", "Làm thêm ban đêm", TN, true, false, Cong, 33),
        ("OT_CHENH_NGHI_BU", "Chênh lệch làm thêm nghỉ bù", TN, false, false, Cong, 34),
        ("PC_DEM", "Phụ cấp làm đêm", TN, true, false, Cong, 40),
        // Một khoản / loại phụ cấp seed (CauHinhHopDongMacDinh.LoaiPhuCap, cờ theo loại).
        ("PC_AN_CA", "Phụ cấp ăn ca", TN, true, false, Cong, 50),
        ("PC_XANG_XE", "Phụ cấp xăng xe", TN, true, false, Cong, 51),
        ("PC_DIEN_THOAI", "Phụ cấp điện thoại", TN, true, false, Cong, 52),
        ("PC_TRACH_NHIEM", "Phụ cấp trách nhiệm", TN, true, true, Cong, 53),
        ("PC_DOC_HAI", "Phụ cấp độc hại", TN, true, true, Cong, 54),
        ("PC_NGOAI_NGU", "Phụ cấp ngoại ngữ", TN, true, false, Cong, 55),
        ("SVC", "Service charge", TN, true, false, Cong, 70),
        ("THANH_TOAN_PHEP", "Thanh toán phép năm chưa nghỉ", TN, true, false, Cong, 80),
        ("THANH_TOAN_NGHI_BU", "Thanh toán giờ nghỉ bù", TN, true, false, Cong, 81),
        ("QUY_DOI_PHEP_TON", "Quy đổi tiền phép tồn", TN, true, false, Cong, 82),
        ("THUONG", "Thưởng", TN, true, false, Tay, 90),
        ("TRUY_LINH", "Truy lĩnh", TN, true, false, Tay, 91),
        ("HOAN_THUE", "Hoàn thuế TNCN", TN, false, false, He, 92),
        ("BH_NLD", "BHXH, BHYT, BHTN người lao động", KT, false, false, He, 100),
        ("THUE_TNCN", "Thuế TNCN", KT, false, false, He, 110),
        ("DOAN_PHI", "Đoàn phí công đoàn", KT, false, false, He, 120),
        ("TAM_UNG", "Tạm ứng", KT, false, false, Tay, 130),
        ("TRUY_THU", "Truy thu", KT, false, false, Tay, 131),
        ("TRUY_THU_THUE", "Truy thu thuế TNCN", KT, false, false, He, 132),
        ("KHAU_TRU_KHAC", "Khấu trừ khác", KT, false, false, Tay, 133),
    ];

    public static IEnumerable<KhoanLuong> KhoanLuong() => Khoan.Select((k, i) => new KhoanLuong
    {
        Id = i + 1, Ma = k.Ma, Ten = k.Ten, Loai = k.Loai, ChiuThue = k.ChiuThue, TinhBaoHiem = k.TinhBh,
        CachTinh = k.Cach, ThuTuHienThi = k.ThuTu, LaHeThong = true, DangHoatDong = true,
        NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    });

    /// <summary>Biểu lũy tiến 5 bậc (PRD §1.4) ⚖️.</summary>
    public static IEnumerable<BieuThueTNCN> BieuThue() =>
    [
        Bac(1, 1, 0m, 10_000_000m, 5m),
        Bac(2, 2, 10_000_000m, 30_000_000m, 10m),
        Bac(3, 3, 30_000_000m, 60_000_000m, 20m),
        Bac(4, 4, 60_000_000m, 100_000_000m, 30m),
        Bac(5, 5, 100_000_000m, null, 35m),
    ];

    private static BieuThueTNCN Bac(int id, int bac, decimal tu, decimal? den, decimal thueSuat) => new()
    {
        Id = id, NgayHieuLuc = NgayHieuLucBieuThue, Bac = bac, ThuNhapTu = tu, ThuNhapDen = den, ThueSuat = thueSuat,
        NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    };
}
