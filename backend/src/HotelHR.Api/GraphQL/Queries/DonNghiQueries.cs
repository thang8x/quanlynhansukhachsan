using HotChocolate.Authorization;
using HotelHR.Api.GraphQL.Types;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Input xem trước đơn nghỉ; <c>donTuId</c> ⇒ xem trước đổi thời gian của đơn đó (module-4/04 §2).</summary>
public sealed record TinhSoNgayNghiInput(
    int? DonTuId, int? NhanVienId, int LoaiNghiPhepId, DateOnly TuNgay, DateOnly DenNgay, BuoiNghi BuoiBatDau,
    BuoiNghi BuoiKetThuc, decimal? SoGio);

/// <summary>Đơn nghỉ & lịch nghỉ phép – đợt 4C (module-4/04 §2).</summary>
[QueryType]
public static class DonNghiQueries
{
    [Authorize(Policy = DanhSachQuyen.DonTao)]
    public static Task<XemTruocDonNghiDto> GetTinhSoNgayNghiAsync(
        TinhSoNgayNghiInput input, IDonNghiPhepService s, CancellationToken ct)
        => s.XemTruocAsync(new TinhSoNgayNghiLenh(input.DonTuId, input.NhanVienId, input.LoaiNghiPhepId,
            new ThoiGianDon(input.TuNgay, input.DenNgay, input.BuoiBatDau, input.BuoiKetThuc, input.SoGio)), ct);

    [Authorize(Policy = DanhSachQuyen.DonXem)]
    [UsePaging(ConnectionName = "DonNghiPhep", IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]
    public static async Task<IQueryable<DonNghiPhepDto>> GetDanhSachDonNghiAsync(
        int? boPhanId, int? nhanVienId, int? loaiNghiPhepId, IReadOnlyList<TrangThaiDon>? trangThai, DateOnly? tuNgay,
        DateOnly? denNgay, string? timKiem, IDonNghiTruyVanService s, CancellationToken ct)
        => (await s.DanhSachAsync(new BoLocDonNghi(boPhanId, nhanVienId, loaiNghiPhepId, trangThai, tuNgay, denNgay, timKiem), ct))
            .AsQueryable();

    /// <summary>Đơn của chính người dùng (mọi loại đơn – 4C: đơn nghỉ).</summary>
    [Authorize]
    [UsePaging(typeof(DonTuChungType), ConnectionName = "DonTuChung", IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]
    public static async Task<IQueryable<IDonTuChung>> GetDonCuaToiAsync(
        IReadOnlyList<LoaiDon>? loaiDon, IReadOnlyList<TrangThaiDon>? trangThai, int? nam,
        IDonNghiTruyVanService s, CancellationToken ct)
        => (await s.CuaToiAsync(loaiDon, trangThai, nam, ct)).AsQueryable();

    /// <summary>null khi không tồn tại hoặc ngoài phạm vi.</summary>
    [Authorize(Policy = DanhSachQuyen.DonXem)]
    public static Task<DonNghiPhepDto?> GetChiTietDonNghiAsync(int id, IDonNghiTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    /// <summary>Đơn người xem duyệt được ở cấp hiện tại (không quyền duyệt ⇒ rỗng).</summary>
    [Authorize]
    [UsePaging(typeof(DonTuChungType), ConnectionName = "DonChoDuyet", IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]
    public static async Task<IQueryable<IDonTuChung>> GetDonChoDuyetAsync(
        IReadOnlyList<LoaiDon>? loaiDon, int? boPhanId, IDonNghiTruyVanService s, CancellationToken ct)
        => (await s.ChoDuyetAsync(loaiDon, boPhanId, ct)).AsQueryable();

    [Authorize(Policy = DanhSachQuyen.DonXem)]
    public static Task<LichNghiPhepDto> GetLichNghiPhepAsync(
        DateOnly tuNgay, DateOnly denNgay, int? boPhanId, IReadOnlyList<int>? loaiNghiPhepIds,
        IReadOnlyList<TrangThaiDon>? trangThai, string? timKiem, bool? chiCuaToi, ILichNghiPhepService s, CancellationToken ct)
        => s.LayAsync(new BoLocLichNghi(tuNgay, denNgay, boPhanId, loaiNghiPhepIds, trangThai, timKiem, chiCuaToi == true), ct);
}
