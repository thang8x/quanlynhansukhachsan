namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>Mã khoản lương hệ thống engine dùng (module-6/03 §5; seed <c>LuongMacDinh</c>).</summary>
public static class MaKhoanHeThong
{
    public const string LuongTg = "LUONG_TG";
    public const string LuongHq = "LUONG_HQ";
    public const string Ot150 = "OT_150";
    public const string Ot200 = "OT_200";
    public const string Ot300 = "OT_300";
    public const string OtDem = "OT_DEM";
    public const string OtChenhNghiBu = "OT_CHENH_NGHI_BU";
    public const string PcDem = "PC_DEM";
    public const string Svc = "SVC";
    public const string ThanhToanPhep = "THANH_TOAN_PHEP";
    public const string ThanhToanNghiBu = "THANH_TOAN_NGHI_BU";
    public const string QuyDoiPhepTon = "QUY_DOI_PHEP_TON";
    public const string BhNld = "BH_NLD";
    public const string ThueTncn = "THUE_TNCN";
    public const string DoanPhi = "DOAN_PHI";

    /// <summary>Tiền tố khoản phụ cấp theo loại: <c>PC_&lt;LoaiPhuCap.Ma&gt;</c>.</summary>
    public const string TienToPhuCap = "PC_";

    /// <summary>Khoản bắt buộc – thiếu ⇒ <c>CAU_HINH_LUONG_THIEU</c> (02 §4.6).</summary>
    public static readonly IReadOnlyList<string> BatBuoc =
    [
        LuongTg, LuongHq, Ot150, Ot200, Ot300, OtDem, OtChenhNghiBu, PcDem, Svc,
        ThanhToanPhep, ThanhToanNghiBu, QuyDoiPhepTon, BhNld, ThueTncn, DoanPhi,
    ];

    public static string PhuCap(string maLoai) => TienToPhuCap + maLoai;

    public static bool LaOT(string ma) => ma is Ot150 or Ot200 or Ot300 or OtDem or OtChenhNghiBu;
    public static bool LaPhuCap(string ma) => ma.StartsWith(TienToPhuCap, StringComparison.Ordinal);
}
