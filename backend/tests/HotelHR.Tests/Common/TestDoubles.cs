using HotelHR.Application.Common;

namespace HotelHR.Tests.Common;

public sealed class FakeCurrentUser : ICurrentUser
{
    public int? Id { get; set; }
    public string? TenDangNhap { get; set; }
    public List<string> DsVaiTro { get; } = [];
    public IReadOnlyList<string> VaiTro => DsVaiTro;
    public bool CoVaiTro(string vaiTro) => DsVaiTro.Contains(vaiTro);
}

/// <summary>TimeProvider điều khiển được để test hết hạn token.</summary>
public sealed class FakeTimeProvider(DateTimeOffset start) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = start;
    public override DateTimeOffset GetUtcNow() => Now;
    public void Advance(TimeSpan by) => Now += by;
}
