using HotChocolate.CostAnalysis.Types;
using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.NghiPhep.TangCa;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Phiếu OT (module-4/04 §1) – cài đặt <c>DonTuChung</c>. Quan hệ nạp theo lô (Cost 1 – tránh HC0047).</summary>
[ObjectType<PhieuOTDto>]
public static partial class PhieuOTType
{
    static partial void Configure(IObjectTypeDescriptor<PhieuOTDto> descriptor)
    {
        descriptor.Name("PhieuOT");
        descriptor.Implements<DonTuChungType>();
        descriptor.Ignore(x => x.RowVersionGoc);
        descriptor.Ignore(x => x.NhanVienId);
        descriptor.Ignore(x => x.NguoiLapId);
    }

    public static string GetRowVersion([Parent] PhieuOTDto x) => DongThoi.MaHoa(x.RowVersionGoc);

    [Cost(1)]
    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] PhieuOTDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.NhanVienId, ct);

    [Cost(1)]
    public static async Task<NhanVienTomTatDto?> GetNguoiLapAsync(
        [Parent] PhieuOTDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => x.NguoiLapId is int id ? await l.LoadAsync(id, ct) : null;

    [Cost(1)]
    public static async Task<IReadOnlyList<LichSuDuyetDto>> GetLichSuAsync(
        [Parent] PhieuOTDto x, ILichSuTheoDonDataLoader l, CancellationToken ct) => await l.LoadAsync(x.Id, ct) ?? [];

    [Cost(1)]
    public static async Task<IReadOnlyList<PhanDoanOTDto>> GetPhanDoanAsync(
        [Parent] PhieuOTDto x, IPhanDoanTheoPhieuDataLoader l, CancellationToken ct) => await l.LoadAsync(x.Id, ct) ?? [];

    /// <summary>Σ giờ × hệ số của bộ phân đoạn hiện hành.</summary>
    [Cost(1)]
    public static async Task<decimal> GetGioQuyDoiAsync(
        [Parent] PhieuOTDto x, IPhanDoanTheoPhieuDataLoader l, CancellationToken ct)
        => (await l.LoadAsync(x.Id, ct) ?? []).Sum(d => Math.Round(d.SoGio * d.HeSo, 2));
}

[ObjectType<XemTruocPhieuOTDto>]
public static partial class XemTruocPhieuOTType
{
    static partial void Configure(IObjectTypeDescriptor<XemTruocPhieuOTDto> descriptor) => descriptor.Ignore(x => x.Loi);

    public static IReadOnlyList<LoiNghiepVu> GetLoi([Parent] XemTruocPhieuOTDto x) =>
        [.. x.Loi.Select(LoiNghiepVu.CreateErrorFrom)];
}

[ObjectType<DongTongHopGioOTDto>]
public static partial class DongTongHopGioOTType
{
    static partial void Configure(IObjectTypeDescriptor<DongTongHopGioOTDto> descriptor) => descriptor.Ignore(x => x.NhanVienId);

    [Cost(1)]
    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] DongTongHopGioOTDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.NhanVienId, ct);
}
