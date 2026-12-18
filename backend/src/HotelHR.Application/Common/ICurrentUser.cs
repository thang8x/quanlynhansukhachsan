using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Common;

/// <summary>Người dùng của request hiện tại (null/rỗng khi chưa đăng nhập hoặc chạy nền).</summary>
public interface ICurrentUser
{
    int? Id { get; }
    string? TenDangNhap { get; }

    /// <summary>Hồ sơ nhân viên liên kết (claim <c>nhan_vien</c>, D12); null = chưa liên kết / tài khoản quản trị.</summary>
    int? NhanVienId { get; }
    IReadOnlyList<string> VaiTro { get; }
    bool CoVaiTro(string vaiTro);

    /// <summary>Quyền trong access token hiện tại (mỗi mã một dòng, phạm vi rộng nhất). Rỗng khi bắt buộc đổi mật khẩu.</summary>
    IReadOnlyList<QuyenCuaToi> Quyen { get; }

    /// <summary>Nhóm giao diện trong token; chưa đăng nhập ⇒ Nhân viên.</summary>
    NhomGiaoDien NhomGiaoDien { get; }

    /// <summary>Tài khoản phải đổi mật khẩu trước khi dùng nghiệp vụ (PRD §2.2).</summary>
    bool BatBuocDoiMatKhau { get; }

    /// <summary>Phạm vi của quyền; null = không có quyền.</summary>
    PhamViDuLieu? PhamVi(string maQuyen) => Quyen.FirstOrDefault(q => q.Ma == maQuyen)?.PhamVi;

    /// <summary>Có quyền với phạm vi tối thiểu <paramref name="toiThieu"/> (CaNhan &lt; BoPhan &lt; ToanKhachSan).</summary>
    bool CoQuyen(string maQuyen, PhamViDuLieu toiThieu = PhamViDuLieu.CaNhan) =>
        PhamVi(maQuyen) is { } phamVi && phamVi >= toiThieu;
}
