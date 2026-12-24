using HotChocolate.Authorization;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Cấu hình nền tảng hợp đồng – đợt 3A (module-3/04 §2).</summary>
[QueryType]
public static class CauHinhHopDongQueries
{
    /// <summary>dangHoatDong = true ⇒ ô chọn của HĐ mới; null ⇒ tất cả (FR-PC-02).</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongXem)]
    public static Task<IReadOnlyList<LoaiPhuCapDto>> GetDanhSachLoaiPhuCapAsync(
        bool? dangHoatDong, ILoaiPhuCapService s, CancellationToken ct)
        => s.DanhSachAsync(dangHoatDong, ct);

    /// <summary>HOP_DONG.QUAN_LY hoặc MAU_VAN_BAN.QUAN_LY (kiểm trong service). conHieuLucNgay ⇒ chỉ người chọn được.</summary>
    [Authorize]
    public static Task<IReadOnlyList<NguoiKyDaiDienDto>> GetDanhSachNguoiKyDaiDienAsync(
        DateOnly? conHieuLucNgay, INguoiKyDaiDienService s, CancellationToken ct)
        => s.DanhSachAsync(conHieuLucNgay, ct);

    [Authorize(Policy = DanhSachQuyen.CauHinhXem)]
    public static Task<ThongTinDonViDto> GetThongTinDonViAsync(IThongTinDonViService s, CancellationToken ct)
        => s.LayAsync(ct);

    [Authorize(Policy = DanhSachQuyen.CauHinhXem)]
    public static Task<IReadOnlyList<LuongToiThieuVungDto>> GetDanhSachLuongToiThieuVungAsync(
        ILuongToiThieuVungService s, CancellationToken ct)
        => s.DanhSachAsync(ct);
}
