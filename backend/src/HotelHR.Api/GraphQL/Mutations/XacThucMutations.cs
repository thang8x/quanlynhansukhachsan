using HotChocolate.Authorization;
using HotelHR.Application.Services.XacThuc;
using HotelHR.Application.Common;

namespace HotelHR.Api.GraphQL.Mutations;

[MutationType]
public static class XacThucMutations
{
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaDangNhap> DangNhapAsync(string tenDangNhap, string matKhau, IAuthService auth, CancellationToken ct)
        => auth.DangNhapAsync(tenDangNhap, matKhau, ct);

    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaDangNhap> LamMoiTokenAsync(string refreshToken, IAuthService auth, CancellationToken ct)
        => auth.LamMoiTokenAsync(refreshToken, ct);

    /// <summary>
    /// Đổi mật khẩu của chính mình. Chỉ cần đã đăng nhập (kể cả token "bắt buộc đổi mật khẩu" không mang quyền).
    /// Thành công: mọi phiên khác bị thu hồi, trả cặp token mới.
    /// </summary>
    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaDangNhap> DoiMatKhauAsync(
        string matKhauCu, string matKhauMoi, ICurrentUser currentUser, IAuthService auth, CancellationToken ct)
        => auth.DoiMatKhauAsync(
            currentUser.Id ?? throw new LoiNghiepVuException("REFRESH_TOKEN_KHONG_HOP_LE", "Phiên đăng nhập không hợp lệ."),
            matKhauCu, matKhauMoi, ct);

    /// <summary>Thu hồi refresh token. ketQua = false nếu token không tồn tại/đã thu hồi.</summary>
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<bool> DangXuatAsync(string refreshToken, IAuthService auth, CancellationToken ct)
        => auth.DangXuatAsync(refreshToken, ct);
}
