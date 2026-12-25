using HotChocolate.Authorization;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.NghiPhep.KyPhep;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Số dư nghỉ & kỳ phép năm – đợt 4B (module-4/04 §2).</summary>
[QueryType]
public static class SoDuNghiQueries
{
    /// <summary>Số dư của chính người dùng (năm mặc định = năm nay).</summary>
    [Authorize]
    public static Task<SoDuNghiDto> GetSoDuNghiCuaToiAsync(int? nam, ISoDuNghiTruyVanService s, CancellationToken ct)
        => s.CuaToiAsync(nam, ct);

    [Authorize(Policy = DanhSachQuyen.DonXem)]
    public static Task<SoDuNghiDto> GetSoDuNghiNhanVienAsync(
        int nhanVienId, int? nam, ISoDuNghiTruyVanService s, CancellationToken ct)
        => s.CuaNhanVienAsync(nhanVienId, nam, ct);

    [Authorize(Policy = DanhSachQuyen.DonXem)]
    [UsePaging(ConnectionName = "SoDuNghi", IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]
    public static async Task<IQueryable<SoDuNghiDto>> GetDanhSachSoDuNghiAsync(
        int nam, int? boPhanId, string? timKiem, bool? sapMatTon, bool? nghiBuSapHetHan,
        ISoDuNghiTruyVanService s, CancellationToken ct)
        => (await s.DanhSachAsync(new BoLocSoDuNghi(nam, boPhanId, timKiem, sapMatTon, nghiBuSapHetHan), ct)).AsQueryable();

    /// <summary>Sổ bút toán của NV, mới nhất trước (phạm vi DON.XEM: cá nhân / bộ phận / toàn KS).</summary>
    [Authorize(Policy = DanhSachQuyen.DonXem)]
    [UsePaging(ConnectionName = "ButToanNghi", IncludeTotalCount = true, DefaultPageSize = 25, MaxPageSize = 100)]
    public static Task<IQueryable<ButToanNghiDto>> GetSoButToanNghiAsync(
        int nhanVienId, LoaiQuyNghi? loaiQuy, int? namPhep, ISoDuNghiTruyVanService s, CancellationToken ct)
        => s.SoButToanAsync(nhanVienId, loaiQuy, namPhep, ct);

    /// <summary>Tệp mẫu .xlsx nhập số dư đầu kỳ.</summary>
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    public static TepXuatDto GetMauNhapSoDuDauKy(IDieuChinhSoDuService s) => s.TaoMauNhap();

    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    public static Task<IReadOnlyList<KyPhepNamDto>> GetDanhSachKyPhepNamAsync(IKyPhepNamService s, CancellationToken ct)
        => s.DanhSachAsync(ct);

    /// <summary>Kỳ lương đang mở để chọn nơi nhận quy đổi phép tồn.</summary>
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    public static Task<IReadOnlyList<KyLuongTomTatDto>> GetDanhSachKyLuongMoAsync(IKyPhepNamService s, CancellationToken ct)
        => s.DanhSachKyLuongMoAsync(ct);

    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    public static Task<XemTruocChotKyPhepDto> GetXemTruocChotKyPhepAsync(
        int nam, BuocChotKyPhep buoc, int? boPhanId, string? timKiem, bool? chiGiaHanRieng,
        IKyPhepNamService s, CancellationToken ct)
        => s.XemTruocAsync(new BoLocChotKyPhep(nam, buoc, boPhanId, timKiem, chiGiaHanRieng), ct);

    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    public static Task<TepXuatDto> GetXuatXemTruocChotKyPhepAsync(
        int nam, BuocChotKyPhep buoc, IKyPhepNamService s, CancellationToken ct)
        => s.XuatXemTruocAsync(nam, buoc, ct);
}
