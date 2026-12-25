using HotChocolate.Authorization;
using HotelHR.Application.Services.NghiPhep.CapPhep;
using HotelHR.Application.Services.NghiPhep.KyPhep;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Số dư nghỉ & kỳ phép năm – đợt 4B (module-4/04 §3).</summary>
[MutationType]
public static class SoDuNghiMutations
{
    /// <summary>HR chạy tay bước 1–3 của job cho một NV / toàn KS; khóa nguồn ⇒ không cấp trùng.</summary>
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaCapPhepDto> CapPhepNamAsync(int nam, int? nhanVienId, ICapPhepService s, CancellationToken ct)
        => s.CapPhepAsync(nam, nhanVienId, ct);

    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<SoDuNghiDto> DieuChinhSoDuNghiAsync(
        int nhanVienId, LoaiQuyNghi loaiQuy, decimal soLuong, int? namPhep, DateOnly ngayHieuLuc, DateOnly? ngayHetHan,
        string lyDo, IDieuChinhSoDuService s, CancellationToken ct)
        => s.DieuChinhAsync(new DieuChinhSoDuLenh(nhanVienId, loaiQuy, soLuong, namPhep, ngayHieuLuc, ngayHetHan, lyDo), ct);

    /// <summary>Nhập .xlsx theo mẫu – tất cả hoặc không (E7024 kèm "dòng: mã lỗi").</summary>
    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<KetQuaNhapSoDuDto> NhapSoDuDauKyAsync(IFile tep, IDieuChinhSoDuService s, CancellationToken ct)
    {
        await using var noiDung = tep.OpenReadStream();
        return await s.NhapDauKyAsync(noiDung, ct);
    }

    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KyPhepNamDto> ChotNamPhepAsync(int nam, string rowVersion, IKyPhepNamService s, CancellationToken ct)
        => s.ChotNamAsync(nam, rowVersion, ct);

    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KyPhepNamDto> ChotTonPhepAsync(
        int nam, string rowVersion, int kyLuongId, IKyPhepNamService s, CancellationToken ct)
        => s.ChotTonAsync(nam, rowVersion, kyLuongId, ct);

    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KyPhepNamDto> MoLaiKyPhepAsync(
        int nam, string rowVersion, string lyDo, IKyPhepNamService s, CancellationToken ct)
        => s.MoLaiAsync(nam, rowVersion, lyDo, ct);

    [Authorize(Policy = DanhSachQuyen.PhepQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KyPhepNamDto> CapNhatHanTonKyPhepAsync(
        int nam, string rowVersion, DateOnly hanTon, IKyPhepNamService s, CancellationToken ct)
        => s.CapNhatHanTonAsync(nam, rowVersion, hanTon, ct);
}
