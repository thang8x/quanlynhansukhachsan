using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>Ràng buộc dữ liệu của quyết định nhân sự, bổ nhiệm, BHXH, thuế TNCN, hồ sơ kê khai (PRD §3.6, §7.5–§7.7).</summary>
public class QuyetDinhBaoHiemThueTests
{
    [Fact]
    public async Task So_quyet_dinh_la_duy_nhat_va_lien_ket_hai_chieu_voi_phu_luc()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        var (nhanVienId, boPhanId, chucDanhId) = await TaoNhanVienAsync(host);

        await LuuAsync(host, db => db.QuyetDinhNhanSu.Add(QuyetDinhMau("01/2026/QĐ-GM", nhanVienId)));
        await Assert.ThrowsAsync<DbUpdateException>(() =>
            LuuAsync(host, db => db.QuyetDinhNhanSu.Add(QuyetDinhMau("01/2026/QĐ-GM", nhanVienId))));

        // Quyết định đổi lương → phụ lục HĐ (FK vòng QĐ ↔ phụ lục, cả hai Restrict).
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var qd = await db.QuyetDinhNhanSu.SingleAsync();
        var hopDong = new HopDong
        {
            SoHopDong = "HD001", NhanVienId = nhanVienId, BoPhanId = boPhanId, ChucDanhId = chucDanhId,
            Loai = LoaiHopDong.KhongXacDinhThoiHan, TrangThai = TrangThaiHopDong.HieuLuc,
            NgayKy = new DateOnly(2026, 1, 1), NgayHieuLuc = new DateOnly(2026, 1, 5), LuongCoBan = 8_000_000m, LuongDongBaoHiem = 6_000_000m,
        };
        var phuLuc = new PhuLucHopDong
        {
            HopDong = hopDong, SoPhuLuc = "PL001", NgayKy = new DateOnly(2026, 6, 1), NgayHieuLuc = new DateOnly(2026, 7, 1),
            LuongCoBanMoi = 10_000_000m, QuyetDinhId = qd.Id,
        };
        db.PhuLucHopDong.Add(phuLuc);
        await db.SaveChangesAsync();
        qd.PhuLucHopDongId = phuLuc.Id;
        qd.TrangThai = TrangThaiQuyetDinh.DaApDung;
        await db.SaveChangesAsync();

