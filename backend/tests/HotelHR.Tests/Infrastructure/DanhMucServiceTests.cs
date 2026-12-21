using HotelHR.Application.Common;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B2A.1 – FR-DM-01…05: danh mục dùng chung & tỉnh thành.</summary>
public class DanhMucServiceTests
{
    private static async Task<T> VoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> thaoTac)
        where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<TService>());
    }

    [Fact]
    public async Task Seed_63_tinh_thanh_34_hien_hanh_ten_cu_tro_don_vi_hien_hanh()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var hienHanh = await VoiAsync<ITinhThanhService, IReadOnlyList<TinhThanhDto>>(host, s => s.DanhSachAsync(false));
        var tatCa = await VoiAsync<ITinhThanhService, IReadOnlyList<TinhThanhDto>>(host, s => s.DanhSachAsync(true));

        Assert.Equal(34, hienHanh.Count);
        Assert.Equal(63, tatCa.Count);
        Assert.Equal(6, hienHanh.Count(t => t.LoaiDonVi == LoaiDonViHanhChinh.ThanhPho));
        Assert.Equal(hienHanh.Count, hienHanh.Select(t => t.Ma).Distinct().Count());
        Assert.Equal(tatCa.Take(34).Select(t => t.Id), hienHanh.Select(t => t.Id)); // tên cũ xếp sau

        var idHienHanh = hienHanh.Select(t => t.Id).ToHashSet();
        Assert.All(tatCa.Where(t => !t.ConHieuLuc), t =>
        {
            Assert.Contains(t.SapNhapVaoId!.Value, idHienHanh);
            Assert.Equal(new DateOnly(2025, 6, 30), t.NgayHetHieuLuc);
        });

        var haGiang = tatCa.Single(t => t.Ten == "Hà Giang");
        Assert.Equal("Tuyên Quang", tatCa.Single(t => t.Id == haGiang.SapNhapVaoId).Ten);
    }

    [Fact]
    public async Task Danh_muc_theo_loai_sap_theo_thu_tu_va_dem_muc()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var loai = await VoiAsync<IDanhMucService, IReadOnlyList<LoaiDanhMucDto>>(host, s => s.DanhSachLoaiAsync());
        var danToc = await VoiAsync<IDanhMucService, IReadOnlyList<DanhMucDto>>(host,
            s => s.TheoLoaiAsync(MaLoaiDanhMuc.DanToc, true));

        Assert.Equal(danToc.Count, loai.Single(l => l.Ma == MaLoaiDanhMuc.DanToc).SoMuc);
        Assert.Equal(danToc.OrderBy(d => d.ThuTu).Select(d => d.Id), danToc.Select(d => d.Id));
    }

    [Fact]
    public async Task Them_sua_ngung_muc_danh_muc()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var moi = await VoiAsync<IDanhMucService, DanhMucDto>(host,
            s => s.TaoAsync(new TaoDanhMucLenh(MaLoaiDanhMuc.NganHang, " TEST ", "Ngân hàng thử", null, null, null)));
        Assert.Equal("TEST", moi.Ma);

        var trung = await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync<IDanhMucService, DanhMucDto>(host,
            s => s.TaoAsync(new TaoDanhMucLenh(MaLoaiDanhMuc.NganHang, "TEST", "Trùng", null, null, null))));
        Assert.Equal("MA_DANH_MUC_DA_TON_TAI", trung.Ma);

        var sua = await VoiAsync<IDanhMucService, DanhMucDto>(host,
            s => s.CapNhatAsync(new CapNhatDanhMucLenh(moi.Id, "TEST", "Đã sửa", "TS", 1, "ghi chú", moi.RowVersion)));
        Assert.Equal("Đã sửa", sua.Ten);

        await VoiAsync<IDanhMucService, DanhMucDto>(host, s => s.NgungAsync(moi.Id, true));
        var dangHoatDong = await VoiAsync<IDanhMucService, IReadOnlyList<DanhMucDto>>(host,
            s => s.TheoLoaiAsync(MaLoaiDanhMuc.NganHang, true));
        var tatCa = await VoiAsync<IDanhMucService, IReadOnlyList<DanhMucDto>>(host,
            s => s.TheoLoaiAsync(MaLoaiDanhMuc.NganHang, false));
        Assert.DoesNotContain(dangHoatDong, d => d.Id == moi.Id);
        Assert.Contains(tatCa, d => d.Id == moi.Id && !d.DangHoatDong);
    }

    [Fact]
    public async Task Loai_khong_cho_them_bi_chan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            (await db.LoaiDanhMuc.SingleAsync(l => l.Ma == MaLoaiDanhMuc.QuocTich)).ChoPhepThem = false;
            await db.SaveChangesAsync();
        }

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync<IDanhMucService, DanhMucDto>(host,
            s => s.TaoAsync(new TaoDanhMucLenh(MaLoaiDanhMuc.QuocTich, "XX", "Thử", null, null, null))));
        Assert.Equal("LOAI_DANH_MUC_KHONG_CHO_THEM", loi.Ma);
    }

    [Fact]
    public async Task Danh_dau_het_hieu_luc_bat_buoc_chon_don_vi_tiep_nhan()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var caoBang = (await VoiAsync<ITinhThanhService, IReadOnlyList<TinhThanhDto>>(host, s => s.DanhSachAsync(false)))
            .Single(t => t.Ten == "Cao Bằng");
        var thaiNguyen = (await VoiAsync<ITinhThanhService, IReadOnlyList<TinhThanhDto>>(host, s => s.DanhSachAsync(false)))
            .Single(t => t.Ten == "Thái Nguyên");

        var thieu = await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync<ITinhThanhService, TinhThanhDto>(host,
            s => s.CapNhatAsync(new CapNhatTinhThanhLenh(caoBang.Id, caoBang.Ma, caoBang.Ten, false, null, null, caoBang.RowVersion))));
        Assert.Equal("TINH_THANH_THIEU_DON_VI_SAP_NHAP", thieu.Ma);

        // Đơn vị đang là nơi tiếp nhận tên cũ (Bắc Kạn → Thái Nguyên) không đánh dấu hết hiệu lực được.
        var dangTiepNhan = await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync<ITinhThanhService, TinhThanhDto>(host,
            s => s.CapNhatAsync(new CapNhatTinhThanhLenh(
                thaiNguyen.Id, thaiNguyen.Ma, thaiNguyen.Ten, false, null, caoBang.Id, thaiNguyen.RowVersion))));
        Assert.Equal("DU_LIEU_KHONG_HOP_LE", dangTiepNhan.Ma);

        var kq = await VoiAsync<ITinhThanhService, TinhThanhDto>(host, s => s.CapNhatAsync(new CapNhatTinhThanhLenh(
            caoBang.Id, caoBang.Ma, caoBang.Ten, false, new DateOnly(2030, 1, 1), thaiNguyen.Id, caoBang.RowVersion)));
        Assert.False(kq.ConHieuLuc);
        Assert.Equal(thaiNguyen.Id, kq.SapNhapVaoId);
        Assert.Equal(33, (await VoiAsync<ITinhThanhService, IReadOnlyList<TinhThanhDto>>(host, s => s.DanhSachAsync(false))).Count);
    }

    [Fact]
    public async Task Rowversion_sai_dinh_dang_bao_du_lieu_da_thay_doi()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var muc = (await VoiAsync<IDanhMucService, IReadOnlyList<DanhMucDto>>(host,
            s => s.TheoLoaiAsync(MaLoaiDanhMuc.NganHang, true)))[0];
        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync<IDanhMucService, DanhMucDto>(host,
            s => s.CapNhatAsync(new CapNhatDanhMucLenh(muc.Id, muc.Ma, muc.Ten, null, 1, null, "không-phải-base64"))));
        Assert.Equal("DU_LIEU_DA_THAY_DOI", loi.Ma);
    }

    [Fact]
    public async Task Muc_he_thong_tuyen_dung_khong_ngung_va_khong_doi_ma_duoc()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        int id;
        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            id = await TuyenDungMau.DanhMucAsync(db, MaLoaiDanhMuc.LyDoKhongTuyen, MaDanhMucHeThong.TuChoiDeNghi);
        }

        var loi = await Assert.ThrowsAsync<LoiNghiepVuException>(() =>
            VoiAsync<IDanhMucService, DanhMucDto>(host, s => s.NgungAsync(id, true)));
        Assert.Equal(DanhMucService.MaLoiMucHeThong, loi.Ma);
        // Đổi tên vẫn được, đổi mã thì không.
        var doiMa = await Assert.ThrowsAsync<LoiNghiepVuException>(() => VoiAsync<IDanhMucService, DanhMucDto>(host,
            s => s.CapNhatAsync(new CapNhatDanhMucLenh(id, "KHAC_2", "Từ chối", null, 1, null, ""))));
        Assert.Equal(DanhMucService.MaLoiMucHeThong, doiMa.Ma);
        var doiTen = await VoiAsync<IDanhMucService, DanhMucDto>(host,
            s => s.CapNhatAsync(new CapNhatDanhMucLenh(id, MaDanhMucHeThong.TuChoiDeNghi, "Ứng viên từ chối đề nghị", null, 6, null, "")));
        Assert.Equal("Ứng viên từ chối đề nghị", doiTen.Ten);
    }
}
