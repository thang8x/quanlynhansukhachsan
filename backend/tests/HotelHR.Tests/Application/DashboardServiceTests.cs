using HotelHR.Application.Services.Dashboard;
using HotelHR.Domain.Enums;
using Microsoft.Extensions.Options;

namespace HotelHR.Tests.Application;

public class DashboardServiceTests
{
    private readonly DashboardService _svc = new(Options.Create(new DashboardOptions { SoNgayCanhBaoHetHan = 45 }));

    [Fact]
    public async Task Pham_vi_ca_nhan_an_KPI_hien_the_ca_nhan_va_don_cua_toi()
    {
        var tq = _svc.TaoTongQuan(5, ["NhanVien"]);

        Assert.Equal(PhamViDuLieu.CaNhan, tq.PhamVi);
        Assert.Null(await _svc.LayKpiNhanSuAsync(tq));
        Assert.NotNull(await _svc.LayTheCaNhanAsync(tq));
        Assert.Equal(CheDoHangCho.DonCuaToi, (await _svc.LayHangChoDuyetAsync(tq)).CheDo);
    }

    [Fact]
    public async Task Quan_ly_thay_KPI_hang_cho_can_duyet_va_so_ngay_canh_bao_tu_cau_hinh()
    {
        var tq = _svc.TaoTongQuan(2, ["TruongBoPhan"]);

        Assert.Equal(PhamViDuLieu.BoPhan, tq.PhamVi);
        Assert.NotNull(await _svc.LayKpiNhanSuAsync(tq));
        Assert.Null(await _svc.LayTheCaNhanAsync(tq));
        Assert.Equal(CheDoHangCho.CanToiDuyet, (await _svc.LayHangChoDuyetAsync(tq)).CheDo);
        Assert.Equal(45, (await _svc.LayCanhBaoHopDongAsync(tq)).SoNgayCanhBao);
    }

    [Fact]
    public async Task M1_moi_khoi_o_trang_thai_chua_trien_khai()
    {
        var tq = _svc.TaoTongQuan(1, ["Admin"]);
        Assert.False((await _svc.LayKpiNhanSuAsync(tq))!.DaTrienKhai);
        Assert.False((await _svc.LayCanhBaoHopDongAsync(tq)).DaTrienKhai);
        Assert.False((await _svc.LayHangChoDuyetAsync(tq)).DaTrienKhai);
    }
}
