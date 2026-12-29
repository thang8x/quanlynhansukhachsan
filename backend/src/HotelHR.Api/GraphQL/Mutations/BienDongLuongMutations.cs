using HotChocolate.Authorization;
using HotelHR.Application.Services.Luong;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Biến động lương, quỹ SVC, hệ số hiệu quả – đợt 6A (module-6/04 §3.2). Quyền <c>BANG_LUONG.TINH</c>.</summary>
[MutationType]
public static class BienDongLuongMutations
{
    /// <summary><paramref name="id"/> null = thêm; sửa bắt buộc <paramref name="rowVersion"/>.</summary>
    [Authorize(Policy = DanhSachQuyen.BangLuongTinh)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<BienDongLuongDto> NhapBienDongLuongAsync(int? id, int kyLuongId, int nhanVienId, int khoanLuongId,
        decimal soTien, int? kyGocId, string? ghiChu, string? rowVersion, IBienDongLuongService s, CancellationToken ct)
        => s.NhapAsync(new NhapBienDongLenh(id, kyLuongId, nhanVienId, khoanLuongId, soTien, kyGocId, ghiChu, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.BangLuongTinh)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<int> XoaBienDongLuongAsync(int id, string rowVersion, IBienDongLuongService s, CancellationToken ct)
        => s.XoaAsync(id, rowVersion, ct);

    /// <summary>Import Excel – tất cả hoặc không; <paramref name="kiemTraTruoc"/> = chỉ kiểm tra.</summary>
    [Authorize(Policy = DanhSachQuyen.BangLuongTinh)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<KetQuaImportBienDongDto> ImportBienDongLuongAsync(int kyLuongId, IFile tep, bool kiemTraTruoc,
        IImportBienDongLuongService s, CancellationToken ct)
    {
        await using var noiDung = tep.OpenReadStream();
        return await s.ImportAsync(kyLuongId, new TepBienDong(tep.Name, tep.Length ?? 0, noiDung), kiemTraTruoc, ct);
    }

    [Authorize(Policy = DanhSachQuyen.BangLuongTinh)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KyLuongLuongTomTatDto> CapNhatQuyServiceChargeAsync(int kyLuongId, decimal soTien, string rowVersion,
        IKyLuongLuongService s, CancellationToken ct) => s.CapNhatQuySVCAsync(kyLuongId, soTien, rowVersion, ct);

    /// <summary>Upsert hệ số của tối đa 500 NV; trả số dòng thay đổi.</summary>
    [Authorize(Policy = DanhSachQuyen.BangLuongTinh)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<int> CapNhatHeSoHieuQuaAsync(int kyLuongId, IReadOnlyList<HeSoHieuQuaLenh> dong,
        IKyLuongLuongService s, CancellationToken ct) => s.CapNhatHeSoHieuQuaAsync(kyLuongId, dong, ct);
}
