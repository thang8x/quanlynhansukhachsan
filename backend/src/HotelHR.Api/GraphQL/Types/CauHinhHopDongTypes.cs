using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.HopDongLaoDong;

namespace HotelHR.Api.GraphQL.Types;

[ObjectType<NguoiKyDaiDienDto>]
public static partial class NguoiKyDaiDienType
{
    static partial void Configure(IObjectTypeDescriptor<NguoiKyDaiDienDto> descriptor)
    {
        descriptor.Ignore(x => x.NhanVienId); // lộ ra dạng nhanVien
    }

    /// <summary>Nhân viên liên kết (nếu người ký là nhân viên của khách sạn).</summary>
    public static async Task<NhanVienTomTatDto?> GetNhanVienAsync(
        [Parent] NguoiKyDaiDienDto nguoiKy, INhanVienTomTatTheoIdDataLoader loader, CancellationToken ct)
        => nguoiKy.NhanVienId is int id ? await loader.LoadAsync(id, ct) : null;
}
