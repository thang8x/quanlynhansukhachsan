using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.DinhBienMua;

/// <summary>Kế hoạch / thực tế công suất (BR-MUA-03, API-DB-03/04): xem <c>CA.XEM</c>; nhập / import <c>CA.QUAN_LY</c> toàn KS.</summary>
public interface IKeHoachCongSuatService
{
    Task<IReadOnlyList<KeHoachCongSuatNgayDto>> DanhSachAsync(DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default);
    Task<int> LuuAsync(IReadOnlyList<DongKeHoachLenh> dong, CancellationToken ct = default);
    Task<KetQuaImportKeHoachDto> ImportAsync(TepChamCong tep, CancellationToken ct = default);
    Task<TepXuatDto> TepMauAsync(CancellationToken ct = default);
}

public sealed class KeHoachCongSuatService(IAppDbContext db, ICurrentUser user, PhamViCaLich phamVi, KhoTepXuat kho, TimeProvider time)
    : IKeHoachCongSuatService
{
    public const int SoNgayToiDa = 366;
    public const int GiaTriToiDa = 1_000_000;
    public const long KichThuocToiDa = 5 * 1024 * 1024;
    public static readonly string[] TieuDe = ["Ngày", "Loại (KH/TT)", "Phòng bán", "Phòng trả", "Khách", "Suất ăn"];

    public async Task<IReadOnlyList<KeHoachCongSuatNgayDto>> DanhSachAsync(DateOnly tuNgay, DateOnly denNgay, CancellationToken ct = default)
    {
        if (denNgay < tuNgay || denNgay.DayNumber - tuNgay.DayNumber >= SoNgayToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Khoảng ngày tối đa {SoNgayToiDa} ngày.");
        return await db.KeHoachCongSuat.AsNoTracking().Where(k => k.Ngay >= tuNgay && k.Ngay <= denNgay)
            .OrderBy(k => k.Ngay).ThenBy(k => k.LaThucTe)
            .Select(k => new KeHoachCongSuatNgayDto(k.Ngay, k.LaThucTe, k.SoPhongBan, k.SoPhongTra, k.SoKhach, k.SoSuatAn, k.Nguon))
            .ToListAsync(ct);
    }

    public async Task<int> LuuAsync(IReadOnlyList<DongKeHoachLenh> dong, CancellationToken ct = default)
    {
        await phamVi.DamBaoQuanLyAsync(null, ct);
        if (dong.Count is 0 or > SoNgayToiDa * 2) throw new LoiNghiepVuException(KiemTra.MaLoi, "Số dòng từ 1 đến 732.");
        if (dong.GroupBy(d => (d.Ngay, d.LaThucTe)).Any(g => g.Count() > 1))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mỗi ngày chỉ một dòng kế hoạch và một dòng thực tế.");
        if (dong.Any(d => !SoHopLe(d.SoPhongBan) || !SoHopLe(d.SoPhongTra) || !SoHopLe(d.SoKhach) || !SoHopLe(d.SoSuatAn)))
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Số liệu từ 0 đến {GiaTriToiDa}.");
        await GhiAsync(dong, NguonKeHoachCongSuat.NhapTay, ct);
        return dong.Count;
    }

    public async Task<KetQuaImportKeHoachDto> ImportAsync(TepChamCong tep, CancellationToken ct = default)
    {
        await phamVi.DamBaoQuanLyAsync(null, ct);
        if (!tep.TenFile.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) || tep.KichThuoc is <= 0 or > KichThuocToiDa)
            throw TepKhongHopLe();
        IReadOnlyList<IReadOnlyList<string>> bang;
        using (var ms = new MemoryStream())
        {
            await tep.NoiDung.CopyToAsync(ms, ct);
            ms.Position = 0;
            try { bang = XlsxDocDonGian.Doc(ms, SoNgayToiDa * 2 + 1); }
            catch (InvalidDataException) { throw TepKhongHopLe(); }
        }
        if (bang.Count == 0 || !DungTieuDe(bang[0]))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Tiêu đề cột không đúng mẫu.");
        var (hopLe, loi) = KiemDong(bang.Skip(1).ToList());
        if (hopLe.Count > 0) await GhiAsync(hopLe, NguonKeHoachCongSuat.Import, ct);
        return new KetQuaImportKeHoachDto(hopLe.Count, loi.Count, [.. loi.Take(ImportChamCongService.SoLoiTraVe)]);
    }

    public async Task<TepXuatDto> TepMauAsync(CancellationToken ct = default)
    {
        await phamVi.DamBaoQuanLyAsync(null, ct);
        var ngay = time.HomNay().AddDays(1);
        string D(DateOnly d) => d.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        var bytes = XlsxDonGian.Tao("KeHoachCongSuat", TieuDe,
            [new[] { D(ngay), "KH", "120", "110", "210", "180" }, new[] { D(ngay.AddDays(1)), "KH", "135", "", "", "" }]);
        return kho.Luu(user.Id ?? 0, "mau-ke-hoach-cong-suat.xlsx", XlsxDonGian.KieuNoiDung, bytes);
    }

    /// <summary>Kiểm từng dòng (dòng 1 của tệp là tiêu đề ⇒ số dòng báo lỗi bắt đầu từ 2). Thuần – có unit test.</summary>
    public static (List<DongKeHoachLenh> HopLe, List<LoiDongImportDto> Loi) KiemDong(IReadOnlyList<IReadOnlyList<string>> duLieu)
    {
        var hopLe = new List<DongKeHoachLenh>();
        var loi = new List<LoiDongImportDto>();
        var daCo = new HashSet<(DateOnly, bool)>();
        for (var i = 0; i < duLieu.Count; i++)
        {
            var d = duLieu[i];
            var soDong = i + 2;
            string Cot(int c) => c < d.Count ? d[c].Trim() : "";
            if (Enumerable.Range(0, TieuDe.Length).All(c => Cot(c).Length == 0)) continue;
            if (KiemTraDongChamCong.DocNgay(Cot(0)) is not DateOnly ngay) { loi.Add(new(soDong, TieuDe[0], MaLoiDongKeHoach.NgaySai)); continue; }
            bool? thucTe = Cot(1).ToUpperInvariant() switch { "" or "KH" => false, "TT" => true, _ => null };
            if (thucTe is not bool laThucTe) { loi.Add(new(soDong, TieuDe[1], MaLoiDongKeHoach.LoaiSai)); continue; }
            var so = new int?[4];
            var sai = -1;
            for (var c = 0; c < 4 && sai < 0; c++)
            {
                var s = Cot(c + 2);
                if (s.Length == 0) { if (c == 0) sai = c; continue; }
                if (decimal.TryParse(s, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var v)
                    && v == decimal.Truncate(v) && v >= 0 && v <= GiaTriToiDa) so[c] = (int)v;
                else sai = c;
            }
            if (sai >= 0) { loi.Add(new(soDong, TieuDe[sai + 2], MaLoiDongKeHoach.SoSai)); continue; }
            if (!daCo.Add((ngay, laThucTe))) { loi.Add(new(soDong, TieuDe[0], MaLoiDongKeHoach.TrungDong)); continue; }
            hopLe.Add(new DongKeHoachLenh(ngay, laThucTe, so[0]!.Value, so[1], so[2], so[3]));
        }
        return (hopLe, loi);
    }

    private async Task GhiAsync(IReadOnlyList<DongKeHoachLenh> dong, NguonKeHoachCongSuat nguon, CancellationToken ct)
    {
        var tu = dong.Min(d => d.Ngay);
        var den = dong.Max(d => d.Ngay);
        var cu = (await db.KeHoachCongSuat.Where(k => k.Ngay >= tu && k.Ngay <= den).ToListAsync(ct))
            .ToDictionary(k => (k.Ngay, k.LaThucTe));
        foreach (var d in dong)
        {
            if (!cu.TryGetValue((d.Ngay, d.LaThucTe), out var x))
            {
                x = new KeHoachCongSuat { Ngay = d.Ngay, LaThucTe = d.LaThucTe };
                db.KeHoachCongSuat.Add(x);
            }
            (x.SoPhongBan, x.SoPhongTra, x.SoKhach, x.SoSuatAn, x.Nguon) = (d.SoPhongBan, d.SoPhongTra, d.SoKhach, d.SoSuatAn, nguon);
        }
        await db.LuuCoKiemTraAsync(ct);
    }

    private static bool DungTieuDe(IReadOnlyList<string> dong) =>
        dong.Count >= TieuDe.Length && TieuDe.Select((t, i) => ChuoiTiengViet.BoDau(dong[i].Trim()).Equals(ChuoiTiengViet.BoDau(t),
            StringComparison.OrdinalIgnoreCase)).All(x => x);

    private static bool SoHopLe(int? v) => v is null or (>= 0 and <= GiaTriToiDa);

    private static LoiNghiepVuException TepKhongHopLe() =>
        new(MaLoiChamCong.TepKhongHopLe, "Tệp không phải .xlsx hợp lệ hoặc vượt 5 MB.");
}
