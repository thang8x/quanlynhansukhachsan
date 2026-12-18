using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2B.1 – phạm vi dữ liệu (D3, BR-12, FR-PV-01…03): 3 phạm vi × có/không liên kết hồ sơ.</summary>
public class PhamViDuLieuTests
{
    private const string Xem = DanhSachQuyen.NhanVienXem;

    /// <summary>NV ở Tiền sảnh (FO), Lễ tân (FO-LT, con của FO), Buồng (HK-BP).</summary>
    private sealed record DuLieu(int TruongFo, int LeTan, int Buong);

    private static async Task<(SqliteTestHost Host, DuLieu Nv)> TaoAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        var truongFo = await NhanVienMau.ThemAsync(host, "FO", "LT-TC", "Trưởng Tiền Sảnh");
        var leTan = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Lê Thị Tân");
        var buong = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB", "Phạm Văn Buồng");
        return (host, new DuLieu(truongFo.Id, leTan.Id, buong.Id));
    }

    private static async Task<List<int>> DsIdAsync(SqliteTestHost host)
    {
        await using var scope = host.CreateScope();
        var phamVi = scope.ServiceProvider.GetRequiredService<IPhamViDuLieuService>();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await (await phamVi.LocTheoPhamViAsync(db.NhanVien, Xem)).Select(nv => nv.Id).OrderBy(x => x).ToListAsync();
    }

    [Fact]
    public async Task Toan_khach_san_thay_moi_nhan_vien()
    {
        var (host, nv) = await TaoAsync();
        await using var _ = host;
        host.CurrentUser.DangNhap(null, (Xem, PhamViDuLieu.ToanKhachSan));

        Assert.Equal([nv.TruongFo, nv.LeTan, nv.Buong], await DsIdAsync(host));
    }

    [Fact]
    public async Task Bo_phan_gom_bo_phan_con_khong_gom_bo_phan_khac()
    {
        var (host, nv) = await TaoAsync();
        await using var _ = host;
        host.CurrentUser.DangNhap(nv.TruongFo, (Xem, PhamViDuLieu.BoPhan));

        Assert.Equal([nv.TruongFo, nv.LeTan], await DsIdAsync(host));
    }

    [Fact]
    public async Task Bo_phan_con_khong_thay_bo_phan_cha()
    {
        var (host, nv) = await TaoAsync();
        await using var _ = host;
        host.CurrentUser.DangNhap(nv.LeTan, (Xem, PhamViDuLieu.BoPhan));

        Assert.Equal([nv.LeTan], await DsIdAsync(host));
    }

    [Fact]
    public async Task Ca_nhan_chi_thay_chinh_minh()
    {
        var (host, nv) = await TaoAsync();
        await using var _ = host;
        host.CurrentUser.DangNhap(nv.Buong, (Xem, PhamViDuLieu.CaNhan));

        Assert.Equal([nv.Buong], await DsIdAsync(host));
    }

    [Theory]
    [InlineData(PhamViDuLieu.BoPhan)]
    [InlineData(PhamViDuLieu.CaNhan)]
    public async Task Pham_vi_hep_chua_lien_ket_ho_so_thi_rong(PhamViDuLieu phamVi)
    {
        var (host, _) = await TaoAsync();
        await using var __ = host;
        host.CurrentUser.DangNhap(null, (Xem, phamVi));

        Assert.Empty(await DsIdAsync(host));
        await using var scope = host.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IPhamViDuLieuService>();
        Assert.True(svc.ChuaLienKetHoSo(Xem));
        Assert.Empty((await svc.LayBoPhanTrongPhamViAsync(Xem))!);
    }

    [Fact]
    public async Task Khong_co_quyen_thi_rong()
    {
        var (host, nv) = await TaoAsync();
        await using var _ = host;
        host.CurrentUser.DangNhap(nv.TruongFo, (DanhSachQuyen.DashboardXem, PhamViDuLieu.ToanKhachSan));

        Assert.Empty(await DsIdAsync(host));
    }

    [Fact]
    public async Task Ngoai_pham_vi_bao_khong_du_quyen()
    {
        var (host, nv) = await TaoAsync();
        await using var _ = host;
        host.CurrentUser.DangNhap(nv.TruongFo, (Xem, PhamViDuLieu.BoPhan));
        await using var scope = host.CreateScope();
        var svc = scope.ServiceProvider.GetRequiredService<IPhamViDuLieuService>();

        await svc.DamBaoTrongPhamViAsync(nv.LeTan, Xem);
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => svc.DamBaoTrongPhamViAsync(nv.Buong, Xem));
        Assert.Equal("KHONG_DU_QUYEN", loi.Ma);
        // Id không tồn tại cũng cùng mã lỗi – không lộ sự tồn tại (FR-PV-02).
        loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => svc.DamBaoTrongPhamViAsync(999_999, Xem));
        Assert.Equal("KHONG_DU_QUYEN", loi.Ma);
    }

    [Fact]
    public async Task Bo_phan_trong_pham_vi()
    {
        var (host, nv) = await TaoAsync();
        await using var _ = host;
        host.CurrentUser.DangNhap(nv.TruongFo, (Xem, PhamViDuLieu.BoPhan));
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var svc = scope.ServiceProvider.GetRequiredService<IPhamViDuLieuService>();

        var ds = await svc.LayBoPhanTrongPhamViAsync(Xem);
        var maFo = await db.BoPhan.Where(b => ds!.Contains(b.Id)).Select(b => b.Ma).OrderBy(m => m).ToListAsync();
        Assert.Equal(["FO", "FO-CON", "FO-LT", "FO-TD"], maFo);

        host.CurrentUser.DangNhap(null, (Xem, PhamViDuLieu.ToanKhachSan));
        await using var scope2 = host.CreateScope();
        Assert.Null(await scope2.ServiceProvider.GetRequiredService<IPhamViDuLieuService>().LayBoPhanTrongPhamViAsync(Xem));
    }
}
