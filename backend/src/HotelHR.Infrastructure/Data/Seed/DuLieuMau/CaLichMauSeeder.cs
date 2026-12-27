using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelHR.Infrastructure.Data.Seed.DuLieuMau;

/// <summary>
/// D5E.1 – dữ liệu mẫu ca &amp; lịch (module-5/06 §5E) cho Dev / E2E: ca dùng chung S / C / D (qua đêm) / G (ca gãy),
/// mẫu 8 ngày <c>S S C C D D OFF OFF</c> + kíp Nhà hàng (DEMO02) / Bar (DEMO05), mẫu ca gãy + kíp Bếp (DEMO03), định biên Nhà hàng,
/// lịch tháng này đã công bố theo mẫu (chu kỳ kíp tính từ đầu tháng trước), lịch HC cho NV BO (DEMO10). Idempotent: đã có ca mã <c>S</c> ⇒ bỏ qua.
/// Ghi trạng thái cuối (không qua service) – chỉ chạy khi bật <c>Seed:DuLieuMau</c>, không bao giờ ở Production.
/// </summary>
public sealed class CaLichMauSeeder(AppDbContext db, TimeProvider time, ILogger<CaLichMauSeeder> logger)
{
    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await db.Ca.IgnoreQueryFilters().AnyAsync(c => c.Ma == "S", ct)) return;
        if (!await db.NhanVien.AnyAsync(n => n.MaNhanVien == "DEMO02" || n.MaNhanVien == "DEMO03" || n.MaNhanVien == "DEMO05", ct)) return;
        var boPhan = await db.BoPhan.AsNoTracking().ToDictionaryAsync(b => b.Ma, b => b.Id, ct);

        var homNay = time.HomNay();
        // Chỉ công bố tháng này: chưa seed log chấm công ⇒ lịch tháng trước sẽ thành ngày vắng, chặn đối soát / chốt kỳ (E2E-46 M4).
        var dauThangNay = new DateOnly(homNay.Year, homNay.Month, 1);
        var dauThangTruoc = dauThangNay.AddMonths(-1);
        var cuoiThangNay = new DateOnly(homNay.Year, homNay.Month, 1).AddMonths(1).AddDays(-1);

        await db.TrongTransactionAsync(async c =>
        {
            // TrongTransactionAsync xóa ChangeTracker ⇒ nạp entity cần sửa / tham chiếu bên trong giao dịch.
            var nv = await db.NhanVien.AsTracking().Where(n => n.MaNhanVien.StartsWith(KichBanDuLieuMau.TienTo)).ToDictionaryAsync(n => n.MaNhanVien, c);
            var off = await db.Ca.AsTracking().FirstAsync(x => x.LaCaNghi && x.BoPhanId == null, c);
            var hc = await db.Ca.AsTracking().FirstAsync(x => x.LaCaHanhChinh, c);
            var s = TaoCa("S", "Ca sáng", "#2E8B57", (6, 14));
            var ch = TaoCa("C", "Ca chiều", "#D97706", (14, 22));
            var d = TaoCa("D", "Ca đêm", "#5B4B8A", (22, 6));
            var g = TaoCa("G", "Ca gãy", "#B4417A", (10, 14), (17, 21));
            db.Ca.AddRange(s, ch, d, g);

            var mauLt = TaoMau("LT8", "Lễ tân 3 ca 8 ngày", [s, s, ch, ch, d, d, off, off]);
            var mauBep = TaoMau("BEP-G", "Bếp ca gãy", [g, g, g, g, g, off, off]);
            db.MauXoayVong.AddRange(mauLt, mauBep);

            var kipA = TaoKip("NH-A", "Kíp A Nhà hàng", boPhan["FB-NH"], mauLt, dauThangTruoc);
            var kipB = TaoKip("BAR-A", "Kíp A Bar", boPhan["FB-BAR"], mauLt, dauThangTruoc.AddDays(4));
            var kipBep = TaoKip("BEP-1", "Kíp Bếp nóng", boPhan["BEP-NONG"], mauBep, dauThangTruoc);
            db.Kip.AddRange(kipA, kipB, kipBep);
            await db.SaveChangesAsync(c);

            foreach (var ca in new[] { s, ch, d })
                foreach (var loai in new[] { LoaiNgay.NgayThuong, LoaiNgay.CuoiTuan, LoaiNgay.NgayLe })
                    db.DinhBien.Add(new DinhBien { BoPhanId = boPhan["FB-NH"], CaId = ca.Id, LoaiNgay = loai, SoNguoiToiThieu = 1 });

            var congBo = time.GetUtcNow().UtcDateTime;
            foreach (var (ma, kip, mau) in new[] { ("DEMO02", kipA, mauLt), ("DEMO05", kipB, mauLt), ("DEMO03", kipBep, mauBep) })
            {
                var n = nv[ma];
                n.KipId = kip.Id;
                var chuKy = mau.ChiTiet.OrderBy(x => x.NgayThu).Select(x => x.CaId).ToArray();
                for (var ngay = dauThangNay; ngay <= cuoiThangNay; ngay = ngay.AddDays(1))
                {
                    var i = ((ngay.DayNumber - kip.NgayBatDauChuKy.DayNumber) % chuKy.Length + chuKy.Length) % chuKy.Length;
                    db.LichLamViec.Add(TaoLich(n.Id, ngay, chuKy[i], kip.Id, NguonLich.MauXoayVong, congBo));
                }
            }
            if (nv.TryGetValue("DEMO10", out var bo))
                for (var ngay = dauThangNay; ngay <= cuoiThangNay; ngay = ngay.AddDays(1))
                {
                    var nghi = ngay.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
                    db.LichLamViec.Add(TaoLich(bo.Id, ngay, nghi ? off.Id : hc.Id, null, NguonLich.HanhChinh, congBo));
                }
            await db.SaveChangesAsync(c);
            return 0;
        }, ct);
        logger.LogInformation("Đã seed dữ liệu mẫu ca & lịch (4 ca, 2 mẫu, 3 kíp) từ {Tu} đến {Den}.", dauThangNay, cuoiThangNay);
    }

    private static Ca TaoCa(string ma, string ten, string mau, params (int Tu, int Den)[] doan)
    {
        var ca = new Ca
        {
            Ma = ma, Ten = ten, MauHienThi = mau, SoCongQuyDoi = 1m, DungSaiDiMuonPhut = 5, DungSaiVeSomPhut = 5,
        };
        var stt = 0;
        foreach (var (tu, den) in doan)
            ca.DoanGio.Add(new CaDoanGio { ThuTu = ++stt, GioBatDau = new TimeOnly(tu, 0), GioKetThuc = new TimeOnly(den, 0) });
        return ca;
    }

    private static MauXoayVong TaoMau(string ma, string ten, IReadOnlyList<Ca> chuKy)
    {
        var mau = new MauXoayVong { Ma = ma, Ten = ten, SoNgayChuKy = chuKy.Count, MoTa = "Dữ liệu mẫu (DEMO)" };
        for (var i = 0; i < chuKy.Count; i++) mau.ChiTiet.Add(new MauXoayVongChiTiet { NgayThu = i + 1, Ca = chuKy[i] });
        return mau;
    }

    private static Kip TaoKip(string ma, string ten, int boPhanId, MauXoayVong mau, DateOnly batDau) =>
        new() { Ma = ma, Ten = ten, BoPhanId = boPhanId, MauXoayVong = mau, NgayBatDauChuKy = batDau };

    private static LichLamViec TaoLich(int nvId, DateOnly ngay, int caId, int? kipId, NguonLich nguon, DateTime congBo) => new()
    {
        NhanVienId = nvId, Ngay = ngay, CaId = caId, KipId = kipId, Nguon = nguon, TrangThai = TrangThaiLich.DaCongBo,
        ThoiDiemCongBo = congBo,
    };
}
