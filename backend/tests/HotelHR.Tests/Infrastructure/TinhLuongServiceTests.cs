using HotelHR.Application.Common;
using HotelHR.Application.Services.Luong;
using HotelHR.Application.Services.Luong.TinhLuong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.ChamCongMau;
using static HotelHR.Tests.Common.LuongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>TC-TL-01..08 (module-6/07 §3) – <c>tinhLuongThang</c> trên SQLite.</summary>
public class TinhLuongServiceTests
{
    private static Task<TomTatTinhLuongDto> TinhAsync(SqliteTestHost host, int ky, string? rv = null) =>
        GoiAsync<ITinhLuongService, TomTatTinhLuongDto>(host, s => s.TinhLuongThangAsync(new(ky, rv)));

    private static async Task<(SqliteTestHost Host, NhanVien Nv, int Ky)> ChuanBiAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhapKeToan();
        var nv = await NhanVienCoHopDongAsync(host);
        var ky = await KyAsync(host, 2026, 3, TrangThaiKyLuong.DaChotCong);
        await BangCongAsync(host, ky, nv);
        return (host, nv, ky);
    }

    [Fact]
    public async Task TC_TL_01_Ky_chua_chot_cong_bi_chan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var ky = await KyAsync(host, 2026, 3);
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TinhAsync(host, ky));
        Assert.Equal(MaLoiLuong.KyLuongChuaChotCong, loi.Ma);
    }

    [Fact]
    public async Task TC_TL_02_Tinh_tao_bang_nhap_va_tinh_lai_thay_chi_tiet_cu()
    {
        var (host, nv, ky) = await ChuanBiAsync();
        await using var _ = host;

        var lan1 = await TinhAsync(host, ky);
        Assert.Equal(1, lan1.SoNhanVien);
        Assert.True(lan1.TongThucLinh > 0);

        await DbAsync(host, async db =>
        {
            var b = await db.BangLuong.SingleAsync(x => x.Id == lan1.BangLuongId);
            b.CanTinhLai = true;
            return await db.SaveChangesAsync();
        });
        var lan2 = await TinhAsync(host, ky);
        Assert.Equal(lan1.BangLuongId, lan2.BangLuongId);
        Assert.Equal(lan1.TongThucLinh, lan2.TongThucLinh);

        await DbAsync(host, async db =>
        {
            var bang = await db.BangLuong.SingleAsync(x => x.Id == lan1.BangLuongId);
            Assert.False(bang.CanTinhLai);
            Assert.Equal(TrangThaiBangLuong.Nhap, bang.TrangThai);
            Assert.NotNull(bang.ThamSoSnapshot);
            // Xóa cứng chi tiết cũ (KT-01): không còn dòng xóa mềm.
            Assert.Equal(1, await db.BangLuongChiTiet.IgnoreQueryFilters().CountAsync(x => x.BangLuongId == bang.Id));
            var ct = await db.BangLuongChiTiet.Include(x => x.KhoanLuongDong).ThenInclude(k => k.KhoanLuong).SingleAsync();
            Assert.Equal(nv.Id, ct.NhanVienId);
            Assert.Equal(9_000_000, ct.KhoanLuongDong.Single(k => k.KhoanLuong.Ma == "LUONG_TG").SoTien);
            Assert.Equal(1_000_000, ct.KhoanLuongDong.Single(k => k.KhoanLuong.Ma == "LUONG_HQ").SoTien);
            Assert.Contains(ct.KhoanLuongDong, k => k.KhoanLuong.Ma == "PC_AN_CA");
            Assert.Equal(ct.ThucLinh, ct.TongThuNhap - ct.KhauTruBaoHiem - ct.ThueTNCN - ct.DoanPhi - ct.TongKhauTruKhac);
            Assert.Equal(2, await db.LichSuBangLuong.CountAsync(x => x.BangLuongId == bang.Id && x.HanhDong == HanhDongBangLuong.Tinh));
            // KT-09: không audit từng dòng.
            Assert.False(await db.AuditLog.AnyAsync(a => a.TenBang == "BangLuongChiTiet" || a.TenBang == "KhoanLuongDong"));
            return 0;
        });
    }

    [Fact]
    public async Task TC_TL_03_Thieu_tham_so_bat_buoc_dung_lan_tinh()
    {
        var (host, _, ky) = await ChuanBiAsync();
        await using var _h = host;
        await DbAsync(host, async db =>
        {
            db.ThamSoHeThong.RemoveRange(db.ThamSoHeThong.Where(t => t.Ma == MaThamSo.LuongCoSo));
            return await db.SaveChangesAsync();
        });
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TinhAsync(host, ky));
        Assert.Equal(MaLoiLuong.CauHinhLuongThieu, loi.Ma);
        Assert.Contains(MaThamSo.LuongCoSo, loi.ChiTiet ?? []);
        Assert.Equal(0, await DbAsync(host, db => db.BangLuong.CountAsync()));
    }

    [Fact]
    public async Task TC_TL_04_Bang_da_trinh_khong_tinh_lai()
    {
        var (host, _, ky) = await ChuanBiAsync();
        await using var _h = host;
        await BangLuongAsync(host, ky, TrangThaiBangLuong.ChoGMDuyet);
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TinhAsync(host, ky));
        Assert.Equal(MaLoiLuong.BangLuongDaTrinh, loi.Ma);
    }

    [Fact]
    public async Task TC_TL_05_Nhan_vien_thieu_bang_cong_bi_canh_bao_chan()
    {
        var (host, _, ky) = await ChuanBiAsync();
        await using var _h = host;
        var nv2 = await NhanVienCoHopDongAsync(host, "NV thiếu công");
        var kq = await TinhAsync(host, ky);
        Assert.Equal(2, kq.SoNhanVien);
        Assert.True(kq.SoCanhBaoChan >= 1);
        var canhBao = await DbAsync(host, db => db.BangLuongChiTiet.Where(x => x.NhanVienId == nv2.Id).Select(x => x.CanhBao).SingleAsync());
        Assert.Contains(MaCanhBaoLuong.ThieuBangCong, canhBao);
    }

    [Fact]
    public async Task TC_TL_06_Nguoi_phu_thuoc_ngung_giam_tru_khong_tinh_va_loai_phu_cap_moi_sinh_khoan()
    {
        var (host, nv, ky) = await ChuanBiAsync();
        await using var _h = host;
        await DbAsync(host, async db =>
        {
            var qh = await db.DanhMuc.Select(d => d.Id).FirstAsync();
            NguoiPhuThuoc Npt(string ten, TrangThaiDangKyNPT tt, DateOnly? den = null) => new()
            {
                NhanVienId = nv.Id, HoTen = ten, QuanHeId = qh, GiamTruTuNgay = new DateOnly(2026, 1, 1), GiamTruDenNgay = den, TrangThaiDangKy = tt,
            };
            db.NguoiPhuThuoc.AddRange(Npt("Con 1", TrangThaiDangKyNPT.DaCoMST), Npt("Con 2", TrangThaiDangKyNPT.NgungGiamTru),
                Npt("Mẹ", TrangThaiDangKyNPT.DaCoMST, new DateOnly(2026, 2, 28)));
            db.LoaiPhuCap.Add(new LoaiPhuCap { Ma = "TET", Ten = "Phụ cấp Tết", ChiuThue = true });
            return await db.SaveChangesAsync();
        });

        await TinhAsync(host, ky);
        Assert.Equal(1, await DbAsync(host, db => db.BangLuongChiTiet.Select(x => x.SoNguoiPhuThuoc).SingleAsync()));
        Assert.True(await DbAsync(host, db => db.KhoanLuong.AnyAsync(k => k.Ma == "PC_TET" && k.LaHeThong)));
    }
}
