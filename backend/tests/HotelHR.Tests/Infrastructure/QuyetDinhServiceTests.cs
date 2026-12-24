using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.QuyetDinhMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2D.1 / B2D.4 – lập, sửa, ký, hủy, tiện ích, phạm vi đọc, chức vụ (FR-QD-01…03, 05, 06, 09; BR-14, 16, 20).</summary>
public class QuyetDinhServiceTests
{
    [Fact]
    public void May_trang_thai_quyet_dinh_dung_bang_chuyen()
    {
        var may = MayTrangThaiQuyetDinh.May;
        var hopLe = new HashSet<(TrangThaiQuyetDinh, HanhDongQuyetDinh)>
        {
            (TrangThaiQuyetDinh.Nhap, HanhDongQuyetDinh.CapNhat), (TrangThaiQuyetDinh.Nhap, HanhDongQuyetDinh.Ky),
            (TrangThaiQuyetDinh.Nhap, HanhDongQuyetDinh.Huy), (TrangThaiQuyetDinh.DaKy, HanhDongQuyetDinh.ApDung),
            (TrangThaiQuyetDinh.DaKy, HanhDongQuyetDinh.Huy),
        };
        foreach (var tt in Enum.GetValues<TrangThaiQuyetDinh>())
            foreach (var hd in Enum.GetValues<HanhDongQuyetDinh>())
                Assert.Equal(hopLe.Contains((tt, hd)), may.CoTheThucHien(tt, hd));
    }

    [Fact]
    public async Task Lap_kiem_tra_truong_theo_loai()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var buong = await IdAsync(host, "BoPhan", "HK-BP");
        var nvBuong = await IdAsync(host, "ChucDanh", "HK-NVB");
        var leTan = await IdAsync(host, "ChucDanh", "LT-NV");

        Task<string> Loi(LoaiQuyetDinh loai, ThongTinQuyetDinhLenh tt) => MaLoiAsync(host,
            sp => sp.GetRequiredService<IQuyetDinhService>().TaoAsync(new TaoQuyetDinhLenh(loai, nv.Id, tt)));

