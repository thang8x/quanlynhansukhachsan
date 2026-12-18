using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.TaiKhoan;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Tài khoản (04 §6): vai trò và NV liên kết nạp theo lô; khóa tạm chỉ trả khi còn hiệu lực.</summary>
[ObjectType<TaiKhoanDto>]
public static partial class TaiKhoanType
{
    static partial void Configure(IObjectTypeDescriptor<TaiKhoanDto> descriptor)
    {
        descriptor.Ignore(x => x.KhoaTamDen);
    }

    /// <summary>Đang bị khóa tạm do đăng nhập sai nhiều lần tới thời điểm này (UTC); null = không bị khóa tạm.</summary>
    public static DateTime? GetDangBiKhoaDenLuc([Parent] TaiKhoanDto tk, [Service] TimeProvider time) =>
        tk.KhoaTamDen is { } den && den > time.GetUtcNow() ? den.UtcDateTime : null;

    public static async Task<IReadOnlyList<VaiTroTomTatDto>> GetVaiTroAsync(
        [Parent] TaiKhoanDto tk, IVaiTroTheoTaiKhoanDataLoader loader, CancellationToken ct)
        => await loader.LoadAsync(tk.Id, ct) ?? [];

    public static async Task<NhanVienTomTatDto?> GetNhanVienAsync(
        [Parent] TaiKhoanDto tk, INhanVienTomTatTheoIdDataLoader loader, CancellationToken ct)
        => tk.NhanVienId is int id ? await loader.LoadAsync(id, ct) : null;
}
