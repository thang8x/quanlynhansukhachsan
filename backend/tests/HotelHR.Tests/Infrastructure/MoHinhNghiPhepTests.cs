using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Tests.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Infrastructure;

/// <summary>B4A.1 – seed migration <c>ThemNenTangNghiPhep</c>: quyền 52, ma trận, tham số, định mức mặc định.</summary>
public class MoHinhNghiPhepTests
{
    [Fact]
    public async Task Seed_quyen_ma_tran_tham_so_dinh_muc()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var quyen = await db.Quyen.SingleAsync(q => q.Id == 52);
        Assert.Equal((DanhSachQuyen.PhepQuanLy, false), (quyen.Ma, quyen.CoPhamVi));

        // Nối cuối ma trận: 138–139 PHEP.QUAN_LY cho Admin, HR; 140 DON.TAO toàn KS cho HR (đơn hộ).
        // (141 trở đi thuộc M6 – PHIEU_LUONG.XEM cho 3C, kiểm ở CauHinhLuongServiceTests.)
        var moi = await db.VaiTroQuyen.Where(v => v.Id >= 138 && v.Id <= 140).OrderBy(v => v.Id)
            .Select(v => new { v.Id, v.VaiTroId, v.QuyenId, v.PhamVi }).ToListAsync();
        Assert.Equal(
            [(138, 1, 52), (139, 2, 52), (140, 2, 18)],
            moi.Select(v => (v.Id, v.VaiTroId, v.QuyenId)));
        Assert.All(moi, v => Assert.Equal(PhamViDuLieu.ToanKhachSan, v.PhamVi));

        // Dải Id 13–37 của M4 (M5 nối tiếp từ 38 – module-5/03 §4).
        var thamSo = await db.ThamSoHeThong.Where(t => t.Id >= 13 && t.Id <= 37).OrderBy(t => t.Id).ToListAsync();
        Assert.Equal(25, thamSo.Count);
        Assert.Equal((MaThamSo.PhepThamNienSoNam, "5"), (thamSo[0].Ma, thamSo[0].GiaTri));
        Assert.Equal((MaThamSo.LichNghiCanhBaoTyLe, "0.3"), (thamSo[^1].Ma, thamSo[^1].GiaTri));

        Assert.All(await db.ChucDanh.Select(c => c.SoNgayPhepNamCoBan).ToListAsync(), so => Assert.Equal(12, so));
        Assert.Equal(13, await db.LoaiNghiPhep.CountAsync());
    }

    [Fact]
    public void Gia_tri_enum_moi_on_dinh()
    {
        Assert.Equal(3, (int)TraLuongNghi.KhongLuong);
        Assert.Equal(3, (int)DonViNghi.Gio);
        Assert.Equal(2, (int)CachDemNgayNghi.NgayLich);
        Assert.Equal(3, (int)LoaiNgayLe.CongTy);
    }
}
