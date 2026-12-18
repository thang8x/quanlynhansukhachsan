using HotChocolate.Authorization;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Application.Services.XacThuc;
using HotelHR.Application.Common;

namespace HotelHR.Api.GraphQL.Queries;

[QueryType]
public static class XacThucQueries
{
    /// <summary>
    /// Thông tin người dùng đang đăng nhập. Hồ sơ đọc từ DB; nhóm và quyền lấy từ access token hiện tại
    /// (đúng thứ BE đang cho phép – thay đổi ma trận hiển thị sau lần làm mới token kế tiếp).
    /// </summary>
    [Authorize]
    public static async Task<ThongTinNguoiDung?> GetToiAsync(ICurrentUser currentUser, IAuthService auth, CancellationToken ct)
        => currentUser.Id is int id
            ? await auth.LayNguoiDungAsync(id, new QuyenNguoiDung(currentUser.NhomGiaoDien, currentUser.Quyen), ct)
            : null;
}
