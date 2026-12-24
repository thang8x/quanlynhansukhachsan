namespace HotelHR.Domain.Common;

/// <summary>Định nghĩa một quyền. <see cref="Id"/> cố định – không bao giờ đánh số lại.</summary>
public sealed record DinhNghiaQuyen(int Id, string Ma, string Ten, string PhanHe, bool CoPhamVi);

/// <summary>
/// Danh mục quyền của hệ thống (bảng Quyen) – nguồn sự thật nằm trong code vì mỗi quyền phải có điểm kiểm tra tương ứng.
/// Ma trận vai trò ↔ quyền (VaiTroQuyen) chỉnh được trên UI; giá trị mặc định khớp PRD §2.
/// </summary>
public static class DanhSachQuyen
{
    public const string DashboardXem = "DASHBOARD.XEM";
    public const string ToChucXem = "TO_CHUC.XEM";
    public const string ToChucQuanLy = "TO_CHUC.QUAN_LY";
    public const string NhanVienXem = "NHAN_VIEN.XEM";
    public const string NhanVienTao = "NHAN_VIEN.TAO";
    public const string NhanVienSua = "NHAN_VIEN.SUA";
    public const string NhanVienXoa = "NHAN_VIEN.XOA";
    public const string HopDongXem = "HOP_DONG.XEM";
    public const string HopDongQuanLy = "HOP_DONG.QUAN_LY";
    public const string CaXem = "CA.XEM";
    public const string CaQuanLy = "CA.QUAN_LY";
    public const string LichXem = "LICH.XEM";
    public const string LichQuanLy = "LICH.QUAN_LY";
    public const string ChamCongXem = "CHAM_CONG.XEM";
    public const string ChamCongSua = "CHAM_CONG.SUA";
    public const string ChamCongImport = "CHAM_CONG.IMPORT";
    public const string DonXem = "DON.XEM";
    public const string DonTao = "DON.TAO";
    public const string DonDuyet = "DON.DUYET";
    public const string DonDuyetCap2 = "DON.DUYET_CAP2";
    public const string BangCongXem = "BANG_CONG.XEM";
    public const string BangCongXacNhan = "BANG_CONG.XAC_NHAN";
    public const string BangCongChot = "BANG_CONG.CHOT";
    public const string BangCongMoKhoa = "BANG_CONG.MO_KHOA";
    public const string BangLuongXem = "BANG_LUONG.XEM";
    public const string BangLuongTinh = "BANG_LUONG.TINH";
    public const string BangLuongDuyet = "BANG_LUONG.DUYET";
    public const string BangLuongKhoa = "BANG_LUONG.KHOA";
    public const string PhieuLuongXem = "PHIEU_LUONG.XEM";
    public const string CauHinhXem = "CAU_HINH.XEM";
    public const string CauHinhSuaHeThong = "CAU_HINH.SUA_HE_THONG";
    public const string CauHinhSuaLuong = "CAU_HINH.SUA_LUONG";
    public const string DanhMucXem = "DANH_MUC.XEM";
    public const string DanhMucQuanLy = "DANH_MUC.QUAN_LY";
    public const string TaiKhoanXem = "TAI_KHOAN.XEM";
    public const string TaiKhoanQuanLy = "TAI_KHOAN.QUAN_LY";
    public const string VaiTroQuanLy = "VAI_TRO.QUAN_LY";
    public const string QuyetDinhXem = "QUYET_DINH.XEM";
    public const string QuyetDinhQuanLy = "QUYET_DINH.QUAN_LY";
    public const string QuyetDinhKy = "QUYET_DINH.KY";
    public const string BaoHiemXem = "BAO_HIEM.XEM";
    public const string BaoHiemQuanLy = "BAO_HIEM.QUAN_LY";
    public const string ThueXem = "THUE.XEM";
    public const string ThueQuanLy = "THUE.QUAN_LY";
    public const string TuyenDungXem = "TUYEN_DUNG.XEM";
    public const string TuyenDungDeXuat = "TUYEN_DUNG.DE_XUAT";
    public const string TuyenDungQuanLy = "TUYEN_DUNG.QUAN_LY";
    public const string TuyenDungDuyet = "TUYEN_DUNG.DUYET";
    public const string HopDongDuyet = "HOP_DONG.DUYET";
    public const string MauVanBanQuanLy = "MAU_VAN_BAN.QUAN_LY";
    public const string HopDongXemLuong = "HOP_DONG.XEM_LUONG";
    // Nghỉ phép & OT (module-4/03 §6).
    public const string PhepQuanLy = "PHEP.QUAN_LY";

    /// <summary>Quyền vai trò Admin không thể bị gỡ (chống tự khóa quyền quản trị).</summary>
    public static readonly IReadOnlyList<string> KhongTheGoKhoiAdmin = [TaiKhoanQuanLy, VaiTroQuanLy];

