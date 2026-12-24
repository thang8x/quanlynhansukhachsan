namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>Mã lỗi nghiệp vụ Module 3 (module-3/04 §9). FE ánh xạ sang E6xxx trong <c>maThongBao.ts</c> – không đổi mã cũ.</summary>
public static class MaLoiHopDong
{
    public const string KhongTimThay = "KHONG_TIM_THAY";
    public const string KhongDuQuyen = "KHONG_DU_QUYEN";
    public const string MaPhuCapDaTonTai = "MA_PHU_CAP_DA_TON_TAI";
    public const string NguoiKyHetHieuLuc = "NGUOI_KY_HET_HIEU_LUC";
    public const string ThieuGiayUyQuyen = "THIEU_GIAY_UY_QUYEN";
    /// <summary>Ngừng người ký đang mặc định – phải đặt người khác làm mặc định trước (quyết định 2026-12-21).</summary>
    public const string NguoiKyDangMacDinh = "NGUOI_KY_DANG_MAC_DINH";
    /// <summary>Trùng mức lương tối thiểu cùng vùng, cùng ngày hiệu lực.</summary>
    public const string LuongToiThieuVungDaTonTai = "LUONG_TOI_THIEU_VUNG_DA_TON_TAI";

    // ── Lập / sửa / xóa HĐ nháp – đợt 3B (04 §9) ──
    /// <summary>Dùng lại mã M2 (FE E2008).</summary>
    public const string NhanVienDaNghiViec = "NHAN_VIEN_DA_NGHI_VIEC";
    public const string KhoangNgay = "KHOANG_NGAY_KHONG_HOP_LE";
    public const string ThuViecVuotThoiHan = "THU_VIEC_VUOT_THOI_HAN";
    public const string LuongThuViecDuoiTyLe = "LUONG_THU_VIEC_DUOI_TY_LE";
    public const string HopDongVuotThoiHanToiDa = "HOP_DONG_VUOT_THOI_HAN_TOI_DA";
    public const string VuotSoLanXacDinhThoiHan = "VUOT_SO_LAN_HD_XAC_DINH_THOI_HAN";
    public const string LuongDongBhDuoiToiThieuVung = "LUONG_DONG_BH_DUOI_TOI_THIEU_VUNG";
    public const string HopDongChongThoiGian = "HOP_DONG_CHONG_THOI_GIAN";
    public const string HopDongKhongTheSua = "HOP_DONG_KHONG_THE_SUA";
    /// <summary>BR-31: NV đã có HĐ thử việc (không hủy) cùng chức danh (E6035 – 2026-12-23).</summary>
    public const string DaThuViecChucDanh = "DA_THU_VIEC_CHUC_DANH";
    /// <summary>Phụ cấp nhập sai đơn vị tính của loại (số tiền / tỷ lệ) – E6037 (analyze/dieu-chinh-lap-hop-dong).</summary>
    public const string PhuCapSaiDonViTinh = "PHU_CAP_SAI_DON_VI_TINH";
    /// <summary>Đổi đơn vị / cơ sở tính của loại phụ cấp đã dùng trong HĐ – E6038 (Q9).</summary>
    public const string LoaiPhuCapDaSuDung = "LOAI_PHU_CAP_DA_SU_DUNG";

    // ── Quy trình duyệt – đợt 3B (04 §9) ──
    /// <summary>Trả lại / thu hồi / hủy thiếu lý do (E6011).</summary>
    public const string ThieuLyDo = "THIEU_LY_DO";

