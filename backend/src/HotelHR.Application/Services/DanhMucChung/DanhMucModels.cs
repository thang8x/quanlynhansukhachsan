using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.DanhMucChung;

// Hậu tố "Dto" được bỏ khi đặt tên type GraphQL (LoaiDanhMucDto → LoaiDanhMuc) – xem 04 §3.

public sealed record LoaiDanhMucDto(int Id, string Ma, string Ten, bool ChoPhepThem, int SoMuc);

public sealed record DanhMucDto(
    int Id, int LoaiDanhMucId, string Ma, string Ten, string? TenVietTat, int ThuTu, bool DangHoatDong, string? MoTa,
    string RowVersion)
{
    public static DanhMucDto Tu(DanhMuc x) => new(
        x.Id, x.LoaiDanhMucId, x.Ma, x.Ten, x.TenVietTat, x.ThuTu, x.DangHoatDong, x.MoTa, DongThoi.MaHoa(x.RowVersion));
}

/// <param name="SapNhapVaoId">Nội bộ – GraphQL lộ ra dạng <c>sapNhapVao: TinhThanh</c> qua DataLoader.</param>
public sealed record TinhThanhDto(
    int Id, string Ma, string Ten, LoaiDonViHanhChinh LoaiDonVi, bool ConHieuLuc, DateOnly? NgayHetHieuLuc,
    int? SapNhapVaoId, int ThuTu, string RowVersion)
{
    public static TinhThanhDto Tu(TinhThanh x) => new(
        x.Id, x.Ma, x.Ten, x.LoaiDonVi, x.ConHieuLuc, x.NgayHetHieuLuc, x.SapNhapVaoId, x.ThuTu, DongThoi.MaHoa(x.RowVersion));
}

/// <param name="ThuTu">null ⇒ xếp cuối loại.</param>
public sealed record TaoDanhMucLenh(string MaLoai, string Ma, string Ten, string? TenVietTat, int? ThuTu, string? MoTa);

public sealed record CapNhatDanhMucLenh(
    int Id, string Ma, string Ten, string? TenVietTat, int ThuTu, string? MoTa, string RowVersion);

public sealed record CapNhatTinhThanhLenh(
    int Id, string Ma, string Ten, bool ConHieuLuc, DateOnly? NgayHetHieuLuc, int? SapNhapVaoId, string RowVersion);
