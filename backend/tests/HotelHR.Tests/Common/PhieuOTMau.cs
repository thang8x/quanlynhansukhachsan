using HotelHR.Application.Services.NghiPhep.TangCa;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using static HotelHR.Tests.Common.DonNghiMau;

namespace HotelHR.Tests.Common;

/// <summary>Dữ liệu mẫu đợt 4D: gọi service phiếu OT, ghi thẳng giờ OT đã duyệt để dựng tình huống trần.</summary>
public static class PhieuOTMau
{
    public static TimeOnly G(int gio, int phut = 0) => new(gio, phut);

    public static Task<KetQuaTaoPhieuOTDto> TaoAsync(this SqliteTestHost host, int[] nhanVienIds, DateOnly ngay,
        TimeOnly tu, TimeOnly den, HinhThucBuOT bu = HinhThucBuOT.TraTien, bool leTrongCa = false, string? lyDo = "Tiệc") =>
        host.GoiAsync<IPhieuOTService, KetQuaTaoPhieuOTDto>(s => s.TaoAsync(
            new TaoPhieuOTLenh(nhanVienIds, new KhoangOT(ngay, tu, den), bu, leTrongCa, lyDo)));

    public static async Task<PhieuOTDto> TaoMotAsync(this SqliteTestHost host, int nhanVienId, DateOnly ngay, TimeOnly tu,
        TimeOnly den) => (await host.TaoAsync([nhanVienId], ngay, tu, den)).Phieu.Single();

    public static Task<IReadOnlyList<XemTruocPhieuOTDto>> XemTruocAsync(this SqliteTestHost host, int[] nhanVienIds,
        DateOnly ngay, TimeOnly tu, TimeOnly den) =>
        host.GoiAsync<IPhieuOTService, IReadOnlyList<XemTruocPhieuOTDto>>(s =>
            s.XemTruocAsync(nhanVienIds, new KhoangOT(ngay, tu, den), false));

    public static string Rv(PhieuOTDto p) => Convert.ToBase64String(p.RowVersionGoc is { Length: > 0 } r ? r : [0]);

    public static async Task<PhieuOTDto> DuyetAsync(this SqliteTestHost host, PhieuOTDto p) =>
        (await host.GoiAsync<IDuyetPhieuOTService, KetQuaPhieuOTDto>(s => s.DuyetAsync(p.Id, Rv(p), null))).Phieu;

    public static async Task<PhieuOTDto> HuyAsync(this SqliteTestHost host, PhieuOTDto p, string? lyDo = null) =>
        (await host.GoiAsync<IDuyetPhieuOTService, KetQuaPhieuOTDto>(s => s.HuyAsync(p.Id, Rv(p), lyDo))).Phieu;

    public static async Task<PhieuOTDto> XacNhanAsync(this SqliteTestHost host, PhieuOTDto p, TimeOnly tu, TimeOnly den) =>
        (await host.GoiAsync<IDuyetPhieuOTService, KetQuaPhieuOTDto>(s => s.XacNhanGioAsync(p.Id, Rv(p), tu, den))).Phieu;

    public static Task<PhieuOTDto?> ChiTietPhieuAsync(this SqliteTestHost host, int id) =>
        host.GoiAsync<IPhieuOTTruyVanService, PhieuOTDto?>(s => s.ChiTietAsync(id));

    public static async Task<IReadOnlyList<PhanDoanOTDto>> PhanDoanAsync(this SqliteTestHost host, int id) =>
        [.. (await host.GoiAsync<IPhieuOTTruyVanService, ILookup<int, PhanDoanOTDto>>(s => s.PhanDoanTheoPhieuAsync([id])))[id]];

    /// <summary>Ghi thẳng một phiếu đã duyệt có một đoạn ngày thường (dựng giờ đã có cho tình huống trần).</summary>
    public static async Task ThemGioDaDuyetAsync(SqliteTestHost host, int nhanVienId, DateOnly ngay, decimal gio)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var tu = DateTime.SpecifyKind(ngay.ToDateTime(G(1)), DateTimeKind.Utc);
        var den = tu.AddMinutes((double)(gio * 60));
        var p = new PhieuOT
        {
            NhanVienId = nhanVienId, NgayOT = ngay, NgayGui = tu, TrangThai = TrangThaiDon.DaDuyet, ThoiDiemBatDau = tu,
            ThoiDiemKetThuc = den, SoGio = gio, LoaiOT = LoaiOT.NgayThuong,
        };
        p.PhanDoan.Add(new PhieuOTPhanDoan
        {
            TuLuc = tu, DenLuc = den, NgayLich = ngay, LoaiNgay = LoaiOT.NgayThuong, SoGio = gio, HeSo = 1.5m,
        });
        db.PhieuOT.Add(p);
        await db.SaveChangesAsync();
    }

    /// <summary>Thêm phiên bản tham số hệ thống có hiệu lực từ <paramref name="tuNgay"/>.</summary>
    public static async Task DatThamSoAsync(SqliteTestHost host, string ma, string giaTri, DateOnly tuNgay)
    {
        await using var scope = host.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.ThamSoHeThong.Add(new ThamSoHeThong { Ma = ma, GiaTri = giaTri, NgayHieuLuc = tuNgay });
        await db.SaveChangesAsync();
    }
}
