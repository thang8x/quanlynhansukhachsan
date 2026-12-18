namespace HotelHR.Domain.Common;

/// <summary>
/// Máy trạng thái khai báo bằng bảng chuyển (D10): (trạng thái hiện tại, hành động) → trạng thái mới.
/// Mỗi nghiệp vụ (phiếu nhu cầu, hồ sơ tuyển dụng, quyết định…) khai báo một instance tĩnh và có unit test riêng.
/// </summary>
public sealed class MayTrangThai<TTrangThai, THanhDong>
    where TTrangThai : struct, Enum
    where THanhDong : struct, Enum
{
    private readonly Dictionary<(TTrangThai Tu, THanhDong HanhDong), TTrangThai> _bangChuyen = [];

    public MayTrangThai(IEnumerable<(TTrangThai Tu, THanhDong HanhDong, TTrangThai Den)> dsChuyen)
    {
        foreach (var (tu, hanhDong, den) in dsChuyen)
        {
            if (!_bangChuyen.TryAdd((tu, hanhDong), den))
                throw new ArgumentException($"Khai báo trùng chuyển trạng thái ({tu}, {hanhDong}).", nameof(dsChuyen));
        }
    }

    /// <summary>Toàn bộ bảng chuyển (phục vụ test / tài liệu).</summary>
    public IEnumerable<(TTrangThai Tu, THanhDong HanhDong, TTrangThai Den)> BangChuyen =>
        _bangChuyen.Select(kv => (kv.Key.Tu, kv.Key.HanhDong, kv.Value));

    public bool CoTheThucHien(TTrangThai hienTai, THanhDong hanhDong) => _bangChuyen.ContainsKey((hienTai, hanhDong));

    public bool ThuChuyen(TTrangThai hienTai, THanhDong hanhDong, out TTrangThai trangThaiMoi) =>
        _bangChuyen.TryGetValue((hienTai, hanhDong), out trangThaiMoi);

    /// <summary>Các hành động thực hiện được ở trạng thái hiện tại (FE dùng để bật/tắt nút).</summary>
    public IReadOnlyList<THanhDong> HanhDongHopLe(TTrangThai hienTai) =>
        [.. _bangChuyen.Keys.Where(k => EqualityComparer<TTrangThai>.Default.Equals(k.Tu, hienTai)).Select(k => k.HanhDong)];
}
