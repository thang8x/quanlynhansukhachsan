using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using HotelHR.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Common;

/// <summary>Dữ liệu mẫu đợt 4C: tài khoản thật (FK lịch sử duyệt), vai NV / TBP / GM, gọi service đơn nghỉ.</summary>
public static class DonNghiMau
{
    public const int PhepNam = 1;
    public const int NghiBu = 2;
    public const int KetHon = 3;
    public const int KhongLuong = 7;
    public const int OmDau = 8;
    public const int NghiLe = 13;

    /// <summary>Một người dùng của kịch bản: tài khoản + hồ sơ NV.</summary>
    public sealed record Vai(int NguoiDungId, int NhanVienId, (string Ma, PhamViDuLieu PhamVi)[] Quyen);

    public static async Task<int> TaoNguoiDungAsync(SqliteTestHost host, string ten, int? nhanVienId)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var u = new NguoiDung
        {
            UserName = ten, NormalizedUserName = ten.ToUpperInvariant(), HoTen = ten, NhanVienId = nhanVienId,
            SecurityStamp = Guid.NewGuid().ToString(),
        };
        db.Users.Add(u);
        await db.SaveChangesAsync();
        return u.Id;
    }

    /// <summary>NV khối BO (nghỉ T7, CN) ở bộ phận cho trước, đã được cấp 12 ngày phép năm <paramref name="nam"/>.</summary>
    public static async Task<Vai> TaoVaiAsync(SqliteTestHost host, string ten, string maBoPhan, string maChucDanh, int nam,
        params (string Ma, PhamViDuLieu PhamVi)[] quyen)
    {
        var nv = await NhanVienMau.ThemAsync(host, maBoPhan, maChucDanh, ten, n => n.NhomLaoDong = NhomLaoDong.BO);
        await NghiPhepMau.ThemButToanAsync(host, nv.Id, LoaiQuyNghi.PhepNam, LoaiButToanNghi.CapPhep, 12,
            new DateOnly(nam, 1, 1), nam, new DateOnly(nam + 1, 3, 31));
        return new Vai(await TaoNguoiDungAsync(host, ten, nv.Id), nv.Id, quyen);
    }

    public static readonly (string, PhamViDuLieu)[] QuyenNv =
        [(DanhSachQuyen.DonTao, PhamViDuLieu.CaNhan), (DanhSachQuyen.DonXem, PhamViDuLieu.CaNhan)];
    public static readonly (string, PhamViDuLieu)[] QuyenTbp =
    [
        (DanhSachQuyen.DonTao, PhamViDuLieu.BoPhan), (DanhSachQuyen.DonXem, PhamViDuLieu.BoPhan),
        (DanhSachQuyen.DonDuyet, PhamViDuLieu.BoPhan),
    ];
    public static readonly (string, PhamViDuLieu)[] QuyenGm =
    [
        (DanhSachQuyen.DonXem, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.DonDuyetCap2, PhamViDuLieu.ToanKhachSan),
    ];
    public static readonly (string, PhamViDuLieu)[] QuyenHr =
    [
        (DanhSachQuyen.DonTao, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.DonXem, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.DonDuyet, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.DonDuyetCap2, PhamViDuLieu.ToanKhachSan),
    ];

    public static void La(this SqliteTestHost host, Vai vai)
    {
        host.CurrentUser.Id = vai.NguoiDungId;
        host.CurrentUser.TenDangNhap = $"u{vai.NguoiDungId}";
        host.CurrentUser.NhanVienId = vai.NhanVienId;
        host.CurrentUser.DsQuyen.Clear();
        host.CurrentUser.DsQuyen.AddRange(vai.Quyen.Select(q => new QuyenCuaToi(q.Ma, q.PhamVi)));
    }

    public static async Task<T> GoiAsync<TService, T>(this SqliteTestHost host, Func<TService, Task<T>> thaoTac)
        where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await thaoTac(scope.ServiceProvider.GetRequiredService<TService>());
    }

    public static Task<KetQuaDonNghiDto> GuiAsync(this SqliteTestHost host, int loai, DateOnly tu, DateOnly den,
        BuoiNghi batDau = BuoiNghi.CaNgay, BuoiNghi ketThuc = BuoiNghi.CaNgay, decimal? soGio = null, string? lyDo = "Việc gia đình",
        int? nhanVienId = null) =>
        host.GoiAsync<IDonNghiPhepService, KetQuaDonNghiDto>(s => s.GuiAsync(
            new GuiDonNghiLenh(nhanVienId, loai, new ThoiGianDon(tu, den, batDau, ketThuc, soGio), lyDo, null)));

    public static Task<DonNghiPhepDto?> ChiTietAsync(this SqliteTestHost host, int id) =>
        host.GoiAsync<IDonNghiTruyVanService, DonNghiPhepDto?>(s => s.ChiTietAsync(id));

    /// <summary>rowVersion hiện tại (SQLite không có rowversion ⇒ chuỗi bất kỳ hợp lệ base64).</summary>
    public static string Rv(DonNghiPhepDto d) => Convert.ToBase64String(d.RowVersionGoc is { Length: > 0 } r ? r : [0]);

    public static async Task<T> DocAsync<T>(this SqliteTestHost host, Func<AppDbContext, Task<T>> doc)
    {
        await using var scope = host.CreateScope();
        return await doc(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public static Task<decimal> KhaDungAsync(this SqliteTestHost host, int nvId, int nam) =>
        host.DocAsync(db => db.SoDuNghi.Where(x => x.NhanVienId == nvId && x.NamPhep == nam).SumAsync(x => x.SoLuong));
}
