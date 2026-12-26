namespace HotelHR.Application.Services.NghiPhep;

/// <summary>Mã lỗi / cảnh báo Module 4 (module-4/04 §8). FE ánh xạ sang E7xxx / W7xxx trong <c>maThongBao.ts</c> – không đổi mã cũ.</summary>
public static class MaLoiNghiPhep
{
    public const string KhongTimThay = "KHONG_TIM_THAY";
    public const string KhongDuQuyen = "KHONG_DU_QUYEN";

    /// <summary>E7001 – trùng mã loại nghỉ.</summary>
    public const string LoaiNghiDaTonTai = "LOAI_NGHI_DA_TON_TAI";
    /// <summary>E7005 – có ngày thuộc kỳ đã chốt / khóa.</summary>
    public const string KyDonTuDaChot = "KY_DON_TU_DA_CHOT";
    /// <summary>E7019 – trùng ngày lễ.</summary>
    public const string NgayLeDaTonTai = "NGAY_LE_DA_TON_TAI";

    // ── Đợt 4B: số dư, cấp phép, kỳ phép năm ──
    /// <summary>E7002 – vượt khả dụng phép năm.</summary>
    public const string SoDuPhepKhongDu = "SO_DU_PHEP_KHONG_DU";
    /// <summary>E7018 – thiếu giờ nghỉ bù còn hạn.</summary>
    public const string SoDuNghiBuKhongDu = "SO_DU_NGHI_BU_KHONG_DU";
    /// <summary>E7023 – quỹ phép năm của ngày nghỉ chưa cấp.</summary>
    public const string QuyPhepNamSauChuaCap = "QUY_PHEP_NAM_SAU_CHUA_CAP";
    /// <summary>E7024 – tệp nhập số dư đầu kỳ có dòng lỗi.</summary>
    public const string NhapSoDuLoi = "NHAP_SO_DU_LOI";
    /// <summary>E7026 – thiếu lý do.</summary>
    public const string LyDoBatBuoc = "LY_DO_BAT_BUOC";
    /// <summary>E7029 – kỳ phép năm không ở trạng thái cho thao tác / chưa tới ngày.</summary>
    public const string KyPhepSaiTrangThai = "KY_PHEP_SAI_TRANG_THAI";
    /// <summary>E7030 – kỳ lương nhận quy đổi đã khóa.</summary>
    public const string KyLuongQuyDoiDaKhoa = "KY_LUONG_QUY_DOI_DA_KHOA";
    /// <summary>E7031 – năm phép đã chốt năm.</summary>
    public const string KyPhepDaChot = "KY_PHEP_DA_CHOT";
    /// <summary>E7032 – kỳ đơn từ tháng 12 chưa chốt công.</summary>
    public const string KyDonTuThang12ChuaChot = "KY_DON_TU_THANG_12_CHUA_CHOT";

    // ── Đợt 4C: đơn nghỉ & duyệt ──
    public const string DuLieuKhongHopLe = "DU_LIEU_KHONG_HOP_LE";
    /// <summary>E2008 – NV đã nghỉ việc.</summary>
    public const string NhanVienDaNghiViec = "NHAN_VIEN_DA_NGHI_VIEC";
    /// <summary>E7003 – vượt giới hạn / sự kiện của loại nghỉ.</summary>
    public const string VuotGioiHanLoaiNghi = "VUOT_GIOI_HAN_LOAI_NGHI";
    /// <summary>E7004 – chồng ngày / buổi với đơn khác (chiTiet: id đơn).</summary>
    public const string DonNghiTrungNgay = "DON_NGHI_TRUNG_NGAY";
    /// <summary>E7006 – trạng thái đơn không cho thao tác.</summary>
    public const string DonSaiTrangThai = "DON_SAI_TRANG_THAI";
    /// <summary>E7007 – người duyệt là NV / người lập / người duyệt cấp 1.</summary>
    public const string KhongTuDuyetDon = "KHONG_TU_DUYET_DON";
    /// <summary>E7008 – khoảng ngày không có ngày tính nghỉ.</summary>
    public const string KhongCoNgayNghi = "KHONG_CO_NGAY_NGHI";
    /// <summary>E7009 – buổi / giờ sai đơn vị của loại nghỉ.</summary>
    public const string DonViNghiKhongHopLe = "DON_VI_NGHI_KHONG_HOP_LE";
    /// <summary>E7010 – loại nghỉ ngừng / không cho gửi đơn.</summary>
    public const string LoaiNghiNgungSuDung = "LOAI_NGHI_NGUNG_SU_DUNG";
    /// <summary>E7022 – NV hủy đơn đã bắt đầu nghỉ.</summary>
    public const string KhongTuHuyDonDaNghi = "KHONG_TU_HUY_DON_DA_NGHI";

