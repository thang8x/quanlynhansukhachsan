using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.NghiPhep.KyPhep;
using HotelHR.Application.Services.NghiPhep.SoDu;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Số dư nghỉ (module-4/04 §1) – NV nạp theo lô.</summary>
[ObjectType<SoDuNghiDto>]
public static partial class SoDuNghiType
{
    static partial void Configure(IObjectTypeDescriptor<SoDuNghiDto> descriptor) =>
        descriptor.Ignore(x => x.NhanVienId);

    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] SoDuNghiDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(x.NhanVienId, ct);
}

[ObjectType<NguonBu>]
public static partial class NguonNghiBuType
{
    static partial void Configure(IObjectTypeDescriptor<NguonBu> descriptor) => descriptor.Name("NguonNghiBu");
}

[ObjectType<ButToanNghiDto>]
public static partial class ButToanNghiType
{
    static partial void Configure(IObjectTypeDescriptor<ButToanNghiDto> descriptor) => descriptor.Name("ButToanNghi");
}

/// <summary>Kỳ phép năm (v0.13) – người chốt trả tên đăng nhập.</summary>
[ObjectType<KyPhepNamDto>]
public static partial class KyPhepNamType
{
    static partial void Configure(IObjectTypeDescriptor<KyPhepNamDto> descriptor)
    {
        descriptor.Name("KyPhepNam");
        descriptor.Ignore(x => x.NguoiChotNamId);
        descriptor.Ignore(x => x.NguoiChotTonId);
        descriptor.Ignore(x => x.RowVersionGoc);
    }

    public static string GetRowVersion([Parent] KyPhepNamDto k) => DongThoi.MaHoa(k.RowVersionGoc);

    public static async Task<string?> GetNguoiChotNamAsync(
        [Parent] KyPhepNamDto k, ITenNguoiDungTheoIdDataLoader l, CancellationToken ct)
        => k.NguoiChotNamId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<string?> GetNguoiChotTonAsync(
        [Parent] KyPhepNamDto k, ITenNguoiDungTheoIdDataLoader l, CancellationToken ct)
        => k.NguoiChotTonId is int id ? await l.LoadAsync(id, ct) : null;
}

[ObjectType<KyLuongTomTatDto>]
public static partial class KyLuongTomTatType
{
    static partial void Configure(IObjectTypeDescriptor<KyLuongTomTatDto> descriptor) => descriptor.Name("KyLuongTomTat");
}

[ObjectType<DongChotKyPhepDto>]
public static partial class DongChotKyPhepType
{
    static partial void Configure(IObjectTypeDescriptor<DongChotKyPhepDto> descriptor)
    {
        descriptor.Name("DongChotKyPhep");
        descriptor.Ignore(x => x.NhanVienId);
    }

    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] DongChotKyPhepDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(x.NhanVienId, ct);
}

[ObjectType<TongChotKyPhepDto>]
public static partial class TongChotKyPhepType
{
    static partial void Configure(IObjectTypeDescriptor<TongChotKyPhepDto> descriptor) => descriptor.Name("TongChotKyPhep");
}

/// <summary>Xem trước chốt: <c>tongCong</c> cho toàn bộ dòng theo bộ lọc, <c>dong</c> phân trang.</summary>
[ObjectType<XemTruocChotKyPhepDto>]
public static partial class XemTruocChotKyPhepType
{
    static partial void Configure(IObjectTypeDescriptor<XemTruocChotKyPhepDto> descriptor)
    {
        descriptor.Name("XemTruocChotKyPhep");
        descriptor.Ignore(x => x.Dong);
    }

    [UsePaging(ConnectionName = "DongChotKyPhep", IncludeTotalCount = true, DefaultPageSize = 50, MaxPageSize = 200)]
    public static IQueryable<DongChotKyPhepDto> GetDong([Parent] XemTruocChotKyPhepDto x) => x.Dong.AsQueryable();
}

