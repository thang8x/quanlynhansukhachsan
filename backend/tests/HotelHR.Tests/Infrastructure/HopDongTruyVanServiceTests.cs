using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Tests.Common.HopDongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B3B.3 – danh sách / đếm / chi tiết / của tôi / hiện hành (TC-HD-16, 20, 21, TC-CN-01; BR-44).</summary>
public class HopDongTruyVanServiceTests
{
    private static BoLocHopDong Loc(string? tim = null, IReadOnlyList<TrangThaiHopDong>? tt = null, int? sapHetHan = null) =>
        new(tim, tt, null, null, null, sapHetHan);

    private static Task<List<HopDongDto>> DanhSachAsync(SqliteTestHost host, BoLocHopDong loc) =>
        DungAsync<IHopDongTruyVanService, List<HopDongDto>>(host, async s => await (await s.DanhSachAsync(loc)).ToListAsync());

    /// <summary>NV lễ tân (FO-LT) có HĐ nháp, chờ ký, hiệu lực sắp hết hạn; NV buồng phòng (HK) có HĐ hiệu lực.</summary>
    private static async Task<(int Nhap, int ChoKy, int HieuLuc, int HieuLucHk, int NvLt, int NvHk)> DungDuLieuAsync(SqliteTestHost host)
    {
        var lt = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Nguyễn Thị Lan");
        var lt2 = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Trần Văn Bình");
        var hk = await NhanVienMau.ThemAsync(host, "HK", "HK-NVB", "Lê Văn Cường");
        var nhap = (await TaoAsync(host, lt2.Id, Lenh(lt2))).HopDong.Id;
        var choKy = await ThemHopDongAsync(host, lt, LoaiHopDong.XacDinhThoiHan, new(2027, 3, 1), new(2028, 2, 28), TrangThaiHopDong.ChoKy);
        var hieuLuc = await ThemHopDongAsync(host, lt, LoaiHopDong.XacDinhThoiHan, new(2026, 1, 10), new(2027, 1, 9), TrangThaiHopDong.HieuLuc);
        var hieuLucHk = await ThemHopDongAsync(host, hk, LoaiHopDong.KhongXacDinhThoiHan, new(2025, 1, 1), null, TrangThaiHopDong.HieuLuc);
        return (nhap, choKy, hieuLuc, hieuLucHk, lt.Id, hk.Id);
    }

    [Fact] // TC-HD-16: HR toàn KS – lọc, tìm không dấu, đếm, sắp hết hạn
    public async Task Hr_thay_tat_ca_loc_tim_va_dem()
    {
        await using var host = await TaoHostAsync();
        var d = await DungDuLieuAsync(host);

        Assert.Equal(4, (await DanhSachAsync(host, Loc())).Count);
        Assert.Equal([d.Nhap], (await DanhSachAsync(host, Loc(tt: [TrangThaiHopDong.Nhap]))).Select(x => x.Id));
        Assert.Equal([d.ChoKy, d.HieuLuc], (await DanhSachAsync(host, Loc("nguyen thi lan"))).Select(x => x.Id));
        Assert.Equal([d.HieuLuc], (await DanhSachAsync(host, Loc(sapHetHan: 30))).Select(x => x.Id));

        var dem = await DungAsync<IHopDongTruyVanService, DemHopDongDto>(host, s => s.DemAsync(Loc()));
        Assert.Equal(2, dem.TheoTrangThai.Single(x => x.TrangThai == TrangThaiHopDong.HieuLuc).SoLuong);
        Assert.Equal(1, dem.TheoTrangThai.Single(x => x.TrangThai == TrangThaiHopDong.Nhap).SoLuong);
        Assert.Equal(1, dem.SapHetHan); // tham số mặc định HD_CANH_BAO_HET_HAN_NGAY

        var hienHanh = await DungAsync<IHopDongTruyVanService, IReadOnlyDictionary<int, HopDongDto>>(
            host, s => s.HienHanhTheoNhanVienAsync([d.NvLt, d.NvHk]));
        Assert.Equal((d.HieuLuc, d.HieuLucHk), (hienHanh[d.NvLt].Id, hienHanh[d.NvHk].Id));
        Assert.Equal(730_000m, (await PhuCapAsync(host, d.HieuLuc)).Single().SoTien);
    }

