namespace HotelHR.Domain.Common;

/// <summary>
/// Lớp cơ sở cho mọi entity nghiệp vụ: khóa int, audit, soft delete và RowVersion (optimistic concurrency).
/// </summary>
public abstract class BaseEntity : IAuditable, ISoftDelete
{
    public int Id { get; set; }

    public DateTime NgayTao { get; set; }
    public string? NguoiTao { get; set; }
    public DateTime? NgayCapNhat { get; set; }
    public string? NguoiCapNhat { get; set; }

    public bool DaXoa { get; set; }

    public byte[] RowVersion { get; set; } = [];
}
