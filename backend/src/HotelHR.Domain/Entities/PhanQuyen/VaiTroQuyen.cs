using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Domain.Entities;

/// <summary>Ma trận phân quyền: vai trò được cấp quyền nào, trong phạm vi dữ liệu nào. Mọi thay đổi ghi AuditLog.</summary>
public class VaiTroQuyen : BaseEntity
{
    /// <summary>FK tới bảng VaiTro (cấu hình ở Infrastructure).</summary>
    public int VaiTroId { get; set; }

    public int QuyenId { get; set; }
    public Quyen Quyen { get; set; } = null!;

    /// <summary>Với quyền không có phạm vi (<see cref="Quyen.CoPhamVi"/> = false) luôn là ToanKhachSan.</summary>
    public PhamViDuLieu PhamVi { get; set; } = PhamViDuLieu.ToanKhachSan;
}
