using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.HopDongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B3B.2 – trình / duyệt / trả lại / thu hồi / hủy (TC-HD-09, 10, 12; FR-HD-06…09, BR-38, BR-42).</summary>
public class QuyTrinhHopDongServiceTests
{
    private static Task DangNhapGmAsync(SqliteTestHost host) => DangNhapAsync(host, "gm.test", null,
        (DanhSachQuyen.HopDongDuyet, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.HopDongXemLuong, PhamViDuLieu.ToanKhachSan));

    private static Task<HopDongDto> QtAsync(SqliteTestHost host, Func<IQuyTrinhHopDongService, Task<HopDongDto>> thaoTac) =>
        DungAsync(host, thaoTac);

    [Fact] // TC-HD-09, TC-HD-10
    public async Task Vong_doi_trinh_tra_lai_duyet_thu_hoi_huy_ghi_lich_su()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hd = (await TaoAsync(host, nv.Id, Lenh(nv))).HopDong;

        hd = await QtAsync(host, s => s.TrinhDuyetAsync(hd.Id, Rv(hd), "Trình GM"));
        Assert.Equal(TrangThaiHopDong.ChoDuyet, hd.TrangThai);
        Assert.Equal(MaLoiHopDong.HopDongKhongTheSua, await LoiAsync(() =>
            DungAsync<IHopDongService, KetQuaLuuHopDongDto>(host, s => s.CapNhatAsync(hd.Id, Rv(hd), Lenh(nv)))));

        await DangNhapGmAsync(host);
        Assert.Equal(MaLoiHopDong.ThieuLyDo, await LoiAsync(() => QtAsync(host, s => s.TraLaiAsync(hd.Id, Rv(hd), "  "))));
        hd = await QtAsync(host, s => s.TraLaiAsync(hd.Id, Rv(hd), "Sửa lương"));
        Assert.Equal((TrangThaiHopDong.Nhap, "Sửa lương"), (hd.TrangThai, hd.LyDoTraLai));

        await DangNhapAsync(host, (DanhSachQuyen.HopDongQuanLy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan));
        hd = await QtAsync(host, s => s.TrinhDuyetAsync(hd.Id, Rv(hd), null));
        Assert.Null(hd.LyDoTraLai);

        await DangNhapGmAsync(host);
        hd = await QtAsync(host, s => s.DuyetAsync(hd.Id, Rv(hd), null));
        Assert.Equal(TrangThaiHopDong.ChoKy, hd.TrangThai);
        Assert.NotNull(hd.NguoiDuyetId);
        Assert.NotNull(hd.NgayDuyet);

        await DangNhapAsync(host, (DanhSachQuyen.HopDongQuanLy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan));
        hd = await QtAsync(host, s => s.ThuHoiAsync(hd.Id, Rv(hd), "Đổi ngày"));
        Assert.Equal((TrangThaiHopDong.Nhap, (int?)null, (DateTime?)null), (hd.TrangThai, hd.NguoiDuyetId, hd.NgayDuyet));

        hd = await QtAsync(host, s => s.HuyAsync(hd.Id, Rv(hd), "NV không nhận việc"));
        Assert.Equal((TrangThaiHopDong.DaHuy, "NV không nhận việc"), (hd.TrangThai, hd.LyDoHuy));

        await using var scope = host.CreateScope();
        var ls = await scope.ServiceProvider.GetRequiredService<AppDbContext>().LichSuXuLyHopDong
            .Where(l => l.HopDongId == hd.Id).OrderBy(l => l.Id).Select(l => l.HanhDong).ToListAsync();
        Assert.Equal(
            [HanhDongHopDong.CapNhat, HanhDongHopDong.TrinhDuyet, HanhDongHopDong.TraLai, HanhDongHopDong.TrinhDuyet,
             HanhDongHopDong.Duyet, HanhDongHopDong.ThuHoi, HanhDongHopDong.Huy], ls);
    }

    [Fact] // FR-HD-06: trình kiểm lại BR
    public async Task Trinh_duyet_kiem_lai_quy_tac_khi_du_lieu_da_doi()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hd = (await TaoAsync(host, nv.Id, Lenh(nv))).HopDong;
        await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, D.AddMonths(-6), D.AddMonths(6), TrangThaiHopDong.HieuLuc);

        Assert.Equal(MaLoiHopDong.HopDongChongThoiGian,
            await LoiAsync(() => QtAsync(host, s => s.TrinhDuyetAsync(hd.Id, Rv(hd), null))));
    }

    [Fact] // TC-HD-12, BR-42, sai trạng thái, phạm vi
    public async Task Chan_sai_trang_thai_va_ngoai_pham_vi()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hieuLuc = await ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, D, D.AddMonths(12), TrangThaiHopDong.HieuLuc);
        Assert.Equal(MayTrangThaiExtensions.MaLoiChuyenTrangThai,
            await LoiAsync(() => QtAsync(host, s => s.HuyAsync(hieuLuc, "AAAAAAAAAAA=", "Lý do"))));

        var nv2 = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var nhap = (await TaoAsync(host, nv2.Id, Lenh(nv2))).HopDong;
        await DangNhapGmAsync(host);
        Assert.Equal(MayTrangThaiExtensions.MaLoiChuyenTrangThai,
            await LoiAsync(() => QtAsync(host, s => s.DuyetAsync(nhap.Id, Rv(nhap), null))));
        Assert.Equal(DongThoi.MaLoi,
            await LoiAsync(() => QtAsync(host, s => s.TraLaiAsync(nhap.Id, "khong-phai-base64", "x"))));

        await DangNhapAsync(host, (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan));
        Assert.Equal(MaLoiHopDong.KhongDuQuyen,
            await LoiAsync(() => QtAsync(host, s => s.TrinhDuyetAsync(nhap.Id, Rv(nhap), null))));
        Assert.Equal(MaLoiHopDong.KhongTimThay,
            await LoiAsync(() => QtAsync(host, s => s.TrinhDuyetAsync(999_999, "AAAAAAAAAAA=", null))));
    }
}
