using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>Kiểm tra các ràng buộc dữ liệu (unique lọc soft delete, CHECK, TPH) của mô hình dữ liệu cốt lõi.</summary>
public class MoHinhDuLieuTests
{
    [Fact]
    public async Task Trung_ma_nhan_vien_bi_chan_nhung_duoc_dung_lai_sau_khi_xoa_mem()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        var (boPhanId, chucDanhId) = await TaoToChucAsync(host);

        await LuuAsync(host, db => db.NhanVien.Add(NhanVienMau("NV000001", boPhanId, chucDanhId)));
        await Assert.ThrowsAsync<DbUpdateException>(() =>
            LuuAsync(host, db => db.NhanVien.Add(NhanVienMau("NV000001", boPhanId, chucDanhId))));

        await LuuAsync(host, db => db.NhanVien.Remove(db.NhanVien.Single()));
        await LuuAsync(host, db => db.NhanVien.Add(NhanVienMau("NV000001", boPhanId, chucDanhId)));
    }

    [Fact]
    public async Task Moi_nhan_vien_chi_co_mot_hop_dong_hieu_luc()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        var (boPhanId, chucDanhId) = await TaoToChucAsync(host);
        var nhanVienId = await TaoNhanVienAsync(host, boPhanId, chucDanhId);

        await LuuAsync(host, db => db.HopDong.Add(HopDongMau("HD-01", nhanVienId, boPhanId, chucDanhId, TrangThaiHopDong.HieuLuc)));
        // HĐ nháp không bị giới hạn.
        await LuuAsync(host, db => db.HopDong.Add(HopDongMau("HD-02", nhanVienId, boPhanId, chucDanhId, TrangThaiHopDong.Nhap)));

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            LuuAsync(host, db => db.HopDong.Add(HopDongMau("HD-03", nhanVienId, boPhanId, chucDanhId, TrangThaiHopDong.HieuLuc))));
    }

    [Fact]
    public async Task Check_constraint_chan_ngay_het_han_truoc_ngay_hieu_luc_va_HD_xac_dinh_thoi_han_thieu_ngay_het_han()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        var (boPhanId, chucDanhId) = await TaoToChucAsync(host);
        var nhanVienId = await TaoNhanVienAsync(host, boPhanId, chucDanhId);

        var hetHanTruoc = HopDongMau("HD-01", nhanVienId, boPhanId, chucDanhId, TrangThaiHopDong.Nhap);
        hetHanTruoc.NgayHetHan = hetHanTruoc.NgayHieuLuc.AddDays(-1);
        await Assert.ThrowsAsync<DbUpdateException>(() => LuuAsync(host, db => db.HopDong.Add(hetHanTruoc)));

        var thieuNgayHetHan = HopDongMau("HD-02", nhanVienId, boPhanId, chucDanhId, TrangThaiHopDong.Nhap);
        thieuNgayHetHan.NgayHetHan = null;
        await Assert.ThrowsAsync<DbUpdateException>(() => LuuAsync(host, db => db.HopDong.Add(thieuNgayHetHan)));

        var khongThoiHan = HopDongMau("HD-03", nhanVienId, boPhanId, chucDanhId, TrangThaiHopDong.Nhap);
        khongThoiHan.Loai = LoaiHopDong.KhongXacDinhThoiHan;
        khongThoiHan.NgayHetHan = null;
        await LuuAsync(host, db => db.HopDong.Add(khongThoiHan));
    }

    [Fact]
    public async Task DonTu_TPH_luu_va_doc_lai_dung_kieu_con()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        var (boPhanId, chucDanhId) = await TaoToChucAsync(host);
        var nhanVienId = await TaoNhanVienAsync(host, boPhanId, chucDanhId);
        var ngay = new DateOnly(2026, 12, 24);

        await LuuAsync(host, db =>
        {
            db.DonTu.Add(new DonNghiPhep
            {
                NhanVienId = nhanVienId, LoaiNghi = LoaiNghi.PhepNam, TuNgay = ngay, DenNgay = ngay.AddDays(1), SoNgay = 2,
            });
            db.DonTu.Add(new PhieuOT
            {
                NhanVienId = nhanVienId, NgayOT = ngay, LoaiOT = LoaiOT.NgayThuong, SoGio = 3.5m, SoGioDem = 1,
                ThoiDiemBatDau = new DateTime(2026, 12, 24, 14, 0, 0, DateTimeKind.Utc),
                ThoiDiemKetThuc = new DateTime(2026, 12, 24, 17, 30, 0, DateTimeKind.Utc),
            });
        });

        await using var scope = host.CreateScope();
        var doc = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var don = await doc.DonTu.OrderBy(x => x.Id).ToListAsync();

        var nghi = Assert.IsType<DonNghiPhep>(don[0]);
        Assert.Equal(LoaiDon.NghiPhep, nghi.Loai);
        var ot = Assert.IsType<PhieuOT>(don[1]);
        Assert.Equal(LoaiDon.DangKyOT, ot.Loai);
        Assert.Equal(3.5m, ot.SoGio);
        Assert.Single(await doc.PhieuOT.ToListAsync());
    }

    [Fact]
    public async Task Phieu_OT_ket_thuc_truoc_bat_dau_bi_chan()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        var (boPhanId, chucDanhId) = await TaoToChucAsync(host);
        var nhanVienId = await TaoNhanVienAsync(host, boPhanId, chucDanhId);

        var batDau = new DateTime(2026, 12, 24, 14, 0, 0, DateTimeKind.Utc);
        await Assert.ThrowsAsync<DbUpdateException>(() => LuuAsync(host, db => db.DonTu.Add(new PhieuOT
        {
            NhanVienId = nhanVienId, NgayOT = new DateOnly(2026, 12, 24), LoaiOT = LoaiOT.NgayThuong,
            ThoiDiemBatDau = batDau, ThoiDiemKetThuc = batDau.AddHours(-1),
        })));
    }

    // ---- Helpers ----

    private static async Task LuuAsync(SqliteTestHost host, Action<AppDbContext> thaoTac)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        thaoTac(db);
        await db.SaveChangesAsync();
    }

    private static async Task<(int BoPhanId, int ChucDanhId)> TaoToChucAsync(SqliteTestHost host)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var boPhan = new BoPhan { Ma = "T-FO", Ten = "Tiền sảnh", HuongServiceCharge = true, VanHanh24x7 = true };
        var chucDanh = new ChucDanh { Ma = "T-LT", Ten = "Lễ tân", BoPhan = boPhan };
        db.ChucDanh.Add(chucDanh);
        await db.SaveChangesAsync();
        return (boPhan.Id, chucDanh.Id);
    }

    private static async Task<int> TaoNhanVienAsync(SqliteTestHost host, int boPhanId, int chucDanhId)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var nv = NhanVienMau("NV000001", boPhanId, chucDanhId);
        db.NhanVien.Add(nv);
        await db.SaveChangesAsync();
        return nv.Id;
    }

    private static NhanVien NhanVienMau(string ma, int boPhanId, int chucDanhId) => new()
    {
        MaNhanVien = ma, HoTen = "Nguyễn Văn A", NgaySinh = new DateOnly(1995, 5, 1), NgayVaoLam = new DateOnly(2026, 1, 5),
        BoPhanId = boPhanId, ChucDanhId = chucDanhId, NhomLaoDong = NhomLaoDong.XoayCa,
    };

    private static HopDong HopDongMau(string so, int nhanVienId, int boPhanId, int chucDanhId, TrangThaiHopDong trangThai) => new()
    {
        SoHopDong = so, NhanVienId = nhanVienId, BoPhanId = boPhanId, ChucDanhId = chucDanhId, TrangThai = trangThai,
        Loai = LoaiHopDong.XacDinhThoiHan, NgayKy = new DateOnly(2026, 1, 1), NgayHieuLuc = new DateOnly(2026, 1, 5),
        NgayHetHan = new DateOnly(2027, 1, 4), LuongCoBan = 8_000_000m, LuongDongBaoHiem = 6_000_000m,
    };
}
