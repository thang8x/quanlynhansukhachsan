using HotelHR.Application.Common.VanBan;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.HopDongMau;

namespace HotelHR.Tests.Common;

/// <summary>Dữ liệu mẫu đợt 3C: thông tin đơn vị, người ký, mẫu văn bản, HĐ đã duyệt chờ ký.</summary>
public static class InVanBanMau
{
    /// <summary>Host HR có thêm quyền quản lý mẫu văn bản.</summary>
    public static async Task<SqliteTestHost> TaoHostAsync()
    {
        var host = await HopDongMau.TaoHostAsync();
        await DangNhapHrAsync(host);
        return host;
    }

    public static Task DangNhapHrAsync(SqliteTestHost host) => DangNhapAsync(host,
        (DanhSachQuyen.HopDongQuanLy, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.HopDongXemLuong, PhamViDuLieu.ToanKhachSan),
        (DanhSachQuyen.MauVanBanQuanLy, PhamViDuLieu.ToanKhachSan));

    /// <summary>Nhập đủ thông tin đơn vị (bắt buộc để in) và một người ký mặc định; trả Id người ký.</summary>
    public static async Task<int> ChuanBiDonViAsync(SqliteTestHost host, bool dayDu = true)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var dv = await db.ThongTinDonVi.SingleAsync();
        dv.TenPhapNhan = "Công ty TNHH Khách sạn Mẫu";
        dv.MaSoThue = dayDu ? "0101234567" : null;
        dv.DiaChi = "1 Tràng Tiền, Hà Nội";
        var ky = new NguoiKyDaiDien
        {
            HoTen = "Đặng Văn Quản Lý", ChucVu = "Tổng Giám đốc", LaDaiDienPhapLuat = true,
            HieuLucTu = new DateOnly(2020, 1, 1), LaMacDinh = true,
        };
        db.NguoiKyDaiDien.Add(ky);
        await db.SaveChangesAsync();
        return ky.Id;
    }

    /// <summary>NV đủ giấy tờ để in (CCCD, địa chỉ thường trú).</summary>
    public static Task<NhanVien> ThemNhanVienAsync(SqliteTestHost host, TrangThaiNhanVien tt = TrangThaiNhanVien.ChinhThuc,
        bool coCccd = true) =>
        NhanVienMau.ThemAsync(host, "FO-LT", "LT-NV", tuyChinh: nv =>
        {
            nv.TrangThai = tt;
            nv.SoCCCD = coCccd ? "001095000123" : null;
            nv.DiaChiThuongTru = "12 Hàng Bài, Hà Nội";
        });

    /// <summary>Tải mẫu khởi đầu lên làm mẫu mặc định cho mọi loại HĐ.</summary>
    public static async Task<KetQuaLuuMauVanBanDto> TaiMauAsync(SqliteTestHost host, string ten = "Mẫu HĐLĐ",
        LoaiHopDong? loai = null, bool macDinh = true)
    {
        await using var scope = host.CreateScope();
        var bytes = scope.ServiceProvider.GetRequiredService<ITronVanBan>().TaoVanBan(MauKhoiDauHopDong.Khoi());
        var svc = scope.ServiceProvider.GetRequiredService<IMauVanBanService>();
        return await svc.TaiLenAsync(new ThongTinMauVanBanLenh(ten, LoaiVanBan.HopDong, loai, macDinh, null),
            new TepTaiLen("mau.docx", bytes.LongLength, new MemoryStream(bytes)));
    }

    /// <summary>Lập → trình → GM duyệt ⇒ HĐ <c>CHO_KY</c>; đăng nhập lại HR khi xong.</summary>
    public static async Task<HopDongDto> HopDongChoKyAsync(SqliteTestHost host, ThongTinHopDongLenh lenh, int nvId)
    {
        var hd = (await TaoAsync(host, nvId, lenh)).HopDong;
        hd = await DungAsync<IQuyTrinhHopDongService, HopDongDto>(host, s => s.TrinhDuyetAsync(hd.Id, Rv(hd), null));
        await DangNhapAsync(host, "gm.test", null,
            (DanhSachQuyen.HopDongDuyet, PhamViDuLieu.ToanKhachSan), (DanhSachQuyen.HopDongXem, PhamViDuLieu.ToanKhachSan));
        hd = await DungAsync<IQuyTrinhHopDongService, HopDongDto>(host, s => s.DuyetAsync(hd.Id, Rv(hd), null));
        await DangNhapHrAsync(host);
        return hd;
    }

    public static Task<KetQuaInVanBanDto> InAsync(SqliteTestHost host, int hopDongId, int mauId, int kyId,
        DinhDangIn dinhDang = DinhDangIn.Docx) =>
        DungAsync<IInVanBanService, KetQuaInVanBanDto>(host,
            s => s.InTrinhKyAsync(new InTrinhKyLenh(hopDongId, mauId, kyId, dinhDang)));

    public static Task<HopDongDto> ChiTietAsync(SqliteTestHost host, int id) =>
        DungAsync<IHopDongTruyVanService, HopDongDto>(host, s => s.ChiTietAsync(id));
}
