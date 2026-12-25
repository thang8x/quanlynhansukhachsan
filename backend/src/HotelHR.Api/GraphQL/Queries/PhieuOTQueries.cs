using HotChocolate.Authorization;
using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Input xem trước phiếu OT (module-4/04 §2) – một khối kết quả cho mỗi NV.</summary>
public sealed record XemTruocPhieuOTInput(
    IReadOnlyList<int> NhanVienIds, DateOnly NgayOT, TimeOnly GioBatDau, TimeOnly GioKetThuc, bool LaLamLeTrongCa);

/// <summary>Tăng ca – đợt 4D (module-4/04 §2).</summary>
[QueryType]
public static class PhieuOTQueries
{
    [Authorize(Policy = DanhSachQuyen.DonTao)]
    public static Task<IReadOnlyList<XemTruocPhieuOTDto>> GetXemTruocPhieuOTAsync(
        XemTruocPhieuOTInput input, IPhieuOTService s, CancellationToken ct)
        => s.XemTruocAsync(input.NhanVienIds, new KhoangOT(input.NgayOT, input.GioBatDau, input.GioKetThuc),
            input.LaLamLeTrongCa, ct);

    [Authorize(Policy = DanhSachQuyen.DonXem)]
    [UsePaging(ConnectionName = "PhieuOT", IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]
    public static async Task<IQueryable<PhieuOTDto>> GetDanhSachPhieuOTAsync(
        int? boPhanId, int? nhanVienId, IReadOnlyList<TrangThaiDon>? trangThai, bool? daXacNhanGio, DateOnly? tuNgay,
        DateOnly? denNgay, string? timKiem, IPhieuOTTruyVanService s, CancellationToken ct)
        => (await s.DanhSachAsync(new BoLocPhieuOT(boPhanId, nhanVienId, trangThai, daXacNhanGio, tuNgay, denNgay, timKiem), ct))
            .AsQueryable();

    /// <summary>null khi không tồn tại hoặc ngoài phạm vi (người gửi / người lập luôn xem được).</summary>
    [Authorize]
    public static Task<PhieuOTDto?> GetChiTietPhieuOTAsync(int id, IPhieuOTTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    /// <summary>Giờ OT đã duyệt theo NV trong tháng (hoặc cả năm khi bỏ trống tháng), % so với trần.</summary>
    [Authorize(Policy = DanhSachQuyen.DonXem)]
    public static Task<IReadOnlyList<DongTongHopGioOTDto>> GetTongHopGioOTAsync(
        int nam, int? thang, int? boPhanId, IPhieuOTTruyVanService s, CancellationToken ct)
        => s.TongHopAsync(nam, thang, boPhanId, ct);
}
