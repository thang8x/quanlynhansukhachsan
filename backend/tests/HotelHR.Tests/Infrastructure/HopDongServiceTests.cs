using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.HopDongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B3B.1 – lập / sửa / xóa HĐ nháp, số HĐ, gợi ý (TC-HD-01, 08, 17, 18, 22, 26; FR-HD-01…05, 13, 14).</summary>
public class HopDongServiceTests
{
    [Fact] // TC-HD-01
    public async Task Tao_hop_dong_nhap_sinh_so_luong_thoa_thuan_va_lich_su()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var anCa = await LoaiPhuCapAsync(host, "AN_CA");

        var kq = await TaoAsync(host, nv.Id, Lenh(nv, phuCap: [new(anCa, 730_000m, null)]));

        var hd = kq.HopDong;
        Assert.Equal("HD-2026-00001", hd.SoHopDong);
        Assert.Equal(TrangThaiHopDong.Nhap, hd.TrangThai);
        Assert.Equal(NguonTaoHopDong.ThuCong, hd.NguonTao);
        Assert.Equal(12_500_000m, hd.LuongThoaThuan);
        Assert.False(hd.AnLuong);
        Assert.Equal("Phụ cấp ăn ca", (await PhuCapAsync(host, hd.Id)).Single().TenLoaiPhuCap);
        Assert.Empty(kq.CanhBao);

        await using var scope = host.CreateScope();
        var ls = await scope.ServiceProvider.GetRequiredService<AppDbContext>().LichSuXuLyHopDong.SingleAsync();
        Assert.Equal((HanhDongHopDong.CapNhat, (TrangThaiHopDong?)null, TrangThaiHopDong.Nhap),
            (ls.HanhDong, ls.TuTrangThai, ls.DenTrangThai));

