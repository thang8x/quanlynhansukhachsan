using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Services.DanhMucChung;

namespace HotelHR.Api.GraphQL.Types;

[ObjectType<TinhThanhDto>]
public static partial class TinhThanhType
{
    static partial void Configure(IObjectTypeDescriptor<TinhThanhDto> descriptor)
    {
        descriptor.Ignore(x => x.SapNhapVaoId); // lộ ra dạng đối tượng sapNhapVao
    }

    /// <summary>Đơn vị hiện hành tiếp nhận (chỉ có ở tên cũ) – FE hiển thị "Hà Giang (nay là Tuyên Quang)".</summary>
    public static async Task<TinhThanhDto?> GetSapNhapVaoAsync(
        [Parent] TinhThanhDto tinh, ITinhThanhTheoIdDataLoader loader, CancellationToken ct)
        => tinh.SapNhapVaoId is int id ? await loader.LoadAsync(id, ct) : null;
}
