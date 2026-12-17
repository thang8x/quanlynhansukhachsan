using HotChocolate.Authorization;
using HotelHR.Application.Services.XacThuc;
using HotelHR.Application.Common;

namespace HotelHR.Api.GraphQL.Queries;

[QueryType]
public static class XacThucQueries
{
    /// <summary>Thông tin người dùng đang đăng nhập.</summary>
    [Authorize]
    public static async Task<ThongTinNguoiDung?> GetToiAsync(ICurrentUser currentUser, IAuthService auth, CancellationToken ct)
        => currentUser.Id is int id ? await auth.LayNguoiDungAsync(id, ct) : null;
}
