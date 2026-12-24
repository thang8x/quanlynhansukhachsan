using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using static HotelHR.Tests.Common.HopDongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>
/// Điều chỉnh lập HĐ (analyze/dieu-chinh-lap-hop-dong-api-analysis): nhóm lao động trên HĐ (P1), lương thử việc theo tỷ lệ (P2),
/// đơn vị tính phụ cấp (P3).
/// </summary>
public class DieuChinhLapHopDongTests
{
    private static Task<LoaiPhuCapDto> TaoLoaiAsync(SqliteTestHost host, string ma, DonViTinhPhuCap dv,
        CoSoTinhPhuCap? coSo = null, bool tinhBh = true) =>
        DungAsync<ILoaiPhuCapService, LoaiPhuCapDto>(host, s => s.TaoAsync(
            new ThongTinLoaiPhuCapLenh(ma, ma, true, tinhBh, CachTinhPhuCap.TheoThang, null, dv, coSo)));

    [Fact] // P2 + Q4: lương thử việc tự tính, làm tròn 2 số lẻ; lưu cả lương chính thức và tỷ lệ
    public async Task Thu_viec_tinh_luong_theo_ty_le_luong_chinh_thuc()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var lenh = Lenh(nv, LoaiHopDong.ThuViec) with
        {
            LuongCoBanChinhThuc = 10_000_001m, LuongHieuQuaChinhThuc = 3_333_333m, TyLeLuongThuViec = 85m,
            LuongCoBan = 1m, LuongHieuQua = 1m, LuongDongBaoHiem = 8_000_000m, // CB / HQ gửi lên bị tính lại
        };

        var hd = (await TaoAsync(host, nv.Id, lenh)).HopDong;

