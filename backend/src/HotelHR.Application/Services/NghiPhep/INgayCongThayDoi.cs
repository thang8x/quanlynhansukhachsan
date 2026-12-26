namespace HotelHR.Application.Services.NghiPhep;

/// <summary>
/// Hook M4 → M5 (module-5/04 §7): service M4 gọi sau commit khi đơn nghỉ / phiếu OT / ngày lễ thay đổi để ngày công
/// được tính lại. Cài đặt ở M5 (<c>NgayCongThayDoi</c>); thiếu M5 thì đăng ký <see cref="KhongTinhNgayCong"/>.
/// </summary>
public interface INgayCongThayDoi
{
    Task DanhDauAsync(IReadOnlyCollection<int> nhanVienIds, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct);

    /// <summary>Ngày lễ thêm / sửa / xóa ⇒ mọi NV của ngày đó.</summary>
    Task DanhDauTatCaAsync(DateOnly ngay, CancellationToken ct);
}

/// <summary>Bản rỗng khi không có module chấm công.</summary>
public sealed class KhongTinhNgayCong : INgayCongThayDoi
{
    public Task DanhDauAsync(IReadOnlyCollection<int> nhanVienIds, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct) =>
        Task.CompletedTask;

    public Task DanhDauTatCaAsync(DateOnly ngay, CancellationToken ct) => Task.CompletedTask;
}