    [Fact] // TC-HD-20, Q6: TBP chỉ bộ phận mình, không thấy nháp / chờ duyệt, ẩn lương
    public async Task Truong_bo_phan_chi_thay_bo_phan_minh_va_an_luong()
    {
        await using var host = await TaoHostAsync();
        var d = await DungDuLieuAsync(host);
        var tbp = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Trưởng Lễ Tân");
        await DangNhapAsync(host, "tbp.test", tbp.Id, (DanhSachQuyen.HopDongXem, PhamViDuLieu.BoPhan));

        var ds = await DanhSachAsync(host, Loc());
        Assert.Equal([d.ChoKy, d.HieuLuc], ds.Select(x => x.Id));
        Assert.All(ds, x => Assert.True(x.AnLuong && x.LuongCoBan is null && x.LuongThoaThuan is null));
        Assert.Equal(MaLoiHopDong.KhongDuQuyen, await LoiAsync(() =>
            DungAsync<IHopDongTruyVanService, HopDongDto>(host, s => s.ChiTietAsync(d.HieuLucHk))));
        Assert.Equal(MaLoiHopDong.KhongDuQuyen, await LoiAsync(() =>
            DungAsync<IHopDongTruyVanService, HopDongDto>(host, s => s.ChiTietAsync(d.Nhap))));
    }

    [Fact] // TC-CN-01: NV chỉ thấy HĐ của mình từ chờ ký, thấy lương của mình
    public async Task Nhan_vien_xem_hop_dong_cua_toi()
    {
        await using var host = await TaoHostAsync();
        var d = await DungDuLieuAsync(host);
        await DangNhapAsync(host, "nv.test", d.NvLt,
            (DanhSachQuyen.HopDongXem, PhamViDuLieu.CaNhan), (DanhSachQuyen.HopDongXemLuong, PhamViDuLieu.CaNhan));

        var cuaToi = await DungAsync<IHopDongTruyVanService, IReadOnlyList<HopDongDto>>(host, s => s.CuaToiAsync());
        Assert.Equal([d.ChoKy, d.HieuLuc], cuaToi.Select(x => x.Id));
        Assert.All(cuaToi, x => Assert.False(x.AnLuong));
        Assert.Equal(MaLoiHopDong.KhongDuQuyen, await LoiAsync(() =>
            DungAsync<IHopDongTruyVanService, HopDongDto>(host, s => s.ChiTietAsync(d.HieuLucHk))));
        Assert.Equal(MaLoiHopDong.KhongTimThay, await LoiAsync(() =>
            DungAsync<IHopDongTruyVanService, HopDongDto>(host, s => s.ChiTietAsync(999_999))));
    }

    [Fact] // TC-HD-21: hành động theo trạng thái ∩ quyền
    public async Task Hanh_dong_duoc_phep_theo_quyen()
    {
        await using var host = await TaoHostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hd = (await TaoAsync(host, nv.Id, Lenh(nv))).HopDong;
        var hanhDong = await DungAsync<IHopDongTruyVanService, IReadOnlyList<HanhDongHopDong>>(
            host, s => Task.FromResult(s.HanhDongDuocPhep(hd)));
        Assert.Equal([HanhDongHopDong.CapNhat, HanhDongHopDong.TrinhDuyet, HanhDongHopDong.Huy], hanhDong.Order());

        hd = await DungAsync<IQuyTrinhHopDongService, HopDongDto>(host, s => s.TrinhDuyetAsync(hd.Id, Rv(hd), null));
        await DangNhapAsync(host, "gm.test", null, (DanhSachQuyen.HopDongDuyet, PhamViDuLieu.ToanKhachSan));
        hanhDong = await DungAsync<IHopDongTruyVanService, IReadOnlyList<HanhDongHopDong>>(
            host, s => Task.FromResult(s.HanhDongDuocPhep(hd)));
        Assert.Equal([HanhDongHopDong.Duyet, HanhDongHopDong.TraLai], hanhDong.Order());
    }
}
