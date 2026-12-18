using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Identity;
using HotelHR.Infrastructure.Jobs;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.QuyetDinhMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2D.2 / B2D.3 – áp dụng QĐ theo loại trong transaction, job đến hạn (FR-QD-04, 06, 07; BR-14…16).</summary>
public class ApDungQuyetDinhTests
{
    private static async Task<T> DocAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> doc)
    {
        await using var scope = host.CreateScope();
        return await doc(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    [Fact]
    public async Task Dieu_chuyen_cap_nhat_nhan_vien_va_ghi_lich_su_cong_tac()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var buong = await IdAsync(host, "BoPhan", "HK-BP");
        var qd = await LapVaKyAsync(host, LoaiQuyetDinh.DieuChuyen, nv.Id,
            ThongTin(boPhanMoiId: buong, chucDanhMoiId: await IdAsync(host, "ChucDanh", "HK-NVB")));

        var kq = await ApDungAsync(host, s => s.ApDungAsync(qd.Id, RV(qd)));

        Assert.Equal(TrangThaiQuyetDinh.DaApDung, kq.TrangThai);
        Assert.NotNull(kq.ThoiDiemApDung);
        var sau = await DocAsync(host, db => db.NhanVien.SingleAsync(x => x.Id == nv.Id));
        Assert.Equal(buong, sau.BoPhanId);
        var ls = await DocAsync(host, db => db.LichSuCongTac.SingleAsync(l => l.QuyetDinhId == qd.Id));
        Assert.Equal((LoaiThayDoiCongTac.DieuChuyen, nv.BoPhanId, buong), (ls.LoaiThayDoi, ls.BoPhanCuId, ls.BoPhanMoiId));
        var giaTriCu = await DungAsync<GiaTriCongTacDto?, IQuyetDinhTruyVanService>(host, s => s.GiaTriCuAsync(kq));
        Assert.Equal("Lễ tân", giaTriCu!.TenBoPhan);
        Assert.True(await DocAsync(host, db => db.AuditLog.AnyAsync(a => a.GiaTriMoi!.Contains("ApDungQuyetDinh"))));
    }

    [Fact]
    public async Task Ap_dung_qd_chua_ky_bi_chan()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var qd = await QdAsync(host, s => s.TaoAsync(new TaoQuyetDinhLenh(LoaiQuyetDinh.KhenThuong, nv.Id, ThongTin(noiDung: "x"))));
        Assert.Equal("QUYET_DINH_CHUA_KY", await MaLoiAsync(host,
            sp => sp.GetRequiredService<IApDungQuyetDinhService>().ApDungAsync(qd.Id, RV(qd))));
    }

    [Fact]
    public async Task Bo_nhiem_va_mien_nhiem_truong_bo_phan_theo_BR15()
    {
        await using var host = await TaoHostAsync();
        var tbp = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-TC", "Trần Trưởng");
        var khac = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Lê Khác");
        var buong = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB", "Phạm Buồng");
        var fo = await IdAsync(host, "BoPhan", "FO");
        var cvTbp = await IdAsync(host, "ChucVu", "TRUONG_BO_PHAN");
        ThongTinQuyetDinhLenh BoNhiemFo() => ThongTin(chucVuId: cvTbp, boPhanChucVuId: fo);

        // NV Buồng không thuộc Tiền sảnh ⇒ chặn khi áp dụng, rollback (QĐ vẫn đã ký, không có nhiệm kỳ).
        var sai = await LapVaKyAsync(host, LoaiQuyetDinh.BoNhiem, buong.Id, BoNhiemFo());
        Assert.Equal("TBP_KHONG_THUOC_BO_PHAN", await MaLoiAsync(host,
            sp => sp.GetRequiredService<IApDungQuyetDinhService>().ApDungAsync(sai.Id, RV(sai))));
        Assert.Equal(TrangThaiQuyetDinh.DaKy, await DocAsync(host, db => db.QuyetDinhNhanSu.Where(x => x.Id == sai.Id).Select(x => x.TrangThai).SingleAsync()));
        Assert.False(await DocAsync(host, db => db.BoNhiemChucVu.AnyAsync()));

        // TBP thuộc bộ phận con (Lễ tân) của Tiền sảnh ⇒ hợp lệ, cập nhật trưởng BP.
        var bn = await LapVaKyAsync(host, LoaiQuyetDinh.BoNhiem, tbp.Id, BoNhiemFo());
        await ApDungAsync(host, s => s.ApDungAsync(bn.Id, RV(bn)));
        Assert.Equal(tbp.Id, await DocAsync(host, db => db.BoPhan.Where(b => b.Id == fo).Select(b => b.TruongBoPhanId).SingleAsync()));
        var hienTai = await DungAsync<IReadOnlyDictionary<int, BoNhiemChucVuDto>, IQuyetDinhTruyVanService>(
            host, s => s.ChucVuHienTaiAsync([tbp.Id]));
        Assert.Equal("Trưởng bộ phận", hienTai[tbp.Id].TenChucVu);

        // Bộ phận đã có TBP đang mở ⇒ trùng nhiệm kỳ.
        var trung = await LapVaKyAsync(host, LoaiQuyetDinh.BoNhiem, khac.Id, BoNhiemFo());
        Assert.Equal("TRUNG_NHIEM_KY_CHUC_VU", await MaLoiAsync(host,
            sp => sp.GetRequiredService<IApDungQuyetDinhService>().ApDungAsync(trung.Id, RV(trung))));

        // Miễn nhiệm ⇒ đóng nhiệm kỳ, gỡ trưởng BP.
        var mn = await LapVaKyAsync(host, LoaiQuyetDinh.MienNhiem, tbp.Id, BoNhiemFo());
        await ApDungAsync(host, s => s.ApDungAsync(mn.Id, RV(mn)));
        Assert.Null(await DocAsync(host, db => db.BoPhan.Where(b => b.Id == fo).Select(b => b.TruongBoPhanId).SingleAsync()));
        var nk = await DocAsync(host, db => db.BoNhiemChucVu.SingleAsync());
        Assert.Equal((HomNay, mn.Id), (nk.DenNgay, nk.QuyetDinhMienNhiemId));
    }

    [Fact]
    public async Task Thoi_viec_khoa_tai_khoan_thu_hoi_token_dong_nhiem_ky()
    {
        await using var host = await TaoHostAsync(coTaiKhoanDemo: true);
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-TC");
        var fo = await IdAsync(host, "BoPhan", "FO");
        var cvTbp = await IdAsync(host, "ChucVu", "TRUONG_BO_PHAN");
        var stampCu = await DocAsync(host, async db =>
        {
            var u = await db.Users.SingleAsync(x => x.UserName == "nv.demo");
            u.NhanVienId = nv.Id;
            db.RefreshToken.Add(new RefreshToken { NguoiDungId = u.Id, TokenHash = "h", TaoLuc = DateTime.UtcNow, HetHanLuc = DateTime.UtcNow.AddDays(7) });
            await db.SaveChangesAsync();
            return u.SecurityStamp;
        });
        var bn = await LapVaKyAsync(host, LoaiQuyetDinh.BoNhiem, nv.Id, ThongTin(chucVuId: cvTbp, boPhanChucVuId: fo));
        await ApDungAsync(host, s => s.ApDungAsync(bn.Id, RV(bn)));

        var lyDo = await IdAsync(host, "LyDoNghiViec", "");
        var tv = await QdAsync(host, s => s.ChoNghiViecAsync(new ChoNghiViecLenh(nv.Id, HomNay, lyDo, "Nghỉ theo nguyện vọng", null)));
        tv = await KyAsync(host, tv);
        await ApDungAsync(host, s => s.ApDungAsync(tv.Id, RV(tv)));

        var sau = await DocAsync(host, db => db.NhanVien.SingleAsync(x => x.Id == nv.Id));
        Assert.Equal((TrangThaiNhanVien.DaNghiViec, HomNay, lyDo), (sau.TrangThai, sau.NgayNghiViec, sau.LyDoNghiViecId));
        var u = await DocAsync(host, db => db.Users.AsNoTracking().SingleAsync(x => x.UserName == "nv.demo"));
        Assert.False(u.DangHoatDong);
        Assert.NotEqual(stampCu, u.SecurityStamp);
        Assert.False(await DocAsync(host, db => db.RefreshToken.AnyAsync(r => r.NguoiDungId == u.Id && r.ThuHoiLuc == null)));
        Assert.Equal(tv.Id, await DocAsync(host, db => db.BoNhiemChucVu.Select(n => n.QuyetDinhMienNhiemId).SingleAsync()));
        Assert.Null(await DocAsync(host, db => db.BoPhan.Where(b => b.Id == fo).Select(b => b.TruongBoPhanId).SingleAsync()));
        Assert.True(await DocAsync(host, db => db.LichSuCongTac.AnyAsync(l => l.QuyetDinhId == tv.Id && l.LoaiThayDoi == LoaiThayDoiCongTac.NghiViec)));

        // NV đã nghỉ ⇒ không lập QĐ mới.
        Assert.Equal("NHAN_VIEN_DA_NGHI_VIEC", await MaLoiAsync(host, sp => sp.GetRequiredService<IQuyetDinhService>()
            .TaoAsync(new TaoQuyetDinhLenh(LoaiQuyetDinh.KhenThuong, nv.Id, ThongTin(noiDung: "x")))));
    }

    [Fact]
    public async Task Job_ap_dung_den_han_loi_mot_qd_khong_dung_lo()
    {
        await using var host = await TaoHostAsync();
        var a = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var b = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB");
        var fo = await IdAsync(host, "BoPhan", "FO");
        var cvTbp = await IdAsync(host, "ChucVu", "TRUONG_BO_PHAN");
        var loi = await LapVaKyAsync(host, LoaiQuyetDinh.BoNhiem, b.Id, ThongTin(chucVuId: cvTbp, boPhanChucVuId: fo));
        var ok = await LapVaKyAsync(host, LoaiQuyetDinh.KhenThuong, a.Id, ThongTin(noiDung: "Khen"));
        var chuaDen = await LapVaKyAsync(host, LoaiQuyetDinh.KhenThuong, a.Id, ThongTin(HomNay.AddDays(1), noiDung: "Mai"));

        var kq = await ApDungAsync(host, s => s.ApDungDenHanAsync());

        Assert.Equal(new KetQuaApDungLoDto(1, 1), kq);
        var ds = await DocAsync(host, db => db.QuyetDinhNhanSu.AsNoTracking().ToDictionaryAsync(x => x.Id));
        Assert.Equal(TrangThaiQuyetDinh.DaApDung, ds[ok.Id].TrangThai);
        Assert.Equal(TrangThaiQuyetDinh.DaKy, ds[loi.Id].TrangThai);
        Assert.Contains("Trưởng bộ phận phải", ds[loi.Id].LoiApDung);
        Assert.Equal(TrangThaiQuyetDinh.DaKy, ds[chuaDen.Id].TrangThai);
        Assert.True(await DocAsync(host, db => db.AuditLog.AnyAsync(x => x.NguoiThucHien == "he-thong")));
    }

    [Theory]
    [InlineData("2026-12-17T10:00:00Z", "2026-12-17T17:15:00Z")] // 17:00 giờ VN ⇒ 00:15 ngày mai (VN) = 17:15 UTC
    [InlineData("2026-12-17T17:00:00Z", "2026-12-17T17:15:00Z")] // 00:00 giờ VN ⇒ 00:15 cùng ngày
    [InlineData("2026-12-17T17:15:00Z", "2026-12-18T17:15:00Z")] // đúng giờ ⇒ ngày sau
    public void Job_tinh_thoi_diem_chay_ke_theo_mui_gio(string now, string mongDoi)
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
        var ke = ApDungQuyetDinhJob.ThoiDiemChayKe(DateTimeOffset.Parse(now, System.Globalization.CultureInfo.InvariantCulture), tz, new TimeOnly(0, 15));
        Assert.Equal(DateTimeOffset.Parse(mongDoi, System.Globalization.CultureInfo.InvariantCulture), ke);
    }
}
