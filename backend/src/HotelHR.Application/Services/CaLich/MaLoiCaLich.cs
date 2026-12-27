namespace HotelHR.Application.Services.CaLich;

/// <summary>Mã lỗi / cảnh báo Module 5 – ca & danh mục (module-5/04 §8). FE ánh xạ sang E8xxx / W8xxx.</summary>
public static class MaLoiCaLich
{
    /// <summary>E8001 – trùng mã ca.</summary>
    public const string CaDaTonTai = "CA_DA_TON_TAI";
    /// <summary>E8002 – đoạn giờ chồng nhau / quá 2 đoạn.</summary>
    public const string DoanGioChongNhau = "DOAN_GIO_CHONG_NHAU";
    /// <summary>E8003 – từ đầu đoạn 1 tới cuối đoạn cuối quá 24 giờ.</summary>
    public const string CaVuot24Gio = "CA_VUOT_24_GIO";
    /// <summary>E8004 – trùng mã mẫu xoay vòng.</summary>
    public const string MauDaTonTai = "MAU_DA_TON_TAI";
    /// <summary>E8005 – mẫu thiếu / thừa ngày hoặc ca không hợp lệ.</summary>
    public const string MauThieuNgay = "MAU_THIEU_NGAY";
    /// <summary>E8006 – trùng mã kíp trong bộ phận.</summary>
    public const string KipDaTonTai = "KIP_DA_TON_TAI";
    /// <summary>E8007 – NV không xoay ca / khác bộ phận / đã nghỉ việc.</summary>
    public const string NhanVienKhongHopLeChoKip = "NHAN_VIEN_KHONG_HOP_LE_CHO_KIP";
    /// <summary>E8008 – ca nghỉ có đoạn giờ, hoặc ca làm không có đoạn.</summary>
    public const string CaNghiCoDoanGio = "CA_NGHI_CO_DOAN_GIO";
    /// <summary>E8009 – ngừng ca đang dùng trong mẫu / lịch tương lai.</summary>
    public const string CaDangSuDung = "CA_DANG_SU_DUNG";
    /// <summary>E8010 – khoảng ngày quá dài.</summary>
    public const string KhoangNgayQuaDai = "KHOANG_NGAY_QUA_DAI";
    /// <summary>E8063 – bộ phận không có NV xoay ca hoặc không có định biên cho phân ca tự động.</summary>
    public const string KhongDuDuLieuPhanCaTuDong = "KHONG_DU_DU_LIEU_PHAN_CA_TU_DONG";

    /// <summary>E8011 – TBP sửa dòng lịch đã công bố của ngày đã qua.</summary>
    public const string KhongSuaLichDaQua = "KHONG_SUA_LICH_DA_QUA";
    /// <summary>E8012 – công bố khi còn ô vi phạm ⛔ (`chiTiet` = số ô).</summary>
    public const string LichConViPhamChan = "LICH_CON_VI_PHAM_CHAN";
    /// <summary>Q8001 – lịch còn cảnh báo, cần xác nhận lại (`chiTiet` = mã W).</summary>
    public const string LichConCanhBao = "LICH_CON_CANH_BAO";
    /// <summary>E8013 – dòng lịch đổi ca không thuộc mình / chưa công bố / ngày đã qua.</summary>
    public const string LichDoiCaKhongHopLe = "LICH_DOI_CA_KHONG_HOP_LE";
    /// <summary>E8014 – người nhận không hợp lệ.</summary>
    public const string NguoiNhanKhongHopLe = "NGUOI_NHAN_KHONG_HOP_LE";
    /// <summary>E8015 – đã có đơn đổi ca chờ trên dòng lịch này.</summary>
    public const string DaCoDonDoiCaCho = "DA_CO_DON_DOI_CA_CHO";
    /// <summary>E8016 – sau đổi có vi phạm ⛔ (`chiTiet` = mã TB).</summary>
    public const string DoiCaViPhamRangBuoc = "DOI_CA_VI_PHAM_RANG_BUOC";
    /// <summary>E8019 – TBP duyệt khi người nhận chưa đồng ý.</summary>
    public const string ChuaCoNguoiNhanDongY = "CHUA_CO_NGUOI_NHAN_DONG_Y";
    /// <summary>E8043 – mẫu xoay vòng chứa ca hành chính (D-M5-16).</summary>
    public const string MauCoCaHanhChinh = "MAU_CO_CA_HANH_CHINH";
    /// <summary>E8045 – người gửi / nhận đổi ca thuộc nhóm BO (D-M5-16).</summary>
    public const string DoiCaNhanVienBo = "DOI_CA_NHAN_VIEN_BO";

    /// <summary>W8001 – số công quy đổi lệch giờ chuẩn / 8 quá 0,1.</summary>
    public const string CanhBaoLechCongQuyDoi = "W8001";
    /// <summary>W8002 – mẫu đang dùng: chỉ áp dụng cho lần sinh lịch sau.</summary>
    public const string CanhBaoMauDangDung = "W8002";
    /// <summary>W8009 – ca đang dùng: ngày công kỳ mở sẽ được tính lại.</summary>
    public const string CanhBaoCaDangDung = "W8009";
}
