using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.ToChuc;

namespace HotelHR.Api.GraphQL.DataLoaders;

/// <summary>DataLoader cho type NhanVien (module-2/04 §1) – danh mục, chức danh, cấp bậc và danh sách con theo lô.</summary>
public static class NhanVienDataLoaders
{
    [DataLoader]
    public static Task<IReadOnlyDictionary<int, DanhMucDto>> DanhMucTheoIdAsync(
        IReadOnlyList<int> dsId, IDanhMucService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);

    [DataLoader]
    public static Task<IReadOnlyDictionary<int, ChucDanhDto>> ChucDanhTheoIdAsync(
        IReadOnlyList<int> dsId, IChucDanhService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);

    /// <summary>Khung lương đã che theo quyền trong service (D4).</summary>
    [DataLoader]
    public static Task<IReadOnlyDictionary<int, CapBacDto>> CapBacTheoIdAsync(
        IReadOnlyList<int> dsId, ICapBacService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);

    [DataLoader]
    public static Task<IReadOnlyDictionary<int, bool>> DuocSuaTruongCongViecAsync(
        IReadOnlyList<int> dsId, INhanVienTruyVanService service, CancellationToken ct)
        => service.DuocSuaTruongCongViecAsync(dsId, ct);

    [DataLoader]
    public static Task<ILookup<int, NguoiPhuThuocDto>> NguoiPhuThuocTheoNhanVienAsync(
        IReadOnlyList<int> dsNhanVienId, IHoSoPhuTruyVanService service, CancellationToken ct)
        => service.NguoiPhuThuocAsync(dsNhanVienId, ct);

    [DataLoader]
    public static Task<ILookup<int, ChungChiDto>> ChungChiTheoNhanVienAsync(
        IReadOnlyList<int> dsNhanVienId, IHoSoPhuTruyVanService service, CancellationToken ct)
        => service.ChungChiAsync(dsNhanVienId, ct);

    [DataLoader]
    public static Task<ILookup<int, TaiLieuDto>> TaiLieuTheoNhanVienAsync(
        IReadOnlyList<int> dsNhanVienId, IHoSoPhuTruyVanService service, CancellationToken ct)
        => service.TaiLieuAsync(dsNhanVienId, ct);
}
