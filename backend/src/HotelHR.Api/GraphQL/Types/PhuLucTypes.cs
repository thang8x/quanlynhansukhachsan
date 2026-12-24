using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.LuongApDung;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Phụ lục hợp đồng (module-3/04 §1, đợt 3D). Lương / phụ cấp null hoặc rỗng khi <c>anLuong</c> (BR-44).</summary>
[ObjectType<PhuLucDto>]
public static partial class PhuLucHopDongType
{
    static partial void Configure(IObjectTypeDescriptor<PhuLucDto> descriptor)
    {
        descriptor.Name("PhuLucHopDong");
        descriptor.Ignore(x => x.HopDongId);
        descriptor.Ignore(x => x.ChucDanhMoiId);
        descriptor.Ignore(x => x.NguoiDuyetId);
        descriptor.Ignore(x => x.RowVersionGoc);
        descriptor.Ignore(x => x.NgayTao);
    }

    public static string GetRowVersion([Parent] PhuLucDto pl) => DongThoi.MaHoa(pl.RowVersionGoc);

    /// <summary>HĐ cha; null khi người xem không thấy HĐ (không xảy ra với phạm vi chuẩn).</summary>
    public static Task<HopDongDto?> GetHopDongAsync([Parent] PhuLucDto pl, IHopDongTheoIdDataLoader l, CancellationToken ct)
        => l.LoadAsync(pl.HopDongId, ct);

    public static async Task<ChucDanhDto?> GetChucDanhMoiAsync(
        [Parent] PhuLucDto pl, IChucDanhTheoIdDataLoader l, CancellationToken ct)
        => pl.ChucDanhMoiId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<IReadOnlyList<PhuCapDeXuatDto>> GetPhuCapDeXuatAsync(
        [Parent] PhuLucDto pl, IPhuCapDeXuatTheoPhuLucDataLoader l, CancellationToken ct)
        => pl.AnLuong ? [] : await l.LoadAsync(pl.Id, ct) ?? [];

    /// <summary>Lương áp dụng ngày liền trước ngày hiệu lực phụ lục – cột "đang áp dụng"; null khi ẩn lương.</summary>
    public static async Task<LuongApDungDto?> GetApDungTruocAsync(
        [Parent] PhuLucDto pl, ILuongApDungService s, CancellationToken ct)
        => pl.AnLuong ? null : await s.TinhTheoNgayAsync(pl.NhanVienId, pl.NgayHieuLuc.AddDays(-1), ct);

    public static async Task<string?> GetNguoiDuyetAsync(
        [Parent] PhuLucDto pl, ITenNguoiDungTheoIdDataLoader l, CancellationToken ct)
        => pl.NguoiDuyetId is int id ? await l.LoadAsync(id, ct) : null;

    public static IReadOnlyList<HanhDongHopDong> GetHanhDongDuocPhep([Parent] PhuLucDto pl, IPhuLucTruyVanService s)
        => s.HanhDongDuocPhep(pl);

    public static Task<IReadOnlyList<LichSuXuLyHopDongDto>> GetLichSuXuLyAsync(
        [Parent] PhuLucDto pl, IPhuLucTruyVanService s, CancellationToken ct)
        => s.LichSuAsync(pl.Id, ct);

    /// <summary>Lịch sử in phụ lục – rỗng khi không được xem lương (bản in chứa lương).</summary>
    public static async Task<IReadOnlyList<HotelHR.Application.Services.HopDongLaoDong.InVanBan.LichSuInVanBanDto>> GetLichSuInAsync(
        [Parent] PhuLucDto pl, ILichSuInTheoPhuLucDataLoader l, CancellationToken ct)
        => pl.AnLuong ? [] : await l.LoadAsync(pl.Id, ct) ?? [];
}

/// <summary>Lương áp dụng tại một ngày (04 §1 – <c>LuongApDung</c>).</summary>
[ObjectType<LuongApDungDto>]
public static partial class LuongApDungType
{
    static partial void Configure(IObjectTypeDescriptor<LuongApDungDto> descriptor)
    {
        descriptor.Name("LuongApDung");
        descriptor.Ignore(x => x.HopDongId);
        descriptor.Ignore(x => x.PhuLucNguonId);
        descriptor.Ignore(x => x.ChucDanhId);
        descriptor.Ignore(x => x.CungMuc(default!));
        descriptor.Ignore(x => x.NhanVienId);
    }

    public static Task<HopDongDto?> GetHopDongAsync([Parent] LuongApDungDto x, IHopDongTheoIdDataLoader l, CancellationToken ct)
        => l.LoadAsync(x.HopDongId, ct);

    public static async Task<PhuLucDto?> GetPhuLucNguonAsync(
        [Parent] LuongApDungDto x, IPhuLucTheoIdDataLoader l, CancellationToken ct)
        => x.PhuLucNguonId is int id ? await l.LoadAsync(id, ct) : null;

    public static Task<ChucDanhDto> GetChucDanhAsync([Parent] LuongApDungDto x, IChucDanhTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(x.ChucDanhId, ct);
}

[ObjectType<PhuCapApDungDto>]
public static partial class PhuCapApDungType
{
    static partial void Configure(IObjectTypeDescriptor<PhuCapApDungDto> descriptor)
    {
        descriptor.Name("PhuCapApDung");
        descriptor.Ignore(x => x.PhuLucHopDongId);
    }

    public static async Task<PhuLucDto?> GetNguonAsync(
        [Parent] PhuCapApDungDto x, IPhuLucTheoIdDataLoader l, CancellationToken ct)
        => x.PhuLucHopDongId is int id ? await l.LoadAsync(id, ct) : null;
}
