using System.IO.Compression;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.Dashboard;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Tests.Common;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.HopDongMau;

namespace HotelHR.Tests.Infrastructure;

/// <summary>3E – khối cảnh báo HĐ trên Dashboard (TC-CB-04…06) và xuất Excel danh sách HĐ (TC-FE-06 phía BE).</summary>
public class CanhBaoHopDongTests
{
    private static readonly DateOnly HomNay = new(2026, 12, 17);
    private static readonly DateOnly Tu = new(2026, 1, 1);

    private sealed record DuLieu(NhanVien SapHet, NhanVien ThuViec, NhanVien CoKeTiep, NhanVien QuaHan,
        NhanVien NgoaiNguong, NhanVien NgoaiBoPhan, int HdSapHet);

    /// <summary>6 NV: 5 ở FO-LT, 1 ở BEP; đủ các tình huống cảnh báo.</summary>
    private static async Task<DuLieu> DungDuLieuAsync(SqliteTestHost host)
    {
        var sapHet = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Sắp Hết Hạn");
        var thuViec = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Đang Thử Việc");
        var coKeTiep = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Đã Có Kế Tiếp");
        var quaHan = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Đã Quá Hạn");
        var ngoaiNguong = await NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", "Còn Lâu");
        var ngoaiBoPhan = await NhanVienMau.ThemAsync(host, "BEP", "BEP-COM", "Bếp Sắp Hết");

        var hdSapHet = await ThemHopDongAsync(host, sapHet, LoaiHopDong.XacDinhThoiHan, Tu, HomNay.AddDays(10), TrangThaiHopDong.HieuLuc);
        await ThemHopDongAsync(host, thuViec, LoaiHopDong.ThuViec, HomNay.AddDays(-25), HomNay.AddDays(5), TrangThaiHopDong.HieuLuc);
        var cu = await ThemHopDongAsync(host, coKeTiep, LoaiHopDong.XacDinhThoiHan, Tu, HomNay.AddDays(8), TrangThaiHopDong.HieuLuc);
        await ThemHopDongAsync(host, coKeTiep, LoaiHopDong.XacDinhThoiHan, HomNay.AddDays(9), HomNay.AddYears(1),
            TrangThaiHopDong.Nhap, truoc: cu);
        await ThemHopDongAsync(host, quaHan, LoaiHopDong.XacDinhThoiHan, new DateOnly(2025, 12, 1), new DateOnly(2026, 12, 10),
            TrangThaiHopDong.HetHan);
        await ThemHopDongAsync(host, ngoaiNguong, LoaiHopDong.XacDinhThoiHan, Tu, HomNay.AddDays(90), TrangThaiHopDong.HieuLuc);
        await ThemHopDongAsync(host, ngoaiBoPhan, LoaiHopDong.XacDinhThoiHan, Tu, HomNay.AddDays(3), TrangThaiHopDong.HieuLuc);
        return new DuLieu(sapHet, thuViec, coKeTiep, quaHan, ngoaiNguong, ngoaiBoPhan, hdSapHet);
    }

    private static async Task<CanhBaoHopDong> LayAsync(SqliteTestHost host, int? nhanVienId, PhamViDuLieu phamVi)
    {
        host.CurrentUser.DangNhap(nhanVienId, (DanhSachQuyen.DashboardXem, phamVi));
        host.CurrentUser.Id = 7;
        host.CurrentUser.NhomGiaoDien = NhomGiaoDien.QuanLy;
        await using var scope = host.CreateScope();
        var s = scope.ServiceProvider.GetRequiredService<IDashboardService>();
        return await s.LayCanhBaoHopDongAsync(s.TaoTongQuan(host.CurrentUser));
    }

    [Fact] // TC-CB-04, 05: 3 loại cảnh báo, loại trừ HĐ đã có kế tiếp / ngoài ngưỡng; quá hạn lên đầu; có hopDongId
    public async Task Canh_bao_hop_dong_theo_bo_phan_va_thu_tu()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var d = await DungDuLieuAsync(host);

