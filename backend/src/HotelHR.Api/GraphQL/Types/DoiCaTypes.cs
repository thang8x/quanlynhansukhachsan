using HotChocolate.CostAnalysis.Types;
using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.NghiPhep.Don;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Đơn đổi / nhường ca (module-5/04 §1) – cài đặt <c>DonTuChung</c>. Quan hệ nạp theo lô (Cost 1).</summary>
[ObjectType<DonDoiCaDto>]
public static partial class DonDoiCaType
{
    static partial void Configure(IObjectTypeDescriptor<DonDoiCaDto> descriptor)
    {
        descriptor.Name("DonDoiCa");
        descriptor.Implements<DonTuChungType>();
        descriptor.Ignore(x => x.RowVersionGoc);
        descriptor.Ignore(x => x.NhanVienId);
        descriptor.Ignore(x => x.NguoiLapId);
        descriptor.Ignore(x => x.NhanVienNhanId);
    }

    public static string GetRowVersion([Parent] DonDoiCaDto x) => DongThoi.MaHoa(x.RowVersionGoc);

    [Cost(1)]
    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] DonDoiCaDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.NhanVienId, ct);

    [Cost(1)]
    public static Task<NhanVienTomTatDto> GetNhanVienNhanAsync(
        [Parent] DonDoiCaDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.NhanVienNhanId, ct);

    [Cost(1)]
    public static async Task<NhanVienTomTatDto?> GetNguoiLapAsync(
        [Parent] DonDoiCaDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => x.NguoiLapId is int id ? await l.LoadAsync(id, ct) : null;

    [Cost(1)]
    public static async Task<IReadOnlyList<LichSuDuyetDto>> GetLichSuAsync(
        [Parent] DonDoiCaDto x, ILichSuTheoDonDataLoader l, CancellationToken ct) => await l.LoadAsync(x.Id, ct) ?? [];
}