        Assert.Equal(qd.Id, (await db.PhuLucHopDong.AsNoTracking().SingleAsync()).QuyetDinhId);
    }

    [Fact]
    public async Task Nhiem_ky_bo_nhiem_kiem_tra_ngay_va_chi_mot_chuc_vu_chinh_dang_mo()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        var (nhanVienId, boPhanId, _) = await TaoNhanVienAsync(host);
        int qdId = 0;
        await LuuAsync(host, db =>
        {
            var qd = QuyetDinhMau("02/2026/QĐ-GM", nhanVienId);
            db.QuyetDinhNhanSu.Add(qd);
            db.SaveChanges();
            qdId = qd.Id;
        });
        // ChucVu 2 = Trưởng bộ phận, 4 = Trưởng ca (seed HasData).
        BoNhiemChucVu NhiemKy(int chucVuId, bool kiemNhiem, DateOnly? den = null) => new()
        {
            NhanVienId = nhanVienId, ChucVuId = chucVuId, BoPhanId = boPhanId, TuNgay = new DateOnly(2026, 7, 1),
            DenNgay = den, LaKiemNhiem = kiemNhiem, QuyetDinhBoNhiemId = qdId,
        };

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            LuuAsync(host, db => db.BoNhiemChucVu.Add(NhiemKy(2, false, new DateOnly(2026, 6, 30)))));

        await LuuAsync(host, db => db.BoNhiemChucVu.Add(NhiemKy(2, false)));
        await LuuAsync(host, db => db.BoNhiemChucVu.Add(NhiemKy(4, true))); // kiêm nhiệm: không giới hạn
        await Assert.ThrowsAsync<DbUpdateException>(() =>
            LuuAsync(host, db => db.BoNhiemChucVu.Add(NhiemKy(4, false))));
    }

    [Fact]
    public async Task Ho_so_ke_khai_duy_nhat_theo_ky_va_lan_bo_sung()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        HoSoKeKhai HoSo(int? thang, int? quy, int lan) => new()
        {
            Loai = LoaiHoSoKeKhai.ThueKhauTru, Nam = 2026, Thang = thang, Quy = quy, LanBoSung = lan,
            TuNgay = new DateOnly(2026, 1, 1), DenNgay = new DateOnly(2026, 3, 31),
        };

        // Unique (Loai, Nam, Thang, Quy, LanBoSung): SQLite coi NULL khác nhau nên chỉ kiểm tra metadata;
        // SQL Server coi NULL bằng nhau → chặn trùng kỳ (đã kiểm chứng bằng script trên SQL Server).
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var ix = db.Model.FindEntityType(typeof(HoSoKeKhai))!.GetIndexes().Single(x => x.GetDatabaseName() == "UX_HoSoKeKhai_Ky");
            Assert.True(ix.IsUnique);
            Assert.Equal(["Loai", "Nam", "Thang", "Quy", "LanBoSung"], ix.Properties.Select(p => p.Name));
        }

        await LuuAsync(host, db => db.HoSoKeKhai.Add(HoSo(null, 1, 0)));
        await LuuAsync(host, db => db.HoSoKeKhai.Add(HoSo(null, 1, 1))); // tờ khai bổ sung lần 1
        // CHECK: tháng 1–12, quý 1–4, không đồng thời tháng và quý.
        await Assert.ThrowsAsync<DbUpdateException>(() => LuuAsync(host, db => db.HoSoKeKhai.Add(HoSo(13, null, 0))));
        await Assert.ThrowsAsync<DbUpdateException>(() => LuuAsync(host, db => db.HoSoKeKhai.Add(HoSo(null, 5, 0))));
        await Assert.ThrowsAsync<DbUpdateException>(() => LuuAsync(host, db => db.HoSoKeKhai.Add(HoSo(1, 1, 0))));
    }

    [Fact]
    public async Task Ho_so_BH_thue_cua_nhan_vien_co_mac_dinh_hop_le()
    {
        await using var host = await SqliteTestHost.CreateAsync(seed: false);
        var (nhanVienId, _, _) = await TaoNhanVienAsync(host);

        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var nv = await db.NhanVien.SingleAsync(x => x.Id == nhanVienId);
        Assert.Equal(TrangThaiBaoHiem.ChuaThamGia, nv.TrangThaiBaoHiem);
        Assert.Equal(TinhTrangCuTru.CuTru, nv.TinhTrangCuTru);

        db.HoSoThueNam.Add(new HoSoThueNam { NhanVienId = nhanVienId, Nam = 2026, UyQuyenQuyetToan = true });
        await db.SaveChangesAsync();
        db.HoSoThueNam.Add(new HoSoThueNam { NhanVienId = nhanVienId, Nam = 2026 });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Quyen_quyet_dinh_bao_hiem_thue_khop_ma_tran_A6()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var maTran = await db.VaiTroQuyen.Where(x => x.QuyenId >= 38)
            .Select(x => new { x.VaiTroId, x.Quyen.Ma, x.PhamVi }).ToListAsync();
        string CapCho(string quyen) => string.Join(' ', maTran.Where(x => x.Ma == quyen).OrderBy(x => x.VaiTroId)
            .Select(x => $"{x.VaiTroId}{x.PhamVi switch { PhamViDuLieu.CaNhan => 'C', PhamViDuLieu.BoPhan => 'B', _ => 'T' }}"));

        Assert.Equal("1T 2T 3B 5T 6C", CapCho(DanhSachQuyen.QuyetDinhXem));
        Assert.Equal("2T", CapCho(DanhSachQuyen.QuyetDinhQuanLy));
        Assert.Equal("5T", CapCho(DanhSachQuyen.QuyetDinhKy));
        Assert.Equal("2T 4T 5T 6C", CapCho(DanhSachQuyen.BaoHiemXem));
        Assert.Equal("2T", CapCho(DanhSachQuyen.BaoHiemQuanLy));
        Assert.Equal("2T 4T 5T 6C", CapCho(DanhSachQuyen.ThueXem));
        Assert.Equal("4T", CapCho(DanhSachQuyen.ThueQuanLy));
        Assert.Equal(5, await db.ChucVu.CountAsync());
    }

    // ---- Helpers ----

    private static QuyetDinhNhanSu QuyetDinhMau(string so, int nhanVienId) => new()
    {
        SoQuyetDinh = so, Loai = LoaiQuyetDinh.BoNhiem, NhanVienId = nhanVienId,
        NgayKy = new DateOnly(2026, 6, 20), NgayHieuLuc = new DateOnly(2026, 7, 1), ChucVuId = 2, LuongCoBanMoi = 10_000_000m,
    };

    private static async Task LuuAsync(SqliteTestHost host, Action<AppDbContext> thaoTac)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        thaoTac(db);
        await db.SaveChangesAsync();
    }

    private static async Task<(int NhanVienId, int BoPhanId, int ChucDanhId)> TaoNhanVienAsync(SqliteTestHost host)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var boPhan = new BoPhan { Ma = "T-FO", Ten = "Tiền sảnh" };
        var chucDanh = new ChucDanh { Ma = "T-LT", Ten = "Lễ tân", BoPhan = boPhan };
        var nv = new NhanVien
        {
            MaNhanVien = "NV000001", HoTen = "Nguyễn Văn A", NgaySinh = new DateOnly(1995, 5, 1), NgayVaoLam = new DateOnly(2026, 1, 5),
            BoPhan = boPhan, ChucDanh = chucDanh, NhomLaoDong = NhomLaoDong.XoayCa,
        };
        db.NhanVien.Add(nv);
        await db.SaveChangesAsync();
        return (nv.Id, boPhan.Id, chucDanh.Id);
    }
}
