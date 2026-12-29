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

    // ── Nghỉ phép & OT (module-4/03 §4) ──
    /// <summary>Số năm thâm niên để được cộng thêm 1 ngày phép năm.</summary>
    public const string PhepThamNienSoNam = "PHEP_THAM_NIEN_SO_NAM";
    /// <summary>Hạn dùng phép tồn năm trước (tháng-ngày của năm sau).</summary>
    public const string PhepTonHan = "PHEP_TON_HAN";
    /// <summary>Tỷ lệ ngày làm + nghỉ hưởng lương tối thiểu để tháng được tính phép.</summary>
    public const string PhepThangDuDieuKienTyLe = "PHEP_THANG_DU_DIEU_KIEN_TY_LE";
    /// <summary>Hạn sử dụng giờ nghỉ bù (tháng).</summary>
    public const string NghiBuHanThang = "NGHI_BU_HAN_THANG";
    /// <summary>Số giờ nghỉ bù quy đổi cho mỗi giờ OT.</summary>
    public const string NghiBuHeSoQuyDoi = "NGHI_BU_HE_SO_QUY_DOI";
    /// <summary>Số giờ nghỉ bù khi ngày lễ trùng ngày nghỉ tuần (Xoay ca).</summary>
    public const string NghiBuLeTrungGio = "NGHI_BU_LE_TRUNG_GIO";
    /// <summary>Số ngày trước hạn để cảnh báo nghỉ bù sắp hết hạn.</summary>
    public const string NghiBuSapHetHanNgay = "NGHI_BU_SAP_HET_HAN_NGAY";
    /// <summary>Số giờ chuẩn một ngày làm việc của lịch quy ước.</summary>
    public const string OtGioChuanNgay = "OT_GIO_CHUAN_NGAY";
    /// <summary>Trần giờ làm thêm một tháng.</summary>
    public const string OtTranThang = "OT_TRAN_THANG";
    /// <summary>Trần giờ làm thêm một năm.</summary>
    public const string OtTranNam = "OT_TRAN_NAM";
    /// <summary>Trần giờ làm thêm một ngày (tỷ lệ giờ chuẩn).</summary>
    public const string OtTranNgayTyLe = "OT_TRAN_NGAY_TY_LE";
    /// <summary>Tổng giờ làm tối đa một ngày (chuẩn + thêm).</summary>
    public const string OtTranNgayGio = "OT_TRAN_NGAY_GIO";
    /// <summary>Tỷ lệ trần để cảnh báo và chuyển duyệt cấp 2.</summary>
    public const string OtCanhBaoTyLe = "OT_CANH_BAO_TY_LE";
    /// <summary>Hệ số làm thêm ngày thường.</summary>
    public const string OtHeSoNgayThuong = "OT_HE_SO_NGAY_THUONG";
    /// <summary>Hệ số làm thêm ngày nghỉ tuần.</summary>
    public const string OtHeSoNghiTuan = "OT_HE_SO_NGHI_TUAN";
    /// <summary>Hệ số làm thêm ngày lễ, Tết.</summary>
    public const string OtHeSoLe = "OT_HE_SO_LE";
    /// <summary>Phụ trội làm việc ban đêm.</summary>
    public const string OtPhuTroiDem = "OT_PHU_TROI_DEM";
    /// <summary>Phụ trội làm thêm ban đêm (× hệ số ngày).</summary>
    public const string OtPhuTroiDemOt = "OT_PHU_TROI_DEM_OT";
    /// <summary>Giờ bắt đầu khung đêm.</summary>
    public const string OtDemTu = "OT_DEM_TU";
    /// <summary>Giờ kết thúc khung đêm.</summary>
    public const string OtDemDen = "OT_DEM_DEN";
    /// <summary>Số ngày tối đa được lập phiếu OT sau sự kiện.</summary>
    public const string OtPhieuSauSoNgay = "OT_PHIEU_SAU_SO_NGAY";
    /// <summary>Giờ làm ngày lễ trong ca có tính vào trần OT (true/false).</summary>
    public const string OtLeTrongCaTinhTran = "OT_LE_TRONG_CA_TINH_TRAN";
    /// <summary>Độ dài tối đa một đơn nghỉ (ngày lịch).</summary>
    public const string DonNghiToiDaNgay = "DON_NGHI_TOI_DA_NGAY";
    /// <summary>Số ngày nghỉ không lương / ốm trong tháng để báo tạm dừng BHXH.</summary>
    public const string BhNguongTamDungNgay = "BH_NGUONG_TAM_DUNG_NGAY";
    /// <summary>Lịch nghỉ phép: tỷ lệ NV bộ phận nghỉ cùng ngày để cảnh báo.</summary>
    public const string LichNghiCanhBaoTyLe = "LICH_NGHI_CANH_BAO_TY_LE";

    // ── Ca & chấm công (module-5/03 §4) ──
    /// <summary>Cửa sổ ghép log vào: số phút trước giờ bắt đầu ca.</summary>
    public const string CcVaoTruocPhut = "CC_VAO_TRUOC_PHUT";
    /// <summary>Cửa sổ ghép log vào: số phút sau giờ bắt đầu ca.</summary>
    public const string CcVaoSauPhut = "CC_VAO_SAU_PHUT";
    /// <summary>Cửa sổ ghép log ra: số phút trước giờ kết thúc ca.</summary>
    public const string CcRaTruocPhut = "CC_RA_TRUOC_PHUT";
    /// <summary>Cửa sổ ghép log ra: số phút sau giờ kết thúc ca.</summary>
    public const string CcRaSauPhut = "CC_RA_SAU_PHUT";
    /// <summary>Muộn / sớm vượt dung sai: tính toàn bộ số phút (true) hay chỉ phần vượt.</summary>
    public const string CcTruToanBoKhiVuotDungSai = "CC_TRU_TOAN_BO_KHI_VUOT_DUNG_SAI";
    /// <summary>Ngưỡng phút OT phát sinh tối thiểu để hiển thị.</summary>
    public const string CcOtPhatSinhToiThieuPhut = "CC_OT_PHAT_SINH_TOI_THIEU_PHUT";
    /// <summary>Hạn gửi giải trình chấm công (ngày).</summary>
    public const string CcGiaiTrinhHanNgay = "CC_GIAI_TRINH_HAN_NGAY";
    /// <summary>Số dòng tối đa một tệp import chấm công.</summary>
    public const string CcImportToiDaDong = "CC_IMPORT_TOI_DA_DONG";
    /// <summary>Khoảng ngày tối đa khi sinh / xem lưới lịch.</summary>
    public const string LichSinhToiDaNgay = "LICH_SINH_TOI_DA_NGAY";
    /// <summary>Số giờ nghỉ tối thiểu giữa hai ca liên tiếp.</summary>
    public const string LichNghiGiuaCaToiThieuGio = "LICH_NGHI_GIUA_CA_TOI_THIEU_GIO";
    /// <summary>Số giờ nghỉ liên tục tối thiểu trong tuần.</summary>
    public const string LichNghiTuanToiThieuGio = "LICH_NGHI_TUAN_TOI_THIEU_GIO";
    /// <summary>Mã ca hành chính dùng cho lịch nhóm BO.</summary>
    public const string LichHcMaCa = "LICH_HC_MA_CA";
    /// <summary>Ngày trong tháng job sinh lịch hành chính cho tháng sau.</summary>
    public const string LichHcNgaySinh = "LICH_HC_NGAY_SINH";
    /// <summary>Ngày trong tháng sau làm hạn TBP xác nhận bảng công.</summary>
    public const string BangCongHanXacNhanNgay = "BANG_CONG_HAN_XAC_NHAN_NGAY";
    /// <summary>Phân vị dùng khi đề xuất định biên mùa (BR-DX-02).</summary>
    public const string DinhBienPhanVi = "DINH_BIEN_PHAN_VI";
    /// <summary>% thiếu khả năng nhân sự để cảnh báo W8060 (BR-DX-04).</summary>
    public const string DinhBienNguongThieuNs = "DINH_BIEN_NGUONG_THIEU_NS";
    /// <summary>Số tuần gần nhất dùng cho hiệu chỉnh định mức (BR-DM-01).</summary>
    public const string HieuChinhSoTuan = "HIEU_CHINH_SO_TUAN";
    /// <summary>Giới hạn thời gian chạy bộ phân ca tự động (giây).</summary>
    public const string PhanCaTuDongGioiHanGiay = "PHAN_CA_TU_DONG_GIOI_HAN_GIAY";

    // ── Lương, BH, thuế (module-6/03 §4) – sửa qua capNhatThamSoLuong (danh sách trắng) ──
    public const string LuongCoSo = "LUONG_CO_SO";
    public const string BhTranHeSo = "BH_TRAN_HE_SO";
    public const string BhTyLeBhxhNld = "BH_TY_LE_BHXH_NLD";
    public const string BhTyLeBhytNld = "BH_TY_LE_BHYT_NLD";
    public const string BhTyLeBhtnNld = "BH_TY_LE_BHTN_NLD";
    public const string BhTyLeBhxhDn = "BH_TY_LE_BHXH_DN";
    public const string BhTyLeBhytDn = "BH_TY_LE_BHYT_DN";
    public const string BhTyLeBhtnDn = "BH_TY_LE_BHTN_DN";
    public const string ThueGiamTruBanThan = "THUE_GIAM_TRU_BAN_THAN";
    public const string ThueGiamTruNpt = "THUE_GIAM_TRU_NPT";
    public const string ThueTyLeKhongCuTru = "THUE_TY_LE_KHONG_CU_TRU";
    public const string ThueTyLeKhauTru10 = "THUE_TY_LE_KHAU_TRU_10";
    public const string ThueNguongKhauTru10 = "THUE_NGUONG_KHAU_TRU_10";
    public const string DoanPhiBat = "DOAN_PHI_BAT";
    public const string DoanPhiTyLe = "DOAN_PHI_TY_LE";
    public const string DoanPhiTran = "DOAN_PHI_TRAN";
    public const string LuongTruDiMuon = "LUONG_TRU_DI_MUON";
    public const string LuongImportToiDaDong = "LUONG_IMPORT_TOI_DA_DONG";
    public const string LuongBaoCaoToiDaKy = "LUONG_BAO_CAO_TOI_DA_KY";
    /// <summary>GOP_KY_LUONG | CHI_RIENG (CR-M6-01).</summary>
    public const string SvcHinhThucChiTra = "SVC_HINH_THUC_CHI_TRA";
}
