namespace HotelHR.Application.Services.Luong;

/// <summary>Mã lỗi Module 6 (module-6/04 §6). FE ánh xạ sang E9xxx / W9xxx trong <c>maThongBao.ts</c> – không đổi mã cũ.</summary>
public static class MaLoiLuong
{
    public const string KhongTimThay = "KHONG_TIM_THAY";

    /// <summary>E9001 – trùng mã khoản.</summary>
    public const string KhoanLuongDaTonTai = "KHOAN_LUONG_DA_TON_TAI";
    /// <summary>E9002 – sửa trường bị khóa của khoản hệ thống.</summary>
    public const string KhoanLuongHeThong = "KHOAN_LUONG_HE_THONG";
    /// <summary>E9003 – sai mẫu mã khoản.</summary>
    public const string MaKhoanKhongHopLe = "MA_KHOAN_KHONG_HOP_LE";
    /// <summary>E9004 – bậc thuế không liên tục / bậc cuối có trần / thuế suất ngoài 0–100.</summary>
    public const string BieuThueKhongLienTuc = "BIEU_THUE_KHONG_LIEN_TUC";
    /// <summary>E9005 – ngày hiệu lực không phải ngày 01.</summary>
    public const string NgayHieuLucKhongHopLe = "NGAY_HIEU_LUC_KHONG_HOP_LE";
    /// <summary>E9006 – sửa / thêm giá trị có hiệu lực cho kỳ lương đã khóa.</summary>
    public const string CauHinhDaSuDung = "CAU_HINH_DA_SU_DUNG";
    /// <summary>E9007 – mã tham số ngoài danh sách trắng nhóm lương.</summary>
    public const string ThamSoKhongThuocNhomLuong = "THAM_SO_KHONG_THUOC_NHOM_LUONG";
    /// <summary>E9008 – giá trị tham số sai kiểu / ngoài khoảng.</summary>
    public const string GiaTriThamSoKhongHopLe = "GIA_TRI_THAM_SO_KHONG_HOP_LE";

    /// <summary>E9011 – bảng lương của kỳ đã trình / duyệt / khóa (hoặc kỳ đã khóa).</summary>
    public const string BangLuongDaTrinh = "BANG_LUONG_DA_TRINH";
    /// <summary>E9012 – khoản không cho nhập tay (engine / hệ thống tính).</summary>
    public const string KhoanKhongNhapTay = "KHOAN_KHONG_NHAP_TAY";
    /// <summary>E9013 – truy thu / truy lĩnh thiếu kỳ gốc hoặc kỳ gốc chưa khóa / không trước kỳ nhận.</summary>
    public const string ThieuKyGoc = "THIEU_KY_GOC";
    /// <summary>E9014 – số tiền ≤ 0, &gt; 1 tỷ hoặc có phần lẻ.</summary>
    public const string SoTienKhongHopLe = "SO_TIEN_KHONG_HOP_LE";
    /// <summary>E9015 – NV không thuộc kỳ.</summary>
    public const string NhanVienKhongThuocKy = "NHAN_VIEN_KHONG_THUOC_KY";
    /// <summary>E9016 – hệ số hiệu quả ngoài 0–2 hoặc sai bước 0,05.</summary>
    public const string HeSoKhongHopLe = "HE_SO_KHONG_HOP_LE";
    /// <summary>E9028 – quỹ service charge âm, &gt; 100 tỷ hoặc có phần lẻ (review 6A L-02; khác E9014 vì quỹ được phép = 0).</summary>
    public const string QuySvcKhongHopLe = "QUY_SVC_KHONG_HOP_LE";

    // 6B – tính lương (module-6/04 §6).
    /// <summary>E9010 – tính khi kỳ chưa chốt công.</summary>
    public const string KyLuongChuaChotCong = "KY_LUONG_CHUA_CHOT_CONG";
    /// <summary>E9020 – thiếu khoản hệ thống / biểu thuế / tham số (<c>chiTiet</c> = mã thiếu).</summary>
    public const string CauHinhLuongThieu = "CAU_HINH_LUONG_THIEU";
    /// <summary>W9001 – khóa <c>BangLuong:{id}</c> đang bị giữ (thử lại).</summary>
    public const string DangTinhLuong = "DANG_TINH_LUONG";

    // Import – dùng lại mã M5 (E8017 / E8018 / E8020).
    public const string TepSaiMau = "TEP_SAI_MAU";
    public const string TepQuaNhieuDong = "TEP_QUA_NHIEU_DONG";
    public const string TepKhongHopLe = "TEP_KHONG_HOP_LE";

    // Mã lỗi theo dòng import (LoiDongImportDto.Ma) – FE ánh xạ cùng bảng trên.
    /// <summary>Dòng import: không tìm thấy NV.</summary>
    public const string DongNhanVienKhongTonTai = "NHAN_VIEN_KHONG_TON_TAI";
    /// <summary>Dòng import: mã khoản không tồn tại / ngừng dùng.</summary>
    public const string DongKhoanKhongTonTai = "KHOAN_LUONG_KHONG_TON_TAI";
    /// <summary>Dòng import trùng NV + khoản + số tiền (cảnh báo W9037).</summary>
    public const string DongTrung = "BIEN_DONG_TRUNG";
}
