using HotelHR.Domain.Enums;
using T = HotelHR.Application.Services.HopDongLaoDong.InVanBan.KieuTruongTron;

namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

public enum KieuTruongTron
{
    VanBan = 1,
    Tien = 2,
    Ngay = 3,
    So = 4,
}

/// <summary>Một trường trộn của danh mục (04 §7, đã chỉnh theo Q-3C-10 / Q-MAU-01, 02).</summary>
/// <param name="Ma">Tên dùng trong mẫu, vd. <c>HD.LuongCoBan</c>; trường của vòng lặp: <c>PhuCap.Ten</c>.</param>
/// <param name="VongLap">Tên vòng lặp chứa trường (vd. <c>PhuCap</c>) – null với trường đơn.</param>
public sealed record TruongTronDto(
    string Ma, string Nhom, KieuTruongTron Kieu, bool BatBuoc, string? VongLap, IReadOnlyList<string> DinhDangHoTro);

/// <summary>Danh mục trường trộn – nguồn sự thật trong code (06 B3C.1), không lưu DB.</summary>
public static class DanhMucTruongTron
{
    public const string DinhDangChu = "chu";
    public const string DinhDangNgayDai = "ngay-dai";
    public const string DinhDangHoa = "hoa";
    public const string DinhDangSo = "so";
    public const string VongLapPhuCap = "PhuCap";

    private static readonly IReadOnlyList<TruongTronDto> HopDong =
    [
        .. Nhom("DonVi", ("TenPhapNhan", T.VanBan, true), ("TenVietTat", T.VanBan, false), ("MaSoThue", T.VanBan, true),
            ("DiaChi", T.VanBan, true), ("DienThoai", T.VanBan, false), ("Email", T.VanBan, false),
            ("SoTaiKhoan", T.VanBan, false), ("NganHang", T.VanBan, false)),
        .. Nhom("NguoiKy", ("HoTen", T.VanBan, true), ("ChucVu", T.VanBan, true), ("SoGiayUyQuyen", T.VanBan, false),
            ("NgayUyQuyen", T.Ngay, false), ("CanCuDaiDien", T.VanBan, false)),
        .. Nhom("NLD", ("HoTen", T.VanBan, true), ("MaNV", T.VanBan, false), ("GioiTinh", T.VanBan, false),
            ("NgaySinh", T.Ngay, true), ("NoiSinh", T.VanBan, false), ("QuocTich", T.VanBan, false),
            ("SoCCCD", T.VanBan, true), ("NgayCapCCCD", T.Ngay, false), ("NoiCapCCCD", T.VanBan, false),
            ("DiaChiThuongTru", T.VanBan, true), ("DiaChiTamTru", T.VanBan, false), ("DienThoai", T.VanBan, false),
            ("Email", T.VanBan, false), ("TrinhDoHocVan", T.VanBan, false), ("MaSoBHXH", T.VanBan, false),
            ("MaSoThue", T.VanBan, false), ("SoTaiKhoan", T.VanBan, false), ("NganHang", T.VanBan, false)),
        .. Nhom("HD", ("So", T.VanBan, true), ("Loai", T.VanBan, false), ("NgayKy", T.Ngay, false),
            ("NgayHieuLuc", T.Ngay, true), ("NgayHetHan", T.Ngay, false), ("ThoiHanThang", T.So, false),
            ("SoNgayThuViec", T.So, false), ("ChucDanh", T.VanBan, true), ("BoPhan", T.VanBan, true),
            ("NhomLaoDong", T.VanBan, false), ("DiaDiemLamViec", T.VanBan, false), ("ThoiGioLamViec", T.VanBan, false),
            ("HinhThucTraLuong", T.VanBan, false), ("LuongCoBan", T.Tien, true), ("LuongHieuQua", T.Tien, false),
            ("LuongThoaThuan", T.Tien, false), ("LuongDongBaoHiem", T.Tien, false),
            ("LuongChinhThucDuKien", T.Tien, false), ("LuongCoBanChinhThuc", T.Tien, false),
            ("LuongHieuQuaChinhThuc", T.Tien, false), ("TyLeLuongThuViec", T.So, false), ("TongPhuCap", T.Tien, false),
            ("TongThuNhap", T.Tien, false), ("HopDongTruoc.So", T.VanBan, false)),
        .. VongLap(VongLapPhuCap, ("STT", T.So), ("Ten", T.VanBan), ("GiaTri", T.VanBan), ("SoTien", T.Tien),
            ("TyLe", T.So), ("CachTinh", T.VanBan)),
        .. Nhom("HeThong", ("NgayIn", T.Ngay, false), ("LanIn", T.So, false), ("MaTraCuu", T.VanBan, false)),
    ];

    public const string VongLapPhuCapPhuLuc = "PhuCapPL";

    /// <summary>Phụ lục (3D, Q-3D-13): mọi trường HĐ + nhóm <c>PL</c> (mức cũ / mới; "…Moi" trống = không đổi) + lặp phụ cấp đổi.</summary>
    private static readonly IReadOnlyList<TruongTronDto> PhuLuc =
    [
        .. HopDong,
        .. Nhom("PL", ("So", T.VanBan, true), ("NgayKy", T.Ngay, false), ("NgayHieuLuc", T.Ngay, true),
            ("NoiDung", T.VanBan, false), ("ChucDanhMoi", T.VanBan, false), ("LuongCoBanCu", T.Tien, false),
            ("LuongCoBanMoi", T.Tien, false), ("LuongHieuQuaCu", T.Tien, false), ("LuongHieuQuaMoi", T.Tien, false),
            ("LuongThoaThuanCu", T.Tien, false), ("LuongThoaThuanMoi", T.Tien, false),
            ("LuongDongBaoHiemCu", T.Tien, false), ("LuongDongBaoHiemMoi", T.Tien, false)),
        .. VongLap(VongLapPhuCapPhuLuc, ("STT", T.So), ("Ten", T.VanBan), ("MucCu", T.VanBan), ("MucMoi", T.VanBan)),
    ];

    public static IReadOnlyList<TruongTronDto> Theo(LoaiVanBan loai) => loai switch
    {
        LoaiVanBan.HopDong => HopDong,
        LoaiVanBan.PhuLuc => PhuLuc,
        _ => [],
    };

    /// <summary>Tên vòng lặp hợp lệ của loại văn bản.</summary>
    public static IReadOnlySet<string> DsVongLap(LoaiVanBan loai) =>
        Theo(loai).Where(t => t.VongLap is not null).Select(t => t.VongLap!).ToHashSet();

    public static IReadOnlyList<string> DinhDangCua(KieuTruongTron kieu) => kieu switch
    {
        T.Tien => [DinhDangChu, DinhDangSo, DinhDangHoa],
        T.Ngay => [DinhDangNgayDai, DinhDangHoa],
        T.So => [DinhDangSo],
        _ => [DinhDangHoa],
    };

    private static IEnumerable<TruongTronDto> Nhom(string nhom, params (string Ten, KieuTruongTron Kieu, bool BatBuoc)[] ds) =>
        ds.Select(x => new TruongTronDto($"{nhom}.{x.Ten}", nhom, x.Kieu, x.BatBuoc, null, DinhDangCua(x.Kieu)));

    private static IEnumerable<TruongTronDto> VongLap(string ten, params (string Ten, KieuTruongTron Kieu)[] ds) =>
        ds.Select(x => new TruongTronDto($"{ten}.{x.Ten}", "#" + ten, x.Kieu, false, ten, DinhDangCua(x.Kieu)));

}

