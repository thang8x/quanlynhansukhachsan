using HotelHR.Domain.Enums;

namespace HotelHR.Infrastructure.Data.Seed.DuLieuMau;

/// <summary>Một HĐ mẫu; ngày tính tương đối từ "hôm nay" lúc seed (số ngày lệch).</summary>
internal sealed record HopDongMau(
    LoaiHopDong Loai, TrangThaiHopDong TrangThai, int TuNgay, int? DenNgay, decimal LuongCoBan, decimal LuongHieuQua,
    bool NoiTiepHopDongTruoc = false);

/// <summary>Một phụ lục mẫu (đã hiệu lực) của HĐ cuối của NV.</summary>
internal sealed record PhuLucMau(int TuNgay, decimal? LuongCoBanMoi, string? MaPhuCapMoi, decimal? SoTienPhuCapMoi);

/// <summary>Một NV mẫu – mã <c>DEMO..</c>; <paramref name="TaiKhoan"/> gắn khi tài khoản chưa liên kết NV (Q-3F-07).</summary>
internal sealed record NhanVienMau(
    string Ma, string HoTen, GioiTinh GioiTinh, string MaBoPhan, string MaChucDanh, NhomLaoDong Nhom,
    TrangThaiNhanVien TrangThai, IReadOnlyList<HopDongMau> HopDong, IReadOnlyList<PhuLucMau> PhuLuc, string? TaiKhoan = null);

/// <summary>
/// Kịch bản dữ liệu mẫu 3F (analyze/khai-quat-chuc-nang-dot-3f §3.1, 07 §5). Lương số tròn trên mức tối thiểu vùng I; thử việc ≤ 30 ngày (chức danh phổ thông).
/// </summary>
internal static class KichBanDuLieuMau
{
    public const string TienTo = "DEMO";

    public static IReadOnlyList<NhanVienMau> DanhSach() =>
    [
        // 1 – thử việc sắp kết thúc, tài khoản nv.demo (HĐ của tôi, cảnh báo thử việc, E2E-33)
        new("DEMO01", "Phạm Thị Lễ Tân", GioiTinh.Nu, "FO-LT", "LT-NV", NhomLaoDong.XoayCa, TrangThaiNhanVien.ThuViec,
            [new(LoaiHopDong.ThuViec, TrangThaiHopDong.HieuLuc, -16, 13, 8_000_000m, 1_500_000m)], [], "nv.demo"),
        // 2 – XĐTH lần 1 sắp hết hạn (tái ký E2E-31, cảnh báo HĐ); tài khoản nvfb.demo (đơn / OT do TBP F&B duyệt – E2E-41..45)
        new("DEMO02", "Nguyễn Văn Nhà Hàng", GioiTinh.Nam, "FB-NH", "FB-PV", NhomLaoDong.XoayCa, TrangThaiNhanVien.ChinhThuc,
            [new(LoaiHopDong.XacDinhThoiHan, TrangThaiHopDong.HieuLuc, -345, 20, 7_500_000m, 1_500_000m)], [], "nvfb.demo"),
        // 3 – XĐTH lần 2 sắp hết hạn ⇒ gợi ý KXĐTH
        new("DEMO03", "Trần Văn Bếp Nóng", GioiTinh.Nam, "BEP-NONG", "BEP-COM", NhomLaoDong.XoayCa, TrangThaiNhanVien.ChinhThuc,
            [
                new(LoaiHopDong.XacDinhThoiHan, TrangThaiHopDong.HetHan, -705, -341, 7_000_000m, 1_000_000m),
                new(LoaiHopDong.XacDinhThoiHan, TrangThaiHopDong.HieuLuc, -340, 25, 8_000_000m, 1_500_000m, NoiTiepHopDongTruoc: true),
            ], []),
        // 4 – KXĐTH có 2 phụ lục (tăng lương, thêm phụ cấp) – dòng thời gian lương, E2E-35
        new("DEMO04", "Lê Thị Buồng Phòng", GioiTinh.Nu, "HK-BP", "HK-NVB", NhomLaoDong.XoayCa, TrangThaiNhanVien.ChinhThuc,
            [new(LoaiHopDong.KhongXacDinhThoiHan, TrangThaiHopDong.HieuLuc, -730, null, 7_000_000m, 1_000_000m)],
            [new(-365, 7_800_000m, null, null), new(-90, null, "TRACH_NHIEM", 500_000m)]),
        // 5 – thời vụ 20 ngày (không thuộc diện BH)
        new("DEMO05", "Hoàng Văn Bar", GioiTinh.Nam, "FB-BAR", "FB-BAR", NhomLaoDong.XoayCa, TrangThaiNhanVien.ChinhThuc,
            [new(LoaiHopDong.ThoiVu, TrangThaiHopDong.HieuLuc, -5, 14, 7_000_000m, 0m)], []),
        // 6 – đã nghỉ việc, HĐ chấm dứt (không cảnh báo)
        new("DEMO06", "Vũ Văn An Ninh", GioiTinh.Nam, "AN", "AN-NV", NhomLaoDong.XoayCa, TrangThaiNhanVien.DaNghiViec,
            [new(LoaiHopDong.XacDinhThoiHan, TrangThaiHopDong.ChamDut, -400, -35, 7_000_000m, 500_000m)], []),
        // 7 – trưởng ca F&B, tài khoản tbp.demo (phạm vi bộ phận F&B, E2E-37)
        new("DEMO07", "Lê Văn Trưởng Ca", GioiTinh.Nam, "FB", "FB-TC", NhomLaoDong.XoayCa, TrangThaiNhanVien.ChinhThuc,
            [new(LoaiHopDong.KhongXacDinhThoiHan, TrangThaiHopDong.HieuLuc, -900, null, 12_000_000m, 3_000_000m)], [], "tbp.demo"),
        // 8 – HĐ chờ duyệt (hàng chờ GM, E2E-32)
        new("DEMO08", "Đỗ Thị Chờ Duyệt", GioiTinh.Nu, "FO-LT", "LT-NV", NhomLaoDong.XoayCa, TrangThaiNhanVien.ThuViec,
            [new(LoaiHopDong.ThuViec, TrangThaiHopDong.ChoDuyet, 7, 36, 8_000_000m, 1_500_000m)], []),
        // 9 – HĐ nháp (do tiếp nhận) – "HĐ của tôi" không thấy nháp
        new("DEMO09", "Bùi Văn Hồ Sơ Mới", GioiTinh.Nam, "FO-LT", "LT-NV", NhomLaoDong.XoayCa, TrangThaiNhanVien.ThuViec,
            [new(LoaiHopDong.ThuViec, TrangThaiHopDong.Nhap, 10, 39, 8_000_000m, 1_500_000m)], []),
        // 10 – kế toán nhóm BO (Q-3F-02)
        new("DEMO10", "Võ Thị Kế Toán", GioiTinh.Nu, "KTOAN", "KTOAN-KTV", NhomLaoDong.BO, TrangThaiNhanVien.ChinhThuc,
            [new(LoaiHopDong.KhongXacDinhThoiHan, TrangThaiHopDong.HieuLuc, -600, null, 11_000_000m, 2_000_000m)], []),
    ];
}
