namespace HotelHR.Infrastructure.Data.Configurations;

/// <summary>Hằng số dùng chung cho cấu hình entity (filter của unique index).</summary>
internal static class CauHinhChung
{
    /// <summary>Unique index chỉ áp cho bản ghi chưa xóa mềm.</summary>
    public const string ChuaXoa = "[DaXoa] = 0";

    /// <summary>Unique index trên cột nullable: bỏ qua NULL và bản ghi đã xóa mềm.</summary>
    public static string KhacNullChuaXoa(string cot) => $"[{cot}] IS NOT NULL AND [DaXoa] = 0";
}
