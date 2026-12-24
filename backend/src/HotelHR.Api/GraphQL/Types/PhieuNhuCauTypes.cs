using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Enums;
using HotChocolate.CostAnalysis.Types;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Phiếu nhu cầu tuyển dụng (04 §8): quan hệ nạp theo lô; hành động theo trạng thái + vai trò (D10).</summary>
[ObjectType<PhieuNhuCauDto>]
public static partial class PhieuNhuCauType
{
    static partial void Configure(IObjectTypeDescriptor<PhieuNhuCauDto> descriptor)
    {
        descriptor.Name("PhieuNhuCauTuyenDung");
        descriptor.Ignore(x => x.RowVersionGoc);
    }

    public static string GetRowVersion([Parent] PhieuNhuCauDto p) => DongThoi.MaHoa(p.RowVersionGoc);

    // DataLoader gom dữ liệu theo batch; cost 1 tránh tính mỗi khóa như một truy vấn DB riêng.
    [Cost(1)]
    public static async Task<string> GetNguoiDeXuatAsync(
        [Parent] PhieuNhuCauDto p, ITenNguoiDungTheoIdDataLoader l, CancellationToken ct)
        => await l.LoadAsync(p.NguoiDeXuatId, ct) ?? string.Empty;

    [Cost(1)]
    public static Task<BoPhanDto> GetBoPhanAsync([Parent] PhieuNhuCauDto p, IBoPhanTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(p.BoPhanId, ct);

    [Cost(1)]
    public static Task<ChucDanhDto> GetChucDanhAsync([Parent] PhieuNhuCauDto p, IChucDanhTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(p.ChucDanhId, ct);

    public static async Task<CapBacDto?> GetCapBacAsync([Parent] PhieuNhuCauDto p, ICapBacTheoIdDataLoader l, CancellationToken ct)
        => p.CapBacId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<NhanVienTomTatDto?> GetNhanVienThayTheAsync(
        [Parent] PhieuNhuCauDto p, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => p.NhanVienThayTheId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<DanhMucDto?> GetTrinhDoToiThieuAsync(
        [Parent] PhieuNhuCauDto p, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => p.TrinhDoToiThieuId is int id ? await l.LoadAsync(id, ct) : null;

    public static Task<IReadOnlyList<HanhDongTuyenDung>> GetHanhDongDuocPhepAsync(
        [Parent] PhieuNhuCauDto p, IPhieuNhuCauTruyVanService s, CancellationToken ct)
        => s.HanhDongDuocPhepAsync(p, ct);

    /// <summary>Chỉ dùng ở màn chi tiết (không nạp theo lô).</summary>
    public static Task<ThongTinThamDinhPhieuDto?> GetThongTinThamDinhAsync(
        [Parent] PhieuNhuCauDto p, IPhieuNhuCauTruyVanService s, CancellationToken ct)
        => s.ThongTinThamDinhAsync(p, ct);

    /// <summary>Chỉ dùng ở màn chi tiết (không nạp theo lô).</summary>
    public static Task<TienDoTuyenDungDto> GetTienDoAsync(
        [Parent] PhieuNhuCauDto p, IPhieuNhuCauTruyVanService s, CancellationToken ct)
        => s.TienDoAsync(p, ct);

    /// <summary>Chỉ dùng ở màn chi tiết (không nạp theo lô).</summary>
    public static Task<IReadOnlyList<LichSuXuLyTuyenDungDto>> GetLichSuAsync(
        [Parent] PhieuNhuCauDto p, IPhieuNhuCauTruyVanService s, CancellationToken ct)
        => s.LichSuPhieuAsync(p.Id, ct);
}

[ObjectType<LichSuXuLyTuyenDungDto>]
public static partial class LichSuXuLyTuyenDungType
{
    public static async Task<string?> GetNguoiThucHienAsync(
        [Parent] LichSuXuLyTuyenDungDto ls, ITenNguoiDungTheoIdDataLoader l, CancellationToken ct)
        => ls.NguoiThucHienId is int id ? await l.LoadAsync(id, ct) : null;
}