        var hd2 = await TaoAsync(host, nv.Id, Lenh(nv, LoaiHopDong.KhongXacDinhThoiHan, hieuLuc: new(2028, 1, 1)));
        Assert.Equal("HD-2026-00002", hd2.HopDong.SoHopDong);
    }

    [Fact] // TC-HD-26: số đã xóa không tái sử dụng
    public async Task Xoa_hop_dong_nhap_la_xoa_mem_va_khong_tai_su_dung_so()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var kq = await TaoAsync(host, nv.Id, Lenh(nv, phuCap: [new(await LoaiPhuCapAsync(host, "AN_CA"), 500_000m, null)]));

        Assert.True(await DungAsync<IHopDongService, bool>(host, s => s.XoaAsync(kq.HopDong.Id, Rv(kq.HopDong))));
        var moi = await TaoAsync(host, nv.Id, Lenh(nv));
        Assert.Equal("HD-2026-00002", moi.HopDong.SoHopDong);

        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.True(await db.HopDong.IgnoreQueryFilters().AnyAsync(h => h.Id == kq.HopDong.Id && h.DaXoa));
        Assert.Equal(0, await db.HopDongPhuCap.CountAsync(p => p.HopDongId == kq.HopDong.Id));
    }

    [Fact] // TC-HD-08, đồng thời, đồng bộ phụ cấp
    public async Task Cap_nhat_chi_khi_nhap_kiem_tra_rowversion_va_dong_bo_phu_cap()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var (anCa, xang) = (await LoaiPhuCapAsync(host, "AN_CA"), await LoaiPhuCapAsync(host, "XANG_XE"));
        var kq = await TaoAsync(host, nv.Id, Lenh(nv, phuCap: [new(anCa, 500_000m, null)]));

        var sua = await DungAsync<IHopDongService, KetQuaLuuHopDongDto>(host, s => s.CapNhatAsync(
            kq.HopDong.Id, Rv(kq.HopDong), Lenh(nv, hieuLuc: D.AddDays(14), phuCap: [new(anCa, 800_000m, null), new(xang, 300_000m, null)])));
        Assert.Equal([(anCa, 800_000m), (xang, 300_000m)],
            (await PhuCapAsync(host, sua.HopDong.Id)).OrderBy(p => p.LoaiPhuCapId).Select(p => (p.LoaiPhuCapId, p.SoTien)).OrderBy(x => x.LoaiPhuCapId));

        var sua2 = await DungAsync<IHopDongService, KetQuaLuuHopDongDto>(host, s => s.CapNhatAsync(
            sua.HopDong.Id, Rv(sua.HopDong), Lenh(nv, phuCap: [new(xang, 300_000m, null)])));
        Assert.Equal([xang], (await PhuCapAsync(host, sua2.HopDong.Id)).Select(p => p.LoaiPhuCapId));

        // SQLite bỏ qua cột RowVersion (AppDbContext) ⇒ kiểm qua rowVersion sai định dạng như các test khác.
        Assert.Equal(DongThoi.MaLoi, await LoiAsync(() => DungAsync<IHopDongService, KetQuaLuuHopDongDto>(host,
            s => s.CapNhatAsync(kq.HopDong.Id, "khong-phai-base64", Lenh(nv)))));

        var choKy = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, new(2030, 1, 1), new(2030, 12, 31), TrangThaiHopDong.ChoKy);
        Assert.Equal(MaLoiHopDong.HopDongKhongTheSua, await LoiAsync(() => DungAsync<IHopDongService, bool>(host,
            s => s.XoaAsync(choKy, "AAAAAAAAAAA="))));
    }

    [Fact] // R1, R2
    public async Task Chan_nhan_vien_nghi_viec_phu_cap_trung_va_khong_co_quyen()
    {
        await using var host = await TaoHostAsync();
        var nghi = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", tuyChinh: n => n.TrangThai = TrangThaiNhanVien.DaNghiViec);
        Assert.Equal(MaLoiHopDong.NhanVienDaNghiViec, await LoiAsync(() => TaoAsync(host, nghi.Id, Lenh(nghi))));

        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var anCa = await LoaiPhuCapAsync(host, "AN_CA");
        Assert.Equal(KiemTra.MaLoi,
            await LoiAsync(() => TaoAsync(host, nv.Id, Lenh(nv, phuCap: [new(anCa, 1m, null), new(anCa, 2m, null)]))));

        await DangNhapAsync(host, (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan));
        Assert.Equal(PhamViDuLieuService.MaLoiKhongDuQuyen, await LoiAsync(() => TaoAsync(host, nv.Id, Lenh(nv))));
    }

    [Fact] // TC-HD-22, TC-HD-25
    public async Task Thu_viec_lan_hai_cung_chuc_danh_bi_chan_va_thay_the_la_tai_ky()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await ThemHopDongAsync(host, nv, LoaiHopDong.ThuViec, new(2026, 1, 1), new(2026, 1, 30), TrangThaiHopDong.ChamDut);
        Assert.Equal(MaLoiHopDong.DaThuViecChucDanh,
            await LoiAsync(() => TaoAsync(host, nv.Id, Lenh(nv, LoaiHopDong.ThuViec))));

        var hieuLuc = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, new(2026, 2, 1), new(2027, 1, 31), TrangThaiHopDong.HieuLuc);
        Assert.Equal(MaLoiHopDong.HopDongChongThoiGian, await LoiAsync(() => TaoAsync(host, nv.Id, Lenh(nv))));
        var thayThe = await TaoAsync(host, nv.Id, Lenh(nv, LoaiHopDong.KhongXacDinhThoiHan, truoc: hieuLuc));
        Assert.Equal(NguonTaoHopDong.TaiKy, thayThe.HopDong.NguonTao);
    }

    [Fact] // TC-HD-23
    public async Task Canh_bao_luong_BH_vuot_van_luu()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var kq = await TaoAsync(host, nv.Id, Lenh(nv) with { LuongDongBaoHiem = 11_000_000m });
        Assert.Equal([MaCanhBaoHopDong.LuongDongBhVuotLuongCoBan], kq.CanhBao);
        Assert.Equal(TrangThaiHopDong.Nhap, kq.HopDong.TrangThai);
    }

    [Fact] // BR-44: không có quyền xem lương ⇒ ẩn
    public async Task Khong_co_quyen_xem_luong_thi_an_luong()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await DangNhapAsync(host, (DanhSachQuyen.HopDongQuanLy, PhamViDuLieu.ToanKhachSan));
        var kq = await TaoAsync(host, nv.Id, Lenh(nv));
        Assert.True(kq.HopDong.AnLuong);
        Assert.Null(kq.HopDong.LuongCoBan);
        Assert.Null(kq.HopDong.LuongThoaThuan);
    }

    [Fact] // Gợi ý NV thử việc chưa có HĐ
    public async Task Goi_y_thu_viec_cho_nhan_vien_moi()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "HK", "HK-NVB", tuyChinh: n => n.TrangThai = TrangThaiNhanVien.ThuViec);
        var g = await DungAsync<IGoiYHopDongService, GoiYHopDongDto>(host, s => s.LayAsync(nv.Id, null));
        Assert.Equal(LoaiHopDong.ThuViec, g.LoaiGoiY);
        Assert.Equal(6, g.SoNgayThuViecToiDa);
        Assert.Equal(new DateOnly(2026, 12, 17), g.NgayHieuLucGoiY);
        Assert.Equal(new DateOnly(2026, 12, 22), g.NgayHetHanGoiY);
        Assert.Equal(5_310_000m, g.LuongToiThieuVung);
        Assert.Equal(25_500m, g.MucGioToiThieuVung);
        Assert.Null(g.LuongCoBanGoiY);
        Assert.Equal((nv.ChucDanhId, nv.BoPhanId), (g.ChucDanhId, g.BoPhanId));
    }

    [Fact] // TC-HD-17, TC-HD-18
    public async Task Goi_y_tai_ky_sao_chep_luong_va_khoa_XDTH_khi_du_so_lan()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var x1 = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, new(2025, 1, 1), new(2025, 12, 31), TrangThaiHopDong.HetHan);

        var g1 = await DungAsync<IGoiYHopDongService, GoiYHopDongDto>(host, s => s.LayAsync(nv.Id, x1));
        Assert.Equal(LoaiHopDong.XacDinhThoiHan, g1.LoaiGoiY);
        Assert.Equal(new DateOnly(2026, 1, 1), g1.NgayHieuLucGoiY);
        Assert.Equal((9_000_000m, 1_000_000m, 9_000_000m), (g1.LuongCoBanGoiY, g1.LuongHieuQuaGoiY, g1.LuongDongBaoHiemGoiY));
        Assert.Equal(730_000m, g1.PhuCapGoiY.Single().SoTien);

        var x2 = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, new(2026, 1, 1), new(2026, 12, 31), TrangThaiHopDong.HieuLuc, x1);
        var g2 = await DungAsync<IGoiYHopDongService, GoiYHopDongDto>(host, s => s.LayAsync(nv.Id, null));
        Assert.Equal(x2, g2.HopDongHienHanhId);
        Assert.Equal(2, g2.SoLanXacDinhThoiHanLienTiep);
        Assert.Equal(LoaiHopDong.KhongXacDinhThoiHan, g2.LoaiGoiY);
        Assert.Contains(LoaiHopDong.XacDinhThoiHan, g2.LoaiBiKhoa);
        Assert.Equal([MaCanhBaoHopDong.DaDuSoLanXacDinhThoiHan], g2.LyDo);
        Assert.Null(g2.NgayHetHanGoiY);

        Assert.Equal(MaLoiHopDong.VuotSoLanXacDinhThoiHan,
            await LoiAsync(() => TaoAsync(host, nv.Id, Lenh(nv, truoc: x2))));
        Assert.Equal(MayTrangThaiExtensions.MaLoiChuyenTrangThai, await LoiAsync(() =>
            DungAsync<IGoiYHopDongService, GoiYHopDongDto>(host, async s =>
                await s.LayAsync(nv.Id, (await TaoAsync(host, nv.Id, Lenh(nv, LoaiHopDong.KhongXacDinhThoiHan, truoc: x2))).HopDong.Id))));
    }
}
