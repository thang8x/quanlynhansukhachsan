using HotChocolate.Authorization;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Lịch làm việc – đợt 5B (module-5/04 §4). Phạm vi B / T kiểm trong service.</summary>
[MutationType]
public static class LichLamViecMutations
{
    /// <summary>Sinh lịch nháp theo mẫu của kíp (không chặn vì ⛔ – chặn khi công bố).</summary>
    [Authorize(Policy = DanhSachQuyen.LichQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaSinhLichDto> SinhLichTheoMauAsync(
        int boPhanId, IReadOnlyList<int>? kipIds, DateOnly tuNgay, DateOnly denNgay, bool ghiDeNhap, ILichLamViecService s,
        CancellationToken ct)
        => s.SinhTheoMauAsync(new SinhLichLenh(boPhanId, kipIds, tuNgay, denNgay, ghiDeNhap), ct);

    /// <summary>Phân ca tự động – chạy lại bộ giải và ghi bản nháp <c>TuDong</c> (API-TD-02); công bố vẫn qua <c>congBoLich</c>.</summary>
    [Authorize(Policy = DanhSachQuyen.LichQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaPhanCaTuDongDto> PhanCaTuDongAsync(int boPhanId, DateOnly tuNgay, DateOnly denNgay,
        IPhanCaTuDongService s, CancellationToken ct, bool dungKipLamNen = true, bool ghiDeNhapTuDong = true)
        => s.GhiAsync(new PhanCaTuDongLenh(boPhanId, tuNgay, denNgay, dungKipLamNen, ghiDeNhapTuDong), ct);

    /// <summary>Lịch hành chính cho NV nhóm BO (chỉ phạm vi toàn KS); trả số dòng đã sinh.</summary>
    [Authorize(Policy = DanhSachQuyen.LichQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<int> SinhLichHanhChinhAsync(
        DateOnly tuNgay, DateOnly denNgay, int? boPhanId, ILichHanhChinhService s, CancellationToken ct)
        => s.SinhAsync(tuNgay, denNgay, boPhanId, ct);

    /// <summary>Phân / xóa ca theo lô (≤ 500 ô); kết quả từng ô – ô ⛔ không lưu, không rollback cả lô.</summary>
    [Authorize(Policy = DanhSachQuyen.LichQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<IReadOnlyList<KetQuaOLichDto>> PhanCaNhanVienAsync(
        IReadOnlyList<OLichLenh> o, string? lyDo, ILichLamViecService s, CancellationToken ct)
        => s.PhanCaAsync(o, lyDo, ct);

    /// <summary>Công bố bản nháp; còn ⛔ ⇒ E8012; còn ⚠️ mà chưa xác nhận ⇒ LICH_CON_CANH_BAO (Q8001).</summary>
    [Authorize(Policy = DanhSachQuyen.LichQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaCongBoDto> CongBoLichAsync(
        int boPhanId, DateOnly tuNgay, DateOnly denNgay, ILichLamViecService s, CancellationToken ct,
        bool xacNhanCanhBao = false)
        => s.CongBoAsync(boPhanId, tuNgay, denNgay, xacNhanCanhBao, ct);
}
