namespace HotelHR.Domain.Common;

/// <summary>Mã tham số trong bảng ThamSoHeThong (giá trị có ngày hiệu lực – không hardcode trong logic).</summary>
public static class MaThamSo
{
    /// <summary>Đuôi tệp đính kèm được phép, phân tách dấu phẩy (BR-11).</summary>
    public const string TepDuoiChoPhep = "TEP_DUOI_CHO_PHEP";
    /// <summary>Dung lượng tối đa một tệp đính kèm (MB).</summary>
    public const string TepDungLuongMB = "TEP_DUNG_LUONG_MB";
    /// <summary>Dung lượng tối đa ảnh đại diện (MB).</summary>
    public const string AnhDaiDienDungLuongMB = "ANH_DAI_DIEN_DUNG_LUONG_MB";
    /// <summary>Số ngày trước hạn để cảnh báo chứng chỉ sắp hết hạn (BR-10).</summary>
    public const string ChungChiCanhBaoNgay = "CHUNG_CHI_CANH_BAO_NGAY";
    /// <summary>Số tháng lưu hồ sơ không trúng tuyển trước khi ẩn danh (§11.2 #11).</summary>
    public const string TuyenDungThoiHanLuuThang = "TUYEN_DUNG_THOI_HAN_LUU_THANG";

    // ── Hợp đồng lao động (module-3/03 §4) ──
    /// <summary>Số ngày trước hạn để cảnh báo HĐ / thử việc sắp hết hạn.</summary>
    public const string HdCanhBaoHetHanNgay = "HD_CANH_BAO_HET_HAN_NGAY";
    /// <summary>Số HĐ xác định thời hạn liên tiếp tối đa (BR-33).</summary>
    public const string HdXdthSoLanToiDa = "HD_XDTH_SO_LAN_TOI_DA";
    /// <summary>Thời hạn tối đa HĐ xác định thời hạn, tháng (BR-33).</summary>
    public const string HdXdthThoiHanToiDaThang = "HD_XDTH_THOI_HAN_TOI_DA_THANG";
    /// <summary>Lương thử việc tối thiểu, % lương chính thức (BR-32).</summary>
    public const string HdTyLeLuongThuViec = "HD_TY_LE_LUONG_THU_VIEC";
    /// <summary>HĐ thử việc riêng có đóng BHXH (true/false).</summary>
    public const string HdThuViecDongBh = "HD_THU_VIEC_DONG_BH";
    /// <summary>Mẫu số hợp đồng.</summary>
    public const string HdDinhDangSo = "HD_DINH_DANG_SO";
    /// <summary>Mẫu số phụ lục.</summary>
    public const string HdDinhDangSoPhuLuc = "HD_DINH_DANG_SO_PHU_LUC";
}
