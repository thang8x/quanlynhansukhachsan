using HotChocolate.Authorization;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.Luong;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Cấu hình lương, kỳ lương, biến động, hệ số hiệu quả – đợt 6A (module-6/04 §2).</summary>
[QueryType]
public static class LuongQueries
{
    [Authorize(Policy = DanhSachQuyen.CauHinhXem)]
    public static Task<IReadOnlyList<KhoanLuongDto>> GetDanhSachKhoanLuongAsync(bool? baoGomNgung, IKhoanLuongService s,
        CancellationToken ct) => s.DanhSachAsync(baoGomNgung ?? false, ct);

    /// <summary>Các phiên bản biểu thuế lũy tiến, mới nhất trước.</summary>
    [Authorize(Policy = DanhSachQuyen.CauHinhXem)]
    public static Task<IReadOnlyList<PhienBanBieuThueDto>> GetBieuThueTNCNAsync(IBieuThueService s, CancellationToken ct)
        => s.DanhSachAsync(ct);

    [Authorize(Policy = DanhSachQuyen.CauHinhXem)]
    public static Task<IReadOnlyList<ThamSoLuongDto>> GetThamSoLuongAsync(IThamSoLuongService s, CancellationToken ct)
        => s.DanhSachAsync(ct);

    /// <summary>Lọc theo năm và / hoặc trạng thái kỳ (VD <c>DA_KHOA</c> cho ô kỳ gốc truy lĩnh / truy thu).</summary>
    [Authorize(Policy = DanhSachQuyen.BangLuongXem)]
    public static Task<IReadOnlyList<KyLuongLuongTomTatDto>> GetDanhSachKyLuongAsync(int? nam,
        Domain.Enums.TrangThaiKyLuong? trangThai, IKyLuongLuongService s, CancellationToken ct)
        => s.DanhSachKyLuongAsync(nam, trangThai, ct);

    /// <summary>Một kỳ lương (trang chi tiết kỳ); null nếu không tồn tại.</summary>
    [Authorize(Policy = DanhSachQuyen.BangLuongXem)]
    public static Task<KyLuongLuongTomTatDto?> GetChiTietKyLuongAsync(int id, IKyLuongLuongService s, CancellationToken ct)
        => s.KyLuongAsync(id, ct);

    [Authorize(Policy = DanhSachQuyen.BangLuongXem)]
    [UsePaging(ConnectionName = "BienDongLuong", IncludeTotalCount = true, DefaultPageSize = 50, MaxPageSize = 200)]
    public static async Task<IQueryable<BienDongLuongDto>> GetBienDongLuongAsync(int kyLuongId, int? boPhanId, int? khoanLuongId,
        Domain.Enums.NguonBienDong? nguon, string? timKiem, IBienDongLuongService s, CancellationToken ct)
        => (await s.DanhSachAsync(kyLuongId, new LocBienDong(boPhanId, khoanLuongId, nguon, timKiem), ct)).AsQueryable();

    [Authorize(Policy = DanhSachQuyen.BangLuongXem)]
    public static Task<IReadOnlyList<TongBienDongTheoKhoanDto>> GetTongBienDongTheoKhoanAsync(int kyLuongId,
        IBienDongLuongService s, CancellationToken ct) => s.TongTheoKhoanAsync(kyLuongId, ct);

    [Authorize(Policy = DanhSachQuyen.BangLuongXem)]
    public static Task<IReadOnlyList<HeSoHieuQuaNhanVienDto>> GetHeSoHieuQuaThangAsync(int kyLuongId, int? boPhanId,
        IKyLuongLuongService s, CancellationToken ct) => s.HeSoHieuQuaAsync(kyLuongId, boPhanId, ct);

    [Authorize(Policy = DanhSachQuyen.BangLuongTinh)]
    public static TepXuatDto GetTepMauBienDongLuong(IImportBienDongLuongService s) => s.TepMau();
}
