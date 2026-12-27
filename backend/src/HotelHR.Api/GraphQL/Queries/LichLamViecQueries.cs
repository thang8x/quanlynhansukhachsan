using HotChocolate.Authorization;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Lịch làm việc – đợt 5B (module-5/04 §2.2). Phạm vi B / T lọc trong service.</summary>
[QueryType]
public static class LichLamViecQueries
{
    /// <summary>Lưới NV × ngày (≤ <c>LICH_SINH_TOI_DA_NGAY</c> ngày) kèm vi phạm ràng buộc và hàng định biên.</summary>
    [Authorize(Policy = DanhSachQuyen.LichXem)]
    public static Task<LuoiLichDto> GetLichLamViecBoPhanAsync(
        int boPhanId, DateOnly tuNgay, DateOnly denNgay, int? kipId, string? timKiem, ILichLamViecTruyVanService s,
        CancellationToken ct)
        => s.LuoiAsync(boPhanId, tuNgay, denNgay, kipId, timKiem, ct);

    /// <summary>Chạy thuật toán sinh lịch không ghi – số dòng thêm / cập nhật / bỏ qua, số vi phạm sau sinh.</summary>
    [Authorize(Policy = DanhSachQuyen.LichQuanLy)]
    public static Task<KetQuaSinhLichDto> GetXemTruocSinhLichAsync(SinhLichLenh input, ILichLamViecService s, CancellationToken ct)
        => s.XemTruocSinhAsync(input, ct);

    /// <summary>Phân ca tự động – chạy bộ giải, không ghi (API-TD-01, M5-AN-06).</summary>
    [Authorize(Policy = DanhSachQuyen.LichQuanLy)]
    public static Task<KetQuaPhanCaTuDongDto> GetXemTruocPhanCaTuDongAsync(int boPhanId, DateOnly tuNgay, DateOnly denNgay,
        IPhanCaTuDongService s, CancellationToken ct, bool dungKipLamNen = true, bool ghiDeNhapTuDong = true)
        => s.XemTruocAsync(new PhanCaTuDongLenh(boPhanId, tuNgay, denNgay, dungKipLamNen, ghiDeNhapTuDong), ct);

    /// <summary>Vi phạm hiện tại của bộ phận trong khoảng, có thể giả định thêm các ô thay đổi chưa lưu.</summary>
    [Authorize(Policy = DanhSachQuyen.LichXem)]
    public static Task<IReadOnlyList<ViPhamRangBuoc>> GetKiemTraRangBuocLichAsync(
        int boPhanId, DateOnly tuNgay, DateOnly denNgay, IReadOnlyList<OLichLenh>? thayDoi, ILichLamViecTruyVanService s,
        CancellationToken ct)
        => s.KiemTraRangBuocAsync(boPhanId, tuNgay, denNgay, thayDoi, ct);

    /// <summary>Lịch đã công bố của chính người dùng (rỗng nếu tài khoản chưa liên kết hồ sơ).</summary>
    [Authorize]
    public static Task<IReadOnlyList<OLichDto>> GetLichCuaToiAsync(
        DateOnly tuNgay, DateOnly denNgay, ILichLamViecTruyVanService s, CancellationToken ct)
        => s.LichCuaToiAsync(tuNgay, denNgay, ct);
}
