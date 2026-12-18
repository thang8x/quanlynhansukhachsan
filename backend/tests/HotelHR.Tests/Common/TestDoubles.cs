using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Common;

public sealed class FakeCurrentUser : ICurrentUser
{
    public int? Id { get; set; }
    public string? TenDangNhap { get; set; }
    public int? NhanVienId { get; set; }
    public List<string> DsVaiTro { get; } = [];
    public IReadOnlyList<string> VaiTro => DsVaiTro;
    public bool CoVaiTro(string vaiTro) => DsVaiTro.Contains(vaiTro);

    public List<QuyenCuaToi> DsQuyen { get; } = [];
    public IReadOnlyList<QuyenCuaToi> Quyen => DsQuyen;
    public NhomGiaoDien NhomGiaoDien { get; set; } = NhomGiaoDien.NhanVien;
    public bool BatBuocDoiMatKhau { get; set; }
}

public sealed class FakeThongTinYeuCau : IThongTinYeuCau
{
    public const string IP = "10.0.0.7";
    public const string TrinhDuyet = "xunit-test-agent";
    public string? DiaChiIP => IP;
    public string? UserAgent => TrinhDuyet;
}

/// <summary>TimeProvider điều khiển được để test hết hạn token.</summary>
public sealed class FakeTimeProvider(DateTimeOffset start) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = start;
    public override DateTimeOffset GetUtcNow() => Now;
    public void Advance(TimeSpan by) => Now += by;
}
