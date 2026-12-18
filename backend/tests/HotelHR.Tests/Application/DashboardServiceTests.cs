using HotelHR.Application.Services.Dashboard;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.Extensions.Options;

namespace HotelHR.Tests.Application;

public class DashboardServiceTests
{
    private readonly DashboardService _svc = new(Options.Create(new DashboardOptions { SoNgayCanhBaoHetHan = 45 }));

    private static FakeCurrentUser NguoiXem(NhomGiaoDien nhom, params (string Ma, PhamViDuLieu PhamVi)[] quyen)
    {
        var u = new FakeCurrentUser { Id = 7, NhomGiaoDien = nhom };
        u.DsQuyen.AddRange(quyen.Select(q => new QuyenCuaToi(q.Ma, q.PhamVi)));
        return u;
    }

    [Fact]
    public async Task Pham_vi_ca_nhan_an_KPI_hien_the_ca_nhan_va_don_cua_toi()
    {
        var tq = _svc.TaoTongQuan(NguoiXem(NhomGiaoDien.NhanVien,
            (DanhSachQuyen.DashboardXem, PhamViDuLieu.CaNhan), (DanhSachQuyen.DonTao, PhamViDuLieu.CaNhan)));

        Assert.Equal(PhamViDuLieu.CaNhan, tq.PhamVi);
        Assert.Equal(7, tq.NguoiDungId);
        Assert.Null(await _svc.LayKpiNhanSuAsync(tq));
        Assert.NotNull(await _svc.LayTheCaNhanAsync(tq));
        Assert.Equal(CheDoHangCho.DonCuaToi, (await _svc.LayHangChoDuyetAsync(tq))!.CheDo);
    }

    [Fact]
    public async Task Quan_ly_thay_KPI_hang_cho_can_duyet_va_so_ngay_canh_bao_tu_cau_hinh()
    {
        var tq = _svc.TaoTongQuan(NguoiXem(NhomGiaoDien.QuanLy,
            (DanhSachQuyen.DashboardXem, PhamViDuLieu.BoPhan), (DanhSachQuyen.DonDuyet, PhamViDuLieu.BoPhan),
            (DanhSachQuyen.DonTao, PhamViDuLieu.BoPhan)));

        Assert.Equal(PhamViDuLieu.BoPhan, tq.PhamVi);
        Assert.Equal(NhomGiaoDien.QuanLy, tq.NhomGiaoDien);
        Assert.NotNull(await _svc.LayKpiNhanSuAsync(tq));
        Assert.Null(await _svc.LayTheCaNhanAsync(tq));
        Assert.Equal(CheDoHangCho.CanToiDuyet, (await _svc.LayHangChoDuyetAsync(tq))!.CheDo);
        Assert.Equal(45, (await _svc.LayCanhBaoHopDongAsync(tq)).SoNgayCanhBao);
    }

    [Fact]
    public async Task Pham_vi_va_nhom_lay_tu_quyen_khong_phu_thuoc_ten_vai_tro()
    {
        // Vai trò tùy biến: không có tên vai trò hệ thống nào nhưng DASHBOARD.XEM toàn KS.
        var tq = _svc.TaoTongQuan(NguoiXem(NhomGiaoDien.QuanTri, (DanhSachQuyen.DashboardXem, PhamViDuLieu.ToanKhachSan)));

        Assert.Equal(PhamViDuLieu.ToanKhachSan, tq.PhamVi);
        Assert.Equal(NhomGiaoDien.QuanTri, tq.NhomGiaoDien);
        Assert.Null(await _svc.LayHangChoDuyetAsync(tq)); // không có quyền duyệt/tạo đơn ⇒ ẩn khối
    }

    [Theory]
    [InlineData(DanhSachQuyen.DonDuyet)]
    [InlineData(DanhSachQuyen.DonDuyetCap2)]
    [InlineData(DanhSachQuyen.BangCongXacNhan)]
    [InlineData(DanhSachQuyen.BangCongChot)]
    [InlineData(DanhSachQuyen.BangLuongDuyet)]
    [InlineData(DanhSachQuyen.QuyetDinhKy)]
    public void Bat_ky_quyen_duyet_nao_cung_cho_che_do_can_toi_duyet(string maQuyen)
    {
        var u = NguoiXem(NhomGiaoDien.QuanLy, (maQuyen, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.DonTao, PhamViDuLieu.CaNhan));
        Assert.Equal(CheDoHangCho.CanToiDuyet, DashboardService.XacDinhCheDoHangCho(u));
    }

    [Fact]
    public void Khong_co_quyen_dashboard_thi_pham_vi_hep_nhat()
    {
        var tq = _svc.TaoTongQuan(NguoiXem(NhomGiaoDien.NhanVien));
        Assert.Equal(PhamViDuLieu.CaNhan, tq.PhamVi);
        Assert.Null(tq.CheDoHangCho);
    }

    [Fact]
    public async Task M1_moi_khoi_o_trang_thai_chua_trien_khai()
    {
        var tq = _svc.TaoTongQuan(NguoiXem(NhomGiaoDien.QuanTri,
            (DanhSachQuyen.DashboardXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.DonDuyet, PhamViDuLieu.ToanKhachSan)));
        Assert.False((await _svc.LayKpiNhanSuAsync(tq))!.DaTrienKhai);
        Assert.False((await _svc.LayCanhBaoHopDongAsync(tq)).DaTrienKhai);
        Assert.False((await _svc.LayHangChoDuyetAsync(tq))!.DaTrienKhai);
    }
}
