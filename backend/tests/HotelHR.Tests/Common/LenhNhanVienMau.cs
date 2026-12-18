using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Tests.Common;

/// <summary>Id danh mục / tổ chức từ seed + lệnh tạo NV hợp lệ để test chỉnh từng trường.</summary>
public sealed record IdSeed(
    int VietNam, int MyQuocTich, int Kinh, int PhatGiao, int Con, int Vcb, int HaNoi, int HaGiangCu,
    int BoPhanLeTan, int BoPhanBuong, int ChucDanhLeTan, int ChucDanhBuong, int BoPhanHcns)
{
    public static async Task<IdSeed> DocAsync(AppDbContext db)
    {
        async Task<int> Dm(string loai, string ma) =>
            await db.DanhMuc.Where(d => d.LoaiDanhMuc.Ma == loai && d.Ma == ma).Select(d => d.Id).SingleAsync();
        async Task<int> Bp(string ma) => await db.BoPhan.Where(b => b.Ma == ma).Select(b => b.Id).SingleAsync();
        async Task<int> Cd(string ma) => await db.ChucDanh.Where(c => c.Ma == ma).Select(c => c.Id).SingleAsync();

        return new IdSeed(
            await Dm("QUOC_TICH", "VN"), await Dm("QUOC_TICH", "US"), await Dm("DAN_TOC", "01"),
            await db.DanhMuc.Where(d => d.LoaiDanhMuc.Ma == "TON_GIAO").Select(d => d.Id).FirstAsync(),
            await Dm("QUAN_HE_GIA_DINH", "CON"), await Dm("NGAN_HANG", "VCB"),
            await db.TinhThanh.Where(t => t.Ten == "Hà Nội").Select(t => t.Id).SingleAsync(),
            await db.TinhThanh.Where(t => t.Ten == "Hà Giang").Select(t => t.Id).SingleAsync(),
            await Bp("FO-LT"), await Bp("HK-BP"), await Cd("LT-NV"), await Cd("HK-NVB"), await Bp("HCNS"));
    }

    /// <summary>NV Việt Nam đủ trường bắt buộc, vào lễ tân.</summary>
    public TaoNhanVienLenh TaoHopLe(string cccd = "001099000111", string hoTen = "  trần   thị  bình ") => new(
        new DinhDanhNhanVienLenh(hoTen, GioiTinh.Nu, new DateOnly(1999, 3, 4)),
        new NhanThanNhanVienLenh(null, Kinh, null, null, TinhTrangHonNhan.DocThan, HaGiangCu, "Xã Lũng Cú", null, null),
        new GiayToNhanVienLenh(cccd, new DateOnly(2021, 5, 1), "Cục CS QLHC về TTXH", null),
        null,
        new LienHeNhanVienLenh("0901 234.567", "binh@example.com", null, null, null, null),
        new NganHangNhanVienLenh(Vcb, null, "1234567890", null),
        new CongViecNhanVienLenh(BoPhanLeTan, ChucDanhLeTan, null, null, new DateOnly(2026, 12, 1), LoaiHinhLamViec.ToanThoiGian, null),
        TrangThaiNhanVien.ThuViec,
        "Nhập dữ liệu ban đầu khi triển khai");
}
