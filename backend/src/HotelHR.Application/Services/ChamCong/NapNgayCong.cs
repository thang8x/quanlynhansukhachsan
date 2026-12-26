using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>Một log đã đổi sang giờ địa phương.</summary>
public sealed record LogDiaPhuong(DateTime ThoiDiem, NguonChamCong Nguon);

/// <summary>Phân đoạn OT đã xác nhận giờ (giờ địa phương).</summary>
public sealed record DoanOTCongNhan(int NhanVienId, DateTime Tu, DateTime Den, decimal SoGio);

/// <summary>Dữ liệu nạp một lượt cho tính lại ngày công (02 §4.6: một truy vấn / bảng).</summary>
public sealed record DuLieuNgayCong(
    IReadOnlyList<LichLamViec> Lich,
    IReadOnlyDictionary<int, CaDuLieu> Ca,
    IReadOnlyDictionary<int, (int DiMuon, int VeSom)> DungSai,
    ILookup<int, LogDiaPhuong> Log,
    IReadOnlyDictionary<(int NhanVienId, DateOnly Ngay), NghiTrongNgay> Nghi,
    IReadOnlySet<(int NhanVienId, DateOnly Ngay)> NgayLe,
    ILookup<int, DoanOTCongNhan> OT,
    IReadOnlyDictionary<int, NgayCong> HienCo,
    IReadOnlyList<NgayCong> MoCoi,
    IReadOnlyList<(DateOnly TuNgay, DateOnly DenNgay)> KyDaChot,
    ThamSoChamCong ThamSo);

/// <summary>Nạp lịch (đã công bố / khóa), ca, log, đơn nghỉ, ngày lễ theo NV, OT đã xác nhận, ngày công hiện có.</summary>
public sealed class NapNgayCong(IAppDbContext db, IThamSoService thamSo, LichQuyUocService quyUoc, TimeProvider time)
{
    /// <summary>Log được xét từ B − 6h đến E + 8h ⇒ nạp rộng [tu − 1, den + 2].</summary>
    private const int GioTruoc = 6;
    private const int GioSau = 8;

    public async Task<DuLieuNgayCong> NapAsync(IReadOnlyCollection<int>? nhanVienIds, DateOnly tu, DateOnly den,
        CancellationToken ct)
    {
        var qLich = db.LichLamViec.AsNoTracking().Where(l => l.Ngay >= tu && l.Ngay <= den && l.TrangThai != TrangThaiLich.Nhap);
        if (nhanVienIds is not null) qLich = qLich.Where(l => nhanVienIds.Contains(l.NhanVienId));
        var lich = await qLich.ToListAsync(ct);
        var ids = lich.Select(l => l.NhanVienId).Distinct().ToList();

        var caIds = lich.Select(l => l.CaId).Distinct().ToList();
        var ca = await db.Ca.AsNoTracking().Include(c => c.DoanGio).Where(c => caIds.Contains(c.Id)).ToListAsync(ct);

        var tuUtc = time.SangUtc(tu.AddDays(-1).ToDateTime(TimeOnly.MinValue));
        var denUtc = time.SangUtc(den.AddDays(2).ToDateTime(TimeOnly.MinValue));
        var log = await db.LogChamCong.AsNoTracking()
            .Where(x => ids.Contains(x.NhanVienId) && x.ThoiDiem >= tuUtc && x.ThoiDiem < denUtc)
            .Select(x => new { x.NhanVienId, x.ThoiDiem, x.Nguon }).ToListAsync(ct);

        var nghi = await db.DonNghiPhepNgay.AsNoTracking()
            .Where(x => ids.Contains(x.DonTu.NhanVienId) && x.DonTu.TrangThai == TrangThaiDon.DaDuyet && x.Ngay >= tu && x.Ngay <= den)
            .Select(x => new { x.DonTu.NhanVienId, x.Ngay, x.Buoi, Nhom = x.DonTu.LoaiNghi }).ToListAsync(ct);

        var otRaw = await db.PhieuOTPhanDoan.AsNoTracking()
            .Where(d => ids.Contains(d.PhieuOT.NhanVienId) && d.PhieuOT.TrangThai == TrangThaiDon.DaDuyet
                && d.PhieuOT.DaXacNhanGio && d.TuLuc < denUtc && d.DenLuc > tuUtc)
            .Select(d => new { d.PhieuOT.NhanVienId, d.TuLuc, d.DenLuc, d.SoGio }).ToListAsync(ct);

        var quy = ids.Count == 0 ? new Dictionary<int, IReadOnlyList<NgayLich>>()
            : await quyUoc.LayLichAsync(ids, tu, den, ct);
        var lichIds = lich.Select(l => l.Id).ToList();
        var hienCo = await db.NgayCong.Where(n => lichIds.Contains(n.LichLamViecId)).ToDictionaryAsync(n => n.LichLamViecId, ct);
        // Ngày công có dòng lịch đã bị xóa / về nháp ⇒ không còn căn cứ.
        var qMoCoi = db.NgayCong.Where(n => n.Ngay >= tu && n.Ngay <= den && !lichIds.Contains(n.LichLamViecId));
        if (nhanVienIds is not null) qMoCoi = qMoCoi.Where(n => nhanVienIds.Contains(n.NhanVienId));
        var moCoi = await qMoCoi.ToListAsync(ct);

        return new DuLieuNgayCong(
            lich,
            ca.ToDictionary(c => c.Id, CaDto.DuLieu),
            ca.ToDictionary(c => c.Id, c => (c.DungSaiDiMuonPhut, c.DungSaiVeSomPhut)),
            log.ToLookup(x => x.NhanVienId, x => new LogDiaPhuong(time.SangDiaPhuong(x.ThoiDiem), x.Nguon)),
            GopNghi(nghi.Select(x => (x.NhanVienId, x.Ngay, x.Buoi, x.Nhom))),
            quy.SelectMany(kv => kv.Value.Where(n => n.Loai == LoaiNgayLich.Le).Select(n => (kv.Key, n.Ngay))).ToHashSet(),
            otRaw.ToLookup(x => x.NhanVienId,
                x => new DoanOTCongNhan(x.NhanVienId, time.SangDiaPhuong(x.TuLuc), time.SangDiaPhuong(x.DenLuc), x.SoGio)),
            hienCo,
            moCoi,
            await db.KhoangDaChotAsync(tu, den, ct),
            await ThamSoAsync(ct));
    }

