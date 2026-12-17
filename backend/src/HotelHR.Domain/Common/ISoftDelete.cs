namespace HotelHR.Domain.Common;

/// <summary>Entity không bị xóa cứng: thao tác xóa chỉ đánh dấu <see cref="DaXoa"/>.</summary>
public interface ISoftDelete
{
    bool DaXoa { get; set; }
}
