using HotChocolate.Authorization;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.Luong.TinhLuong;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Bảng lương – đợt 6B (module-6/04 §2 TL-02..04). Phạm vi bộ phận lọc trong service.</summary>
[QueryType]
public static class BangLuongQueries
{
    /// <summary>null = kỳ chưa tính.</summary>
    [Authorize(Policy = DanhSachQuyen.BangLuongXem)]
    public static Task<BangLuongDto?> GetBangLuongAsync(int kyLuongId, IBangLuongTruyVanService s, CancellationToken ct)
        => s.BangLuongAsync(kyLuongId, ct);

    /// <summary>null = không tồn tại / ngoài phạm vi.</summary>
    [Authorize(Policy = DanhSachQuyen.BangLuongXem)]
    public static Task<ChiTietBangLuongDto?> GetChiTietBangLuongAsync(int id, IBangLuongTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    [Authorize(Policy = DanhSachQuyen.BangLuongXem)]
    public static Task<TepXuatDto> GetXuatBangLuongAsync(int kyLuongId, IXuatBangLuongService s, CancellationToken ct)
        => s.XuatAsync(kyLuongId, ct);
}
