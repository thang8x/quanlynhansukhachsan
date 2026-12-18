using HotChocolate.Authorization;
using HotChocolate.Data.Sorting;
using HotelHR.Api.GraphQL.Types;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Đọc hồ sơ nhân viên (FR-NV-01, 03; FR-PV-01/02; FR-CN-01). Phạm vi áp trong service (D3).</summary>
[QueryType]
public static class NhanVienQueries
{
    /// <summary>Cursor pagination 25/50/100; mặc định sắp theo mã NV, luôn kèm Id làm khóa phụ cho thứ tự ổn định.</summary>
    [Authorize(Policy = DanhSachQuyen.NhanVienXem)]
    [UsePaging(ConnectionName = "NhanVien", IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]
    [UseFiltering(typeof(NhanVienFilterInputType))]
    [UseSorting(typeof(NhanVienSortInputType))]
    public static async Task<IQueryable<NhanVien>> GetDanhSachNhanVienAsync(
        string? timKiem, int? boPhanId, INhanVienTruyVanService s, ISortingContext sorting, CancellationToken ct,
        bool gomBoPhanCon = true)
    {
        // Tiêm ISortingContext ⇒ HotChocolate coi như resolver tự sắp xếp; trả lại cho middleware rồi thêm khóa phụ.
        sorting.Handled(false);
        sorting.OnAfterSortingApplied<IQueryable<NhanVien>>(static (daSapXep, q) =>
            daSapXep && q is IOrderedQueryable<NhanVien> daXep
                ? daXep.ThenBy(nv => nv.Id)
                : q.OrderBy(nv => nv.MaNhanVien).ThenBy(nv => nv.Id));
        return await s.DanhSachAsync(new TieuChiNhanVien(timKiem, boPhanId, gomBoPhanCon), ct);
    }

    /// <summary>Ngoài phạm vi ⇒ lỗi KHONG_DU_QUYEN (không lộ sự tồn tại – FR-PV-02).</summary>
    [Authorize(Policy = DanhSachQuyen.NhanVienXem)]
    public static Task<NhanVien> GetChiTietNhanVienAsync(int id, INhanVienTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    /// <summary>null khi tài khoản chưa liên kết hồ sơ (FR-CN-01) – không che thông tin của chính mình.</summary>
    [Authorize]
    public static Task<NhanVien?> GetHoSoCuaToiAsync(INhanVienTruyVanService s, CancellationToken ct)
        => s.HoSoCuaToiAsync(ct);

    [Authorize(Policy = DanhSachQuyen.NhanVienXem)]
    public static Task<IReadOnlyList<LichSuCongTacDto>> GetLichSuCongTacAsync(
        int nhanVienId, INhanVienTruyVanService s, CancellationToken ct)
        => s.LichSuCongTacAsync(nhanVienId, ct);

    /// <summary>Hết hạn trong N ngày tới (mặc định tham số) + đã hết hạn – NV đang làm, theo phạm vi (FR-NV-11).</summary>
    [Authorize(Policy = DanhSachQuyen.NhanVienXem)]
    public static Task<IReadOnlyList<ChungChiCanhBaoDto>> GetChungChiSapHetHanAsync(
        int? soNgay, IChungChiService s, CancellationToken ct)
        => s.SapHetHanAsync(soNgay, ct);

    /// <summary>
    /// Xuất Excel danh sách đang lọc (FR-NV-02) – link tải một lần, hết hạn sau 10 phút. Bộ lọc tường minh
    /// (cùng nghĩa bộ lọc màn hình) thay cho <c>where</c> vì trường trả về tệp không gắn được middleware lọc.
    /// </summary>
    [Authorize(Policy = DanhSachQuyen.NhanVienXem)]
    public static Task<TepXuatDto> GetXuatDanhSachNhanVienAsync(
        string? timKiem, int? boPhanId, IReadOnlyList<TrangThaiNhanVien>? trangThai, NhomLaoDong? nhomLaoDong,
        int? chucDanhId, LoaiHinhLamViec? loaiHinhLamViec, IXuatNhanVienService s, CancellationToken ct,
        bool gomBoPhanCon = true)
        => s.XuatAsync(new BoLocXuatNhanVien(
            timKiem, boPhanId, gomBoPhanCon, trangThai, nhomLaoDong, chucDanhId, loaiHinhLamViec), ct);
}
