using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Enums;
using HotChocolate.CostAnalysis.Types;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Hồ sơ ứng viên (04 §8). Thông tin nhận việc chỉ HR thấy (D4).</summary>
[ObjectType<HoSoTuyenDungDto>]
public static partial class HoSoTuyenDungType
{
    static partial void Configure(IObjectTypeDescriptor<HoSoTuyenDungDto> descriptor)
    {
        descriptor.Name("HoSoTuyenDung");
        descriptor.Ignore(x => x.RowVersionGoc);
        descriptor.Ignore(x => x.NhanViec);
        descriptor.Ignore(x => x.BoPhanPhieuId);
    }

    public static string GetRowVersion([Parent] HoSoTuyenDungDto h) => DongThoi.MaHoa(h.RowVersionGoc);

    /// <summary>null với TBP / người phỏng vấn (không có TUYEN_DUNG.QUAN_LY).</summary>
    public static ThongTinNhanViecDto? GetThongTinNhanViec([Parent] HoSoTuyenDungDto h, IHoSoTuyenDungTruyVanService s)
        => s.XemDuocNhanViec ? h.NhanViec : null;

    public static Task<PhieuNhuCauDto> GetPhieuNhuCauAsync(
        [Parent] HoSoTuyenDungDto h, IPhieuNhuCauTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(h.PhieuNhuCauTuyenDungId, ct);

    [Cost(1)]
    public static Task<DanhMucDto> GetNguonUngTuyenAsync([Parent] HoSoTuyenDungDto h, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(h.NguonUngTuyenId, ct);

    public static Task<DanhMucDto?> GetQuocTichAsync([Parent] HoSoTuyenDungDto h, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => DanhMucAsync(h.QuocTichId, l, ct);

    public static Task<DanhMucDto?> GetTrinhDoHocVanAsync([Parent] HoSoTuyenDungDto h, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => DanhMucAsync(h.TrinhDoHocVanId, l, ct);

    [Cost(1)]
    public static Task<DanhMucDto?> GetLyDoKhongTuyenAsync([Parent] HoSoTuyenDungDto h, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => DanhMucAsync(h.LyDoKhongTuyenId, l, ct);

    public static async Task<TinhThanhDto?> GetNoiSinhTinhThanhAsync(
        [Parent] HoSoTuyenDungDto h, ITinhThanhTheoIdDataLoader l, CancellationToken ct)
        => h.NoiSinhTinhThanhId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<TinhThanhDto?> GetQueQuanTinhThanhAsync(
        [Parent] HoSoTuyenDungDto h, ITinhThanhTheoIdDataLoader l, CancellationToken ct)
        => h.QueQuanTinhThanhId is int id ? await l.LoadAsync(id, ct) : null;

    public static Task<NhanVienTomTatDto?> GetNguoiGioiThieuAsync(
        [Parent] HoSoTuyenDungDto h, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => NhanVienAsync(h.NguoiGioiThieuId, l, ct);

    public static Task<NhanVienTomTatDto?> GetNhanVienAsync(
        [Parent] HoSoTuyenDungDto h, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => NhanVienAsync(h.NhanVienId, l, ct);

    /// <summary>NV đã nghỉ có cùng CCCD – gợi ý tái tuyển (BR-22).</summary>
    public static Task<NhanVienTomTatDto?> GetNhanVienCuAsync(
        [Parent] HoSoTuyenDungDto h, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct) => NhanVienAsync(h.NhanVienCuId, l, ct);

    public static IReadOnlyList<HanhDongTuyenDung> GetHanhDongDuocPhep([Parent] HoSoTuyenDungDto h, IHoSoTuyenDungTruyVanService s)
        => s.HanhDongDuocPhep(h);

    /// <summary>Cột kanban được thả vào (chuyển tay).</summary>
    public static IReadOnlyList<TrangThaiHoSoTuyenDung> GetChuyenSangDuoc([Parent] HoSoTuyenDungDto h, IHoSoTuyenDungTruyVanService s)
        => s.ChuyenSangDuoc(h);

    /// <summary>Chỉ dùng ở màn chi tiết (không nạp theo lô).</summary>
    public static Task<IReadOnlyList<HoSoTuyenDungChungChiDto>> GetChungChiAsync(
        [Parent] HoSoTuyenDungDto h, IHoSoTuyenDungTruyVanService s, CancellationToken ct) => s.ChungChiAsync(h.Id, ct);

    /// <summary>Chỉ dùng ở màn chi tiết (không nạp theo lô).</summary>
    public static Task<IReadOnlyList<HoSoTuyenDungTepDto>> GetTepAsync(
        [Parent] HoSoTuyenDungDto h, IHoSoTuyenDungTruyVanService s, CancellationToken ct) => s.TepAsync(h.Id, ct);

    /// <summary>Chỉ dùng ở màn chi tiết (không nạp theo lô).</summary>
    public static Task<IReadOnlyList<PhongVanDto>> GetPhongVanAsync(
        [Parent] HoSoTuyenDungDto h, IPhongVanService s, CancellationToken ct) => s.TheoHoSoAsync(h.Id, ct);

    /// <summary>Chỉ dùng ở màn chi tiết (không nạp theo lô) – gồm lịch sử các đề nghị.</summary>
    public static Task<IReadOnlyList<LichSuXuLyTuyenDungDto>> GetLichSuAsync(
        [Parent] HoSoTuyenDungDto h, IHoSoTuyenDungTruyVanService s, CancellationToken ct) => s.LichSuAsync(h.Id, ct);

    private static async Task<DanhMucDto?> DanhMucAsync(int? id, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => id is int x ? await l.LoadAsync(x, ct) : null;

    private static async Task<NhanVienTomTatDto?> NhanVienAsync(int? id, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => id is int x ? await l.LoadAsync(x, ct) : null;
}

[ObjectType<ThongTinNhanViecDto>]
public static partial class ThongTinNhanViecType
{
    public static async Task<DanhMucDto?> GetDanTocAsync([Parent] ThongTinNhanViecDto t, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => t.DanTocId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<DanhMucDto?> GetTonGiaoAsync([Parent] ThongTinNhanViecDto t, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => t.TonGiaoId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<DanhMucDto?> GetNganHangAsync([Parent] ThongTinNhanViecDto t, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => t.NganHangId is int id ? await l.LoadAsync(id, ct) : null;
}

[ObjectType<HoSoTuyenDungTepDto>]
public static partial class HoSoTuyenDungTepType
{
    public static string GetDuongDanTai([Parent] HoSoTuyenDungTepDto t) => DuongDanTep.Tep(NguonTepHoSoTuyenDung.MaLoai, t.Id);
}

[ObjectType<PhongVanDto>]
public static partial class PhongVanUngVienType
{
    static partial void Configure(IObjectTypeDescriptor<PhongVanDto> descriptor)
    {
        descriptor.Name("PhongVanUngVien");
        descriptor.Ignore(x => x.RowVersionGoc);
    }

    public static Task<NhanVienTomTatDto> GetNguoiPhongVanAsync(
        [Parent] PhongVanDto p, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(p.NguoiPhongVanId, ct);

    public static bool GetLaCuaToi([Parent] PhongVanDto p, ICurrentUser user) => user.NhanVienId == p.NguoiPhongVanId;

    /// <summary>Hồ sơ được phỏng vấn (lịch của tôi). Thông tin nhận việc vẫn ẩn với người không phải HR.</summary>
    public static Task<HoSoTuyenDungDto> GetHoSoAsync(
        [Parent] PhongVanDto p, IHoSoTuyenDungTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(p.HoSoTuyenDungId, ct);
}

[ObjectType<PhongVanDanhGiaDto>]
public static partial class PhongVanDanhGiaType
{
    public static Task<DanhMucDto> GetTieuChiAsync([Parent] PhongVanDanhGiaDto d, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(d.TieuChiId, ct);
}

[ObjectType<KetQuaKiemTraTrungDto>]
public static partial class KetQuaKiemTraTrungType
{
    static partial void Configure(IObjectTypeDescriptor<KetQuaKiemTraTrungDto> descriptor)
    {
        descriptor.Ignore(x => x.NhanVienTrungIds);
    }

    public static async Task<IReadOnlyList<NhanVienTomTatDto>> GetNhanVienTrungAsync(
        [Parent] KetQuaKiemTraTrungDto k, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => [.. (await l.LoadAsync(k.NhanVienTrungIds, ct)).Where(x => x is not null).Select(x => x!)];

    public static async Task<NhanVienTomTatDto?> GetNhanVienCuAsync(
        [Parent] KetQuaKiemTraTrungDto k, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => k.NhanVienCuId is int id ? await l.LoadAsync(id, ct) : null;
}
