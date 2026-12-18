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
}
