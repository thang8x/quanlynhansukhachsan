using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.QuyetDinhMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>3D – tích hợp QĐ M2 ↔ HĐ (TC-TH; analyze/tich-hop-quyet-dinh-tuyen-dung).</summary>
public class QuyetDinhHopDongTests
{
    private static readonly DateOnly TuHd = new(2026, 1, 1);
    private static readonly DateOnly DenHd = new(2027, 12, 31);

    /// <summary>Lịch sử HĐ có FK tới NguoiDung ⇒ đăng nhập tài khoản thật với quyền QĐ + HĐ.</summary>
    private static async Task<SqliteTestHost> HostAsync()
    {
        var host = await TaoHostAsync();
        await HopDongMau.DangNhapAsync(host, "hr.qd", null,
            (DanhSachQuyen.QuyetDinhXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.QuyetDinhQuanLy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.QuyetDinhKy, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.NhanVienXem, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.HopDongQuanLy, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.HopDongXemLuong, PhamViDuLieu.ToanKhachSan));
        return host;
    }

    private static async Task<T> DocAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> doc)
    {
        await using var scope = host.CreateScope();
        return await doc(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    [Fact] // TC-TH-01, 02, 03: QĐ thay đổi lương ký ⇒ phụ lục CHO_KY; không thu hồi; hủy QĐ ⇒ hủy phụ lục
    public async Task Qd_thay_doi_luong_ky_sinh_phu_luc_cho_ky_huy_qd_huy_phu_luc()
    {
        await using var host = await HostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        var anCa = await HopDongMau.LoaiPhuCapAsync(host, "AN_CA");
        var hieuLuc = new DateOnly(2027, 1, 1);

        // Không có thay đổi so với mức hiện tại ⇒ chặn ngay khi lập QĐ.
        Assert.Equal(MaLoiHopDong.PhuLucKhongCoThayDoi, await MaLoiAsync(host, sp => sp.GetRequiredService<IQuyetDinhService>()
            .TaoAsync(new TaoQuyetDinhLenh(LoaiQuyetDinh.ThayDoiLuong, nv.Id,
                ThongTin(hieuLuc, noiDung: "Giữ lương") with { LuongCoBanMoi = 9_000_000m }))));

        var qd = await LapVaKyAsync(host, LoaiQuyetDinh.ThayDoiLuong, nv.Id, ThongTin(hieuLuc, noiDung: "Tăng lương") with
        {
            LuongCoBanMoi = 12_000_000m, PhuCap = [new PhuCapLenh(anCa, 900_000m, null)],
        });
        var pl = await DocAsync(host, db => db.PhuLucHopDong.Include(p => p.PhuCapDeXuat).SingleAsync(p => p.QuyetDinhId == qd.Id));
        Assert.Equal((hdId, TrangThaiHopDong.ChoKy, NguonTaoHopDong.QuyetDinh, hieuLuc, (decimal?)12_000_000m),
            (pl.HopDongId, pl.TrangThai, pl.NguonTao, pl.NgayHieuLuc, pl.LuongCoBanMoi));
        Assert.Equal(900_000m, Assert.Single(pl.PhuCapDeXuat).SoTienMoi);
        Assert.Equal(MayTrangThaiExtensions.MaLoiChuyenTrangThai, await MaLoiAsync(host, sp => sp
            .GetRequiredService<IQuyTrinhPhuLucService>().ThuHoiAsync(pl.Id, DongThoi.MaHoa(pl.RowVersion), "Sửa")));
        // v0.10: phụ lục từ QĐ cũng phải in trình ký trước khi xác nhận ký.
        Assert.Equal(MaLoiHopDong.BanInKhongHopLe, await MaLoiAsync(host, sp => sp
            .GetRequiredService<IKyPhuLucService>().XacNhanDaKyAsync(pl.Id, DongThoi.MaHoa(pl.RowVersion), HomNay, null)));

        var daKy = await DungAsync<QuyetDinhDto, IQuyetDinhTruyVanService>(host, s => s.ChiTietAsync(qd.Id));
        await QdAsync(host, s => s.HuyAsync(new HuyQuyetDinhLenh(qd.Id, "Lập nhầm mức", RV(daKy))));
        Assert.Equal(TrangThaiHopDong.DaHuy,
            await DocAsync(host, db => db.PhuLucHopDong.Where(p => p.Id == pl.Id).Select(p => p.TrangThai).SingleAsync()));
    }

    [Fact] // TC-TH-04: QĐ thôi việc áp dụng ⇒ HĐ hiệu lực chấm dứt tại ngày hiệu lực QĐ, phụ lục chờ hủy theo
    public async Task Qd_thoi_viec_ap_dung_cham_dut_hop_dong()
    {
        await using var host = await HostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        var hdId = await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        var hdSau = await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, new DateOnly(2028, 1, 1),
            new DateOnly(2028, 12, 31), TrangThaiHopDong.DaKy);
        var lyDo = await IdAsync(host, "LyDoNghiViec", "");

        var qd = await LapVaKyAsync(host, LoaiQuyetDinh.ThoiViec, nv.Id, ThongTin(HomNay, noiDung: "Nghỉ", lyDoNghiViecId: lyDo));
        await ApDungAsync(host, s => s.ApDungAsync(qd.Id, RV(qd)));

        var hd = await DocAsync(host, db => db.HopDong.SingleAsync(h => h.Id == hdId));
        Assert.Equal((TrangThaiHopDong.ChamDut, (DateOnly?)HomNay, (int?)qd.Id),
            (hd.TrangThai, hd.NgayChamDut, hd.QuyetDinhChamDutId));
        Assert.NotNull(hd.LyDoChamDutLoai);
        Assert.Equal(TrangThaiHopDong.DaHuy,
            await DocAsync(host, db => db.HopDong.Where(h => h.Id == hdSau).Select(h => h.TrangThai).SingleAsync()));
    }

    [Fact] // TC-TH-05: QĐ thay đổi lương khi NV không có HĐ hiệu lực ⇒ E6017
    public async Task Qd_thay_doi_luong_khong_co_hop_dong_bi_chan()
    {
        await using var host = await HostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        Assert.Equal(MaLoiHopDong.NhanVienChuaCoHopDong, await MaLoiAsync(host, sp => sp.GetRequiredService<IQuyetDinhService>()
            .TaoAsync(new TaoQuyetDinhLenh(LoaiQuyetDinh.ThayDoiLuong, nv.Id,
                ThongTin(noiDung: "Tăng") with { LuongCoBanMoi = 12_000_000m }))));
    }

    [Fact] // BR-44: thiếu HOP_DONG.XEM_LUONG ⇒ không nhập được lương trên QĐ; sửa QĐ giữ nguyên lương đã có
    public async Task Qd_luong_can_quyen_xem_luong_va_giu_nguyen_khi_sua()
    {
        await using var host = await HostAsync();
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await HopDongMau.ThemHopDongAsync(host, nv, LoaiHopDong.XacDinhThoiHan, TuHd, DenHd, TrangThaiHopDong.HieuLuc);
        var anCa = await HopDongMau.LoaiPhuCapAsync(host, "AN_CA");
        var qd = await QdAsync(host, s => s.TaoAsync(new TaoQuyetDinhLenh(LoaiQuyetDinh.ThayDoiLuong, nv.Id,
            ThongTin(new DateOnly(2027, 1, 1), noiDung: "Tăng") with
            {
                LuongCoBanMoi = 12_000_000m, PhuCap = [new PhuCapLenh(anCa, 900_000m, null)],
            })));

        await HopDongMau.DangNhapAsync(host, "hr.khong-luong", null,
            (DanhSachQuyen.QuyetDinhXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.QuyetDinhQuanLy, PhamViDuLieu.ToanKhachSan),
            (DanhSachQuyen.NhanVienXem, PhamViDuLieu.ToanKhachSan));
        Assert.Equal("KHONG_DU_QUYEN", await MaLoiAsync(host, sp => sp.GetRequiredService<IQuyetDinhService>()
            .CapNhatAsync(new CapNhatQuyetDinhLenh(qd.Id, RV(qd),
                ThongTin(new DateOnly(2027, 1, 1), noiDung: "Sửa") with { LuongCoBanMoi = 13_000_000m }))));

        await QdAsync(host, s => s.CapNhatAsync(new CapNhatQuyetDinhLenh(qd.Id, RV(qd),
            ThongTin(new DateOnly(2027, 1, 1), noiDung: "Sửa nội dung"))));
        var luu = await DocAsync(host, db => db.QuyetDinhNhanSu.Include(x => x.PhuCap).SingleAsync(x => x.Id == qd.Id));
        Assert.Equal(("Sửa nội dung", (decimal?)12_000_000m), (luu.NoiDung, luu.LuongCoBanMoi));
        Assert.Equal(900_000m, Assert.Single(luu.PhuCap).SoTienMoi);
    }
}