    public static readonly IReadOnlyList<DinhNghiaQuyen> TatCa =
    [
        new(1, DashboardXem, "Xem dashboard", "Dashboard", true),
        new(2, ToChucXem, "Xem bộ phận, chức danh, cấp bậc", "Tổ chức", false),
        new(3, ToChucQuanLy, "Quản lý bộ phận, chức danh, cấp bậc", "Tổ chức", false),
        new(4, NhanVienXem, "Xem hồ sơ nhân viên", "Nhân viên", true),
        new(5, NhanVienTao, "Tạo hồ sơ nhân viên", "Nhân viên", false),
        new(6, NhanVienSua, "Sửa hồ sơ nhân viên", "Nhân viên", true),
        new(7, NhanVienXoa, "Xóa hồ sơ nhân viên", "Nhân viên", false),
        new(8, HopDongXem, "Xem hợp đồng", "Hợp đồng", true),
        new(9, HopDongQuanLy, "Quản lý hợp đồng, phụ lục", "Hợp đồng", false),
        new(10, CaXem, "Xem ca và mẫu xoay vòng", "Ca & lịch", true),
        new(11, CaQuanLy, "Quản lý ca, mẫu xoay vòng, định biên", "Ca & lịch", true),
        new(12, LichXem, "Xem lịch phân ca", "Ca & lịch", true),
        new(13, LichQuanLy, "Phân ca, công bố lịch", "Ca & lịch", true),
        new(14, ChamCongXem, "Xem chấm công", "Chấm công", true),
        new(15, ChamCongSua, "Nhập/sửa chấm công thủ công", "Chấm công", true),
        new(16, ChamCongImport, "Import file chấm công", "Chấm công", false),
        new(17, DonXem, "Xem đơn từ", "Đơn từ", true),
        new(18, DonTao, "Gửi đơn / tạo phiếu OT", "Đơn từ", true),
        new(19, DonDuyet, "Duyệt đơn cấp 1", "Đơn từ", true),
        new(20, DonDuyetCap2, "Duyệt đơn vượt hạn mức (cấp 2)", "Đơn từ", false),
        new(21, BangCongXem, "Xem bảng công", "Bảng công", true),
        new(22, BangCongXacNhan, "Xác nhận bảng công bộ phận", "Bảng công", true),
        new(23, BangCongChot, "Chốt bảng công", "Bảng công", false),
        new(24, BangCongMoKhoa, "Mở khóa bảng công", "Bảng công", false),
        new(25, BangLuongXem, "Xem bảng lương", "Lương", false),
        new(26, BangLuongTinh, "Nhập biến động, tính lương", "Lương", false),
        new(27, BangLuongDuyet, "Duyệt bảng lương", "Lương", false),
        new(28, BangLuongKhoa, "Khóa bảng lương, xuất chi trả", "Lương", false),
        new(29, PhieuLuongXem, "Xem phiếu lương", "Lương", true),
        new(30, CauHinhXem, "Xem cấu hình tham số", "Cấu hình", false),
        new(31, CauHinhSuaHeThong, "Sửa tham số hệ thống", "Cấu hình", false),
        new(32, CauHinhSuaLuong, "Sửa tham số lương, thuế, bảo hiểm", "Cấu hình", false),
        new(33, DanhMucXem, "Xem danh mục dùng chung", "Danh mục", false),
        new(34, DanhMucQuanLy, "Quản lý danh mục dùng chung", "Danh mục", false),
        new(35, TaiKhoanXem, "Xem tài khoản, nhật ký đăng nhập", "Tài khoản", false),
        new(36, TaiKhoanQuanLy, "Tạo, khóa, đặt lại mật khẩu, gán vai trò", "Tài khoản", false),
        new(37, VaiTroQuanLy, "Quản lý vai trò và ma trận quyền", "Tài khoản", false),
        new(38, QuyetDinhXem, "Xem quyết định nhân sự, nhiệm kỳ chức vụ", "Quyết định", true),
        new(39, QuyetDinhQuanLy, "Lập, áp dụng, hủy quyết định nhân sự", "Quyết định", false),
        new(40, QuyetDinhKy, "Ký/duyệt quyết định nhân sự", "Quyết định", false),
        new(41, BaoHiemXem, "Xem biến động, danh sách đóng, hồ sơ BHXH", "Bảo hiểm", true),
        new(42, BaoHiemQuanLy, "Quản lý biến động, hồ sơ kê khai, chế độ BHXH", "Bảo hiểm", false),
        new(43, ThueXem, "Xem tờ khai, quyết toán, chứng từ thuế TNCN", "Thuế", true),
        new(44, ThueQuanLy, "Lập tờ khai, quyết toán, phát hành chứng từ thuế", "Thuế", false),
        new(45, TuyenDungXem, "Xem phiếu nhu cầu, hồ sơ tuyển dụng", "Tuyển dụng", true),
        new(46, TuyenDungDeXuat, "Lập, gửi phiếu nhu cầu tuyển dụng", "Tuyển dụng", true),
        new(47, TuyenDungQuanLy, "Thẩm định phiếu; quản lý hồ sơ, phỏng vấn, đề nghị, tiếp nhận", "Tuyển dụng", false),
        new(48, TuyenDungDuyet, "Duyệt phiếu nhu cầu, đề nghị lương vượt khung", "Tuyển dụng", false),
        // Hợp đồng lao động (module-3/03 §6).
        new(49, HopDongDuyet, "Duyệt / trả lại hợp đồng, phụ lục", "Hợp đồng", false),
        new(50, MauVanBanQuanLy, "Quản lý mẫu văn bản, người ký đại diện", "Hợp đồng", false),
        new(51, HopDongXemLuong, "Xem lương, phụ cấp trong hợp đồng", "Hợp đồng", true),
        // Nghỉ phép & OT (module-4/03 §6).
        new(52, PhepQuanLy, "Cấu hình loại nghỉ, ngày lễ, định mức; điều chỉnh số dư nghỉ", "Đơn từ", false),
    ];
}
