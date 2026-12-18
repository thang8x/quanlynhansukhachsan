using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Infrastructure.Data.Seed;

/// <summary>
/// 63 đơn vị cấp tỉnh: 34 hiện hành (Id 1–34, theo mã) + 29 tên cũ trước sắp xếp 01/07/2025 (Id 35–63).
/// Mã theo Quyết định 19/2025/QĐ-TTg (bảng danh mục ĐVHC); tên cũ giữ mã cũ – 7 mã cũ trùng mã đơn vị mới
/// (vd. Yên Bái 15 = Lào Cai mới) nên unique Ma chỉ áp cho đơn vị còn hiệu lực.
/// CHỈ THÊM VÀO CUỐI. HR/Admin rà lại trước go-live (module-2 README §7).
/// </summary>
internal static class DuLieuTinhThanh
{
    private static readonly DateOnly NgayHetHieuLucTenCu = new(2025, 6, 30);

    private static readonly (string Ma, string Ten, LoaiDonViHanhChinh Loai)[] HienHanh =
    [
        ("01", "Hà Nội", LoaiDonViHanhChinh.ThanhPho),
        ("04", "Cao Bằng", LoaiDonViHanhChinh.Tinh),
        ("08", "Tuyên Quang", LoaiDonViHanhChinh.Tinh),
        ("11", "Điện Biên", LoaiDonViHanhChinh.Tinh),
        ("12", "Lai Châu", LoaiDonViHanhChinh.Tinh),
        ("14", "Sơn La", LoaiDonViHanhChinh.Tinh),
        ("15", "Lào Cai", LoaiDonViHanhChinh.Tinh),
        ("19", "Thái Nguyên", LoaiDonViHanhChinh.Tinh),
        ("20", "Lạng Sơn", LoaiDonViHanhChinh.Tinh),
        ("22", "Quảng Ninh", LoaiDonViHanhChinh.Tinh),
        ("24", "Bắc Ninh", LoaiDonViHanhChinh.Tinh),
        ("25", "Phú Thọ", LoaiDonViHanhChinh.Tinh),
        ("31", "Hải Phòng", LoaiDonViHanhChinh.ThanhPho),
        ("33", "Hưng Yên", LoaiDonViHanhChinh.Tinh),
        ("37", "Ninh Bình", LoaiDonViHanhChinh.Tinh),
        ("38", "Thanh Hóa", LoaiDonViHanhChinh.Tinh),
        ("40", "Nghệ An", LoaiDonViHanhChinh.Tinh),
        ("42", "Hà Tĩnh", LoaiDonViHanhChinh.Tinh),
        ("44", "Quảng Trị", LoaiDonViHanhChinh.Tinh),
        ("46", "Huế", LoaiDonViHanhChinh.ThanhPho),
        ("48", "Đà Nẵng", LoaiDonViHanhChinh.ThanhPho),
        ("51", "Quảng Ngãi", LoaiDonViHanhChinh.Tinh),
        ("52", "Gia Lai", LoaiDonViHanhChinh.Tinh),
        ("56", "Khánh Hòa", LoaiDonViHanhChinh.Tinh),
        ("66", "Đắk Lắk", LoaiDonViHanhChinh.Tinh),
        ("68", "Lâm Đồng", LoaiDonViHanhChinh.Tinh),
        ("75", "Đồng Nai", LoaiDonViHanhChinh.Tinh),
        ("79", "TP. Hồ Chí Minh", LoaiDonViHanhChinh.ThanhPho),
        ("80", "Tây Ninh", LoaiDonViHanhChinh.Tinh),
        ("82", "Đồng Tháp", LoaiDonViHanhChinh.Tinh),
        ("86", "Vĩnh Long", LoaiDonViHanhChinh.Tinh),
        ("91", "An Giang", LoaiDonViHanhChinh.Tinh),
        ("92", "Cần Thơ", LoaiDonViHanhChinh.ThanhPho),
        ("96", "Cà Mau", LoaiDonViHanhChinh.Tinh),
    ];

    /// <summary>(mã cũ, tên cũ, mã đơn vị hiện hành tiếp nhận).</summary>
    private static readonly (string Ma, string Ten, string MaSapNhapVao)[] TenCu =
    [
        ("02", "Hà Giang", "08"),
        ("15", "Yên Bái", "15"),
        ("06", "Bắc Kạn", "19"),
        ("26", "Vĩnh Phúc", "25"),
        ("17", "Hòa Bình", "25"),
        ("24", "Bắc Giang", "24"),
        ("34", "Thái Bình", "33"),
        ("30", "Hải Dương", "31"),
        ("35", "Hà Nam", "37"),
        ("36", "Nam Định", "37"),
        ("44", "Quảng Bình", "44"),
        ("49", "Quảng Nam", "48"),
        ("62", "Kon Tum", "51"),
        ("52", "Bình Định", "52"),
        ("58", "Ninh Thuận", "56"),
        ("67", "Đắk Nông", "68"),
        ("60", "Bình Thuận", "68"),
        ("54", "Phú Yên", "66"),
        ("74", "Bình Dương", "79"),
        ("77", "Bà Rịa - Vũng Tàu", "79"),
        ("70", "Bình Phước", "75"),
        ("80", "Long An", "80"),
        ("94", "Sóc Trăng", "92"),
        ("93", "Hậu Giang", "92"),
        ("83", "Bến Tre", "86"),
        ("84", "Trà Vinh", "86"),
        ("82", "Tiền Giang", "82"),
        ("95", "Bạc Liêu", "96"),
        ("91", "Kiên Giang", "91"),
    ];

    /// <summary>Thứ tự hiển thị tên cũ bắt đầu từ 101 (sau mọi đơn vị hiện hành).</summary>
    private const int ThuTuTenCuBatDau = 101;

    public const int SoDonViHienHanh = 34;
    public const int TongSo = 63;

    public static IEnumerable<TinhThanh> TatCa()
    {
        var idTheoMaHienHanh = new Dictionary<string, int>();
        for (var i = 0; i < HienHanh.Length; i++)
        {
            var (ma, ten, loai) = HienHanh[i];
            idTheoMaHienHanh[ma] = i + 1;
            yield return new TinhThanh
            {
                Id = i + 1, Ma = ma, Ten = ten, LoaiDonVi = loai, ConHieuLuc = true, ThuTu = i + 1,
                NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
            };
        }

        for (var i = 0; i < TenCu.Length; i++)
        {
            var (ma, ten, maSapNhapVao) = TenCu[i];
            yield return new TinhThanh
            {
                Id = HienHanh.Length + i + 1, Ma = ma, Ten = ten, LoaiDonVi = LoaiDonViHanhChinh.Tinh,
                ConHieuLuc = false, NgayHetHieuLuc = NgayHetHieuLucTenCu,
                SapNhapVaoId = idTheoMaHienHanh[maSapNhapVao], ThuTu = ThuTuTenCuBatDau + i,
                NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
            };
        }
    }
}
