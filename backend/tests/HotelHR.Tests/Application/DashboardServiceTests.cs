using HotelHR.Application.Services.Dashboard;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Application;

public class DashboardServiceTests
{
    [Fact]
    public async Task Pham_vi_ca_nhan_an_KPI_va_chua_trien_khai_the_ca_nhan_don_cua_toi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var user = NguoiXem(host, NhomGiaoDien.NhanVien,
            (DanhSachQuyen.DashboardXem, PhamViDuLieu.CaNhan), (DanhSachQuyen.DonTao, PhamViDuLieu.CaNhan));
        await using var scope = host.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IDashboardService>();
        var tongQuan = service.TaoTongQuan(user);

        Assert.Equal(PhamViDuLieu.CaNhan, tongQuan.PhamVi);
        Assert.Equal(7, tongQuan.NguoiDungId);
        Assert.Null(await service.LayKpiNhanSuAsync(tongQuan));
        Assert.False((await service.LayTheCaNhanAsync(tongQuan))!.DaTrienKhai);
        var hangCho = await service.LayHangChoDuyetAsync(tongQuan);
        Assert.Equal(CheDoHangCho.DonCuaToi, hangCho!.CheDo);
        Assert.False(hangCho.DaTrienKhai);
    }

    [Fact]
    public async Task Quan_ly_nhan_duoc_cac_khoi_du_lieu_da_trien_khai()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var user = NguoiXem(host, NhomGiaoDien.QuanLy,
            (DanhSachQuyen.DashboardXem, PhamViDuLieu.BoPhan), (DanhSachQuyen.DonDuyet, PhamViDuLieu.BoPhan));
        await using var scope = host.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IDashboardService>();
        var tongQuan = service.TaoTongQuan(user);

        Assert.True((await service.LayKpiNhanSuAsync(tongQuan))!.DaTrienKhai);
        Assert.True((await service.LayCanhBaoHopDongAsync(tongQuan)).DaTrienKhai);
        Assert.True((await service.LayHangChoDuyetAsync(tongQuan))!.DaTrienKhai); // 4C: hàng chờ đơn nghỉ
    }

    [Theory]
    [InlineData(DanhSachQuyen.DonDuyet)]
    [InlineData(DanhSachQuyen.DonDuyetCap2)]
    [InlineData(DanhSachQuyen.BangCongXacNhan)]
    [InlineData(DanhSachQuyen.BangCongChot)]
    [InlineData(DanhSachQuyen.BangLuongDuyet)]
    [InlineData(DanhSachQuyen.QuyetDinhKy)]
    [InlineData(DanhSachQuyen.TuyenDungQuanLy)]
    [InlineData(DanhSachQuyen.TuyenDungDuyet)]
    public void Bat_ky_quyen_duyet_nao_cung_cho_che_do_can_toi_duyet(string maQuyen)
    {
        var user = new FakeCurrentUser { Id = 7, NhomGiaoDien = NhomGiaoDien.QuanLy };
        user.DsQuyen.Add(new QuyenCuaToi(maQuyen, PhamViDuLieu.ToanKhachSan));
        user.DsQuyen.Add(new QuyenCuaToi(DanhSachQuyen.DonTao, PhamViDuLieu.CaNhan));

        Assert.Equal(CheDoHangCho.CanToiDuyet, DashboardService.XacDinhCheDoHangCho(user));
    }

    [Fact]
    public async Task Kpi_tinh_so_lieu_va_ty_le_nghi_viec_trong_pham_vi_bo_phan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var nhanVienCu = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Nhân viên nghỉ việc", nv =>
        {
            nv.NgayNghiViec = new DateOnly(2026, 12, 5);
            nv.TrangThai = TrangThaiNhanVien.DaNghiViec;
        });
        await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Nhân viên mới", nv =>
        {
            nv.NgayVaoLam = new DateOnly(2026, 12, 1);
            nv.TrangThai = TrangThaiNhanVien.ThuViec;
        });
        await NhanVienMau.ThemAsync(host, "BEP", "BEP-COM", "Ngoài phạm vi");
        var user = NguoiXem(host, NhomGiaoDien.QuanLy, (DanhSachQuyen.DashboardXem, PhamViDuLieu.BoPhan));
        user.NhanVienId = nhanVienCu.Id;

        await using var scope = host.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IDashboardService>();
        var kpi = await service.LayKpiNhanSuAsync(service.TaoTongQuan(user));

        Assert.NotNull(kpi);
        Assert.True(kpi.DaTrienKhai);
        Assert.Equal(2, kpi.TongNhanVienDangLam);
        Assert.Equal(1, kpi.NhanVienMoiTrongThang);
        Assert.Equal(1, kpi.NghiViecTrongThang);
        Assert.Equal(0.5m, kpi.TyLeNghiViec);
        Assert.Equal(1, kpi.DangThuViec);
        Assert.Equal(2, Assert.Single(kpi.TheoBoPhan).SoLuong);
        Assert.Equal(2, Assert.Single(kpi.TheoNhomLaoDong).SoLuong);
    }

    [Fact]
    public async Task Canh_bao_chung_chi_loc_theo_bo_phan_va_ho_tro_pham_vi_ca_nhan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var trongPhamVi = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var cungBoPhan = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Nhân viên cùng bộ phận");
        var ngoaiPhamVi = await NhanVienMau.ThemAsync(host, "BEP", "BEP-COM", "Nhân viên ngoài bộ phận");
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.ChungChi.AddRange(
                ChungChiCua(trongPhamVi.Id, "ATTP hết hạn", new DateOnly(2026, 12, 10)),
                ChungChiCua(cungBoPhan.Id, "ATTP sắp hết hạn", new DateOnly(2026, 12, 20)),
                ChungChiCua(ngoaiPhamVi.Id, "ATTP ngoài phạm vi", new DateOnly(2026, 12, 20)));
            await db.SaveChangesAsync();
        }

        var user = NguoiXem(host, NhomGiaoDien.QuanLy, (DanhSachQuyen.DashboardXem, PhamViDuLieu.BoPhan));
        user.NhanVienId = trongPhamVi.Id;
        await using (var scope = host.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IDashboardService>();
            var canhBao = await service.LayCanhBaoHopDongAsync(service.TaoTongQuan(user));
            Assert.True(canhBao.DaTrienKhai);
            Assert.Equal(2, canhBao.DanhSach.Count);
            Assert.Equal(MucDoCanhBao.DaHetHan, canhBao.DanhSach[0].MucDo);
            Assert.All(canhBao.DanhSach, x => Assert.NotEqual(ngoaiPhamVi.Id, x.NhanVienId));
        }

        user.DangNhap(trongPhamVi.Id, (DanhSachQuyen.DashboardXem, PhamViDuLieu.CaNhan));
        await using var caNhanScope = host.CreateScope();
        var caNhanService = caNhanScope.ServiceProvider.GetRequiredService<IDashboardService>();
        var canhBaoCaNhan = await caNhanService.LayCanhBaoHopDongAsync(caNhanService.TaoTongQuan(user));
        Assert.Equal(trongPhamVi.Id, Assert.Single(canhBaoCaNhan.DanhSach).NhanVienId);
    }

    [Fact]
    public async Task Hang_cho_chi_hien_cac_muc_co_quyen_xu_ly()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var nhanVien = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var nhanVienNgoaiPhamVi = await NhanVienMau.ThemAsync(host, "BEP", "BEP-COM");
        var hoSoId = 0;
        host.CurrentUser.DangNhap(nhanVien.Id,
            (DanhSachQuyen.DashboardXem, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.QuyetDinhXem, PhamViDuLieu.BoPhan),
            (DanhSachQuyen.QuyetDinhKy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.TuyenDungXem, PhamViDuLieu.BoPhan),
            (DanhSachQuyen.TuyenDungQuanLy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.TuyenDungDuyet, PhamViDuLieu.ToanKhachSan));

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.QuyetDinhNhanSu.Add(new QuyetDinhNhanSu
            {
                NhanVienId = nhanVien.Id,
                Loai = LoaiQuyetDinh.TiepNhan,
                NgayHieuLuc = new DateOnly(2026, 12, 17),
                TrangThai = TrangThaiQuyetDinh.Nhap,
                NgayTao = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc),
                NguoiTao = "hr.demo",
            });
            db.QuyetDinhNhanSu.Add(new QuyetDinhNhanSu
            {
                NhanVienId = nhanVienNgoaiPhamVi.Id,
                Loai = LoaiQuyetDinh.TiepNhan,
                NgayHieuLuc = new DateOnly(2026, 12, 17),
                TrangThai = TrangThaiQuyetDinh.Nhap,
            });
            await TuyenDungMau.ThemPhieuAsync(db, trangThai: TrangThaiPhieuNhuCau.ChoThamDinh);
            var phieuChoDuyet = await TuyenDungMau.ThemPhieuAsync(db, trangThai: TrangThaiPhieuNhuCau.ChoDuyet);
            var phieuDangTuyen = await TuyenDungMau.ThemPhieuAsync(db);
            var hoSo = await TuyenDungMau.ThemHoSoAsync(db, phieuDangTuyen.Id);
            hoSoId = hoSo.Id;
            var phieuNgoaiPhamVi = await TuyenDungMau.ThemPhieuAsync(
                db, "BEP", "BEP-COM", TrangThaiPhieuNhuCau.ChoDuyet);
            var hoSoNgoaiPhamVi = await TuyenDungMau.ThemHoSoAsync(db, phieuNgoaiPhamVi.Id);
            db.DeNghiTuyenDung.Add(new DeNghiTuyenDung
            {
                HoSoTuyenDungId = hoSo.Id,
                LanDeNghi = 1,
                BoPhanId = phieuChoDuyet.BoPhanId,
                ChucDanhId = phieuChoDuyet.ChucDanhId,
                LoaiHinhLamViec = LoaiHinhLamViec.ToanThoiGian,
                NhomLaoDong = NhomLaoDong.XoayCa,
                LuongThuViec = 10_000_000m,
                LuongChinhThuc = 12_000_000m,
                SoNgayThuViec = 60,
                NgayVaoLamDuKien = new DateOnly(2027, 1, 5),
                HanPhanHoi = new DateOnly(2026, 12, 20),
                CanDuyet = true,
                TrangThai = TrangThaiDeNghi.ChoDuyet,
            });
            db.DeNghiTuyenDung.Add(new DeNghiTuyenDung
            {
                HoSoTuyenDungId = hoSoNgoaiPhamVi.Id,
                LanDeNghi = 1,
                BoPhanId = phieuNgoaiPhamVi.BoPhanId,
                ChucDanhId = phieuNgoaiPhamVi.ChucDanhId,
                LoaiHinhLamViec = LoaiHinhLamViec.ToanThoiGian,
                NhomLaoDong = NhomLaoDong.XoayCa,
                LuongThuViec = 10_000_000m,
                LuongChinhThuc = 12_000_000m,
                SoNgayThuViec = 60,
                NgayVaoLamDuKien = new DateOnly(2027, 1, 5),
                HanPhanHoi = new DateOnly(2026, 12, 20),
                CanDuyet = true,
                TrangThai = TrangThaiDeNghi.ChoDuyet,
            });
            await db.SaveChangesAsync();
        }

        await using var serviceScope = host.CreateScope();
        var service = serviceScope.ServiceProvider.GetRequiredService<IDashboardService>();
        var hangCho = await service.LayHangChoDuyetAsync(service.TaoTongQuan(host.CurrentUser));

        Assert.NotNull(hangCho);
        Assert.True(hangCho.DaTrienKhai);
        Assert.Equal(4, hangCho.TongSo);
        Assert.Equal(4, hangCho.TheoLoai.Count);
        Assert.Equal(4, hangCho.DanhSach.Count);
        Assert.Contains(hangCho.DanhSach, x => x.Loai == LoaiYeuCauDuyet.QuyetDinhChoKy);
        Assert.Contains(hangCho.DanhSach, x => x.Loai == LoaiYeuCauDuyet.PhieuNhuCauChoThamDinh);
        Assert.Contains(hangCho.DanhSach, x => x.Loai == LoaiYeuCauDuyet.PhieuNhuCauChoDuyet);
        Assert.Contains(hangCho.DanhSach, x =>
            x.Loai == LoaiYeuCauDuyet.DeNghiTuyenDungChoDuyet && x.Id == hoSoId);
    }

    private static FakeCurrentUser NguoiXem(
        SqliteTestHost host, NhomGiaoDien nhom, params (string Ma, PhamViDuLieu PhamVi)[] quyen)
    {
        var user = host.CurrentUser;
        user.Id = 7;
        user.TenDangNhap = "test.user";
        user.NhomGiaoDien = nhom;
        user.DsQuyen.Clear();
        user.DsQuyen.AddRange(quyen.Select(x => new QuyenCuaToi(x.Ma, x.PhamVi)));
        return user;
    }

    private static ChungChi ChungChiCua(int nhanVienId, string ten, DateOnly ngayHetHan) => new()
    {
        NhanVienId = nhanVienId,
        Loai = LoaiChungChi.ATTP,
        Ten = ten,
        NgayCap = new DateOnly(2025, 1, 1),
        NgayHetHan = ngayHetHan,
    };
}
