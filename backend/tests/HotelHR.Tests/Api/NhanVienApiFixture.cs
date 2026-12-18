using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Api;

/// <summary>
/// API thật + dữ liệu NV mẫu, liên kết tài khoản demo (đợt 2B): tbp.demo → TBP Tiền sảnh (FO),
/// nv.demo → lễ tân (FO-LT, con của FO), hr.demo → chuyên viên HCNS. kt/gm/moi chưa liên kết.
/// </summary>
public sealed class NhanVienApiFixture : IAsyncLifetime
{
    public const string CccdLeTan = "001095001234";
    public const string CccdBuong = "001095005678";
    public const string StkLeTan = "0123456789";

    public HotelHRApiFactory Factory { get; } = new();
    public int TruongFo { get; private set; }
    public int LeTan { get; private set; }
    public int Buong { get; private set; }
    public int NhanSu { get; private set; }

    public async Task InitializeAsync()
    {
        using var _ = Factory.CreateClient(); // khởi động host ⇒ seed tài khoản demo
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        TruongFo = (await NhanVienMau.ThemAsync(db, "FO", "LT-TC", "Trần Tiền Sảnh")).Id;
        LeTan = (await NhanVienMau.ThemAsync(db, "FO-LT", "LT-NV", "Nguyễn Thị Lễ Tân", nv =>
        {
            nv.SoCCCD = CccdLeTan;
            nv.SoTaiKhoan = StkLeTan;
            nv.MaSoThue = "8123456789";
            nv.SoDienThoai = "0911222333";
        })).Id;
        Buong = (await NhanVienMau.ThemAsync(db, "HK-BP", "HK-NVB", "Phạm Văn Buồng", nv => nv.SoCCCD = CccdBuong)).Id;
        NhanSu = (await NhanVienMau.ThemAsync(db, "HCNS", "HCNS-CV", "Lê Nhân Sự")).Id;

        await LienKetAsync(db, "tbp.demo", TruongFo);
        await LienKetAsync(db, "nv.demo", LeTan);
        await LienKetAsync(db, "hr.demo", NhanSu);
    }

    public Task DisposeAsync()
    {
        Factory.Dispose();
        return Task.CompletedTask;
    }

    private static async Task LienKetAsync(AppDbContext db, string tenDangNhap, int nhanVienId)
    {
        var user = await db.Users.SingleAsync(u => u.UserName == tenDangNhap);
        user.NhanVienId = nhanVienId;
        await db.SaveChangesAsync();
    }

    // ── Gọi GraphQL ──
    public async Task<JsonElement> GuiAsync(string query, string? token = null, object? variables = null)
    {
        var client = Factory.CreateClient();
        if (token is not null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await client.PostAsJsonAsync("/graphql", new { query, variables });
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    public async Task<string> DangNhapAsync(string ten)
    {
        var json = await GuiAsync($$"""
            mutation { dangNhap(input: { tenDangNhap: "{{ten}}", matKhau: "{{TaiKhoanDemo.MatKhau}}" }) { ketQua { accessToken } } }
            """);
        return json.GetProperty("data").GetProperty("dangNhap").GetProperty("ketQua").GetProperty("accessToken").GetString()!;
    }

    /// <summary>Mã lỗi đầu tiên ở <c>errors[].extensions.code</c> (lỗi quyền / lỗi nghiệp vụ trong query).</summary>
    public static string? MaLoi(JsonElement json) =>
        json.TryGetProperty("errors", out var e) ? e[0].GetProperty("extensions").GetProperty("code").GetString() : null;

    public static JsonElement Data(JsonElement json, string truong)
    {
        Assert.False(json.TryGetProperty("errors", out var errors), errors.ToString());
        return json.GetProperty("data").GetProperty(truong);
    }
}
