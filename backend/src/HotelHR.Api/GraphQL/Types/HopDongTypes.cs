using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>
/// Hợp đồng (module-3/04 §1) – phần đợt 3B; quan hệ nạp theo lô. Trường 3D (phụ lục) và bản scan chưa khai báo (V-TC-01).
/// </summary>
[ObjectType<HopDongDto>]
public static partial class HopDongType
{
    static partial void Configure(IObjectTypeDescriptor<HopDongDto> descriptor)
    {
        descriptor.Ignore(x => x.NhanVienId);
        descriptor.Ignore(x => x.ChucDanhId);
        descriptor.Ignore(x => x.BoPhanId);
        descriptor.Ignore(x => x.HopDongTruocId);
        descriptor.Ignore(x => x.NguoiDuyetId);
        descriptor.Ignore(x => x.RowVersionGoc);
        descriptor.Ignore(x => x.NgayTao);
    }

    public static string GetRowVersion([Parent] HopDongDto hd) => DongThoi.MaHoa(hd.RowVersionGoc);

    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] HopDongDto hd, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(hd.NhanVienId, ct);

    public static Task<ChucDanhDto> GetChucDanhAsync(
        [Parent] HopDongDto hd, IChucDanhTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(hd.ChucDanhId, ct);

    public static Task<BoPhanDto> GetBoPhanAsync(
        [Parent] HopDongDto hd, IBoPhanTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(hd.BoPhanId, ct);

    /// <summary>Phụ cấp gốc; rỗng khi <c>anLuong</c> (BR-44).</summary>
    public static async Task<IReadOnlyList<HopDongPhuCapDto>> GetPhuCapAsync(
        [Parent] HopDongDto hd, IPhuCapTheoHopDongDataLoader l, CancellationToken ct)
        => hd.AnLuong ? [] : await l.LoadAsync(hd.Id, ct) ?? [];

    /// <summary>HĐ trước (tái ký / thay thế); null khi không có hoặc ngoài phạm vi xem (V-TC-03).</summary>
    public static async Task<HopDongDto?> GetHopDongTruocAsync(
        [Parent] HopDongDto hd, IHopDongTheoIdDataLoader l, CancellationToken ct)
        => hd.HopDongTruocId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<string?> GetNguoiDuyetAsync(
        [Parent] HopDongDto hd, ITenNguoiDungTheoIdDataLoader l, CancellationToken ct)
        => hd.NguoiDuyetId is int id ? await l.LoadAsync(id, ct) : null;

    /// <summary>Lịch sử in (3C) – mới nhất trước; rỗng khi người xem không được xem lương HĐ này (bản in chứa lương – Q-IN-04).</summary>
    public static async Task<IReadOnlyList<HotelHR.Application.Services.HopDongLaoDong.InVanBan.LichSuInVanBanDto>> GetLichSuInAsync(
        [Parent] HopDongDto hd, ILichSuInTheoHopDongDataLoader l, CancellationToken ct)
        => hd.AnLuong ? [] : await l.LoadAsync(hd.Id, ct) ?? [];

    /// <summary>Phụ lục (3D) – ngày hiệu lực giảm dần, đã lọc theo phạm vi xem.</summary>
    public static async Task<IReadOnlyList<HotelHR.Application.Services.HopDongLaoDong.PhuLuc.PhuLucDto>> GetPhuLucAsync(
        [Parent] HopDongDto hd, IPhuLucTheoHopDongDataLoader l, CancellationToken ct)
        => [.. await l.LoadAsync(hd.Id, ct) ?? []];

    public static Task<int> GetSoLanXacDinhThoiHanLienTiepAsync(
        [Parent] HopDongDto hd, IHopDongTruyVanService s, CancellationToken ct)
        => s.SoLanXacDinhThoiHanLienTiepAsync(hd, ct);

    public static IReadOnlyList<HanhDongHopDong> GetHanhDongDuocPhep([Parent] HopDongDto hd, IHopDongTruyVanService s)
        => s.HanhDongDuocPhep(hd);

    /// <summary>Theo thời gian tăng dần – chỉ nên lấy ở màn chi tiết.</summary>
    public static Task<IReadOnlyList<LichSuXuLyHopDongDto>> GetLichSuXuLyAsync(
        [Parent] HopDongDto hd, IHopDongTruyVanService s, CancellationToken ct)
        => s.LichSuAsync(hd.Id, ct);
}

[ObjectType<LichSuXuLyHopDongDto>]
public static partial class LichSuXuLyHopDongType
{
    static partial void Configure(IObjectTypeDescriptor<LichSuXuLyHopDongDto> descriptor)
        => descriptor.Ignore(x => x.NguoiThucHienId);

    public static async Task<string?> GetNguoiThucHienAsync(
        [Parent] LichSuXuLyHopDongDto ls, ITenNguoiDungTheoIdDataLoader l, CancellationToken ct)
        => ls.NguoiThucHienId is int id ? await l.LoadAsync(id, ct) : null;
}

[ObjectType<GoiYHopDongDto>]
public static partial class GoiYHopDongType
{
    static partial void Configure(IObjectTypeDescriptor<GoiYHopDongDto> descriptor)
        => descriptor.Ignore(x => x.HopDongHienHanhId);

    public static async Task<HopDongDto?> GetHopDongHienHanhAsync(
        [Parent] GoiYHopDongDto g, IHopDongTheoIdDataLoader l, CancellationToken ct)
        => g.HopDongHienHanhId is int id ? await l.LoadAsync(id, ct) : null;
}