        Assert.Equal("THIEU_THONG_TIN_QUYET_DINH", await Loi(LoaiQuyetDinh.DieuChuyen, ThongTin(boPhanMoiId: buong)));
        Assert.Equal("THIEU_THONG_TIN_QUYET_DINH", await Loi(LoaiQuyetDinh.BoNhiem, ThongTin()));
        Assert.Equal("THIEU_THONG_TIN_QUYET_DINH", await Loi(LoaiQuyetDinh.ThoiViec, ThongTin()));
        Assert.Equal("THIEU_THONG_TIN_QUYET_DINH", await Loi(LoaiQuyetDinh.KhenThuong, ThongTin()));
        // 3D: thay đổi lương đã hỗ trợ – NV mẫu chưa có HĐ hiệu lực ⇒ E6017.
        Assert.Equal("NHAN_VIEN_CHUA_CO_HOP_DONG", await Loi(LoaiQuyetDinh.ThayDoiLuong, ThongTin()));
        Assert.Equal("CHUC_DANH_KHONG_THUOC_BO_PHAN",
            await Loi(LoaiQuyetDinh.DieuChuyen, ThongTin(boPhanMoiId: buong, chucDanhMoiId: leTan)));
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", await Loi(LoaiQuyetDinh.DieuChuyen,
            ThongTin(boPhanMoiId: nv.BoPhanId, chucDanhMoiId: nv.ChucDanhId))); // không có thay đổi
        Assert.Equal("KHONG_GIU_CHUC_VU", await Loi(LoaiQuyetDinh.MienNhiem,
            ThongTin(chucVuId: await IdAsync(host, "ChucVu", "TRUONG_CA"), boPhanChucVuId: nv.BoPhanId)));
        Assert.Equal("KHOANG_NGAY_KHONG_HOP_LE", await Loi(LoaiQuyetDinh.ThoiViec,
            ThongTin(ngayHieuLuc: new DateOnly(2023, 1, 1), lyDoNghiViecId: await IdAsync(host, "LyDoNghiViec", "")))); // BR-16

        // Hợp lệ: trường không thuộc loại bị bỏ (chức vụ trên QĐ điều chuyển).
        var qd = await QdAsync(host, s => s.TaoAsync(new TaoQuyetDinhLenh(LoaiQuyetDinh.DieuChuyen, nv.Id,
            ThongTin(boPhanMoiId: buong, chucDanhMoiId: nvBuong, chucVuId: 1, soTien: 5))));
        Assert.Equal(TrangThaiQuyetDinh.Nhap, qd.TrangThai);
        Assert.Null(qd.SoQuyetDinh);
        Assert.Null(qd.ChucVuId);
        Assert.Null(qd.SoTien);
        Assert.Equal(buong, qd.BoPhanMoiId);
    }

    [Fact]
    public async Task Ky_bat_buoc_so_duy_nhat_va_chi_khi_nhap()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var a = await LapVaKyAsync(host, LoaiQuyetDinh.KhenThuong, nv.Id, ThongTin(noiDung: "Khen thưởng quý IV", soTien: 1_000_000));
        Assert.Equal(TrangThaiQuyetDinh.DaKy, a.TrangThai);
        Assert.Equal(HomNay, a.NgayKy);

        var b = await QdAsync(host, s => s.TaoAsync(new TaoQuyetDinhLenh(LoaiQuyetDinh.KyLuat, nv.Id, ThongTin(noiDung: "Đi muộn"))));
        Assert.Equal("SO_QUYET_DINH_DA_TON_TAI", await MaLoiAsync(host, sp => sp.GetRequiredService<IQuyetDinhService>()
            .KyAsync(new KyQuyetDinhLenh(b.Id, a.SoQuyetDinh!, HomNay, "A", "GM", RV(b)))));
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", await MaLoiAsync(host, sp => sp.GetRequiredService<IQuyetDinhService>()
            .KyAsync(new KyQuyetDinhLenh(b.Id, " ", HomNay, "A", "GM", RV(b)))));
        Assert.Equal("CHUYEN_TRANG_THAI_KHONG_HOP_LE", await MaLoiAsync(host, sp => sp.GetRequiredService<IQuyetDinhService>()
            .KyAsync(new KyQuyetDinhLenh(a.Id, "X-1", HomNay, "A", "GM", RV(a)))));
        Assert.Equal("CHUYEN_TRANG_THAI_KHONG_HOP_LE", await MaLoiAsync(host, sp => sp.GetRequiredService<IQuyetDinhService>()
            .CapNhatAsync(new CapNhatQuyetDinhLenh(a.Id, RV(a), ThongTin(noiDung: "sửa sau ký")))));
    }

    [Fact]
    public async Task Huy_bat_buoc_ly_do_va_khong_huy_sau_ap_dung()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var qd = await LapVaKyAsync(host, LoaiQuyetDinh.KhenThuong, nv.Id, ThongTin(noiDung: "Khen"));

        Assert.Equal("THIEU_Y_KIEN", await MaLoiAsync(host,
            sp => sp.GetRequiredService<IQuyetDinhService>().HuyAsync(new HuyQuyetDinhLenh(qd.Id, " ", RV(qd)))));
        var daApDung = await ApDungAsync(host, s => s.ApDungAsync(qd.Id, RV(qd)));
        Assert.Equal("CHUYEN_TRANG_THAI_KHONG_HOP_LE", await MaLoiAsync(host,
            sp => sp.GetRequiredService<IQuyetDinhService>().HuyAsync(new HuyQuyetDinhLenh(qd.Id, "nhầm", RV(daApDung)))));

        var qd2 = await LapVaKyAsync(host, LoaiQuyetDinh.KhenThuong, nv.Id, ThongTin(noiDung: "Khen 2"));
        var huy = await QdAsync(host, s => s.HuyAsync(new HuyQuyetDinhLenh(qd2.Id, "Lập nhầm nhân viên", RV(qd2))));
        Assert.Equal(TrangThaiQuyetDinh.DaHuy, huy.TrangThai);
        Assert.Equal("Lập nhầm nhân viên", huy.LyDoHuy);
    }

    [Fact]
    public async Task Tien_ich_sinh_qd_nhap_khong_doi_nhan_vien_va_chan_thoi_viec_trung()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var lyDo = await IdAsync(host, "LyDoNghiViec", "");

        var (buong, nvBuong) = (await IdAsync(host, "BoPhan", "HK-BP"), await IdAsync(host, "ChucDanh", "HK-NVB"));
        var dc = await QdAsync(host, s => s.DieuChuyenAsync(new DieuChuyenNhanVienLenh(
            nv.Id, buong, nvBuong, null, null,
            HomNay.AddDays(14), null, "Bổ sung nhân sự buồng")));
        Assert.Equal((LoaiQuyetDinh.DieuChuyen, TrangThaiQuyetDinh.Nhap), (dc.Loai, dc.TrangThai));

        var tv = await QdAsync(host, s => s.ChoNghiViecAsync(new ChoNghiViecLenh(nv.Id, HomNay.AddDays(30), lyDo, "Nghỉ theo nguyện vọng", null)));
        Assert.Equal((LoaiQuyetDinh.ThoiViec, HomNay.AddDays(30), lyDo), (tv.Loai, tv.NgayHieuLuc, tv.LyDoNghiViecId));
        Assert.Equal("DA_CO_QUYET_DINH_CHO_XU_LY", await MaLoiAsync(host, sp => sp.GetRequiredService<IQuyetDinhService>()
            .ChoNghiViecAsync(new ChoNghiViecLenh(nv.Id, HomNay.AddDays(31), lyDo, null, null))));

        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var sau = await db.NhanVien.SingleAsync(x => x.Id == nv.Id);
        Assert.Equal((nv.BoPhanId, TrangThaiNhanVien.ChinhThuc), (sau.BoPhanId, sau.TrangThai)); // D2: chưa áp dụng
    }

    [Fact]
    public async Task Pham_vi_doc_bo_phan_va_ca_nhan()
    {
        await using var host = await TaoHostAsync();
        var tbp = await NhanVienMau.ThemAsync(host, "FO", "LT-TC");
        var leTan = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var buong = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB");
        await QdAsync(host, s => s.TaoAsync(new TaoQuyetDinhLenh(LoaiQuyetDinh.KhenThuong, leTan.Id, ThongTin(noiDung: "nháp"))));
        await LapVaKyAsync(host, LoaiQuyetDinh.KhenThuong, leTan.Id, ThongTin(noiDung: "đã ký"));
        await LapVaKyAsync(host, LoaiQuyetDinh.KhenThuong, buong.Id, ThongTin(noiDung: "buồng"));
        var boLoc = new BoLocQuyetDinh(null, null, null, null, null, null);

        async Task<int> DemAsync() => await DungAsync<int, IQuyetDinhTruyVanService>(host,
            async s => await (await s.DanhSachAsync(boLoc)).CountAsync());

        Assert.Equal(3, await DemAsync());
        host.CurrentUser.DangNhap(tbp.Id, (DanhSachQuyen.QuyetDinhXem, PhamViDuLieu.BoPhan));
        Assert.Equal(2, await DemAsync()); // Tiền sảnh gồm Lễ tân, không có Buồng
        host.CurrentUser.DangNhap(leTan.Id, (DanhSachQuyen.QuyetDinhXem, PhamViDuLieu.CaNhan));
        Assert.Equal(1, await DemAsync()); // cá nhân: không thấy nháp
        Assert.Single(await DungAsync<IReadOnlyList<QuyetDinhDto>, IQuyetDinhTruyVanService>(host, s => s.CuaToiAsync()));
        var dem = await DungAsync<IReadOnlyList<SoLuongQuyetDinhDto>, IQuyetDinhTruyVanService>(host, s => s.DemTheoTrangThaiAsync(boLoc));
        Assert.Equal(1, dem.Single(d => d.TrangThai == TrangThaiQuyetDinh.DaKy).SoLuong);
    }

    [Fact]
    public async Task Hanh_dong_duoc_phep_theo_quyen_va_ngay_hieu_luc()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var tuongLai = await LapVaKyAsync(host, LoaiQuyetDinh.KhenThuong, nv.Id, ThongTin(HomNay.AddDays(3), noiDung: "x"));
        var homNay = await LapVaKyAsync(host, LoaiQuyetDinh.KhenThuong, nv.Id, ThongTin(noiDung: "y"));

        Assert.Equal([HanhDongQuyetDinh.Huy], await DungAsync<IReadOnlyList<HanhDongQuyetDinh>, IQuyetDinhTruyVanService>(
            host, s => Task.FromResult(s.HanhDongDuocPhep(tuongLai))));
        Assert.Contains(HanhDongQuyetDinh.ApDung, await DungAsync<IReadOnlyList<HanhDongQuyetDinh>, IQuyetDinhTruyVanService>(
            host, s => Task.FromResult(s.HanhDongDuocPhep(homNay))));
        Assert.Equal("QUYET_DINH_CHUA_DEN_HIEU_LUC", await MaLoiAsync(host,
            sp => sp.GetRequiredService<IApDungQuyetDinhService>().ApDungAsync(tuongLai.Id, RV(tuongLai))));
    }

    [Fact]
    public async Task Chuc_vu_tao_sua_ngung_va_ma_duy_nhat()
    {
        await using var host = await TaoHostAsync();
        host.CurrentUser.DangNhap(null, (DanhSachQuyen.ToChucQuanLy, PhamViDuLieu.ToanKhachSan));
        var cv = await DungAsync<ChucVuDto, IChucVuService>(host, s => s.TaoAsync(new TaoChucVuLenh(" tro_ly_gm ", "Trợ lý GM", 2, 1_500_000)));
        Assert.Equal(("TRO_LY_GM", 1_500_000m), (cv.Ma, cv.MucPhuCapMacDinh));
        Assert.Equal("MA_CHUC_VU_DA_TON_TAI", await MaLoiAsync(host,
            sp => sp.GetRequiredService<IChucVuService>().TaoAsync(new TaoChucVuLenh("TRUONG_CA", "Trùng", 4, null))));
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", await MaLoiAsync(host, sp => sp.GetRequiredService<IChucVuService>()
            .CapNhatAsync(new CapNhatChucVuLenh(2, "TBP", "Trưởng bộ phận", 2, null, ""))));
        var ngung = await DungAsync<ChucVuDto, IChucVuService>(host, s => s.NgungAsync(cv.Id, true));
        Assert.False(ngung.DangHoatDong);
    }
}
