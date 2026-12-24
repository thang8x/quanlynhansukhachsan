using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.HopDongLaoDong;

// Hậu tố "Dto" được bỏ khi đặt tên type GraphQL (LoaiPhuCapDto → LoaiPhuCap).

public sealed record LoaiPhuCapDto(
    int Id, string Ma, string Ten, bool ChiuThue, bool TinhBaoHiem, CachTinhPhuCap CachTinh, decimal? MucMienThue,
    bool DangHoatDong, string RowVersion, DonViTinhPhuCap DonViTinh, CoSoTinhPhuCap? CoSoTinh)
{
    public static LoaiPhuCapDto Tu(LoaiPhuCap x) => new(
        x.Id, x.Ma, x.Ten, x.ChiuThue, x.TinhBaoHiem, x.CachTinh, x.MucMienThue, x.DangHoatDong, DongThoi.MaHoa(x.RowVersion),
        x.DonViTinh, x.CoSoTinh);
}

public sealed record ThongTinLoaiPhuCapLenh(
    string Ma, string Ten, bool ChiuThue, bool TinhBaoHiem, CachTinhPhuCap CachTinh, decimal? MucMienThue,
    DonViTinhPhuCap DonViTinh = DonViTinhPhuCap.SoTien, CoSoTinhPhuCap? CoSoTinh = null);

/// <param name="NhanVienId">Nội bộ – GraphQL lộ ra <c>nhanVien: NhanVienTomTat</c>.</param>
public sealed record NguoiKyDaiDienDto(
    int Id, string HoTen, string ChucVu, int? NhanVienId, bool LaDaiDienPhapLuat, string? SoGiayUyQuyen,
    DateOnly? NgayUyQuyen, DateOnly HieuLucTu, DateOnly? HieuLucDen, bool LaMacDinh, bool DangHoatDong, string RowVersion)
{
    public static NguoiKyDaiDienDto Tu(NguoiKyDaiDien x) => new(
        x.Id, x.HoTen, x.ChucVu, x.NhanVienId, x.LaDaiDienPhapLuat, x.SoGiayUyQuyen, x.NgayUyQuyen, x.HieuLucTu, x.HieuLucDen,
        x.LaMacDinh, x.DangHoatDong, DongThoi.MaHoa(x.RowVersion));
}

public sealed record ThongTinNguoiKyLenh(
    string HoTen, string ChucVu, int? NhanVienId, bool LaDaiDienPhapLuat, string? SoGiayUyQuyen, DateOnly? NgayUyQuyen,
    DateOnly HieuLucTu, DateOnly? HieuLucDen);

public sealed record ThongTinDonViDto(
    string TenPhapNhan, string? TenVietTat, string? MaSoThue, string? DiaChi, string? DienThoai, string? Email,
    string? SoTaiKhoan, string? NganHang, VungLuongToiThieu Vung, string? DiaDiemLamViecMacDinh,
    string? ThoiGioLamViecBo, string? ThoiGioLamViecXoayCa, string RowVersion)
{
    public static ThongTinDonViDto Tu(ThongTinDonVi x) => new(
        x.TenPhapNhan, x.TenVietTat, x.MaSoThue, x.DiaChi, x.DienThoai, x.Email, x.SoTaiKhoan, x.NganHang, x.Vung,
        x.DiaDiemLamViecMacDinh, x.ThoiGioLamViecBo, x.ThoiGioLamViecXoayCa, DongThoi.MaHoa(x.RowVersion));
}

public sealed record CapNhatThongTinDonViLenh(
    string TenPhapNhan, string? TenVietTat, string? MaSoThue, string? DiaChi, string? DienThoai, string? Email,
    string? SoTaiKhoan, string? NganHang, VungLuongToiThieu Vung, string? DiaDiemLamViecMacDinh,
    string? ThoiGioLamViecBo, string? ThoiGioLamViecXoayCa, string RowVersion);

public sealed record LuongToiThieuVungDto(
    int Id, VungLuongToiThieu Vung, decimal MucThang, decimal MucGio, DateOnly NgayHieuLuc, string? CanCu, string RowVersion)
{
    public static LuongToiThieuVungDto Tu(LuongToiThieuVung x) => new(
        x.Id, x.Vung, x.MucThang, x.MucGio, x.NgayHieuLuc, x.CanCu, DongThoi.MaHoa(x.RowVersion));
}

public sealed record ThongTinLuongToiThieuVungLenh(
    VungLuongToiThieu Vung, decimal MucThang, decimal MucGio, DateOnly NgayHieuLuc, string? CanCu);
