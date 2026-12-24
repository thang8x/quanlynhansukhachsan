using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>
/// Xuất Excel danh sách HĐ đang lọc (FR-CB-04, analyze/canh-bao-hop-dong API-CB-05): cùng bộ lọc / phạm vi như
/// <c>danhSachHopDong</c>, <b>không có cột lương</b> (Q-3E-16). Tiêu đề cột theo khuôn xuất NV.
/// </summary>
public interface IXuatHopDongService
{
    Task<TepXuatDto> XuatAsync(BoLocHopDong boLoc, CancellationToken ct = default);
}

public sealed class XuatHopDongService(
    IHopDongTruyVanService truyVan, KhoTepXuat kho, ICurrentUser user, TimeProvider time) : IXuatHopDongService
{
    /// <summary>Giới hạn dòng một lần xuất (như xuất NV).</summary>
    public const int SoDongToiDa = 5000;

    private static readonly string[] TieuDe =
    [
        "Số HĐ", "Mã NV", "Họ tên", "Bộ phận", "Chức danh", "Loại hợp đồng", "Ngày hiệu lực", "Ngày hết hạn",
        "Còn (ngày)", "Trạng thái",
    ];

    public async Task<TepXuatDto> XuatAsync(BoLocHopDong boLoc, CancellationToken ct = default)
    {
        var nguoiDung = user.Id ?? throw new LoiNghiepVuException(
            PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        var homNay = time.HomNay();
        var ds = await (await truyVan.LocAsync(boLoc, ct))
            .OrderByDescending(h => h.NgayHieuLuc).ThenByDescending(h => h.Id).Take(SoDongToiDa)
            .Select(h => new
            {
                h.SoHopDong, h.NhanVien.MaNhanVien, h.NhanVien.HoTen, BoPhan = h.BoPhan.Ten, ChucDanh = h.ChucDanh.Ten,
                h.Loai, h.NgayHieuLuc, h.NgayHetHan, h.TrangThai,
            })
            .ToListAsync(ct);

        var dong = ds.Select(x => (IReadOnlyList<string?>)
        [
            x.SoHopDong, x.MaNhanVien, x.HoTen, x.BoPhan, x.ChucDanh, Loai(x.Loai), Ngay(x.NgayHieuLuc),
            x.NgayHetHan is { } het ? Ngay(het) : null,
            x.NgayHetHan is { } h2 && x.TrangThai == TrangThaiHopDong.HieuLuc
                ? (h2.DayNumber - homNay.DayNumber).ToString(CultureInfo.InvariantCulture) : null,
            TrangThai(x.TrangThai),
        ]);

        var noiDung = XlsxDonGian.Tao("Hợp đồng", TieuDe, dong);
        var tenFile = $"hop-dong-{time.GetLocalNow():yyyyMMdd-HHmm}.xlsx";
        return kho.Luu(nguoiDung, tenFile, XlsxDonGian.KieuNoiDung, noiDung);
    }

    private static string Ngay(DateOnly d) => d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    private static string Loai(LoaiHopDong x) => x switch
    {
        LoaiHopDong.ThuViec => "Thử việc",
        LoaiHopDong.XacDinhThoiHan => "Xác định thời hạn",
        LoaiHopDong.KhongXacDinhThoiHan => "Không xác định thời hạn",
        LoaiHopDong.ThoiVu => "Thời vụ",
        _ => x.ToString(),
    };

    private static string TrangThai(TrangThaiHopDong x) => x switch
    {
        TrangThaiHopDong.Nhap => "Nháp",
        TrangThaiHopDong.ChoDuyet => "Chờ duyệt",
        TrangThaiHopDong.ChoKy => "Chờ ký",
        TrangThaiHopDong.DaKy => "Đã ký",
        TrangThaiHopDong.HieuLuc => "Hiệu lực",
        TrangThaiHopDong.HetHan => "Hết hạn",
        TrangThaiHopDong.ChamDut => "Chấm dứt",
        TrangThaiHopDong.DaHuy => "Đã hủy",
        _ => x.ToString(),
    };
}
