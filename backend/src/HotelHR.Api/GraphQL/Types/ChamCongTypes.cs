using HotChocolate.CostAnalysis.Types;
using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.NghiPhep.Don;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Đơn giải trình chấm công (module-5/04 §1) – cài đặt <c>DonTuChung</c>. Ngày công nạp theo id (Cost 1).</summary>
[ObjectType<DonGiaiTrinhDto>]
public static partial class DonGiaiTrinhChamCongType
{
    static partial void Configure(IObjectTypeDescriptor<DonGiaiTrinhDto> descriptor)
    {
        descriptor.Name("DonGiaiTrinhChamCong");
        descriptor.Implements<DonTuChungType>();
        descriptor.Ignore(x => x.RowVersionGoc);
        descriptor.Ignore(x => x.NhanVienId);
        descriptor.Ignore(x => x.NguoiLapId);
    }

    public static string GetRowVersion([Parent] DonGiaiTrinhDto x) => DongThoi.MaHoa(x.RowVersionGoc);

    /// <summary>Ngày công giải trình (kèm log). null nếu người xem không còn quyền đọc.</summary>
    [Cost(1)]
    public static Task<NgayCongDto?> GetNgayCongAsync([Parent] DonGiaiTrinhDto x, IChamCongTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(x.NgayCongId, ct);

    [Cost(1)]
    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] DonGiaiTrinhDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => l.LoadRequiredAsync(x.NhanVienId, ct);

    [Cost(1)]
    public static async Task<NhanVienTomTatDto?> GetNguoiLapAsync(
        [Parent] DonGiaiTrinhDto x, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => x.NguoiLapId is int id ? await l.LoadAsync(id, ct) : null;

    [Cost(1)]
    public static async Task<IReadOnlyList<LichSuDuyetDto>> GetLichSuAsync(
        [Parent] DonGiaiTrinhDto x, ILichSuTheoDonDataLoader l, CancellationToken ct) => await l.LoadAsync(x.Id, ct) ?? [];
}
