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
}
