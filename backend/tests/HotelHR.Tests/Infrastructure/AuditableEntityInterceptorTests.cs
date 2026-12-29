using HotelHR.Domain.Enums;
using HotelHR.Domain.Entities;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

public class AuditableEntityInterceptorTests
{
    [Fact]
    // ThamSoHeThong có seed (HasData) ⇒ luôn lọc theo mã tham số của test.
    public async Task Them_moi_dien_audit_va_ghi_log_voi_khoa_chinh()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        host.CurrentUser.TenDangNhap = "hr01";

        int id;
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var ts = new ThamSoHeThong { Ma = "TRAN_OT_THANG", GiaTri = "40", NgayHieuLuc = new DateOnly(2026, 1, 1) };
            db.ThamSoHeThong.Add(ts);
            await db.SaveChangesAsync();
            id = ts.Id;
        }

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var ts = await db.ThamSoHeThong.SingleAsync(x => x.Ma == "TRAN_OT_THANG");
            Assert.Equal(host.Time.GetUtcNow().UtcDateTime, ts.NgayTao);
            Assert.Equal("hr01", ts.NguoiTao);
            Assert.Null(ts.NgayCapNhat);

            var log = await db.AuditLog.SingleAsync();
            Assert.Equal(HanhDongAudit.Them, log.HanhDong);
            Assert.Equal("ThamSoHeThong", log.TenBang);
            Assert.Equal(id.ToString(), log.KhoaChinh);
            Assert.Equal("hr01", log.NguoiThucHien);
            Assert.Contains("\"GiaTri\":\"40\"", log.GiaTriMoi);
        }
    }

    [Fact]
    public async Task Cap_nhat_ghi_gia_tri_cu_moi_va_giu_nguyen_thong_tin_tao()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        host.CurrentUser.TenDangNhap = "hr01";
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.ThamSoHeThong.Add(new ThamSoHeThong { Ma = "A", GiaTri = "1", NgayHieuLuc = new DateOnly(2026, 1, 1) });
            await db.SaveChangesAsync();
        }

        host.CurrentUser.TenDangNhap = "ketoan01";
        host.Time.Advance(TimeSpan.FromHours(1));
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var ts = await db.ThamSoHeThong.SingleAsync(x => x.Ma == "A");
            ts.GiaTri = "2";
            await db.SaveChangesAsync();
        }

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var ts = await db.ThamSoHeThong.SingleAsync(x => x.Ma == "A");
            Assert.Equal("hr01", ts.NguoiTao);
            Assert.Equal("ketoan01", ts.NguoiCapNhat);
            Assert.Equal(host.Time.GetUtcNow().UtcDateTime, ts.NgayCapNhat);

            var log = await db.AuditLog.SingleAsync(x => x.HanhDong == HanhDongAudit.Sua);
            Assert.Contains("\"GiaTri\":\"1\"", log.GiaTriCu);
            Assert.Contains("\"GiaTri\":\"2\"", log.GiaTriMoi);
            Assert.DoesNotContain("NguoiTao", log.GiaTriMoi);
        }
    }

    [Fact]
    // module-6/03 KT-09: dòng bảng lương / khoản lương không ghi AuditLog từng dòng nhưng vẫn điền NgayTao/NguoiTao.
    public async Task Dong_bang_luong_khong_ghi_audit_tung_dong_nhung_van_dien_thong_tin_tao()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var nv = await LuongMau.NhanVienCoHopDongAsync(host);
        var ky = await LuongMau.KyAsync(host, 2026, 3, TrangThaiKyLuong.DaChotCong);
        var bangId = await LuongMau.BangLuongAsync(host, ky);
        var khoanId = await LuongMau.KhoanIdAsync(host, "LUONG_TG");
        host.CurrentUser.TenDangNhap = "ketoan01";

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hd = await db.HopDong.AsNoTracking().FirstAsync(h => h.NhanVienId == nv.Id);
            db.BangLuongChiTiet.Add(new BangLuongChiTiet
            {
                BangLuongId = bangId, NhanVienId = nv.Id, HopDongId = hd.Id, BoPhanId = hd.BoPhanId, ChucDanhId = hd.ChucDanhId,
                ThucLinh = 1_000_000m,
                KhoanLuongDong = [new KhoanLuongDong { KhoanLuongId = khoanId, SoTien = 1_000_000m }],
            });
            await db.SaveChangesAsync();
        }

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var ct = await db.BangLuongChiTiet.Include(x => x.KhoanLuongDong).SingleAsync(x => x.BangLuongId == bangId);
            Assert.Equal("ketoan01", ct.NguoiTao);
            Assert.Equal("ketoan01", ct.KhoanLuongDong.Single().NguoiTao);
            Assert.False(await db.AuditLog.AnyAsync(x => x.TenBang == "BangLuongChiTiet" || x.TenBang == "KhoanLuongDong"));
            Assert.True(await db.AuditLog.AnyAsync(x => x.TenBang == "BangLuong"));
        }
    }

    [Fact]
    public async Task Xoa_la_soft_delete_va_bi_an_khoi_truy_van()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.ThamSoHeThong.Add(new ThamSoHeThong { Ma = "A", GiaTri = "1", NgayHieuLuc = new DateOnly(2026, 1, 1) });
            await db.SaveChangesAsync();
        }

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.ThamSoHeThong.Remove(await db.ThamSoHeThong.SingleAsync(x => x.Ma == "A"));
            await db.SaveChangesAsync();
        }

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            Assert.Empty(await db.ThamSoHeThong.Where(x => x.Ma == "A").ToListAsync());
            var conLai = await db.ThamSoHeThong.IgnoreQueryFilters().SingleAsync(x => x.Ma == "A");
            Assert.True(conLai.DaXoa);
            Assert.Single(await db.AuditLog.Where(x => x.HanhDong == HanhDongAudit.Xoa).ToListAsync());
        }
    }
}
