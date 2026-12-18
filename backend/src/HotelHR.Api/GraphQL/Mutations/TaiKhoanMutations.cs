using HotChocolate.Authorization;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Tài khoản (FR-TK-02…05) và vai trò / ma trận quyền (FR-TK-06/07). Quy tắc BR-17/18 kiểm ở service.</summary>
[MutationType]
public static class TaiKhoanMutations
{
    /// <summary>Mật khẩu tạm trả về MỘT lần; tài khoản phải đổi mật khẩu ở lần đăng nhập đầu.</summary>
    [Authorize(Policy = DanhSachQuyen.TaiKhoanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaMatKhauTamDto> TaoTaiKhoanAsync(
        string tenDangNhap, string? hoTen, string? email, int? nhanVienId, IReadOnlyList<int> vaiTroIds, string? ghiChu,
        ITaiKhoanService s, CancellationToken ct)
        => s.TaoAsync(new TaoTaiKhoanLenh(tenDangNhap, hoTen, email, nhanVienId, vaiTroIds, ghiChu), ct);

    [Authorize(Policy = DanhSachQuyen.TaiKhoanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<TaiKhoanDto> CapNhatTaiKhoanAsync(
        int id, string hoTen, string? email, int? nhanVienId, string? ghiChu, string rowVersion,
        ITaiKhoanService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatTaiKhoanLenh(id, hoTen, email, nhanVienId, ghiChu, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.TaiKhoanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<TaiKhoanDto> KhoaTaiKhoanAsync(int id, ITaiKhoanService s, CancellationToken ct) => s.KhoaAsync(id, ct);

    [Authorize(Policy = DanhSachQuyen.TaiKhoanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<TaiKhoanDto> MoKhoaTaiKhoanAsync(int id, ITaiKhoanService s, CancellationToken ct) => s.MoKhoaAsync(id, ct);

    [Authorize(Policy = DanhSachQuyen.TaiKhoanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaMatKhauTamDto> DatLaiMatKhauAsync(int id, ITaiKhoanService s, CancellationToken ct)
        => s.DatLaiMatKhauAsync(id, ct);

    /// <summary>Thay toàn bộ vai trò của tài khoản.</summary>
    [Authorize(Policy = DanhSachQuyen.TaiKhoanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<TaiKhoanDto> GanVaiTroAsync(int id, IReadOnlyList<int> vaiTroIds, ITaiKhoanService s, CancellationToken ct)
        => s.GanVaiTroAsync(id, vaiTroIds, ct);

    [Authorize(Policy = DanhSachQuyen.VaiTroQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<VaiTroChiTietDto> TaoVaiTroAsync(
        string ma, string tenHienThi, string? moTa, NhomGiaoDien nhomGiaoDien, IVaiTroService s, CancellationToken ct)
        => s.TaoAsync(new TaoVaiTroLenh(ma, tenHienThi, moTa, nhomGiaoDien), ct);

    [Authorize(Policy = DanhSachQuyen.VaiTroQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<VaiTroChiTietDto> CapNhatVaiTroAsync(
        int id, string tenHienThi, string? moTa, NhomGiaoDien nhomGiaoDien, string rowVersion,
        IVaiTroService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatVaiTroLenh(id, tenHienThi, moTa, nhomGiaoDien, rowVersion), ct);

    /// <summary>Trả Id vai trò đã xóa.</summary>
    [Authorize(Policy = DanhSachQuyen.VaiTroQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<int> XoaVaiTroAsync(int id, IVaiTroService s, CancellationToken ct) => s.XoaAsync(id, ct);

    /// <summary>Danh sách quyền ĐẦY ĐỦ sau khi sửa (service tính diff). Hiệu lực ở lần làm mới phiên kế tiếp (≤ 15 phút).</summary>
    [Authorize(Policy = DanhSachQuyen.VaiTroQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<IReadOnlyList<QuyenCuaVaiTroDto>> CapNhatQuyenVaiTroAsync(
        int vaiTroId, IReadOnlyList<QuyenVaiTroLenh> quyen, IVaiTroService s, CancellationToken ct)
        => s.CapNhatQuyenAsync(vaiTroId, quyen, ct);
}
