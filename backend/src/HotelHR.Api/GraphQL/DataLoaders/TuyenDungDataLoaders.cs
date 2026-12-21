using HotelHR.Application.Services.TaiKhoan;

namespace HotelHR.Api.GraphQL.DataLoaders;

/// <summary>DataLoader tuyển dụng (2E).</summary>
public static class TuyenDungDataLoaders
{
    /// <summary>Họ tên người dùng (người đề xuất phiếu, người xử lý trong lịch sử).</summary>
    [DataLoader]
    public static Task<IReadOnlyDictionary<int, string>> TenNguoiDungTheoIdAsync(
        IReadOnlyList<int> dsId, ITenNguoiDungService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);
}

public static class TuyenDungDoiTuongDataLoaders
{
    [DataLoader]
    public static Task<IReadOnlyDictionary<int, HotelHR.Application.Services.TuyenDung.PhieuNhuCauDto>> PhieuNhuCauTheoIdAsync(
        IReadOnlyList<int> dsId, HotelHR.Application.Services.TuyenDung.IPhieuNhuCauTruyVanService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);

    [DataLoader]
    public static Task<IReadOnlyDictionary<int, HotelHR.Application.Services.TuyenDung.HoSoTuyenDungDto>> HoSoTuyenDungTheoIdAsync(
        IReadOnlyList<int> dsId, HotelHR.Application.Services.TuyenDung.IHoSoTuyenDungTruyVanService service, CancellationToken ct)
        => service.TheoIdAsync(dsId, ct);
}

public static class NguonTuyenDungDataLoaders
{
    [DataLoader]
    public static Task<IReadOnlyDictionary<int, HotelHR.Application.Services.TuyenDung.NguonTuyenDungNhanVienDto>> NguonTuyenDungTheoHoSoAsync(
        IReadOnlyList<int> dsHoSoId, HotelHR.Application.Services.TuyenDung.ITiepNhanService service, CancellationToken ct)
        => service.NguonTuyenDungAsync(dsHoSoId, ct);
}
