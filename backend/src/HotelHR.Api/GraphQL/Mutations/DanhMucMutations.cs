using HotChocolate.Authorization;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Mutations;

[MutationType]
public static class DanhMucMutations
{
    [Authorize(Policy = DanhSachQuyen.DanhMucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DanhMucDto> TaoDanhMucAsync(
        string maLoai, string ma, string ten, string? tenVietTat, int? thuTu, string? moTa,
        IDanhMucService s, CancellationToken ct)
        => s.TaoAsync(new TaoDanhMucLenh(maLoai, ma, ten, tenVietTat, thuTu, moTa), ct);

    [Authorize(Policy = DanhSachQuyen.DanhMucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DanhMucDto> CapNhatDanhMucAsync(
        int id, string ma, string ten, string? tenVietTat, int thuTu, string? moTa, string rowVersion,
        IDanhMucService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatDanhMucLenh(id, ma, ten, tenVietTat, thuTu, moTa, rowVersion), ct);

    /// <summary>ngung = true: ngừng; false: kích hoạt lại (FR-DM-03).</summary>
    [Authorize(Policy = DanhSachQuyen.DanhMucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DanhMucDto> NgungDanhMucAsync(int id, bool ngung, IDanhMucService s, CancellationToken ct)
        => s.NgungAsync(id, ngung, ct);

    [Authorize(Policy = DanhSachQuyen.DanhMucQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<TinhThanhDto> CapNhatTinhThanhAsync(
        int id, string ma, string ten, bool conHieuLuc, DateOnly? ngayHetHieuLuc, int? sapNhapVaoId, string rowVersion,
        ITinhThanhService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatTinhThanhLenh(id, ma, ten, conHieuLuc, ngayHetHieuLuc, sapNhapVaoId, rowVersion), ct);
}
