using HotChocolate.CostAnalysis.Types;
using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.NghiPhep.SoDu;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Interface <c>DonTuChung</c> (module-4/04 §1) – đơn nghỉ (4C), phiếu OT (4D) dùng chung hàng chờ.</summary>
public sealed class DonTuChungType : InterfaceType<IDonTuChung>
{
    protected override void Configure(IInterfaceTypeDescriptor<IDonTuChung> d)
    {
        d.Name("DonTuChung");
        d.Ignore(x => x.RowVersionGoc);
        d.Ignore(x => x.NhanVienId);
        d.Ignore(x => x.NguoiLapId);
        d.Field("nhanVien").Type("NhanVienTomTat!");
        d.Field("nguoiLap").Type("NhanVienTomTat");
        d.Field("lichSu").Type("[LichSuDuyet!]!");
        d.Field("rowVersion").Type("String!");
    }
}

[ObjectType<DonNghiPhepDto>]
public static partial class DonNghiPhepType
{
    static partial void Configure(IObjectTypeDescriptor<DonNghiPhepDto> descriptor)
    {
        descriptor.Name("DonNghiPhep");
        descriptor.Implements<DonTuChungType>();
        descriptor.Ignore(x => x.RowVersionGoc);
        descriptor.Ignore(x => x.NhanVienId);
        descriptor.Ignore(x => x.NguoiLapId);
        descriptor.Ignore(x => x.LoaiNghiPhepId);
        descriptor.Ignore(x => x.TaiLieuId);
    }

    public static string GetRowVersion([Parent] DonNghiPhepDto x) => DongThoi.MaHoa(x.RowVersionGoc);

    [Cost(1)]
    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] DonNghiPhepDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.NhanVienId, ct);

    [Cost(1)]
    public static async Task<NhanVienTomTatDto?> GetNguoiLapAsync(
        [Parent] DonNghiPhepDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => x.NguoiLapId is int id ? await l.LoadAsync(id, ct) : null;

    [Cost(1)]
    public static Task<LoaiNghiPhepDto> GetLoaiNghiPhepAsync(
        [Parent] DonNghiPhepDto x, ILoaiNghiPhepTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.LoaiNghiPhepId, ct);

    [Cost(1)]
    public static async Task<IReadOnlyList<NgayTrongDonDto>> GetNgayAsync(
        [Parent] DonNghiPhepDto x, INgayTheoDonDataLoader l, CancellationToken ct) => await l.LoadAsync(x.Id, ct) ?? [];

    [Cost(1)]
    public static async Task<IReadOnlyList<LichSuDuyetDto>> GetLichSuAsync(
        [Parent] DonNghiPhepDto x, ILichSuTheoDonDataLoader l, CancellationToken ct) => await l.LoadAsync(x.Id, ct) ?? [];

    [Cost(1)]
    public static async Task<IReadOnlyList<ButToanNghiDto>> GetButToanAsync(
        [Parent] DonNghiPhepDto x, IButToanTheoDonDataLoader l, CancellationToken ct) => await l.LoadAsync(x.Id, ct) ?? [];

    [Cost(1)]
    public static async Task<TaiLieuDto?> GetGiayToAsync(
        [Parent] DonNghiPhepDto x, IGiayToTheoDonDataLoader l, CancellationToken ct)
        => x.TaiLieuId is null ? null : await l.LoadAsync(x.Id, ct);
}

[ObjectType<LichSuDuyetDto>]
public static partial class LichSuDuyetType
{
    static partial void Configure(IObjectTypeDescriptor<LichSuDuyetDto> descriptor)
    {
        descriptor.Ignore(x => x.NguoiThucHienId);
        descriptor.Ignore(x => x.DonTuId);
    }

    [Cost(1)]
    public static async Task<string?> GetNguoiThucHienAsync(
        [Parent] LichSuDuyetDto x, ITenNguoiDungTheoIdDataLoader l, CancellationToken ct) => await l.LoadAsync(x.NguoiThucHienId, ct);
}

[ObjectType<XemTruocDonNghiDto>]
public static partial class XemTruocDonNghiType
{
    static partial void Configure(IObjectTypeDescriptor<XemTruocDonNghiDto> descriptor) => descriptor.Ignore(x => x.Loi);

    public static IReadOnlyList<LoiNghiepVu> GetLoi([Parent] XemTruocDonNghiDto x) =>
        [.. x.Loi.Select(LoiNghiepVu.CreateErrorFrom)];
}

[ObjectType<KetQuaDuyetDonDto>]
public static partial class KetQuaDuyetDonType
{
    static partial void Configure(IObjectTypeDescriptor<KetQuaDuyetDonDto> descriptor) => descriptor.Ignore(x => x.Loi);

    public static LoiNghiepVu? GetLoi([Parent] KetQuaDuyetDonDto x) => x.Loi is { } e ? LoiNghiepVu.CreateErrorFrom(e) : null;
}

[ObjectType<LichNghiPhepDto>]
public static partial class LichNghiPhepType
{
    static partial void Configure(IObjectTypeDescriptor<LichNghiPhepDto> descriptor) => descriptor.Ignore(x => x.Hang);

    [UsePaging(ConnectionName = "HangLichNghi", IncludeTotalCount = true, DefaultPageSize = 50, MaxPageSize = 200)]
    public static IQueryable<HangLichNghiDto> GetHang([Parent] LichNghiPhepDto x) => x.Hang.AsQueryable();
}

[ObjectType<HangLichNghiDto>]
public static partial class HangLichNghiType
{
    static partial void Configure(IObjectTypeDescriptor<HangLichNghiDto> descriptor) => descriptor.Ignore(x => x.NhanVienId);

    [Cost(1)]
    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] HangLichNghiDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.NhanVienId, ct);
}

[ObjectType<DonTrenLichDto>]
public static partial class DonTrenLichType
{
    static partial void Configure(IObjectTypeDescriptor<DonTrenLichDto> descriptor)
    {
        descriptor.Ignore(x => x.RowVersionGoc);
        descriptor.Ignore(x => x.LoaiNghiPhepId);
    }

    public static string GetRowVersion([Parent] DonTrenLichDto x) => DongThoi.MaHoa(x.RowVersionGoc);

    [Cost(1)]
    public static Task<LoaiNghiPhepDto> GetLoaiNghiPhepAsync(
        [Parent] DonTrenLichDto x, ILoaiNghiPhepTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.LoaiNghiPhepId, ct);
}
