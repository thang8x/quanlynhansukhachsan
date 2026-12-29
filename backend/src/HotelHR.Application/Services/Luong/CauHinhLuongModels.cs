using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.Luong;

// Hậu tố "Dto" được bỏ khi đặt tên type GraphQL (KhoanLuongDto → KhoanLuong).

/// <param name="NhapTay">Cho phép nhập qua biến động (<c>CachTinh = NhapTay</c>).</param>
/// <param name="DaSuDung">Đã có biến động / dòng bảng lương dùng khoản – FE khóa đổi loại.</param>
public sealed record KhoanLuongDto(
    int Id, string Ma, string Ten, LoaiKhoanLuong Loai, bool ChiuThue, bool TinhBaoHiem, int ThuTuHienThi,
    bool LaHeThong, bool NhapTay, bool DangHoatDong, bool DaSuDung, string RowVersion)
{
    public static KhoanLuongDto Tu(KhoanLuong x, bool daSuDung = false) => new(
        x.Id, x.Ma, x.Ten, x.Loai, x.ChiuThue, x.TinhBaoHiem, x.ThuTuHienThi, x.LaHeThong,
        x.CachTinh == CachTinhKhoanLuong.NhapTay, x.DangHoatDong, daSuDung, DongThoi.MaHoa(x.RowVersion));
}

/// <summary>Trường chung tạo / sửa khoản người dùng. Khoản hệ thống chỉ nhận <c>Ten</c>, <c>ThuTuHienThi</c>.</summary>
public sealed record ThongTinKhoanLuongLenh(string Ten, bool ChiuThue, bool TinhBaoHiem, int ThuTuHienThi);

public sealed record BacThueDto(int Bac, decimal ThuNhapTu, decimal? ThuNhapDen, decimal ThueSuat);

/// <param name="DaSuDung">Có kỳ lương đã khóa áp dụng phiên bản này – không sửa được.</param>
public sealed record PhienBanBieuThueDto(DateOnly NgayHieuLuc, IReadOnlyList<BacThueDto> Bac, bool DaSuDung);

public sealed record BacThueLenh(int Bac, decimal ThuNhapTu, decimal? ThuNhapDen, decimal ThueSuat);

public sealed record GiaTriThamSoDto(int Id, string GiaTri, DateOnly NgayHieuLuc, bool DaSuDung);

/// <param name="Kieu">TIEN | PHAN_TRAM | SO | SO_NGUYEN | BOOL | LUA_CHON.</param>
/// <param name="LuaChon">Giá trị cho phép khi <c>Kieu = LUA_CHON</c>.</param>
/// <param name="GiaTriHienHanh">Giá trị hiệu lực hôm nay; null = chưa cấu hình.</param>
public sealed record ThamSoLuongDto(
    string Ma, string Ten, string Kieu, decimal? GiaTriToiThieu, decimal? GiaTriToiDa, IReadOnlyList<string> LuaChon,
    string? GiaTriHienHanh, DateOnly? NgayHieuLuc, IReadOnlyList<GiaTriThamSoDto> LichSu);
