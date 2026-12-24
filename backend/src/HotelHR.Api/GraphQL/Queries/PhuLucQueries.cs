using HotChocolate.Authorization;
using HotelHR.Application.Services.HopDongLaoDong.LuongApDung;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Phụ lục và lương áp dụng (module-3/04 §2, đợt 3D).</summary>
[QueryType]
public static class PhuLucQueries
{
    [Authorize(Policy = DanhSachQuyen.HopDongXem)]
    public static Task<PhuLucDto> GetChiTietPhuLucAsync(int id, IPhuLucTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    /// <summary>Chính NV hoặc <c>HOP_DONG.XEM_LUONG</c> trong phạm vi (kiểm ở service); null khi ngày không thuộc HĐ nào.</summary>
    [Authorize]
    public static Task<LuongApDungDto?> GetLuongApDungTheoNgayAsync(
        int nhanVienId, DateOnly ngay, ILuongApDungService s, CancellationToken ct)
        => s.TheoNgayAsync(nhanVienId, ngay, ct);

    [Authorize]
    public static Task<IReadOnlyList<DoanLuongApDungDto>> GetLuongApDungTheoKhoangAsync(
        int nhanVienId, DateOnly tuNgay, DateOnly denNgay, ILuongApDungService s, CancellationToken ct)
        => s.TheoKhoangAsync(nhanVienId, tuNgay, denNgay, ct);

    /// <summary>Chuẩn bị trang in phụ lục (API-PL-006): mẫu loại phụ lục, người ký, trường thiếu.</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    public static Task<HotelHR.Application.Services.HopDongLaoDong.InVanBan.ThongTinInDto> GetThongTinInPhuLucAsync(
        int phuLucId, int? mauVanBanId, int? nguoiKyDaiDienId,
        HotelHR.Application.Services.HopDongLaoDong.InVanBan.IInPhuLucService s, CancellationToken ct)
        => s.ThongTinInAsync(phuLucId, mauVanBanId, nguoiKyDaiDienId, ct);
}
