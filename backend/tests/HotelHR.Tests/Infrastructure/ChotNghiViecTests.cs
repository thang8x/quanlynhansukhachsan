using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.CapPhep;
using HotelHR.Application.Services.NghiPhep.NghiViec;
using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.DonNghiMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4E.2 – TC-NV-01…04: QĐ thôi việc ⇒ hủy / rút ngắn đơn, định mức tỷ lệ, thanh toán phép + nghỉ bù, không trùng.</summary>
public class ChotNghiViecTests
{
    private static readonly DateOnly HomNay = new(2027, 6, 10);
    private static readonly DateOnly NgayNghi = new(2027, 6, 30);

    private static async Task<(SqliteTestHost Host, Vai Nv, Vai Hr)> TaoAsync()
    {
        var host = await SqliteTestHost.CreateAsync();
        host.DatHomNay(HomNay);
        var nv = await TaoVaiAsync(host, "Trần Bình", "HCNS", "HCNS-CV", 2027, QuyenNv);
        var hr = await TaoVaiAsync(host, "Phạm Dung", "HCNS", "HCNS-CV", 2027, QuyenHr);
        return (host, nv, hr);
    }

    private static async Task ChotAsync(SqliteTestHost host, int nvId, int qdId)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
        var chot = scope.ServiceProvider.GetRequiredService<IChotNghiViec>();
        await db.TrongTransactionAsync(async c =>
        {
            await chot.ChotAsync(nvId, NgayNghi, qdId, c);
            await db.SaveChangesAsync(c);
            return 0;
        });
    }

    [Fact]
    public async Task TC_NV_01_02_huy_don_cho_rut_ngan_don_da_duyet_va_thanh_toan_so_du()
    {
        var (host, nv, hr) = await TaoAsync();
        await using var _h = host;
        host.La(nv);
        var cho = (await host.GuiAsync(PhepNam, new DateOnly(2027, 7, 5), new DateOnly(2027, 7, 6))).Don;
        var daDuyet = (await host.GuiAsync(PhepNam, new DateOnly(2027, 6, 29), new DateOnly(2027, 7, 2))).Don;
        host.La(hr);
        await host.GoiAsync<HotelHR.Application.Services.NghiPhep.Don.IDuyetDonService,
            HotelHR.Application.Services.NghiPhep.Don.KetQuaDonNghiDto>(s => s.DuyetAsync(daDuyet.Id, Rv(daDuyet), null));
        await NghiPhepMau.ThemButToanAsync(host, nv.NhanVienId, LoaiQuyNghi.NghiBu, LoaiButToanNghi.QuyDoiOT, 6,
            new DateOnly(2027, 5, 1), ngayHetHan: new DateOnly(2027, 8, 1));

        await ChotAsync(host, nv.NhanVienId, 9001);

        Assert.Equal(TrangThaiDon.DaHuy, (await host.ChiTietAsync(cho.Id))!.TrangThai);
        var rut = (await host.ChiTietAsync(daDuyet.Id))!;
        Assert.Equal((TrangThaiDon.DaDuyet, NgayNghi, 2m), (rut.TrangThai, rut.DenNgay, rut.SoNgay));

        var dinhMuc = await host.GoiAsync<ICapPhepService, decimal>(s => s.DinhMucAsync(nv.NhanVienId, 2027));
        var dc = await host.DocAsync(db => db.SoDuNghi.SingleAsync(x => x.MaNguon == "NV:9001:PHEP:DC"));
        Assert.Equal(TyLePhepNghiViec.DinhMucTyLe(dinhMuc, 6) - 12m, dc.SoLuong);
        Assert.Equal(0m, await host.KhaDungAsync(nv.NhanVienId, 2027));
        var ttPhep = await host.DocAsync(db => db.SoDuNghi.SingleAsync(x => x.MaNguon == "NV:9001:PHEP:2027"));
        Assert.Equal(-(12m + dc.SoLuong - 2m), ttPhep.SoLuong);
        var ttBu = await host.DocAsync(db => db.SoDuNghi.SingleAsync(x => x.MaNguon!.StartsWith("NV:9001:BU:")));
        Assert.Equal((LoaiButToanNghi.ThanhToanNghiViec, -6m), (ttBu.LoaiButToan, ttBu.SoLuong));
    }

    [Fact]
    public async Task TC_NV_03_da_nghi_vuot_khong_tru_am_va_chay_lai_khong_trung()
    {
        var (host, nv, _) = await TaoAsync();
        await using var _h = host;
        // Đã dùng 10/12 ngày nhưng định mức tỷ lệ 6 tháng chỉ ≈ 6 ⇒ chỉ giảm tới khả dụng 0.
        await NghiPhepMau.ThemButToanAsync(host, nv.NhanVienId, LoaiQuyNghi.PhepNam, LoaiButToanNghi.Tru, -10,
            new DateOnly(2027, 3, 1), 2027);
        await ChotAsync(host, nv.NhanVienId, 9002);
        await ChotAsync(host, nv.NhanVienId, 9002);
        var ds = await host.DocAsync(db => db.SoDuNghi.Where(x => x.MaNguon!.StartsWith("NV:9002:")).ToListAsync());
        Assert.Equal(-2m, Assert.Single(ds).SoLuong);
        Assert.Equal(0m, await host.KhaDungAsync(nv.NhanVienId, 2027));
    }

    [Fact]
    public async Task TC_NV_04_ap_dung_QD_thoi_viec_goi_chot_trong_cung_giao_dich()
    {
        await using var host = await QuyetDinhMau.TaoHostAsync();
        host.DatHomNay(QuyetDinhMau.HomNay);
        var nv = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV");
        await NghiPhepMau.ThemButToanAsync(host, nv.Id, LoaiQuyNghi.NghiBu, LoaiButToanNghi.QuyDoiOT, 4,
            new DateOnly(2026, 11, 1), ngayHetHan: new DateOnly(2027, 2, 1));
        var lyDo = await QuyetDinhMau.IdAsync(host, "LyDoNghiViec", "");
        var tv = await QuyetDinhMau.LapVaKyAsync(host, LoaiQuyetDinh.ThoiViec, nv.Id,
            QuyetDinhMau.ThongTin(QuyetDinhMau.HomNay, noiDung: "Nghỉ", lyDoNghiViecId: lyDo));
        await QuyetDinhMau.ApDungAsync(host, s => s.ApDungAsync(tv.Id, QuyetDinhMau.RV(tv)));

        var bu = await host.DocAsync(db => db.SoDuNghi.SingleAsync(x => x.MaNguon!.StartsWith($"NV:{tv.Id}:BU:")));
        Assert.Equal(-4m, bu.SoLuong);
        Assert.Equal(TrangThaiNhanVien.DaNghiViec, await host.DocAsync(db => db.NhanVien.Where(x => x.Id == nv.Id)
            .Select(x => x.TrangThai).SingleAsync()));
    }
}
