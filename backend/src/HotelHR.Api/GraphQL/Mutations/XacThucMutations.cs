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

    /// <summary>Thu hồi refresh token. ketQua = false nếu token không tồn tại/đã thu hồi.</summary>
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<bool> DangXuatAsync(string refreshToken, IAuthService auth, CancellationToken ct)
        => auth.DangXuatAsync(refreshToken, ct);
}
