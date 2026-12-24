using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.HopDongMau;
using static HotelHR.Tests.Common.PhuLucMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>3D – lập / kiểm tra / quy trình phụ lục (TC-PL, analyze/phu-luc-hop-dong API-PL-001…005).</summary>
public class PhuLucServiceTests
{
    [Fact] // TC-PL-01, 02
    public async Task Lap_phu_luc_danh_so_va_chuan_hoa_bo_truong_trung_muc_hien_tai()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        var anCa = await LoaiPhuCapAsync(host, "AN_CA");

        // LHQ = mức hiện tại (1tr) ⇒ bỏ; ăn ca 730k trùng ⇒ bỏ; còn lương CB mới.
        var kq = await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 2, 1), hieuQua: 1_000_000m,
            phuCap: [new PhuCapLenh(anCa, 730_000m, null)]));
        var pl = kq.PhuLuc;
        Assert.Equal((1, TrangThaiHopDong.Nhap, NguonTaoHopDong.ThuCong), (pl.SoThuTu, pl.TrangThai, pl.NguonTao));
        Assert.EndsWith("/PL-01", pl.SoPhuLuc);
        Assert.Equal((10_000_000m, (decimal?)null), (pl.LuongCoBanMoi, pl.LuongHieuQuaMoi));

        var pl2 = (await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 6, 1), coBan: null,
            phuCap: [new PhuCapLenh(anCa, 0m, null)]))).PhuLuc; // 0 = bỏ phụ cấp
        Assert.Equal(2, pl2.SoThuTu);
        Assert.EndsWith("/PL-02", pl2.SoPhuLuc);
    }

    [Fact] // TC-PL-03…06
    public async Task Lap_phu_luc_bi_chan_theo_quy_tac()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 2, 1)));

        Assert.Equal(MaLoiHopDong.PhuLucTrungNgayHieuLuc,
            await LoiAsync(() => TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 2, 1), coBan: 11_000_000m))));
        Assert.Equal(MaLoiHopDong.PhuLucNgoaiThoiHanHd,
            await LoiAsync(() => TaoPlAsync(host, hdId, LenhPl(new DateOnly(2028, 1, 1)))));
        Assert.Equal(MaLoiHopDong.PhuLucKhongCoThayDoi,
            await LoiAsync(() => TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 3, 1), coBan: 9_000_000m))));
        Assert.Equal(MaLoiHopDong.LuongDongBhDuoiToiThieuVung,
            await LoiAsync(() => TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 3, 1), baoHiem: 1_000_000m))));

        var thuViec = await ThemHopDongAsync(host, nv, LoaiHopDong.ThuViec, new DateOnly(2025, 1, 1),
            new DateOnly(2025, 1, 30), TrangThaiHopDong.HetHan);
        Assert.Equal(MaLoiHopDong.PhuLucKhongApDungThuViec,
            await LoiAsync(() => TaoPlAsync(host, thuViec, LenhPl(new DateOnly(2025, 1, 15)))));
        var nhap = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, new DateOnly(2028, 1, 1), new DateOnly(2028, 12, 31),
            TrangThaiHopDong.Nhap);
        Assert.Equal(MaLoiHopDong.HopDongChuaHieuLuc,
            await LoiAsync(() => TaoPlAsync(host, nhap, LenhPl(new DateOnly(2028, 2, 1)))));
    }

    [Fact] // Q-3D-05: HĐ đã ký chưa hiệu lực ⇒ phụ lục phải sau ngày hiệu lực HĐ
    public async Task Hop_dong_da_ky_chi_nhan_phu_luc_sau_ngay_hieu_luc()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, D, D.AddYears(1).AddDays(-1),
            TrangThaiHopDong.DaKy);
        Assert.Equal(MaLoiHopDong.PhuLucNgoaiThoiHanHd, await LoiAsync(() => TaoPlAsync(host, hdId, LenhPl(D))));
        Assert.Equal(TrangThaiHopDong.Nhap, (await TaoPlAsync(host, hdId, LenhPl(D.AddDays(1)))).PhuLuc.TrangThai);
    }

    [Fact] // TC-PL-07: trình / trả lại / duyệt / thu hồi / hủy + sửa chỉ khi nháp
    public async Task Vong_doi_phu_luc_va_sua_xoa_chi_khi_nhap()
    {
        await using var host = await InVanBanMau.TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        var pl = (await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 2, 1)))).PhuLuc;

        pl = (await DungAsync<IPhuLucService, KetQuaLuuPhuLucDto>(host,
            s => s.CapNhatAsync(pl.Id, Rv(pl), LenhPl(new DateOnly(2027, 2, 1), coBan: 12_000_000m)))).PhuLuc;
        Assert.Equal(12_000_000m, pl.LuongCoBanMoi);

        pl = await QtAsync(host, s => s.TrinhDuyetAsync(pl.Id, Rv(pl), null));
        Assert.Equal(TrangThaiHopDong.ChoDuyet, pl.TrangThai);
        Assert.Equal(MaLoiHopDong.HopDongKhongTheSua, await LoiAsync(() => DungAsync<IPhuLucService, KetQuaLuuPhuLucDto>(
            host, s => s.CapNhatAsync(pl.Id, Rv(pl), LenhPl(new DateOnly(2027, 2, 1))))));

        await DangNhapGmAsync(host);
        Assert.Equal(MaLoiHopDong.ThieuLyDo, await LoiAsync(() => QtAsync(host, s => s.TraLaiAsync(pl.Id, Rv(pl), " "))));
        pl = await QtAsync(host, s => s.TraLaiAsync(pl.Id, Rv(pl), "Sửa mức"));
        Assert.Equal((TrangThaiHopDong.Nhap, "Sửa mức"), (pl.TrangThai, pl.LyDoTraLai));

        await InVanBanMau.DangNhapHrAsync(host);
        pl = await QtAsync(host, s => s.TrinhDuyetAsync(pl.Id, Rv(pl), null));
        await DangNhapGmAsync(host);
        pl = await QtAsync(host, s => s.DuyetAsync(pl.Id, Rv(pl), null));
        Assert.Equal(TrangThaiHopDong.ChoKy, pl.TrangThai);
        Assert.NotNull(pl.NguoiDuyetId);

        await InVanBanMau.DangNhapHrAsync(host);
        pl = await QtAsync(host, s => s.ThuHoiAsync(pl.Id, Rv(pl), "Đổi ngày"));
        Assert.Equal((TrangThaiHopDong.Nhap, (int?)null), (pl.TrangThai, pl.NguoiDuyetId));
        pl = await QtAsync(host, s => s.HuyAsync(pl.Id, Rv(pl), "Không điều chỉnh nữa"));
        Assert.Equal(TrangThaiHopDong.DaHuy, pl.TrangThai);

        // Phụ lục đã hủy không giữ ngày: lập lại cùng ngày được; số thứ tự vẫn tăng.
        var moi = (await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 2, 1)))).PhuLuc;
        Assert.Equal(2, moi.SoThuTu);
        Assert.True(await DungAsync<IPhuLucService, bool>(host, s => s.XoaAsync(moi.Id, Rv(moi))));

        var lichSu = await DungAsync<IPhuLucTruyVanService, IReadOnlyList<LichSuXuLyHopDongDto>>(host,
            s => s.LichSuAsync(pl.Id));
        Assert.True(lichSu.Count >= 6);
    }

    [Fact] // TC-PL-09: hủy HĐ ⇒ phụ lục chưa hiệu lực bị hủy theo
    public async Task Huy_hop_dong_huy_phu_luc_chua_hieu_luc()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, D, D.AddYears(1).AddDays(-1),
            TrangThaiHopDong.DaKy);
        var pl = (await TaoPlAsync(host, hdId, LenhPl(D.AddMonths(2)))).PhuLuc;
        var hd = await InVanBanMau.ChiTietAsync(host, hdId);

        await DungAsync<IQuyTrinhHopDongService, HopDongDto>(host, s => s.HuyAsync(hdId, HopDongMau.Rv(hd), "NV không nhận"));

        pl = await ChiTietPlAsync(host, pl.Id);
        Assert.Equal(TrangThaiHopDong.DaHuy, pl.TrangThai);
        Assert.Contains("Hủy theo hợp đồng", pl.LyDoHuy);
    }

    [Fact] // BR-44: người không có quyền xem lương ⇒ phụ lục ẩn lương
    public async Task Nguoi_khong_xem_luong_thay_phu_luc_an_luong()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        var pl = (await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 2, 1)))).PhuLuc;

        await DangNhapAsync(host, (HotelHR.Domain.Common.DanhSachQuyen.HopDongXem, HotelHR.Domain.Enums.PhamViDuLieu.ToanKhachSan));
        var xem = await ChiTietPlAsync(host, pl.Id);
        Assert.True(xem.AnLuong);
        Assert.Null(xem.LuongCoBanMoi);
    }

    [Fact]
    public async Task So_thu_tu_tinh_ca_phu_luc_da_xoa()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        var pl = (await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 2, 1)))).PhuLuc;
        await DungAsync<IPhuLucService, bool>(host, s => s.XoaAsync(pl.Id, Rv(pl)));

        await using (var scope = host.CreateScope())
            Assert.Equal(0, await scope.ServiceProvider.GetRequiredService<AppDbContext>().PhuLucHopDong.CountAsync());
        Assert.Equal(2, (await TaoPlAsync(host, hdId, LenhPl(new DateOnly(2027, 2, 1)))).PhuLuc.SoThuTu);
    }
}
