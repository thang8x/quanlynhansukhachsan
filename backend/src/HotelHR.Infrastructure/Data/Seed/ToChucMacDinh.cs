using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Infrastructure.Data.Seed;

/// <summary>
/// Tổ chức mặc định khách sạn (module-2/03 §4.2, PRD §3.1–3.2): 23 bộ phận (9 khối cấp 1), 27 chức danh, 6 cấp bậc.
/// Id cố định – CHỈ THÊM VÀO CUỐI. HR chỉnh trên màn hình Tổ chức sau khi cài đặt.
/// </summary>
internal static class ToChucMacDinh
{
    private const NhomLaoDong XC = NhomLaoDong.XoayCa;
    private const NhomLaoDong BO = NhomLaoDong.BO;

    /// <summary>(Mã, Tên, Mã cha, Nhóm LĐ, hưởng SVC, 24/7).</summary>
    private static readonly (string Ma, string Ten, string? MaCha, NhomLaoDong Nhom, bool Svc, bool CaNgay)[] DsBoPhan =
    [
        ("FO", "Tiền sảnh", null, XC, true, true),
        ("FO-LT", "Lễ tân", "FO", XC, true, true),
        ("FO-CON", "Concierge / Hành lý", "FO", XC, true, true),
        ("FO-TD", "Tổng đài", "FO", XC, true, true),
        ("HK", "Buồng phòng", null, XC, true, true),
        ("HK-BP", "Buồng", "HK", XC, true, true),
        ("HK-GL", "Giặt là", "HK", XC, true, false),
        ("HK-KVC", "Khu vực công cộng", "HK", XC, true, false),
        ("FB", "F&B Service", null, XC, true, true),
        ("FB-NH", "Nhà hàng", "FB", XC, true, false),
        ("FB-BAR", "Bar", "FB", XC, true, false),
        ("FB-RS", "Room Service", "FB", XC, true, true),
        ("FB-TIEC", "Tiệc / Banquet", "FB", XC, true, false),
        ("BEP", "Bếp", null, XC, false, true),
        ("BEP-NONG", "Bếp nóng", "BEP", XC, false, false),
        ("BEP-LANH", "Bếp lạnh", "BEP", XC, false, false),
        ("BEP-BANH", "Bếp bánh", "BEP", XC, false, false),
        ("BEP-STW", "Steward", "BEP", XC, false, false),
        ("KT", "Kỹ thuật", null, XC, false, true),
        ("AN", "An ninh", null, XC, true, true),
        ("SM", "Kinh doanh – Tiếp thị", null, BO, false, false),
        ("HCNS", "Hành chính – Nhân sự", null, BO, false, false),
        ("KTOAN", "Kế toán", null, BO, false, false),
    ];

    private const TrinhDoYeuCau PT = TrinhDoYeuCau.PhoThong;
    private const TrinhDoYeuCau TC = TrinhDoYeuCau.TrungCap;
    private const TrinhDoYeuCau CD = TrinhDoYeuCau.CaoDangTroLen;

    /// <summary>(Mã, Tên, Mã bộ phận, Trình độ). Gắn khối cấp 1 ⇒ dùng được cho mọi bộ phận con (BR-06).</summary>
    private static readonly (string Ma, string Ten, string MaBoPhan, TrinhDoYeuCau TrinhDo)[] DsChucDanh =
    [
        ("LT-NV", "Nhân viên lễ tân", "FO-LT", TC),
        ("LT-TC", "Trưởng ca lễ tân", "FO-LT", CD),
        ("CON-HL", "Nhân viên hành lý", "FO-CON", PT),
        ("CON-CC", "Concierge", "FO-CON", TC),
        ("TD-NV", "Nhân viên tổng đài", "FO-TD", TC),
        ("HK-NVB", "Nhân viên buồng", "HK", PT),
        ("HK-GS", "Giám sát buồng", "HK", TC),
        ("HK-GL", "Nhân viên giặt là", "HK", PT),
        ("HK-VS", "Nhân viên vệ sinh công cộng", "HK", PT),
        ("FB-PV", "Nhân viên phục vụ", "FB", PT),
        ("FB-TC", "Trưởng ca F&B", "FB", TC),
        ("FB-BAR", "Bartender", "FB", TC),
        ("FB-RS", "Nhân viên room service", "FB", PT),
        ("FB-TIEC", "Nhân viên tiệc", "FB", PT),
        ("BEP-COM", "Commis", "BEP", TC),
        ("BEP-DEMI", "Demi Chef", "BEP", TC),
        ("BEP-CDP", "Chef de Partie", "BEP", TC),
        ("BEP-SOUS", "Sous Chef", "BEP", CD),
        ("BEP-EXE", "Bếp trưởng", "BEP", CD),
        ("BEP-STW", "Steward", "BEP", PT),
        ("KT-KTV", "Kỹ thuật viên", "KT", TC),
        ("KT-TC", "Trưởng ca kỹ thuật", "KT", TC),
        ("AN-NV", "Nhân viên an ninh", "AN", PT),
        ("AN-TC", "Trưởng ca an ninh", "AN", TC),
        ("SM-NV", "Nhân viên kinh doanh", "SM", CD),
        ("HCNS-CV", "Chuyên viên nhân sự", "HCNS", CD),
        ("KTOAN-KTV", "Kế toán viên", "KTOAN", CD),
    ];

    private static readonly string[] DsCapBac =
    [
        "Nhân viên", "Nhân viên chính / Trưởng nhóm", "Giám sát / Trưởng ca", "Trợ lý quản lý", "Quản lý bộ phận",
        "Ban điều hành",
    ];

    private static int IdBoPhan(string ma) => Array.FindIndex(DsBoPhan, b => b.Ma == ma) + 1;

    public static IEnumerable<BoPhan> BoPhan() => DsBoPhan.Select((b, i) => new BoPhan
    {
        Id = i + 1, Ma = b.Ma, Ten = b.Ten, BoPhanChaId = b.MaCha is null ? null : IdBoPhan(b.MaCha),
        NhomLaoDongMacDinh = b.Nhom, HuongServiceCharge = b.Svc, VanHanh24x7 = b.CaNgay, DangHoatDong = true,
        NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    });

    public static IEnumerable<ChucDanh> ChucDanh() => DsChucDanh.Select((c, i) => new ChucDanh
    {
        Id = i + 1, Ma = c.Ma, Ten = c.Ten, BoPhanId = IdBoPhan(c.MaBoPhan), TrinhDoYeuCau = c.TrinhDo,
        DangHoatDong = true, NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    });

    /// <summary>Khung lương 0–0 = chưa cấu hình (BR-07); hệ số SVC 0 chờ PRD §11.2 #4.</summary>
    public static IEnumerable<CapBac> CapBac() => DsCapBac.Select((ten, i) => new CapBac
    {
        Id = i + 1, Ma = $"CB{i + 1:00}", Ten = ten, Bac = i + 1, LuongToiThieu = 0, LuongToiDa = 0, HeSoDiemSVC = 0,
        NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    });
}
