using HotChocolate.Authorization;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Danh mục ca, mẫu xoay vòng, kíp, định biên – đợt 5A (module-5/04 §3). Phạm vi B / T kiểm trong service.</summary>
[MutationType]
public static class CaLichMutations
{
    // ── Ca (FR-CA-01..03) ──
    /// <summary>Trả kèm <c>canhBao</c> W8001 khi số công quy đổi lệch giờ chuẩn.</summary>
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaCaDto> TaoCaAsync(
        string ma, string ten, int? boPhanId, bool laCaNghi, decimal soCongQuyDoi, IReadOnlyList<DoanGioLenh> doanGio,
        int phutNghiGiuaCa, bool nghiGiuaCaTinhCong, int dungSaiDiMuonPhut, int dungSaiVeSomPhut, string? mauHienThi,
        ICaService s, CancellationToken ct, bool laCaHanhChinh = false)
        => s.TaoAsync(ma, new ThongTinCaLenh(ten, boPhanId, laCaNghi, soCongQuyDoi, doanGio, phutNghiGiuaCa,
            nghiGiuaCaTinhCong, dungSaiDiMuonPhut, dungSaiVeSomPhut, mauHienThi, laCaHanhChinh), ct);

    /// <summary>Không đổi mã. Ca đang dùng ⇒ <c>canhBao</c> W8009.</summary>
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaCaDto> CapNhatCaAsync(
        int id, string rowVersion, string ten, int? boPhanId, bool laCaNghi, decimal soCongQuyDoi,
        IReadOnlyList<DoanGioLenh> doanGio, int phutNghiGiuaCa, bool nghiGiuaCaTinhCong, int dungSaiDiMuonPhut,
        int dungSaiVeSomPhut, string? mauHienThi, ICaService s, CancellationToken ct, bool laCaHanhChinh = false)
        => s.CapNhatAsync(id, rowVersion, new ThongTinCaLenh(ten, boPhanId, laCaNghi, soCongQuyDoi, doanGio,
            phutNghiGiuaCa, nghiGiuaCaTinhCong, dungSaiDiMuonPhut, dungSaiVeSomPhut, mauHienThi, laCaHanhChinh), ct);

    /// <summary>dangHoatDong = false ⇒ ngừng (E8009 nếu đang dùng); true ⇒ dùng lại.</summary>
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaCaDto> NgungCaAsync(
        int id, string rowVersion, bool dangHoatDong, ICaService s, CancellationToken ct)
        => s.DoiTrangThaiAsync(id, rowVersion, dangHoatDong, ct);

    // ── Mẫu xoay vòng (FR-MX-01) ──
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaMauXoayVongDto> TaoMauXoayVongAsync(
        string ma, string ten, int? boPhanId, int soNgayChuKy, IReadOnlyList<NgayMauLenh> chiTiet, string? moTa,
        IMauXoayVongService s, CancellationToken ct)
        => s.TaoAsync(ma, boPhanId, new ThongTinMauLenh(ten, soNgayChuKy, chiTiet, moTa), ct);

    /// <summary>Không đổi mã, bộ phận. Mẫu đang dùng ⇒ <c>canhBao</c> W8002.</summary>
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaMauXoayVongDto> CapNhatMauXoayVongAsync(
        int id, string rowVersion, string ten, int soNgayChuKy, IReadOnlyList<NgayMauLenh> chiTiet, string? moTa,
        IMauXoayVongService s, CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, new ThongTinMauLenh(ten, soNgayChuKy, chiTiet, moTa), ct);

    // ── Kíp (FR-MX-03/04) ──
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KipDto> TaoKipAsync(
        string ma, string ten, int boPhanId, int mauXoayVongId, DateOnly ngayBatDauChuKy, IKipService s, CancellationToken ct)
        => s.TaoAsync(ma, boPhanId, new ThongTinKipLenh(ten, mauXoayVongId, ngayBatDauChuKy), ct);

    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KipDto> CapNhatKipAsync(
        int id, string rowVersion, string ten, int mauXoayVongId, DateOnly ngayBatDauChuKy, IKipService s,
        CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, new ThongTinKipLenh(ten, mauXoayVongId, ngayBatDauChuKy), ct);

    /// <summary>Thay toàn bộ NV của kíp (E8007 kèm mã NV không hợp lệ).</summary>
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KipDto> GanKipNhanVienAsync(
        int kipId, IReadOnlyList<int> nhanVienIds, IKipService s, CancellationToken ct)
        => s.GanNhanVienAsync(kipId, nhanVienIds, ct);

    // ── Định biên (FR-DB-01) ──
    /// <summary>Thay toàn bộ định biên của bộ phận.</summary>
    [Authorize(Policy = DanhSachQuyen.CaQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<IReadOnlyList<DinhBienDto>> LuuDinhBienAsync(
        int boPhanId, IReadOnlyList<DongDinhBienLenh> dong, int? muaKinhDoanhId, IDinhBienService s, CancellationToken ct)
        => s.LuuAsync(boPhanId, dong, muaKinhDoanhId, ct);
}
