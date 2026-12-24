using HotelHR.Application.Common;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using H = HotelHR.Domain.Enums.TrangThaiHoSoTuyenDung;
using P = HotelHR.Domain.Enums.TrangThaiPhieuNhuCau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2E.6 – tiếp nhận / tái tuyển / hủy tiếp nhận: TC-TD-11, 12, 13 (BR-22, 24, 25, 27).</summary>
public class TiepNhanServiceTests
{
    private static readonly DateOnly HomNay = new(2026, 12, 17);

    [Fact]
    public async Task Thieu_truong_bao_ma_truong_con_thieu()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var c = await DungAsync(host, soLuong: 2, tuyChinh: h => { h.SoCCCD = null; h.DiaChiThuongTru = null; });
        await host.DangNhapHrAsync();

        Assert.Equal([TruongTiepNhan.DiaChiThuongTru, TruongTiepNhan.SoCccd],
            await VoiAsync<ITiepNhanService, IReadOnlyList<string>>(host, s => s.TruongConThieuAsync(c.HoSo)));
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => TiepNhanAsync(host, c));
        Assert.Equal("THIEU_THONG_TIN_TIEP_NHAN", loi.Ma);
        Assert.Contains(TruongTiepNhan.SoCccd, loi.Message);
    }

    [Fact]
    public async Task Tiep_nhan_nv_moi_chep_du_thong_tin_qd_nhap_va_phieu_tang()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var c = await DungAsync(host, soLuong: 2);
        await host.DangNhapHrAsync();

        var kq = await TiepNhanAsync(host, c);
        Assert.False(kq.LaTaiTuyen);
        Assert.True(kq.GoiYTaoTaiKhoan);

        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var nv = await db.NhanVien.Include(n => n.ChungChi).Include(n => n.TaiLieu).SingleAsync(n => n.Id == kq.NhanVienId);
        Assert.Equal(("NV000001", "001200000777", c.Hue, c.NganHang), (nv.MaNhanVien, nv.SoCCCD, nv.NoiSinhTinhThanhId, nv.NganHangId));
        Assert.Equal((TrangThaiNhanVien.ThuViec, HomNay, c.HoSo), (nv.TrangThai, nv.NgayVaoLam, nv.HoSoTuyenDungId));
        Assert.Single(nv.ChungChi);
        Assert.Equal("ho-so-tuyen-dung/2026/12/cv.pdf", Assert.Single(nv.TaiLieu).DuongDan);

        var qd = await db.QuyetDinhNhanSu.SingleAsync(q => q.Id == kq.QuyetDinhTiepNhanId);
        Assert.Equal((LoaiQuyetDinh.TiepNhan, TrangThaiQuyetDinh.Nhap, HomNay, nv.Id), (qd.Loai, qd.TrangThai, qd.NgayHieuLuc, qd.NhanVienId));
        var phieu = await db.PhieuNhuCauTuyenDung.SingleAsync(p => p.Id == c.Phieu);
        Assert.Equal((1, P.DangTuyen), (phieu.SoDaTiepNhan, phieu.TrangThai));
        var h = await db.HoSoTuyenDung.SingleAsync(x => x.Id == c.HoSo);
        Assert.Equal((H.DaTiepNhan, nv.Id, qd.Id), (h.TrangThai, h.NhanVienId, h.QuyetDinhTiepNhanId));

        // BR-09: NV đến từ tuyển dụng không sửa trực tiếp trường công việc. BR-27: hồ sơ khóa sửa.
        var duocSua = await scope.ServiceProvider.GetRequiredService<INhanVienTruyVanService>().DuocSuaTruongCongViecAsync([nv.Id]);
        Assert.False(duocSua[nv.Id]);
        var hoSoDto = await VoiAsync<IHoSoTuyenDungTruyVanService, HoSoTuyenDungDto>(host, s => s.ChiTietAsync(c.HoSo));
        Assert.Equal("HO_SO_DA_KHOA", (await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            VoiAsync<IHoSoTuyenDungService, HoSoTuyenDungDto>(host, s => s.ChuyenTrangThaiAsync(
                new(c.HoSo, H.KhongTuyen, null, null, DongThoi.MaHoa(hoSoDto.RowVersionGoc)))))).Ma);
    }

    [Fact]
    public async Task Du_so_luong_phieu_hoan_thanh_va_slot_cuoi_bi_chiem_thi_rollback()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var c = await DungAsync(host, soLuong: 1);
        var c2 = await DungAsync(host, soLuong: 1, cccd: "001200000888");
        await host.DangNhapHrAsync();

        await TiepNhanAsync(host, c);
        Assert.Equal(P.HoanThanh, await DbAsync(host, db => db.PhieuNhuCauTuyenDung.Where(p => p.Id == c.Phieu).Select(p => p.TrangThai).SingleAsync()));

        // Người khác vừa tiếp nhận slot cuối sau khi form được mở (phiếu vẫn "đang tuyển" lúc kiểm tra) ⇒ điều kiện nguyên tử chặn.
        await DbAsync(host, db => db.PhieuNhuCauTuyenDung.Where(p => p.Id == c2.Phieu)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.SoDaTiepNhan, 1)));
        Assert.Equal("PHIEU_NHU_CAU_DA_DU_SO_LUONG", (await Assert.ThrowsAsync<LoiNghiepVuException>(() => TiepNhanAsync(host, c2))).Ma);
        Assert.Equal(H.NhanViec, await TrangThaiHoSoAsync(host, c2.HoSo));
    }

    [Fact]
    public async Task Loi_o_buoc_ghi_cuoi_rollback_toan_bo()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var c = await DungAsync(host, soLuong: 2);
        await DbAsync(host, db => db.Database.ExecuteSqlRawAsync(
            "CREATE TRIGGER chan_qd BEFORE INSERT ON QuyetDinhNhanSu BEGIN SELECT RAISE(ABORT, 'loi gia lap'); END;"));
        await host.DangNhapHrAsync();

        await Assert.ThrowsAsync<DbUpdateException>(() => TiepNhanAsync(host, c));
        Assert.Equal(0, await DbAsync(host, db => db.NhanVien.CountAsync(n => n.HoSoTuyenDungId == c.HoSo)));
        Assert.Equal(0, await DbAsync(host, db => db.PhieuNhuCauTuyenDung.Where(p => p.Id == c.Phieu).Select(p => p.SoDaTiepNhan).SingleAsync()));
        Assert.Equal(H.NhanViec, await TrangThaiHoSoAsync(host, c.HoSo));
    }

    [Fact]
    public async Task Tai_tuyen_giu_ma_cu_huy_thi_khoi_phuc_ap_dung_qd_khong_nhan_doi_lich_su()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var cu = await NhanVienMau.ThemAsync(host, "HK-BP", "HK-NVB", "Trần Thị Bình", n =>
        {
            n.SoCCCD = "001200000777";
            n.TrangThai = TrangThaiNhanVien.DaNghiViec;
            n.NgayNghiViec = new DateOnly(2025, 3, 31);
            n.GhiChuNghiViec = "Chuyển nơi ở";
        });
        var taiKhoanCu = await DbAsync(host, async db =>
        {
            var u = new HotelHR.Infrastructure.Identity.NguoiDung
            {
                UserName = "binh.cu", NormalizedUserName = "BINH.CU", NhanVienId = cu.Id, DangHoatDong = false,
                SecurityStamp = Guid.NewGuid().ToString(),
            };
            db.Users.Add(u);
            await db.SaveChangesAsync();
            return u.Id;
        });
        var c = await DungAsync(host, soLuong: 1);
        await host.DangNhapHrAsync();

        var kq = await TiepNhanAsync(host, c);
        Assert.Equal((true, cu.Id, taiKhoanCu, false), (kq.LaTaiTuyen, kq.NhanVienId, kq.TaiKhoanCanMoLaiId, kq.GoiYTaoTaiKhoan));
        var nv = await DbAsync(host, db => db.NhanVien.SingleAsync(n => n.Id == cu.Id));
        Assert.Equal((cu.MaNhanVien, TrangThaiNhanVien.ThuViec, (DateOnly?)null), (nv.MaNhanVien, nv.TrangThai, nv.NgayNghiViec));
        Assert.Equal(1, await DbAsync(host, db => db.LichSuCongTac.CountAsync(l => l.NhanVienId == cu.Id && l.LoaiThayDoi == LoaiThayDoiCongTac.TaiTuyen)));

        // Hủy tiếp nhận ⇒ NV trở lại đã nghỉ với thông tin nghỉ việc cũ; phiếu hoàn thành ⇒ đang tuyển.
        await HuyAsync(host, c.HoSo);
        nv = await DbAsync(host, db => db.NhanVien.SingleAsync(n => n.Id == cu.Id));
        Assert.Equal((TrangThaiNhanVien.DaNghiViec, new DateOnly(2025, 3, 31), "Chuyển nơi ở", (int?)null),
            (nv.TrangThai, nv.NgayNghiViec, nv.GhiChuNghiViec, nv.HoSoTuyenDungId));
        Assert.Equal(0, await DbAsync(host, db => db.LichSuCongTac.CountAsync(l => l.NhanVienId == cu.Id)));
        Assert.Equal(0, await DbAsync(host, db => db.ChungChi.CountAsync(x => x.NhanVienId == cu.Id)));
        Assert.Equal((0, P.DangTuyen), await DbAsync(host, db => db.PhieuNhuCauTuyenDung.Where(p => p.Id == c.Phieu)
            .Select(p => new ValueTuple<int, P>(p.SoDaTiepNhan, p.TrangThai)).SingleAsync()));
        Assert.Equal(H.NhanViec, await TrangThaiHoSoAsync(host, c.HoSo));

        // Tiếp nhận lại → ký → áp dụng QĐ: chỉ một dòng lịch sử (TaiTuyen) cho QĐ; sau đó không hủy được.
        kq = await TiepNhanAsync(host, c);
        var qd = await VoiAsync<IQuyetDinhTruyVanService, QuyetDinhDto>(host, s => s.ChiTietAsync(kq.QuyetDinhTiepNhanId));
        qd = await VoiAsync<IQuyetDinhService, QuyetDinhDto>(host, s => s.KyAsync(new(qd.Id, "01/2026/QĐ-TN", HomNay, "Giám đốc", "GM", DongThoi.MaHoa(qd.RowVersionGoc))));
        await VoiAsync<IApDungQuyetDinhService, QuyetDinhDto>(host, s => s.ApDungAsync(qd.Id, DongThoi.MaHoa(qd.RowVersionGoc)));
        var lichSu = await DbAsync(host, db => db.LichSuCongTac.Where(l => l.QuyetDinhId == qd.Id).ToListAsync());
        Assert.Equal(LoaiThayDoiCongTac.TaiTuyen, Assert.Single(lichSu).LoaiThayDoi);
        Assert.Equal(c.HkBp, lichSu[0].BoPhanCuId);
        Assert.Equal("KHONG_THE_HUY_TIEP_NHAN", (await Assert.ThrowsAsync<LoiNghiepVuException>(() => HuyAsync(host, c.HoSo))).Ma);
    }

    [Fact]
    public async Task Huy_tiep_nhan_nv_moi_xoa_mem_nv()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var c = await DungAsync(host, soLuong: 2);
        await host.DangNhapHrAsync();
        var kq = await TiepNhanAsync(host, c);

        Assert.Equal("THIEU_Y_KIEN", (await Assert.ThrowsAsync<LoiNghiepVuException>(() => HuyAsync(host, c.HoSo, " "))).Ma);
        var h = await HuyAsync(host, c.HoSo);
        Assert.Equal((H.NhanViec, (int?)null), (h.TrangThai, h.NhanVienId));
        Assert.False(await DbAsync(host, db => db.NhanVien.AnyAsync(n => n.Id == kq.NhanVienId)));
        Assert.Equal(TrangThaiQuyetDinh.DaHuy, await DbAsync(host, db => db.QuyetDinhNhanSu.Where(q => q.Id == kq.QuyetDinhTiepNhanId).Select(q => q.TrangThai).SingleAsync()));
        Assert.Equal(0, await DbAsync(host, db => db.PhieuNhuCauTuyenDung.Where(p => p.Id == c.Phieu).Select(p => p.SoDaTiepNhan).SingleAsync()));
    }

    [Fact] // 3D TC-TH: tiếp nhận sinh HĐ thử việc nháp; hủy tiếp nhận hủy HĐ nháp hoặc chặn khi HĐ đã ký
    public async Task Tiep_nhan_sinh_hop_dong_thu_viec_nhap_va_huy_theo()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var c = await DungAsync(host, soLuong: 3);
        await host.DangNhapHrAsync();
        var kq = await TiepNhanAsync(host, c);

        var hd = await DbAsync(host, db => db.HopDong.SingleAsync(x => x.Id == kq.HopDongNhapId));
        Assert.Equal((LoaiHopDong.ThuViec, TrangThaiHopDong.Nhap, NguonTaoHopDong.TuyenDung, kq.NhanVienId, HomNay),
            (hd.Loai, hd.TrangThai, hd.NguonTao, hd.NhanVienId, hd.NgayHieuLuc));
        Assert.Equal((HomNay.AddDays(29), 7_000_000m, 8_000_000m), (hd.NgayHetHan, hd.LuongCoBan, hd.LuongCoBanChinhThuc));

        await HuyAsync(host, c.HoSo);
        Assert.Equal(TrangThaiHopDong.DaHuy,
            await DbAsync(host, db => db.HopDong.IgnoreQueryFilters().Where(x => x.Id == hd.Id).Select(x => x.TrangThai).SingleAsync()));

        // Tiếp nhận lại, HĐ đã ký ⇒ không hủy tiếp nhận được (E6018).
        kq = await TiepNhanAsync(host, c);
        await DbAsync(host, async db =>
        {
            var x = await db.HopDong.SingleAsync(h => h.Id == kq.HopDongNhapId);
            x.TrangThai = TrangThaiHopDong.DaKy;
            return await db.SaveChangesAsync();
        });
        Assert.Equal("DA_CO_HOP_DONG_KY", (await Assert.ThrowsAsync<LoiNghiepVuException>(() => HuyAsync(host, c.HoSo))).Ma);
    }

    internal sealed record Canh(int Phieu, int HoSo, int LeTan, int NvLeTan, int Hue, int NganHang, int HkBp);

    /// <summary>Phiếu lễ tân đang tuyển + hồ sơ "nhận việc" đủ trường, có đề nghị đồng ý, 1 chứng chỉ, 1 tệp.</summary>
    internal static Task<Canh> DungAsync(SqliteTestHost host, int soLuong, string cccd = "001200000777", Action<HoSoTuyenDung>? tuyChinh = null) =>
        DbAsync(host, async db =>
        {
            int Bp(string ma) => db.BoPhan.Single(b => b.Ma == ma).Id;
            var leTan = Bp("FO-LT");
            var nvLeTan = db.ChucDanh.Single(x => x.Ma == "LT-NV").Id;
            var hue = db.TinhThanh.First(t => t.Ten == "Huế").Id;
            var nganHang = db.DanhMuc.First(d => d.LoaiDanhMuc.Ma == MaLoaiDanhMuc.NganHang).Id;
            var vn = await TuyenDungMau.DanhMucAsync(db, MaLoaiDanhMuc.QuocTich, "VN");
            var kinh = db.DanhMuc.First(d => d.LoaiDanhMuc.Ma == MaLoaiDanhMuc.DanToc).Id;
            var p = await TuyenDungMau.ThemPhieuAsync(db, soLuong: soLuong);
            var h = await TuyenDungMau.ThemHoSoAsync(db, p.Id, H.NhanViec, x =>
            {
                x.GioiTinh = GioiTinh.Nu; x.QuocTichId = vn; x.DanTocId = kinh; x.NoiSinhTinhThanhId = hue;
                x.SoCCCD = cccd; x.NgayCapCCCD = new DateOnly(2021, 5, 1); x.NoiCapCCCD = "Cục CS QLHC";
                x.DiaChiThuongTru = "12 Lê Lợi, Huế"; x.NganHangId = nganHang; x.SoTaiKhoan = "0123456789"; x.ChuTaiKhoan = "TRAN THI BINH";
                tuyChinh?.Invoke(x);
            });
            db.HoSoTuyenDungChungChi.Add(new HoSoTuyenDungChungChi { HoSoTuyenDungId = h.Id, Loai = LoaiChungChi.NgoaiNgu, Ten = "TOEIC 650", NgayCap = new DateOnly(2024, 6, 1) });
            db.HoSoTuyenDungTep.Add(new HoSoTuyenDungTep { HoSoTuyenDungId = h.Id, Loai = LoaiTaiLieu.CV, TenFile = "cv.pdf", DuongDan = "ho-so-tuyen-dung/2026/12/cv.pdf", KichThuoc = 100 });
            db.DeNghiTuyenDung.Add(new DeNghiTuyenDung
            {
                HoSoTuyenDungId = h.Id, LanDeNghi = 1, BoPhanId = leTan, ChucDanhId = nvLeTan, LoaiHinhLamViec = LoaiHinhLamViec.ToanThoiGian,
                NhomLaoDong = NhomLaoDong.XoayCa, LuongThuViec = 7_000_000, LuongChinhThuc = 8_000_000, SoNgayThuViec = 30,
                NgayVaoLamDuKien = HomNay, HanPhanHoi = HomNay, TrangThai = TrangThaiDeNghi.DongY,
            });
            await db.SaveChangesAsync();
            return new Canh(p.Id, h.Id, leTan, nvLeTan, hue, nganHang, Bp("HK-BP"));
        });

    private static async Task<KetQuaTiepNhanDto> TiepNhanAsync(SqliteTestHost host, Canh c)
    {
        var rv = await VoiAsync<IHoSoTuyenDungTruyVanService, HoSoTuyenDungDto>(host, s => s.ChiTietAsync(c.HoSo));
        var phieu = await VoiAsync<IPhieuNhuCauTruyVanService, PhieuNhuCauDto>(host, s => s.ChiTietAsync(c.Phieu));
        return await VoiAsync<ITiepNhanService, KetQuaTiepNhanDto>(host, s => s.TiepNhanAsync(new(c.HoSo, c.LeTan, c.NvLeTan, null, null,
            HomNay, LoaiHinhLamViec.ToanThoiGian, NhomLaoDong.XoayCa, DongThoi.MaHoa(rv.RowVersionGoc), DongThoi.MaHoa(phieu.RowVersionGoc))));
    }

    private static async Task<HoSoTuyenDungDto> HuyAsync(SqliteTestHost host, int hoSo, string lyDo = "Ứng viên không đến nhận việc")
    {
        var h = await VoiAsync<IHoSoTuyenDungTruyVanService, HoSoTuyenDungDto>(host, s => s.ChiTietAsync(hoSo));
        return await VoiAsync<IHuyTiepNhanService, HoSoTuyenDungDto>(host, s => s.HuyAsync(new(hoSo, lyDo, DongThoi.MaHoa(h.RowVersionGoc))));
    }

    private static Task<H> TrangThaiHoSoAsync(SqliteTestHost host, int id) =>
        DbAsync(host, db => db.HoSoTuyenDung.Where(h => h.Id == id).Select(h => h.TrangThai).SingleAsync());

    private static async Task<T> VoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> f) where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<TService>());
    }

    private static async Task<T> DbAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }
}
