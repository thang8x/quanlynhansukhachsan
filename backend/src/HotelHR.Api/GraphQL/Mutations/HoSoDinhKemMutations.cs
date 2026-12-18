using HotChocolate.Authorization;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Chứng chỉ & tài liệu đính kèm hồ sơ (FR-NV-09, FR-NV-10). Phạm vi ghi kiểm ở service.</summary>
[MutationType]
public static class HoSoDinhKemMutations
{
    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<ChungChiDto> ThemChungChiAsync(
        int nhanVienId, LoaiChungChi loai, string ten, string? soHieu, string? noiCap, DateOnly ngayCap,
        DateOnly? ngayHetHan, IChungChiService s, CancellationToken ct)
        => s.ThemAsync(nhanVienId, new ChungChiLenh(loai, ten, soHieu, noiCap, ngayCap, ngayHetHan), ct);

    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<ChungChiDto> CapNhatChungChiAsync(
        int id, LoaiChungChi loai, string ten, string? soHieu, string? noiCap, DateOnly ngayCap, DateOnly? ngayHetHan,
        string rowVersion, IChungChiService s, CancellationToken ct)
        => s.CapNhatAsync(id, new ChungChiLenh(loai, ten, soHieu, noiCap, ngayCap, ngayHetHan), rowVersion, ct);

    /// <summary>Xóa mềm – trả Id.</summary>
    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<int> XoaChungChiAsync(int id, IChungChiService s, CancellationToken ct) => s.XoaAsync(id, ct);

    /// <summary>Đuôi & dung lượng theo tham số <c>TEP_DUOI_CHO_PHEP</c>, <c>TEP_DUNG_LUONG_MB</c> (BR-11).</summary>
    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<TaiLieuDto> TaiLenTaiLieuNhanVienAsync(
        int nhanVienId, LoaiTaiLieu loai, IFile tep, string? moTa, ITaiLieuService s, CancellationToken ct)
    {
        await using var noiDung = tep.OpenReadStream();
        return await s.TaiLenAsync(nhanVienId, loai, tep.Name, tep.Length ?? noiDung.Length, tep.ContentType, noiDung, moTa, ct);
    }

    /// <summary>Xóa mềm bản ghi – trả Id.</summary>
    [Authorize(Policy = DanhSachQuyen.NhanVienSua)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<int> XoaTaiLieuNhanVienAsync(int id, ITaiLieuService s, CancellationToken ct) => s.XoaAsync(id, ct);
}