    // ── Mẫu văn bản, in trình ký, xác nhận ký, kích hoạt – đợt 3C (04 §9) ──
    public const string MauKhongPhaiDocx = "MAU_KHONG_PHAI_DOCX";
    public const string MauKhongDocDuoc = "MAU_KHONG_DOC_DUOC";
    public const string MauVongLapKhongHopLe = "MAU_VONG_LAP_KHONG_HOP_LE";
    public const string MauDaDuocSuDung = "MAU_DA_DUOC_SU_DUNG";
    public const string MauKhongPhuHopLoai = "MAU_KHONG_PHU_HOP_LOAI";
    /// <summary>E6027 – <c>chiTiet</c> = mã các trường thiếu dữ liệu (Q-IN-03).</summary>
    public const string ThieuDuLieuIn = "THIEU_DU_LIEU_IN";
    public const string HopDongChuaDuyet = "HOP_DONG_CHUA_DUYET";
    public const string NgayKyKhongHopLe = "NGAY_KY_KHONG_HOP_LE";
    public const string ChuaDenNgayHieuLuc = "CHUA_DEN_NGAY_HIEU_LUC";
    /// <summary>E6009 – NV đã có HĐ hiệu lực không phải HĐ trước, chưa hết hạn (BR-34).</summary>
    public const string HopDongHieuLucDaTonTai = "HOP_DONG_HIEU_LUC_DA_TON_TAI";
    /// <summary>E6039 – lần in không thuộc HĐ / đã vô hiệu, hoặc HĐ chưa in trình ký (Q-KY-08).</summary>
    public const string BanInKhongHopLe = "BAN_IN_KHONG_HOP_LE";
    /// <summary>Dùng lại mã M1 (FE E2102).</summary>
    public const string TepVuotDungLuong = "TEP_VUOT_DUNG_LUONG";

    // ── Phụ lục, lương áp dụng, tích hợp QĐ / tuyển dụng – đợt 3D (04 §9) ──
    /// <summary>E6016 – chấm dứt HĐ với lý do cần QĐ thôi việc (BR-43).</summary>
    public const string CanQuyetDinhThoiViec = "CAN_QUYET_DINH_THOI_VIEC";
    /// <summary>E6017 – QĐ có nội dung lương nhưng NV không có HĐ hiệu lực bao phủ ngày QĐ.</summary>
    public const string NhanVienChuaCoHopDong = "NHAN_VIEN_CHUA_CO_HOP_DONG";
    /// <summary>E6018 – hủy tiếp nhận khi HĐ sinh từ tuyển dụng đã ký.</summary>
    public const string DaCoHopDongKy = "DA_CO_HOP_DONG_KY";
    public const string PhuLucNgoaiThoiHanHd = "PHU_LUC_NGOAI_THOI_HAN_HD";
    public const string PhuLucTrungNgayHieuLuc = "PHU_LUC_TRUNG_NGAY_HIEU_LUC";
    public const string PhuLucKhongCoThayDoi = "PHU_LUC_KHONG_CO_THAY_DOI";
    public const string PhuLucKhongApDungThuViec = "PHU_LUC_KHONG_AP_DUNG_THU_VIEC";
    /// <summary>E6041 – HĐ cha chưa / không còn hiệu lực (lập hoặc kích hoạt phụ lục).</summary>
    public const string HopDongChuaHieuLuc = "HOP_DONG_CHUA_HIEU_LUC";
}

/// <summary>Mã cảnh báo (không chặn) trả trong <c>canhBao</c> / <c>lyDo</c> – FE ánh xạ sang W6xxx.</summary>
public static class MaCanhBaoHopDong
{
    /// <summary>W6002: lương đóng BH &gt; lương cơ bản + phụ cấp tính BH (FR-HD-03).</summary>
    public const string LuongDongBhVuotLuongCoBan = "LUONG_DONG_BH_VUOT_LUONG_CO_BAN";
    /// <summary>W6001: đã đủ số HĐ xác định thời hạn liên tiếp – lần này phải KXĐTH (gợi ý loại).</summary>
    public const string DaDuSoLanXacDinhThoiHan = "DA_DU_SO_LAN_HD_XAC_DINH_THOI_HAN";
    /// <summary>W6009: nhóm lao động trên HĐ khác hồ sơ nhân viên.</summary>
    public const string NhomLaoDongKhacHoSo = "NHOM_LAO_DONG_KHAC_HO_SO";
    /// <summary>W6003: mẫu có trường không nhận diện – vẫn lưu, giữ nguyên thẻ khi in.</summary>
    public const string TruongKhongNhanDien = "TRUONG_KHONG_NHAN_DIEN";
    /// <summary>W6004: loại HĐ chưa có mẫu hoạt động.</summary>
    public const string ChuaCoMau = "CHUA_CO_MAU";
    /// <summary>W6006: chọn PDF nhưng máy chủ chưa cấu hình / chuyển lỗi – trả .docx.</summary>
    public const string KhongChuyenDuocPdf = "KHONG_CHUYEN_DUOC_PDF";
    /// <summary>W6010: ngày ký thực tế sau ngày hiệu lực (ký trễ – Q-KY-02, cho phép).</summary>
    public const string KySauNgayHieuLuc = "KY_SAU_NGAY_HIEU_LUC";
}
