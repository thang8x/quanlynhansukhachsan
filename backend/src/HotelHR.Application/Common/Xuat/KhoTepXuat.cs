using System.Collections.Concurrent;
using HotelHR.Application.Common.Tep;

namespace HotelHR.Application.Common.Xuat;

/// <summary>Link tải tệp xuất (04 §5 <c>TepXuat</c>): đường dẫn tương đối, tên tệp, thời điểm hết hạn (UTC).</summary>
public sealed record TepXuatDto(string DuongDanTai, string TenFile, DateTime HetHanLuc);

/// <summary>
/// Giữ tệp xuất trong bộ nhớ (singleton) để tải qua <c>GET /tep/xuat/{id}</c>: <b>một lần</b>, chỉ người đã tạo,
/// hết hạn sau <see cref="ThoiHan"/>. Tệp nhỏ (danh sách vài trăm dòng) nên không ghi đĩa.
/// </summary>
public sealed class KhoTepXuat(TimeProvider time)
{
    public const string MaLoai = "xuat";
    public static readonly TimeSpan ThoiHan = TimeSpan.FromMinutes(10);

    private sealed record Muc(int NguoiDungId, string TenFile, string KieuNoiDung, byte[] NoiDung, DateTime HetHanLuc);

    private readonly ConcurrentDictionary<int, Muc> _kho = new();
    // Id bắt đầu ngẫu nhiên, tăng dần – kết hợp kiểm tra chủ sở hữu nên không dò được tệp người khác.
    private int _idCuoi = Random.Shared.Next(1_000_000, 100_000_000);

    public TepXuatDto Luu(int nguoiDungId, string tenFile, string kieuNoiDung, byte[] noiDung)
    {
        var now = time.GetUtcNow().UtcDateTime;
        foreach (var (id, m) in _kho)
            if (m.HetHanLuc <= now) _kho.TryRemove(id, out _);

        var idMoi = Interlocked.Increment(ref _idCuoi);
        var hetHan = now + ThoiHan;
        _kho[idMoi] = new Muc(nguoiDungId, tenFile, kieuNoiDung, noiDung, hetHan);
        return new TepXuatDto(DuongDanTep.Tep(MaLoai, idMoi), tenFile, hetHan);
    }

    /// <summary>Lấy và xóa khỏi kho; null nếu không có / hết hạn / không phải người tạo.</summary>
    public ThongTinTep? LayMotLan(int id, int nguoiDungId)
    {
        if (!_kho.TryGetValue(id, out var m) || m.NguoiDungId != nguoiDungId) return null;
        if (!_kho.TryRemove(id, out m) || m.HetHanLuc <= time.GetUtcNow().UtcDateTime) return null;
        return new ThongTinTep(string.Empty, m.TenFile, m.KieuNoiDung, m.NoiDung);
    }
}

/// <summary>Nguồn tệp cho endpoint tải – loại <c>xuat</c>.</summary>
public sealed class NguonTepXuat(KhoTepXuat kho, ICurrentUser user) : INguonTep
{
    public string Loai => KhoTepXuat.MaLoai;

    public Task<ThongTinTep?> LayAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(user.Id is int nguoiDung ? kho.LayMotLan(id, nguoiDung) : null);
}
