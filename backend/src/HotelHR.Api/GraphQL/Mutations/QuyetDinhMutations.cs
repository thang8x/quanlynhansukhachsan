using HotChocolate.Authorization;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Lập – ký – áp dụng – hủy QĐ (FR-QD-02…07). Quy tắc nghiệp vụ & máy trạng thái ở service.</summary>
[MutationType]
public static class QuyetDinhMutations
{
    /// <summary>
    /// Trường theo loại: tiếp nhận / điều chuyển ⇒ boPhanMoiId, chucDanhMoiId (capBacMoiId, nhomLaoDongMoi tùy chọn);
    /// bổ nhiệm / miễn nhiệm ⇒ chucVuId, boPhanChucVuId; thôi việc ⇒ lyDoNghiViecId (ngày nghỉ = ngayHieuLuc);
    /// khen thưởng / kỷ luật ⇒ noiDung, soTien. Thiếu ⇒ THIEU_THONG_TIN_QUYET_DINH.
    /// </summary>
    [Authorize(Policy = DanhSachQuyen.QuyetDinhQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<QuyetDinhDto> TaoQuyetDinhAsync(
        LoaiQuyetDinh loai, int nhanVienId, DateOnly ngayHieuLuc, DateOnly? ngayHetHieuLuc, string? soQuyetDinh,
        string? noiDung, int? boPhanMoiId, int? chucDanhMoiId, int? capBacMoiId, NhomLaoDong? nhomLaoDongMoi,
        int? chucVuId, int? boPhanChucVuId, bool? laKiemNhiem, int? lyDoNghiViecId, decimal? soTien,
        decimal? luongCoBanMoi, decimal? luongHieuQuaMoi, decimal? luongDongBaoHiemMoi, IReadOnlyList<PhuCapLenh>? phuCap,
        IQuyetDinhService s, CancellationToken ct)
        => s.TaoAsync(new TaoQuyetDinhLenh(loai, nhanVienId, new ThongTinQuyetDinhLenh(
            ngayHieuLuc, ngayHetHieuLuc, soQuyetDinh, noiDung, boPhanMoiId, chucDanhMoiId, capBacMoiId, nhomLaoDongMoi,
            chucVuId, boPhanChucVuId, laKiemNhiem ?? false, lyDoNghiViecId, soTien, luongCoBanMoi, luongHieuQuaMoi,
            luongDongBaoHiemMoi, phuCap)), ct);

    /// <summary>Chỉ khi nháp; loại và NV không đổi.</summary>
    [Authorize(Policy = DanhSachQuyen.QuyetDinhQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<QuyetDinhDto> CapNhatQuyetDinhAsync(
        int id, string rowVersion, DateOnly ngayHieuLuc, DateOnly? ngayHetHieuLuc, string? soQuyetDinh,
        string? noiDung, int? boPhanMoiId, int? chucDanhMoiId, int? capBacMoiId, NhomLaoDong? nhomLaoDongMoi,
        int? chucVuId, int? boPhanChucVuId, bool? laKiemNhiem, int? lyDoNghiViecId, decimal? soTien,
        decimal? luongCoBanMoi, decimal? luongHieuQuaMoi, decimal? luongDongBaoHiemMoi, IReadOnlyList<PhuCapLenh>? phuCap,
        IQuyetDinhService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatQuyetDinhLenh(id, rowVersion, new ThongTinQuyetDinhLenh(
            ngayHieuLuc, ngayHetHieuLuc, soQuyetDinh, noiDung, boPhanMoiId, chucDanhMoiId, capBacMoiId, nhomLaoDongMoi,
            chucVuId, boPhanChucVuId, laKiemNhiem ?? false, lyDoNghiViecId, soTien, luongCoBanMoi, luongHieuQuaMoi,
            luongDongBaoHiemMoi, phuCap)), ct);

    [Authorize(Policy = DanhSachQuyen.QuyetDinhKy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<QuyetDinhDto> KyQuyetDinhAsync(
        int id, string soQuyetDinh, DateOnly ngayKy, string nguoiKy, string chucVuNguoiKy, string rowVersion,
        IQuyetDinhService s, CancellationToken ct)
        => s.KyAsync(new KyQuyetDinhLenh(id, soQuyetDinh, ngayKy, nguoiKy, chucVuNguoiKy, rowVersion), ct);

    /// <summary>Đã ký và đến ngày hiệu lực – một transaction (02 §7.2).</summary>
    [Authorize(Policy = DanhSachQuyen.QuyetDinhQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<QuyetDinhDto> ApDungQuyetDinhAsync(
        int id, string rowVersion, IApDungQuyetDinhService s, CancellationToken ct)
        => s.ApDungAsync(id, rowVersion, ct);

    [Authorize(Policy = DanhSachQuyen.QuyetDinhQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<QuyetDinhDto> HuyQuyetDinhAsync(
        int id, string lyDo, string rowVersion, IQuyetDinhService s, CancellationToken ct)
        => s.HuyAsync(new HuyQuyetDinhLenh(id, lyDo, rowVersion), ct);

    /// <summary>Sinh QĐ điều chuyển nháp – NV chưa đổi cho tới khi áp dụng (D2).</summary>
    [Authorize(Policy = DanhSachQuyen.QuyetDinhQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<QuyetDinhDto> DieuChuyenNhanVienAsync(
        int nhanVienId, int boPhanMoiId, int chucDanhMoiId, int? capBacMoiId, NhomLaoDong? nhomLaoDongMoi,
        DateOnly ngayHieuLuc, string? soQuyetDinh, string? noiDung, IQuyetDinhService s, CancellationToken ct)
        => s.DieuChuyenAsync(new DieuChuyenNhanVienLenh(
            nhanVienId, boPhanMoiId, chucDanhMoiId, capBacMoiId, nhomLaoDongMoi, ngayHieuLuc, soQuyetDinh, noiDung), ct);

    /// <summary>Sinh QĐ thôi việc nháp (FR-QD-06) – kiểm tra BR-16 ngay khi tạo.</summary>
    [Authorize(Policy = DanhSachQuyen.QuyetDinhQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<QuyetDinhDto> ChoNghiViecAsync(
        int nhanVienId, DateOnly ngayNghiViec, int lyDoNghiViecId, string? ghiChu, string? soQuyetDinh,
        IQuyetDinhService s, CancellationToken ct)
        => s.ChoNghiViecAsync(new ChoNghiViecLenh(nhanVienId, ngayNghiViec, lyDoNghiViecId, ghiChu, soQuyetDinh), ct);

    /// <summary>Đuôi & dung lượng theo tham số tệp (BR-11); thay bản cũ nếu có.</summary>
    [Authorize(Policy = DanhSachQuyen.QuyetDinhQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<QuyetDinhDto> TaiLenBanScanQuyetDinhAsync(
        int id, IFile tep, IQuyetDinhService s, CancellationToken ct)
    {
        await using var noiDung = tep.OpenReadStream();
        return await s.TaiLenBanScanAsync(id, tep.Name, tep.Length ?? noiDung.Length, noiDung, ct);
    }
}
