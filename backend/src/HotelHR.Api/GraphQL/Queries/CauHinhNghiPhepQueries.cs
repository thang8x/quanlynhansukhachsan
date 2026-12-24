using HotChocolate.Authorization;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Cấu hình nghỉ phép – đợt 4A (module-4/04 §2).</summary>
[QueryType]
public static class CauHinhNghiPhepQueries
{
    /// <summary>Mặc định chỉ loại đang dùng (ô chọn khi gửi đơn); baoGomNgung = true cho trang cấu hình.</summary>
    [Authorize]
    public static Task<IReadOnlyList<LoaiNghiPhepDto>> GetDanhSachLoaiNghiAsync(
        ILoaiNghiPhepService s, CancellationToken ct, bool baoGomNgung = false)
        => s.DanhSachAsync(baoGomNgung, ct);

    [Authorize]
    public static Task<IReadOnlyList<NgayLeDto>> GetDanhSachNgayLeAsync(int nam, INgayLeService s, CancellationToken ct)
        => s.DanhSachAsync(nam, ct);

    /// <summary>Định mức phép năm cơ bản theo chức danh (tab Định mức).</summary>
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    public static Task<IReadOnlyList<DinhMucPhepDto>> GetDanhSachDinhMucPhepAsync(
        IDinhMucPhepService s, CancellationToken ct)
        => s.DanhSachAsync(ct);

    /// <summary>Lưới NV Xoay ca × ngày (≤ 62 ngày), lọc theo phạm vi <c>DON.DUYET</c>.</summary>
    [Authorize(Policy = DanhSachQuyen.DonDuyet)]
    public static Task<IReadOnlyList<NgayNghiTuanNhanVienDto>> GetLichNghiTuanNhanVienAsync(
        int? boPhanId, DateOnly tuNgay, DateOnly denNgay, INgayNghiTuanService s, CancellationToken ct)
        => s.LichAsync(boPhanId, tuNgay, denNgay, ct);
}
