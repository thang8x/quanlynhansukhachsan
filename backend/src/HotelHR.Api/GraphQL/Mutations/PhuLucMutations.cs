using HotChocolate.Authorization;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>
/// Phụ lục HĐ (module-3/04 §3–4, đợt 3D): lập / sửa / xóa nháp, quy trình duyệt, xác nhận ký, kích hoạt.
/// Phụ lục tay không đổi chức danh (Q-3D-07) ⇒ input không có <c>chucDanhMoiId</c>.
/// </summary>
[MutationType]
public static class PhuLucMutations
{
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaLuuPhuLucDto> TaoPhuLucHopDongAsync(
        int hopDongId, DateOnly ngayKy, DateOnly ngayHieuLuc, decimal? luongCoBanMoi, decimal? luongHieuQuaMoi,
        decimal? luongDongBaoHiemMoi, IReadOnlyList<PhuCapLenh> phuCap, string? noiDung, IPhuLucService s,
        CancellationToken ct)
        => s.TaoAsync(hopDongId, new PhuLucLenh(ngayKy, ngayHieuLuc, luongCoBanMoi, luongHieuQuaMoi, luongDongBaoHiemMoi,
            phuCap, noiDung), ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaLuuPhuLucDto> CapNhatPhuLucHopDongAsync(
        int id, string rowVersion, DateOnly ngayKy, DateOnly ngayHieuLuc, decimal? luongCoBanMoi,
        decimal? luongHieuQuaMoi, decimal? luongDongBaoHiemMoi, IReadOnlyList<PhuCapLenh> phuCap, string? noiDung,
        IPhuLucService s, CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, new PhuLucLenh(ngayKy, ngayHieuLuc, luongCoBanMoi, luongHieuQuaMoi,
            luongDongBaoHiemMoi, phuCap, noiDung), ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<bool> XoaPhuLucHopDongAsync(int id, string rowVersion, IPhuLucService s, CancellationToken ct)
        => s.XoaAsync(id, rowVersion, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhuLucDto> TrinhDuyetPhuLucAsync(
        int id, string rowVersion, string? yKien, IQuyTrinhPhuLucService s, CancellationToken ct)
        => s.TrinhDuyetAsync(id, rowVersion, yKien, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhuLucDto> DuyetPhuLucAsync(
        int id, string rowVersion, string? yKien, IQuyTrinhPhuLucService s, CancellationToken ct)
        => s.DuyetAsync(id, rowVersion, yKien, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhuLucDto> TraLaiPhuLucAsync(
        int id, string rowVersion, string? lyDo, IQuyTrinhPhuLucService s, CancellationToken ct)
        => s.TraLaiAsync(id, rowVersion, lyDo, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhuLucDto> ThuHoiPhuLucAsync(
        int id, string rowVersion, string? lyDo, IQuyTrinhPhuLucService s, CancellationToken ct)
        => s.ThuHoiAsync(id, rowVersion, lyDo, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhuLucDto> HuyPhuLucAsync(
        int id, string rowVersion, string? lyDo, IQuyTrinhPhuLucService s, CancellationToken ct)
        => s.HuyAsync(id, rowVersion, lyDo, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaXacNhanKyPhuLucDto> XacNhanDaKyPhuLucAsync(
        int id, string rowVersion, DateOnly ngayKyThucTe, int? lichSuInId, IKyPhuLucService s, CancellationToken ct)
        => s.XacNhanDaKyAsync(id, rowVersion, ngayKyThucTe, lichSuInId, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhuLucDto> KichHoatPhuLucAsync(int id, string rowVersion, IKyPhuLucService s, CancellationToken ct)
        => s.KichHoatAsync(id, rowVersion, ct);

    /// <summary>In trình ký phụ lục (API-PL-006) – phụ lục phải ở CHO_KY.</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HotelHR.Application.Services.HopDongLaoDong.InVanBan.KetQuaInVanBanDto> InTrinhKyPhuLucAsync(
        int phuLucId, int mauVanBanId, int nguoiKyDaiDienId, HotelHR.Domain.Enums.DinhDangIn dinhDang,
        HotelHR.Application.Services.HopDongLaoDong.InVanBan.IInPhuLucService s, CancellationToken ct)
        => s.InTrinhKyAsync(new(phuLucId, mauVanBanId, nguoiKyDaiDienId, dinhDang), ct);
}
