using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace HotelHR.Tests.Common;

/// <summary>Dữ liệu mẫu chấm công (module-5 đợt 5C): ca, dòng lịch đã công bố, log (giờ địa phương ⇒ UTC), kỳ chốt.</summary>
public static class ChamCongMau
{
    /// <summary>Ngày quá khứ so với FakeTimeProvider (2026-12-17).</summary>
    public static readonly DateOnly Ngay = new(2026, 12, 14);

    public static async Task<T> DbAsync<T>(SqliteTestHost host, Func<AppDbContext, Task<T>> f)
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public static async Task<T> GoiAsync<TService, T>(SqliteTestHost host, Func<TService, Task<T>> f) where TService : notnull
    {
        await using var scope = host.CreateScope();
        return await f(scope.ServiceProvider.GetRequiredService<TService>());
    }

    /// <summary>Ca một đoạn [h1, h2), dung sai 5 / 5.</summary>
    public static Task<int> CaAsync(SqliteTestHost host, string ma, int h1, int h2) => DbAsync(host, async db =>
    {
        var ca = new Ca
        {
            Ma = ma, Ten = ma, SoCongQuyDoi = 1, DungSaiDiMuonPhut = 5, DungSaiVeSomPhut = 5,
            DoanGio = [new CaDoanGio { ThuTu = 1, GioBatDau = new(h1, 0), GioKetThuc = new(h2, 0) }],
        };
        db.Ca.Add(ca);
        await db.SaveChangesAsync();
        return ca.Id;
    });

    public static Task<int> LichAsync(SqliteTestHost host, int nvId, DateOnly ngay, int caId,
        TrangThaiLich trangThai = TrangThaiLich.DaCongBo) => DbAsync(host, async db =>
    {
        var l = new LichLamViec { NhanVienId = nvId, Ngay = ngay, CaId = caId, TrangThai = trangThai, Nguon = NguonLich.PhanTay };
        db.LichLamViec.Add(l);
        await db.SaveChangesAsync();
        return l.Id;
    });

    /// <summary>Thêm log theo giờ địa phương của <paramref name="ngay"/> (lechNgay cho log qua đêm).</summary>
    public static Task<int> LogAsync(SqliteTestHost host, int nvId, DateOnly ngay, NguonChamCong nguon,
        params (int H, int M, int LechNgay)[] gio) => DbAsync(host, async db =>
    {
        foreach (var (h, m, lech) in gio)
            db.LogChamCong.Add(new LogChamCong
            {
                NhanVienId = nvId, Nguon = nguon, NgayGhiNhan = ngay,
                ThoiDiem = host.Time.SangUtc(ngay.AddDays(lech).ToDateTime(new TimeOnly(h, m))),
            });
        return await db.SaveChangesAsync();
    });

    public static Task<int> ChotKyAsync(SqliteTestHost host, int nam, int thang) => DbAsync(host, async db =>
    {
        var tu = new DateOnly(nam, thang, 1);
        db.KyLuong.Add(new KyLuong { Nam = nam, Thang = thang, TuNgay = tu, DenNgay = tu.AddMonths(1).AddDays(-1), TrangThai = TrangThaiKyLuong.DaChotCong });
        return await db.SaveChangesAsync();
    });

    /// <summary>Đơn nghỉ đã duyệt một ngày (ghi thẳng – không qua luồng duyệt M4).</summary>
    public static Task<int> DonNghiDaDuyetAsync(SqliteTestHost host, int nvId, DateOnly ngay, BuoiNghi buoi, LoaiNghi loai) =>
        DbAsync(host, async db =>
        {
            var don = new DonNghiPhep
            {
                Loai = LoaiDon.NghiPhep, NhanVienId = nvId, TrangThai = TrangThaiDon.DaDuyet, NgayGui = DateTime.UtcNow,
                LoaiNghi = loai, TuNgay = ngay, DenNgay = ngay, BuoiBatDau = buoi, BuoiKetThuc = buoi,
                SoNgay = buoi == BuoiNghi.CaNgay ? 1 : 0.5m,
                Ngay = [new DonNghiPhepNgay { Ngay = ngay, Buoi = buoi, SoNgay = buoi == BuoiNghi.CaNgay ? 1 : 0.5m }],
            };
            db.DonNghiPhep.Add(don);
            await db.SaveChangesAsync();
            return don.Id;
        });
}