        var kq = await LayAsync(host, d.SapHet.Id, PhamViDuLieu.BoPhan);

        Assert.Equal(30, kq.SoNgayCanhBao);
        Assert.Equal(
            [(LoaiCanhBao.HopDongQuaHan, MucDoCanhBao.DaHetHan, d.QuaHan.Id),
             (LoaiCanhBao.ThuViecSapKetThuc, MucDoCanhBao.SapHetHan, d.ThuViec.Id),
             (LoaiCanhBao.HopDongSapHetHan, MucDoCanhBao.SapHetHan, d.SapHet.Id)],
            kq.DanhSach.Select(x => (x.Loai, x.MucDo, x.NhanVienId)).ToList());
        Assert.Equal(d.HdSapHet, kq.DanhSach[^1].HopDongId);
        Assert.Equal(HomNay.AddDays(10), kq.DanhSach[^1].NgayHetHan);
    }

    [Fact] // TC-CB-06: phạm vi cá nhân chỉ thấy HĐ của mình; toàn KS thấy cả bộ phận khác; ngưỡng theo tham số
    public async Task Canh_bao_pham_vi_ca_nhan_toan_ks_va_nguong_tham_so()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var d = await DungDuLieuAsync(host);

        var caNhan = await LayAsync(host, d.ThuViec.Id, PhamViDuLieu.CaNhan);
        Assert.Equal(d.ThuViec.Id, Assert.Single(caNhan.DanhSach).NhanVienId);

        var toanKs = await LayAsync(host, null, PhamViDuLieu.ToanKhachSan);
        Assert.Contains(toanKs.DanhSach, x => x.NhanVienId == d.NgoaiBoPhan.Id);
        Assert.DoesNotContain(toanKs.DanhSach, x => x.NhanVienId == d.CoKeTiep.Id || x.NhanVienId == d.NgoaiNguong.Id);

        await using (var scope = host.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HotelHR.Infrastructure.Data.AppDbContext>();
            db.ThamSoHeThong.Single(t => t.Ma == MaThamSo.HdCanhBaoHetHanNgay).GiaTri = "90";
            await db.SaveChangesAsync();
        }
        var nguong90 = await LayAsync(host, null, PhamViDuLieu.ToanKhachSan);
        Assert.Equal(90, nguong90.SoNgayCanhBao);
        Assert.Contains(nguong90.DanhSach, x => x.NhanVienId == d.NgoaiNguong.Id);
    }

    [Fact] // xuatDanhSachHopDong: theo phạm vi HOP_DONG.XEM, không có cột lương
    public async Task Xuat_excel_hop_dong_theo_pham_vi_khong_co_luong()
    {
        await using var host = await SqliteTestHost.CreateAsync();
        var d = await DungDuLieuAsync(host);
        await DangNhapAsync(host, "tbp.test", d.SapHet.Id, (DanhSachQuyen.HopDongXem, PhamViDuLieu.BoPhan));

        var tep = await DungAsync<IXuatHopDongService, TepXuatDto>(host,
            s => s.XuatAsync(new BoLocHopDong(null, null, null, null, null, null)));
        Assert.EndsWith(".xlsx", tep.TenFile);

        var kho = host.Services.GetRequiredService<KhoTepXuat>();
        var tt = kho.LayMotLan(int.Parse(tep.DuongDanTai.Split('/')[^1]), host.CurrentUser.Id!.Value);
        using var zip = new ZipArchive(new MemoryStream(tt!.NoiDung!));
        using var doc = new StreamReader(zip.GetEntry("xl/worksheets/sheet1.xml")!.Open());
        var sheet = await doc.ReadToEndAsync();
        Assert.Contains("Sắp Hết Hạn", sheet);
        Assert.Contains("Số HĐ", sheet);
        Assert.DoesNotContain("Bếp Sắp Hết", sheet);
        Assert.DoesNotContain("9000000", sheet);
    }
}
