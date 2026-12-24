using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B3A.1 – enum, seed, quyền và ràng buộc nền tảng hợp đồng (module-3/03 §2–§6).</summary>
public class MoHinhHopDongTests
{
    [Fact]
    public void Enum_trang_thai_chi_noi_cuoi()
    {
        // D1: UX_HopDong_MotHopDongHieuLuc lọc TrangThai = 2.
        Assert.Equal([1, 2, 3, 4, 5, 6, 7, 8], Enum.GetValues<TrangThaiHopDong>().Select(x => (int)x));
        Assert.Equal(2, (int)TrangThaiHopDong.HieuLuc);
        Assert.Equal(12, (int)HanhDongHopDong.TaiKy);
        Assert.Equal(7, (int)LoaiTaiLieu.HopDongDaKy);
        Assert.Equal(8, (int)LoaiTaiLieu.PhuLucDaKy);
    }

    [Fact]
    public async Task Seed_quyen_phu_cap_tham_so_don_vi_luong_toi_thieu()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var quyen = await db.Quyen.Where(q => q.Id >= 49 && q.Id <= 51).OrderBy(q => q.Id).Select(q => q.Ma).ToListAsync();
        Assert.Equal([DanhSachQuyen.HopDongDuyet, DanhSachQuyen.MauVanBanQuanLy, DanhSachQuyen.HopDongXemLuong], quyen);

        var maTran = await db.VaiTroQuyen.Where(v => v.QuyenId >= 49 && v.QuyenId <= 51).OrderBy(v => v.Id)
            .Select(v => new { v.Id, v.VaiTroId, v.QuyenId, v.PhamVi }).ToListAsync();
        Assert.Equal(Enumerable.Range(130, 8), maTran.Select(x => x.Id));
        Assert.Contains(maTran, x => x is { VaiTroId: 5, QuyenId: 49 });
        Assert.Contains(maTran, x => x is { VaiTroId: 6, QuyenId: 51, PhamVi: PhamViDuLieu.CaNhan });
        Assert.DoesNotContain(maTran, x => x is { VaiTroId: 3 }); // TBP không xem lương

        var phuCap = await db.LoaiPhuCap.OrderBy(p => p.Id).ToListAsync();
        Assert.Equal(["AN_CA", "XANG_XE", "DIEN_THOAI", "TRACH_NHIEM", "DOC_HAI", "NGOAI_NGU"], phuCap.Select(p => p.Ma));
        Assert.All(phuCap, p => Assert.True(p.DangHoatDong));
        Assert.Equal(730_000m, phuCap[0].MucMienThue);
        Assert.Equal(["TRACH_NHIEM", "DOC_HAI"], phuCap.Where(p => p.TinhBaoHiem).Select(p => p.Ma));

        var thamSo = await db.ThamSoHeThong.Where(t => t.Ma.StartsWith("HD_")).ToDictionaryAsync(t => t.Ma, t => t.GiaTri);
        Assert.Equal(7, thamSo.Count);
        Assert.Equal("85", thamSo[MaThamSo.HdTyLeLuongThuViec]);
        Assert.Equal("36", thamSo[MaThamSo.HdXdthThoiHanToiDaThang]);

        var donVi = await db.ThongTinDonVi.SingleAsync();
        Assert.Equal(ThongTinDonVi.IdDuyNhat, donVi.Id);
        Assert.Equal(VungLuongToiThieu.I, donVi.Vung);
        Assert.Equal(8, await db.LuongToiThieuVung.CountAsync());
    }

    [Fact]
    public async Task Check_nguoi_ky_khong_dai_dien_phap_luat_phai_co_uy_quyen()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.NguoiKyDaiDien.Add(new NguoiKyDaiDien
        {
            HoTen = "Lê Thu Hà", ChucVu = "Phó Tổng Giám đốc", LaDaiDienPhapLuat = false, HieuLucTu = new(2026, 1, 1),
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Unique_chi_mot_nguoi_ky_mac_dinh()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.NguoiKyDaiDien.AddRange(
            new NguoiKyDaiDien { HoTen = "A", ChucVu = "GM", LaDaiDienPhapLuat = true, HieuLucTu = new(2026, 1, 1), LaMacDinh = true },
            new NguoiKyDaiDien { HoTen = "B", ChucVu = "GM", LaDaiDienPhapLuat = true, HieuLucTu = new(2026, 1, 1), LaMacDinh = true });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}
