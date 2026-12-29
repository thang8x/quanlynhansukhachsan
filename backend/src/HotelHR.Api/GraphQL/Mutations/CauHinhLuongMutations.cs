using HotChocolate.Authorization;
using HotelHR.Application.Services.Luong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Cấu hình lương – đợt 6A (module-6/04 §3.1). Quyền <c>CAU_HINH.SUA_LUONG</c>.</summary>
[MutationType]
public static class CauHinhLuongMutations
{
    [Authorize(Policy = DanhSachQuyen.CauHinhSuaLuong)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KhoanLuongDto> TaoKhoanLuongAsync(string ma, LoaiKhoanLuong loai, string ten, bool chiuThue,
        bool tinhBaoHiem, int thuTuHienThi, IKhoanLuongService s, CancellationToken ct)
        => s.TaoAsync(ma, loai, new ThongTinKhoanLuongLenh(ten, chiuThue, tinhBaoHiem, thuTuHienThi), ct);

    [Authorize(Policy = DanhSachQuyen.CauHinhSuaLuong)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KhoanLuongDto> CapNhatKhoanLuongAsync(int id, string rowVersion, string ten, bool chiuThue,
        bool tinhBaoHiem, int thuTuHienThi, bool dangHoatDong, IKhoanLuongService s, CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, new ThongTinKhoanLuongLenh(ten, chiuThue, tinhBaoHiem, thuTuHienThi), dangHoatDong, ct);

    /// <summary>Ghi cả phiên bản biểu thuế tại <paramref name="ngayHieuLuc"/> (thêm mới hoặc thay toàn bộ bậc).</summary>
    [Authorize(Policy = DanhSachQuyen.CauHinhSuaLuong)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhienBanBieuThueDto> CapNhatBieuThueAsync(DateOnly ngayHieuLuc, IReadOnlyList<BacThueLenh> bac,
        IBieuThueService s, CancellationToken ct) => s.CapNhatAsync(ngayHieuLuc, bac, ct);

    [Authorize(Policy = DanhSachQuyen.CauHinhSuaLuong)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<ThamSoLuongDto> CapNhatThamSoLuongAsync(string ma, string giaTri, DateOnly ngayHieuLuc,
        IThamSoLuongService s, CancellationToken ct) => s.CapNhatAsync(ma, giaTri, ngayHieuLuc, ct);
}
