namespace HotelHR.Domain.Common;

/// <summary>
/// Mã các loại danh mục dùng chung (bảng LoaiDanhMuc). Code tham chiếu theo mã; Id cố định = thứ tự seed.
/// Service phải kiểm tra DanhMuc được gán đúng loại (vd. NhanVien.DanTocId phải thuộc DAN_TOC).
/// </summary>
public static class MaLoaiDanhMuc
{
    public const string DanToc = "DAN_TOC";
    public const string TonGiao = "TON_GIAO";
    public const string QuocTich = "QUOC_TICH";
    public const string TrinhDoHocVan = "TRINH_DO_HOC_VAN";
    public const string QuanHeGiaDinh = "QUAN_HE_GIA_DINH";
    public const string NganHang = "NGAN_HANG";
    public const string LyDoNghiViec = "LY_DO_NGHI_VIEC";
    public const string NguonTuyenDung = "NGUON_TUYEN_DUNG";
    public const string LyDoKhongTuyen = "LY_DO_KHONG_TUYEN";
    public const string TieuChiPhongVan = "TIEU_CHI_PHONG_VAN";
}

/// <summary>Mã mục danh mục hệ thống dùng cố định trong code – không được ngừng hoạt động.</summary>
public static class MaDanhMucHeThong
{
    /// <summary>Mục "Giới thiệu nội bộ" của NGUON_TUYEN_DUNG – bắt buộc chọn người giới thiệu.</summary>
    public const string GioiThieuNoiBo = "GIOI_THIEU_NOI_BO";
    /// <summary>LY_DO_KHONG_TUYEN gán tự động khi ứng viên từ chối đề nghị (FR-TD-10).</summary>
    public const string TuChoiDeNghi = "TU_CHOI_DE_NGHI";
    /// <summary>LY_DO_KHONG_TUYEN khi ứng viên đã đồng ý nhưng không đến nhận việc.</summary>
    public const string KhongDenNhanViec = "KHONG_DEN_NHAN_VIEC";

    public static readonly IReadOnlyList<(string Loai, string Ma)> KhongNgungDuoc =
    [
        (MaLoaiDanhMuc.NguonTuyenDung, GioiThieuNoiBo),
        (MaLoaiDanhMuc.LyDoKhongTuyen, TuChoiDeNghi),
        (MaLoaiDanhMuc.LyDoKhongTuyen, KhongDenNhanViec),
    ];
}
