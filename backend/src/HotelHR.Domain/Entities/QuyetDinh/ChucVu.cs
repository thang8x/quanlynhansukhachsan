using HotelHR.Domain.Common;

namespace HotelHR.Domain.Entities;

/// <summary>Chức vụ quản lý (Trưởng bộ phận, Phó bộ phận, Trưởng ca…) – tách khỏi chức danh nghề (PRD §3.6).</summary>
public class ChucVu : BaseEntity
{
    public required string Ma { get; set; }
    public required string Ten { get; set; }
    /// <summary>Cấp quản lý: 1 = cao nhất.</summary>
    public int CapQuanLy { get; set; }

    /// <summary>Loại phụ cấp chức vụ/trách nhiệm gắn với chức vụ.</summary>
    public int? LoaiPhuCapId { get; set; }
    public LoaiPhuCap? LoaiPhuCap { get; set; }
    public decimal? MucPhuCapMacDinh { get; set; }

    /// <summary>Vai trò hệ thống gợi ý gán khi bổ nhiệm (FK tới VaiTro, cấu hình ở Infrastructure).</summary>
    public int? VaiTroGoiYId { get; set; }
    public bool DangHoatDong { get; set; } = true;
}
