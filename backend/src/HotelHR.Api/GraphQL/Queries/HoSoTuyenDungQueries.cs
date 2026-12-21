using HotChocolate.Authorization;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Hồ sơ ứng viên & phỏng vấn (FR-TD-05…07). Phạm vi TUYEN_DUNG.XEM theo bộ phận của phiếu.</summary>
[QueryType]
public static class HoSoTuyenDungQueries
{
    /// <summary>Ngày nộp mới nhất trước. Tìm theo mã hồ sơ, họ tên (không dấu), SĐT.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungXem)]
    [UsePaging(ConnectionName = "HoSoTuyenDung", IncludeTotalCount = true, DefaultPageSize = 50, MaxPageSize = 200)]
    public static Task<IQueryable<HoSoTuyenDungDto>> GetDanhSachHoSoTuyenDungAsync(
        int? phieuNhuCauId, IReadOnlyList<TrangThaiHoSoTuyenDung>? trangThai, string? timKiem,
        IHoSoTuyenDungTruyVanService s, CancellationToken ct)
        => s.DanhSachAsync(new BoLocHoSoTuyenDung(phieuNhuCauId, trangThai, timKiem), ct);

    /// <summary>Người có TUYEN_DUNG.XEM (trong phạm vi) hoặc người phỏng vấn được phân công.</summary>
    [Authorize]
    public static Task<HoSoTuyenDungDto> GetChiTietHoSoTuyenDungAsync(
        int id, IHoSoTuyenDungTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    /// <summary>BR-22 – FE gọi trước khi lưu để hiện cảnh báo; mutation vẫn kiểm tra lại.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    public static Task<KetQuaKiemTraTrungDto> GetKiemTraTrungUngVienAsync(
        string? soCCCD, string? soDienThoai, string? email, int? boQuaHoSoId, IKiemTraTrungUngVien s, CancellationToken ct)
        => s.KiemTraAsync(soCCCD, soDienThoai, email, boQuaHoSoId, ct);

    /// <summary>Lịch phỏng vấn của NV liên kết tài khoản (mặc định từ hôm nay).</summary>
    [Authorize]
    public static Task<IReadOnlyList<PhongVanDto>> GetLichPhongVanCuaToiAsync(
        DateOnly? tuNgay, DateOnly? denNgay, IPhongVanService s, CancellationToken ct)
        => s.LichCuaToiAsync(tuNgay, denNgay, ct);
}

[QueryType]
public static class DeNghiTuyenDungQueries
{
    /// <summary>Đề nghị chờ GM duyệt – khối "cần tôi xử lý".</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungDuyet)]
    public static Task<IReadOnlyList<DeNghiTuyenDungDto>> GetDeNghiTuyenDungChoDuyetAsync(
        IDeNghiTuyenDungService s, CancellationToken ct)
        => s.ChoDuyetAsync(ct);
}

[QueryType]
public static class BaoCaoTuyenDungQueries
{
    /// <summary>FR-TD-16: phiếu đang tuyển & số còn thiếu, phễu, thời gian tuyển TB, theo nguồn – theo phạm vi xem.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungXem)]
    public static Task<BaoCaoTuyenDungDto> GetBaoCaoTuyenDungAsync(
        DateOnly tuNgay, DateOnly denNgay, IBaoCaoTuyenDungService s, CancellationToken ct)
        => s.BaoCaoAsync(tuNgay, denNgay, ct);
}