    /// <summary>Gộp phần nghỉ trong ngày: sáng + chiều (hai đơn) hoặc một dòng cả ngày ⇒ cả ngày.</summary>
    public static Dictionary<(int, DateOnly), NghiTrongNgay> GopNghi(IEnumerable<(int Nv, DateOnly Ngay, BuoiNghi Buoi, LoaiNghi Nhom)> ds) =>
        ds.GroupBy(x => (x.Nv, x.Ngay)).ToDictionary(g => g.Key, g =>
        {
            var buoi = g.Select(x => x.Buoi).Distinct().ToList();
            var caNgay = buoi.Contains(BuoiNghi.CaNgay) || (buoi.Contains(BuoiNghi.Sang) && buoi.Contains(BuoiNghi.Chieu));
            return new NghiTrongNgay(caNgay ? BuoiNghi.CaNgay : buoi[0], g.First().Nhom);
        });

    /// <summary>Tham số <c>CC_*</c> + khung đêm.</summary>
    public async Task<ThamSoChamCong> ThamSoAsync(CancellationToken ct) => new(
        await thamSo.LaySoNguyenAsync(MaThamSo.CcVaoTruocPhut, ct: ct),
        await thamSo.LaySoNguyenAsync(MaThamSo.CcVaoSauPhut, ct: ct),
        await thamSo.LaySoNguyenAsync(MaThamSo.CcRaTruocPhut, ct: ct),
        await thamSo.LaySoNguyenAsync(MaThamSo.CcRaSauPhut, ct: ct),
        string.Equals(await thamSo.LayGiaTriAsync(MaThamSo.CcTruToanBoKhiVuotDungSai, ct: ct), "true", StringComparison.OrdinalIgnoreCase),
        await thamSo.LaySoNguyenAsync(MaThamSo.CcOtPhatSinhToiThieuPhut, ct: ct),
        TimeOnly.Parse(await thamSo.LayGiaTriAsync(MaThamSo.OtDemTu, ct: ct) ?? "22:00"),
        TimeOnly.Parse(await thamSo.LayGiaTriAsync(MaThamSo.OtDemDen, ct: ct) ?? "06:00"));

    /// <summary>Cửa sổ log / OT của một dòng lịch: [B − 6h, E + 8h] (ca nghỉ: cả ngày).</summary>
    public static (DateTime Tu, DateTime Den) CuaSo(KhoangCa k) =>
        k.BatDau is { } b && k.KetThuc is { } e
            ? (b.AddHours(-GioTruoc), e.AddHours(GioSau))
            : (k.Ngay.ToDateTime(TimeOnly.MinValue), k.Ngay.AddDays(1).ToDateTime(TimeOnly.MinValue));
}
