using HotelHR.Application.Common;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2B.3 – tạo trực tiếp, cập nhật theo tab, hồ sơ của tôi (FR-NV-04/05, FR-CN-02; BR-01/02/03/06/08/09/13).</summary>
public class NhanVienGhiServiceTests
{
    private static async Task<(SqliteTestHost Host, IdSeed Id)> TaoAsync(PhamViDuLieu phamViSua = PhamViDuLieu.ToanKhachSan)
    {
        var host = await SqliteTestHost.CreateAsync();
        host.CurrentUser.DangNhap(null,
            (DanhSachQuyen.NhanVienXem, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.NhanVienTao, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.NhanVienSua, phamViSua));
        await using var scope = host.CreateScope();
        return (host, await IdSeed.DocAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>()));
    }

    private static async Task<T> GhiAsync<T>(SqliteTestHost host, Func<INhanVienGhiService, Task<T>> thaoTac)
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<INhanVienGhiService>());
    }

    private static async Task<string> MaLoiAsync(SqliteTestHost host, Func<INhanVienGhiService, Task> thaoTac) =>
        (await Assert.ThrowsAsync<LoiNghiepVuException>(() => GhiAsync(host, async s => { await thaoTac(s); return 0; }))).Ma;

    [Fact]
    public async Task Tao_truc_tiep_sinh_ma_chuan_hoa_va_ghi_ly_do()
    {
        var (host, id) = await TaoAsync();
        await using var _ = host;

        var nv = await GhiAsync(host, s => s.TaoAsync(id.TaoHopLe()));

        Assert.Equal("NV000001", nv.MaNhanVien);
        Assert.Equal("Trần Thị Bình", nv.HoTen);
        Assert.Equal("tran thi binh", nv.TenKhongDau);
        Assert.Equal(id.VietNam, nv.QuocTichId); // mặc định Việt Nam
        Assert.Equal(NhomLaoDong.XoayCa, nv.NhomLaoDong); // mặc định theo bộ phận lễ tân
        Assert.Equal("0901234567", nv.SoDienThoai);
        Assert.Equal("TRAN THI BINH", nv.ChuTaiKhoan);
        Assert.Equal(TrangThaiNhanVien.ThuViec, nv.TrangThai);

        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var audit = await db.AuditLog.Where(a => a.TenBang == "NhanVien" && a.GiaTriMoi!.Contains("LyDoKhoiTao")).SingleAsync();
        Assert.Contains("Nhập dữ liệu ban đầu khi triển khai", audit.GiaTriMoi);
        Assert.False(await db.LichSuCongTac.AnyAsync()); // không có QĐ tiếp nhận
    }

    [Fact]
    public async Task Ma_khong_tai_su_dung_sau_khi_xoa_mem()
    {
        var (host, id) = await TaoAsync();
        await using var _ = host;
        var nv1 = await GhiAsync(host, s => s.TaoAsync(id.TaoHopLe("001099000111")));
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.NhanVien.Remove(await db.NhanVien.SingleAsync(x => x.Id == nv1.Id));
            await db.SaveChangesAsync();
        }

        var nv2 = await GhiAsync(host, s => s.TaoAsync(id.TaoHopLe("001099000111"))); // CCCD của NV đã xóa dùng lại được
        Assert.Equal("NV000002", nv2.MaNhanVien);
    }

    [Fact]
    public async Task Vi_pham_quy_tac_bi_chan_dung_ma_loi()
    {
        var (host, id) = await TaoAsync();
        await using var _ = host;
        var hopLe = id.TaoHopLe();
        await GhiAsync(host, s => s.TaoAsync(hopLe));

        Assert.Equal("CCCD_DA_TON_TAI", await MaLoiAsync(host, s => s.TaoAsync(hopLe)));
        Assert.Equal("CHUA_DU_TUOI_LAO_DONG", await MaLoiAsync(host, s => s.TaoAsync(id.TaoHopLe("001099000222") with
        {
            DinhDanh = hopLe.DinhDanh with { NgaySinh = new DateOnly(2012, 1, 1) },
        })));
        Assert.Equal("NOI_SINH_BAT_BUOC", await MaLoiAsync(host, s => s.TaoAsync(id.TaoHopLe("001099000333") with
        {
            NhanThan = hopLe.NhanThan with { NoiSinhTinhThanhId = null },
        })));
        Assert.Equal("CHUC_DANH_KHONG_THUOC_BO_PHAN", await MaLoiAsync(host, s => s.TaoAsync(id.TaoHopLe("001099000444") with
        {
            CongViec = hopLe.CongViec with { ChucDanhId = id.ChucDanhBuong },
        })));
        Assert.Equal("DANH_MUC_SAI_LOAI", await MaLoiAsync(host, s => s.TaoAsync(id.TaoHopLe("001099000555") with
        {
            NhanThan = hopLe.NhanThan with { DanTocId = id.PhatGiao },
        })));
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(host, s => s.TaoAsync(id.TaoHopLe("12345"))));
        Assert.Equal(KiemTra.MaLoi, await MaLoiAsync(host, s => s.TaoAsync(id.TaoHopLe("001099000666") with
        {
            LienHe = hopLe.LienHe with { SoDienThoai = "12345" },
        })));
    }

    [Fact]
    public async Task Nguoi_nuoc_ngoai_khong_can_tinh_noi_sinh_nhung_can_chi_tiet()
    {
        var (host, id) = await TaoAsync();
        await using var _ = host;
        var hopLe = id.TaoHopLe();
        var nuocNgoai = hopLe with
        {
            NhanThan = new NhanThanNhanVienLenh(id.MyQuocTich, null, null, null, null, null, "Boston, Hoa Kỳ", null, null),
            GiayTo = null,
        };

        var nv = await GhiAsync(host, s => s.TaoAsync(nuocNgoai));
        Assert.Null(nv.SoCCCD);
        Assert.Equal("NOI_SINH_BAT_BUOC", await MaLoiAsync(host, s => s.TaoAsync(nuocNgoai with
        {
            NhanThan = nuocNgoai.NhanThan with { NoiSinhChiTiet = null },
        })));
    }

    [Fact]
    public async Task Cap_nhat_theo_tab_va_truong_cong_viec_theo_BR09()
    {
        var (host, id) = await TaoAsync();
        await using var _ = host;
        var nv = await GhiAsync(host, s => s.TaoAsync(id.TaoHopLe()));
        var congViec = new CongViecNhanVienLenh(id.BoPhanBuong, id.ChucDanhBuong, null, null, nv.NgayVaoLam,
            LoaiHinhLamViec.ToanThoiGian, null);

        // Chưa có lịch sử công tác ⇒ HR sửa sai nhập liệu khởi tạo được.
        var sua = await GhiAsync(host, s => s.CapNhatAsync(new CapNhatNhanVienLenh(nv.Id, "", null, null, null, null,
            new LienHeNhanVienLenh("0987654321", null, null, null, null, null), null, congViec)));
        Assert.Equal(id.BoPhanBuong, sua.BoPhanId);
        Assert.Equal("0987654321", sua.SoDienThoai);
        Assert.Equal("Trần Thị Bình", sua.HoTen); // tab không gửi giữ nguyên

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.LichSuCongTac.Add(new LichSuCongTac
            {
                NhanVienId = nv.Id, LoaiThayDoi = LoaiThayDoiCongTac.DieuChuyen, NgayHieuLuc = new DateOnly(2026, 12, 10),
            });
            await db.SaveChangesAsync();
        }
        Assert.Equal("TRUONG_CONG_VIEC_DOI_QUA_QUYET_DINH", await MaLoiAsync(host, s => s.CapNhatAsync(
            new CapNhatNhanVienLenh(nv.Id, "", null, null, null, null, null, null, congViec with { BoPhanId = id.BoPhanLeTan, ChucDanhId = id.ChucDanhLeTan }))));
        // Gửi lại đúng giá trị cũ (không đổi trường công việc) vẫn hợp lệ.
        await GhiAsync(host, s => s.CapNhatAsync(new CapNhatNhanVienLenh(nv.Id, "", null, null, null, null, null, null, congViec)));
    }

    [Fact]
    public async Task Pham_vi_bo_phan_khong_sua_duoc_tab_nhay_cam_nhung_sua_duoc_lien_he()
    {
        var (host, id) = await TaoAsync();
        await using var _ = host;
        var nv = await GhiAsync(host, s => s.TaoAsync(id.TaoHopLe()));
        var tbp = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Trưởng Lễ Tân");
        host.CurrentUser.DangNhap(tbp.Id,
            (DanhSachQuyen.NhanVienXem, PhamViDuLieu.BoPhan), (DanhSachQuyen.NhanVienSua, PhamViDuLieu.BoPhan));

        Assert.Equal("KHONG_DU_QUYEN", await MaLoiAsync(host, s => s.CapNhatAsync(new CapNhatNhanVienLenh(
            nv.Id, "", null, null, new GiayToNhanVienLenh("••••••••0111", null, null, null), null, null, null, null))));
        Assert.Equal("KHONG_DU_QUYEN", await MaLoiAsync(host, s => s.CapNhatAsync(new CapNhatNhanVienLenh(
            nv.Id, "", null, null, null, null, null, new NganHangNhanVienLenh(null, null, "••••6789", null), null))));

        var sua = await GhiAsync(host, s => s.CapNhatAsync(new CapNhatNhanVienLenh(nv.Id, "", null, null, null, null,
            new LienHeNhanVienLenh("0987654321", null, null, null, null, null), null, null)));
        Assert.Equal("0987654321", sua.SoDienThoai);
        Assert.Equal("001099000111", sua.SoCCCD);

        // Người phụ thuộc: thêm được (chưa có dữ liệu che), sửa thì không (CCCD/MST bị che – D4).
        await using var scope = host.CreateScope();
        var npt = scope.ServiceProvider.GetRequiredService<INguoiPhuThuocService>();
        var them = await npt.ThemAsync(new ThemNguoiPhuThuocLenh(
            nv.Id, "Con A", id.Con, null, null, null, new DateOnly(2026, 1, 1), null));
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => npt.CapNhatAsync(new CapNhatNguoiPhuThuocLenh(
            them.Id, "Con A", id.Con, null, null, null, new DateOnly(2026, 1, 1), null, them.RowVersion)));
        Assert.Equal("KHONG_DU_QUYEN", loi.Ma);
    }

    [Fact]
    public async Task Pham_vi_ca_nhan_khong_dung_cap_nhat_nhan_vien_ma_dung_ho_so_cua_toi()
    {
        var (host, id) = await TaoAsync(PhamViDuLieu.CaNhan);
        await using var _ = host;
        var nv = await GhiAsync(host, s => s.TaoAsync(id.TaoHopLe()));
        host.CurrentUser.DangNhap(nv.Id, (DanhSachQuyen.NhanVienSua, PhamViDuLieu.CaNhan));

        Assert.Equal("TRUONG_KHONG_DUOC_TU_SUA", await MaLoiAsync(host, s => s.CapNhatAsync(new CapNhatNhanVienLenh(
            nv.Id, "", null, null, new GiayToNhanVienLenh("001099999999", null, null, null), null, null, null, null))));

        var sua = await GhiAsync(host, s => s.CapNhatHoSoCuaToiAsync(
            new CapNhatHoSoCuaToiLenh("0912345678", "moi@example.com", "12 Lý Thường Kiệt", "Mẹ", "0909000111", "")));
        Assert.Equal("0912345678", sua.SoDienThoai);
        Assert.Equal("12 Lý Thường Kiệt", sua.DiaChiTamTru);
        Assert.Equal("001099000111", sua.SoCCCD);

        host.CurrentUser.DangNhap(null, (DanhSachQuyen.NhanVienSua, PhamViDuLieu.CaNhan));
        Assert.Equal("CHUA_LIEN_KET_HO_SO", await MaLoiAsync(host, s => s.CapNhatHoSoCuaToiAsync(
            new CapNhatHoSoCuaToiLenh("0912345678", null, null, null, null, ""))));
    }

    [Fact]
    public async Task Nguoi_phu_thuoc_khoang_ngay_va_khong_xoa_khi_da_dang_ky()
    {
        var (host, id) = await TaoAsync();
        await using var _ = host;
        var nv = await GhiAsync(host, s => s.TaoAsync(id.TaoHopLe()));
        await using var scope = host.CreateScope();
        var npt = scope.ServiceProvider.GetRequiredService<INguoiPhuThuocService>();

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => npt.ThemAsync(new ThemNguoiPhuThuocLenh(
            nv.Id, "Con A", id.Con, null, null, null, new DateOnly(2026, 1, 1), new DateOnly(2025, 1, 1))));
        Assert.Equal("KHOANG_NGAY_KHONG_HOP_LE", loi.Ma);
        loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => npt.ThemAsync(new ThemNguoiPhuThuocLenh(
            nv.Id, "Con A", id.Kinh, null, null, null, new DateOnly(2026, 1, 1), null)));
        Assert.Equal("DANH_MUC_SAI_LOAI", loi.Ma);

        var them = await npt.ThemAsync(new ThemNguoiPhuThuocLenh(
            nv.Id, "trần bảo an", id.Con, new DateOnly(2020, 2, 2), null, null, new DateOnly(2026, 1, 1), null));
        Assert.Equal("Trần Bảo An", them.HoTen);

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        (await db.NguoiPhuThuoc.SingleAsync(x => x.Id == them.Id)).TrangThaiDangKy = TrangThaiDangKyNPT.DaCoMST;
        await db.SaveChangesAsync();
        loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => npt.XoaAsync(them.Id));
        Assert.Equal("NGUOI_PHU_THUOC_DA_DANG_KY", loi.Ma);

        var ketThuc = await npt.KetThucGiamTruAsync(them.Id, new DateOnly(2026, 12, 31), "");
        Assert.Equal(new DateOnly(2026, 12, 31), ketThuc.GiamTruDenNgay);
    }

    [Theory]
    [InlineData("001095001234", "••••••••1234")]
    [InlineData("123", "•••")]
    [InlineData(null, null)]
    public void Che_giu_4_ky_tu_cuoi(string? vao, string? ra) => Assert.Equal(ra, CheThongTin.Che(vao));
}
