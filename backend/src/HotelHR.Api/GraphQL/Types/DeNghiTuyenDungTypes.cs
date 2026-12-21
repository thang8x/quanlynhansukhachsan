using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Đề nghị tuyển dụng. <c>lyDoCanDuyet</c> là mã (NGOAI_KHUNG_CAP_BAC, VUOT_LUONG_DU_KIEN) – FE dịch.</summary>
[ObjectType<DeNghiTuyenDungDto>]
public static partial class DeNghiTuyenDungType
{
    static partial void Configure(IObjectTypeDescriptor<DeNghiTuyenDungDto> descriptor)
    {
        descriptor.Name("DeNghiTuyenDung");
        descriptor.Ignore(x => x.RowVersionGoc);
    }

    public static string GetRowVersion([Parent] DeNghiTuyenDungDto d) => DongThoi.MaHoa(d.RowVersionGoc);

    public static Task<BoPhanDto> GetBoPhanAsync([Parent] DeNghiTuyenDungDto d, IBoPhanTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(d.BoPhanId, ct);

    public static Task<ChucDanhDto> GetChucDanhAsync([Parent] DeNghiTuyenDungDto d, IChucDanhTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(d.ChucDanhId, ct);

    public static async Task<CapBacDto?> GetCapBacAsync([Parent] DeNghiTuyenDungDto d, ICapBacTheoIdDataLoader l, CancellationToken ct)
        => d.CapBacId is int id ? await l.LoadAsync(id, ct) : null;

    public static Task<HoSoTuyenDungDto> GetHoSoAsync(
        [Parent] DeNghiTuyenDungDto d, IHoSoTuyenDungTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(d.HoSoTuyenDungId, ct);

    public static IReadOnlyList<HanhDongTuyenDung> GetHanhDongDuocPhep([Parent] DeNghiTuyenDungDto d, IDeNghiTuyenDungService s)
        => s.HanhDongDuocPhep(d);
}

[ExtendObjectType<HoSoTuyenDungDto>]
public static class HoSoTuyenDungDeNghiExtension
{
    /// <summary>Chỉ dùng ở màn chi tiết (không nạp theo lô).</summary>
    public static Task<IReadOnlyList<DeNghiTuyenDungDto>> GetDeNghiAsync(
        [Parent] HoSoTuyenDungDto h, IDeNghiTuyenDungService s, CancellationToken ct) => s.TheoHoSoAsync(h.Id, ct);
}