        Assert.Equal((8_500_000.85m, 2_833_333.05m), (hd.LuongCoBan, hd.LuongHieuQua));
        Assert.Equal((10_000_001m, 3_333_333m, 85m), (hd.LuongCoBanChinhThuc, hd.LuongHieuQuaChinhThuc, hd.TyLeLuongThuViec));
        Assert.Equal(13_333_334m, hd.LuongChinhThucDuKien);
        var nv2 = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Trần Thị Bình");
        Assert.Equal(MaLoiHopDong.LuongThuViecDuoiTyLe, // BLLĐ Điều 26
            await LoiAsync(() => TaoAsync(host, nv2.Id, lenh with { TyLeLuongThuViec = 80m })));
    }

    [Fact] // P2: HĐ chính thức bỏ các trường chỉ dùng cho thử việc
    public async Task Hop_dong_chinh_thuc_bo_truong_thu_viec()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hd = (await TaoAsync(host, nv.Id, Lenh(nv) with { TyLeLuongThuViec = 90m, LuongCoBanChinhThuc = 1m })).HopDong;
        Assert.Equal(10_000_000m, hd.LuongCoBan);
        Assert.Null(hd.TyLeLuongThuViec);
        Assert.Null(hd.LuongCoBanChinhThuc);
        Assert.Null(hd.LuongChinhThucDuKien);
    }

    [Fact] // P1: nhóm mặc định theo hồ sơ; khác hồ sơ ⇒ W6009 (không chặn); lọc danh sách theo nhóm
    public async Task Nhom_lao_dong_mac_dinh_theo_ho_so_va_canh_bao_khi_khac()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");

        var macDinh = await TaoAsync(host, nv.Id, Lenh(nv));
        Assert.Equal(nv.NhomLaoDong, macDinh.HopDong.NhomLaoDong);
        Assert.DoesNotContain(MaCanhBaoHopDong.NhomLaoDongKhacHoSo, macDinh.CanhBao);

        var khac = nv.NhomLaoDong == NhomLaoDong.BO ? NhomLaoDong.XoayCa : NhomLaoDong.BO;
        var kq = await TaoAsync(host, nv.Id, Lenh(nv, hieuLuc: D.AddYears(1)) with { NhomLaoDong = khac });
        Assert.Equal(khac, kq.HopDong.NhomLaoDong);
        Assert.Contains(MaCanhBaoHopDong.NhomLaoDongKhacHoSo, kq.CanhBao);

        var loc = await DungAsync<IHopDongTruyVanService, List<int>>(host, async s =>
            [.. (await s.DanhSachAsync(new BoLocHopDong(null, null, null, null, nv.Id, null, khac))).Select(h => h.Id)]);
        Assert.Equal([kq.HopDong.Id], loc);
    }

    [Fact] // P3: giá trị phụ cấp phải đúng đơn vị tính của loại (E6037); tỷ lệ không giới hạn trên (Q11)
    public async Task Phu_cap_dung_don_vi_tinh_cua_loai()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var anCa = await LoaiPhuCapAsync(host, "AN_CA");
        var tyLe = await TaoLoaiAsync(host, "TL_CB", DonViTinhPhuCap.TyLe, CoSoTinhPhuCap.LuongCoBan);

        foreach (var sai in new PhuCapLenh[] { new(anCa, null, 10m), new(tyLe.Id, 500_000m, null), new(tyLe.Id, null, 0m) })
            Assert.Equal(MaLoiHopDong.PhuCapSaiDonViTinh, await LoiAsync(() => TaoAsync(host, nv.Id, Lenh(nv, phuCap: [sai]))));

        var hd = (await TaoAsync(host, nv.Id, Lenh(nv, phuCap: [new(tyLe.Id, null, 150m)]))).HopDong;
        var pc = Assert.Single(await PhuCapAsync(host, hd.Id));
        Assert.Equal((null, 150m, DonViTinhPhuCap.TyLe, CoSoTinhPhuCap.LuongCoBan),
            (pc.SoTien, pc.TyLe, pc.DonViTinh, pc.CoSoTinh));
    }

    [Fact] // W6002: phụ cấp tỷ lệ tính BH quy ra tiền theo cơ sở tính; phụ cấp không khoán tháng không cộng
    public async Task Canh_bao_luong_BH_tinh_phu_cap_ty_le_theo_co_so()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var tyLe = await TaoLoaiAsync(host, "TL_CB", DonViTinhPhuCap.TyLe, CoSoTinhPhuCap.LuongCoBan);
        var lenh = Lenh(nv) with { LuongDongBaoHiem = 11_000_000m }; // CB 10tr

        var du = await TaoAsync(host, nv.Id, lenh with { PhuCap = [new(tyLe.Id, null, 10m)] });       // 10tr + 1tr
        Assert.DoesNotContain(MaCanhBaoHopDong.LuongDongBhVuotLuongCoBan, du.CanhBao);
        var thieu = await TaoAsync(host, nv.Id, lenh with { NgayHieuLuc = D.AddYears(1), NgayKy = D.AddYears(1),
            NgayHetHan = D.AddYears(2).AddDays(-1), PhuCap = [new(tyLe.Id, null, 9.99m)] });
        Assert.Contains(MaCanhBaoHopDong.LuongDongBhVuotLuongCoBan, thieu.CanhBao);
    }

    [Fact] // Q9: loại đã dùng trong HĐ không đổi đơn vị / cơ sở tính (E6038); loại chưa dùng thì được
    public async Task Khong_doi_don_vi_tinh_cua_loai_phu_cap_da_dung()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var loai = await TaoLoaiAsync(host, "TIEN_X", DonViTinhPhuCap.SoTien);
        var doi = new ThongTinLoaiPhuCapLenh("TIEN_X", "TIEN_X", true, true, CachTinhPhuCap.TheoThang, null,
            DonViTinhPhuCap.TyLe, CoSoTinhPhuCap.LuongThoaThuan);

        var moi = await DungAsync<ILoaiPhuCapService, LoaiPhuCapDto>(host, s => s.CapNhatAsync(loai.Id, loai.RowVersion, doi));
        Assert.Equal(DonViTinhPhuCap.TyLe, moi.DonViTinh);

        await TaoAsync(host, nv.Id, Lenh(nv, phuCap: [new(loai.Id, null, 5m)]));
        Assert.Equal(MaLoiHopDong.LoaiPhuCapDaSuDung, await LoiAsync(() => DungAsync<ILoaiPhuCapService, LoaiPhuCapDto>(host,
            s => s.CapNhatAsync(loai.Id, moi.RowVersion, doi with { DonViTinh = DonViTinhPhuCap.SoTien, CoSoTinh = null }))));
        Assert.Equal(KiemTra.MaLoi, await LoiAsync(() => TaoLoaiAsync(host, "TL_KHONG_CO_SO", DonViTinhPhuCap.TyLe)));
    }

    [Fact] // Gợi ý: nhóm theo hồ sơ, thời giờ theo nhóm từ thông tin đơn vị, tỷ lệ tối thiểu theo tham số
    public async Task Goi_y_nhom_thoi_gio_va_ty_le_toi_thieu()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var dv = await DungAsync<IThongTinDonViService, ThongTinDonViDto>(host, s => s.LayAsync());
        await DungAsync<IThongTinDonViService, ThongTinDonViDto>(host, s => s.CapNhatAsync(new CapNhatThongTinDonViLenh(
            "KS", null, null, null, null, null, null, null, VungLuongToiThieu.I, null, "8h–17h T2–T6", "48h/tuần xoay ca",
            dv.RowVersion)));

        var g = await DungAsync<IGoiYHopDongService, GoiYHopDongDto>(host, s => s.LayAsync(nv.Id, null));

        Assert.Equal(nv.NhomLaoDong, g.NhomLaoDongGoiY);
        Assert.Equal(nv.NhomLaoDong == NhomLaoDong.XoayCa ? "48h/tuần xoay ca" : "8h–17h T2–T6", g.ThoiGioLamViecGoiY);
        Assert.Equal(85m, g.TyLeLuongThuViecToiThieu);
    }
}
