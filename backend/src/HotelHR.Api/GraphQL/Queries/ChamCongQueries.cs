using HotChocolate.Authorization;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Chấm công – đợt 5C (module-5/04 §2.3). Phạm vi dữ liệu kiểm trong service.</summary>
[QueryType]
public static class ChamCongQueries
{
    /// <summary>Bảng chấm công một ngày: dòng ngày công, tổng theo trạng thái, NV có mặt ngày nghỉ (W8041).</summary>
    [Authorize(Policy = DanhSachQuyen.ChamCongXem)]
    public static Task<BangChamCongNgayDto> GetBangChamCongNgayAsync(DateOnly ngay, int? boPhanId,
        IReadOnlyList<TrangThaiNgayCong>? trangThai, string? timKiem, IChamCongTruyVanService s, CancellationToken ct)
        => s.BangNgayAsync(ngay, boPhanId, trangThai, timKiem, ct);

    /// <summary>null nếu không tồn tại hoặc ngoài phạm vi (NV xem được ngày công của chính mình).</summary>
    [Authorize]
    public static Task<NgayCongDto?> GetChiTietNgayCongAsync(int id, IChamCongTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    /// <summary>Công tháng của người dùng hiện tại.</summary>
    [Authorize]
    public static Task<CongThangCuaToiDto> GetCongCuaToiAsync(int nam, int thang, IChamCongTruyVanService s, CancellationToken ct)
        => s.CuaToiAsync(nam, thang, ct);

    [Authorize(Policy = DanhSachQuyen.ChamCongImport)]
    public static TepXuatDto GetTepMauImportChamCong(IImportChamCongService s) => s.TepMau();

    [Authorize(Policy = DanhSachQuyen.ChamCongXem)]
    public static Task<IReadOnlyList<LichSuImportDto>> GetDanhSachLichSuImportAsync(DateOnly tuNgay, DateOnly denNgay,
        IImportChamCongService s, CancellationToken ct)
        => s.DanhSachLichSuAsync(tuNgay, denNgay, ct);

    [Authorize(Policy = DanhSachQuyen.ChamCongXem)]
    public static Task<LichSuImportDto?> GetChiTietLichSuImportAsync(int id, IImportChamCongService s, CancellationToken ct)
        => s.ChiTietLichSuAsync(id, ct);

    /// <summary>null nếu không tồn tại hoặc người xem không phải người gửi / trong phạm vi <c>DON.XEM</c>.</summary>
    [Authorize]
    public static Task<DonGiaiTrinhDto?> GetChiTietDonGiaiTrinhAsync(int id, IGiaiTrinhTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    /// <summary>Gợi ý giờ OT thực tế từ ngày công / log (form xác nhận giờ OT).</summary>
    [Authorize(Policy = DanhSachQuyen.DonDuyet)]
    public static Task<GoiYGioOTDto> GetGoiYGioOTAsync(int phieuOTId, IGoiYGioOTService s, CancellationToken ct)
        => s.GoiYAsync(phieuOTId, ct);
}