    // Tăng ca (4D – module-4/04 §8)
    /// <summary>E7011 – ngày OT quá OT_PHIEU_SAU_SO_NGAY.</summary>
    public const string PhieuOTQuaHanLap = "PHIEU_OT_QUA_HAN_LAP";
    /// <summary>E7012 – khoảng OT &lt; 0,5 giờ hoặc không hợp lệ.</summary>
    public const string KhoangOTKhongHopLe = "KHOANG_OT_KHONG_HOP_LE";
    /// <summary>E7013 – vượt trần tháng.</summary>
    public const string OTVuotTranThang = "OT_VUOT_TRAN_THANG";
    /// <summary>E7014 – vượt trần năm.</summary>
    public const string OTVuotTranNam = "OT_VUOT_TRAN_NAM";
    /// <summary>E7015 – vượt trần ngày.</summary>
    public const string OTVuotTranNgay = "OT_VUOT_TRAN_NGAY";
    /// <summary>E7016 – chồng giờ với phiếu khác của NV.</summary>
    public const string PhieuOTTrungGio = "PHIEU_OT_TRUNG_GIO";
    /// <summary>E7017 – giờ xác nhận ngoài khoảng đã duyệt.</summary>
    public const string GioXacNhanVuotPhieu = "GIO_XAC_NHAN_VUOT_PHIEU";
    /// <summary>E7025 – xóa ngày lễ đã có đoạn OT.</summary>
    public const string NgayLeDaDuocDung = "NGAY_LE_DA_DUOC_DUNG";
    /// <summary>E7020 – hủy phiếu OT đã quy đổi nghỉ bù khi giờ quy đổi đã được dùng / hết hạn.</summary>
    public const string NghiBuDaSuDung = "NGHI_BU_DA_SU_DUNG";
    /// <summary>E7021 – chốt kỳ khi còn đơn / phiếu chờ duyệt hoặc phiếu đã duyệt chưa xác nhận giờ.</summary>
    public const string KyDonTuConViecDo = "KY_DON_TU_CON_VIEC_DO";

    /// <summary>W7002 – đơn hồi tố.</summary>
    public const string CanhBaoHoiTo = "W7002";
    /// <summary>W7001 – OT ≥ OT_CANH_BAO_TY_LE trần tháng / năm ⇒ cần duyệt cấp 2.</summary>
    public const string CanhBaoTranOT = "W7001";
    /// <summary>W7003 – khoảng OT của NV BO trùng giờ hành chính 08:00–17:00 T2–T6.</summary>
    public const string CanhBaoOTTrungGioHanhChinh = "W7003";
    /// <summary>W7005 – đơn dùng phép tồn sắp hết hạn.</summary>
    public const string CanhBaoTonSapHetHan = "W7005";
    /// <summary>W7007 – đơn làm phát sinh / hủy biến động BHXH.</summary>
    public const string CanhBaoBienDongBh = "W7007";
    /// <summary>W7009 – đơn chờ GM duyệt đổi thời gian quay về chờ duyệt cấp 1.</summary>
    public const string CanhBaoVeCap1 = "W7009";

    /// <summary>W7008 – ngày lễ theo luật trùng T7 / CN (gợi ý ngày nghỉ bù lễ).</summary>
    public const string CanhBaoLeTrungNghiTuan = "W7008";
    /// <summary>W7010 – phép tồn năm {nam} đã quá hạn nhưng chưa chốt tồn (tính khi đọc Dashboard).</summary>
    public const string CanhBaoTonQuaHanChuaChot = "W7010";
    /// <summary>W7004 – chốt kỳ khi còn đơn thiếu giấy tờ (không chặn).</summary>
    public const string CanhBaoThieuGiayTo = "W7004";
    /// <summary>W8056 – HR (DON.TAO toàn KS) lập phiếu OT quá hạn OT_PHIEU_SAU_SO_NGAY khi kỳ còn mở (module-5 Q-M5-32).</summary>
    public const string CanhBaoOTQuaHanHR = "W8056";
}
