using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>Lỗi một dòng import (04 §1 <c>LoiDongImport</c>): số dòng trong tệp (1 = tiêu đề), cột, mã L01..L07.</summary>
public sealed record LoiDongImportDto(int Dong, string? Cot, string Ma);

/// <summary>Dòng hợp lệ: log vào / ra (giờ địa phương, ra &lt; vào ⇒ ngày hôm sau), ngày ghi nhận.</summary>
public sealed record DongChamCongHopLe(int Dong, int NhanVienId, DateOnly Ngay, DateTime? Vao, DateTime? Ra);

/// <summary>NV dùng để kiểm dòng: id, khoảng làm việc.</summary>
public sealed record NhanVienImport(int Id, DateOnly NgayVaoLam, DateOnly? NgayNghiViec);

/// <summary>
/// Kiểm từng dòng tệp chấm công – hàm thuần (module-5/02 §9). Cột: Mã NV · Ngày (dd/MM/yyyy hoặc số ngày Excel) ·
/// Giờ vào · Giờ ra (HH:mm hoặc phần ngày Excel). Mã lỗi: L01 NV không tồn tại, L02 ngày sai, L03 giờ sai / thiếu cả hai,
/// L04 trùng trong tệp, L05 kỳ đã chốt, L06 ngoài thời gian làm việc, L07 ngày tương lai.
/// </summary>
public static class KiemTraDongChamCong
{
    public static readonly IReadOnlyList<string> TieuDe = ["Mã nhân viên", "Ngày", "Giờ vào", "Giờ ra"];
    public const string CotMa = "A", CotNgay = "B", CotVao = "C", CotRa = "D";

    /// <summary>Tiêu đề đúng mẫu (so không dấu, không phân biệt hoa thường / khoảng trắng).</summary>
    public static bool DungTieuDe(IReadOnlyList<string>? dong) =>
        dong is not null && dong.Count >= TieuDe.Count
        && TieuDe.Select((t, i) => Chuan(t) == Chuan(dong[i])).All(x => x);

    public static (IReadOnlyList<DongChamCongHopLe> HopLe, IReadOnlyList<LoiDongImportDto> Loi) Kiem(
        IReadOnlyList<IReadOnlyList<string>> dongDuLieu, IReadOnlyDictionary<string, NhanVienImport> nhanVien,
        IReadOnlyList<(DateOnly TuNgay, DateOnly DenNgay)> kyDaChot, DateOnly homNay)
    {
        var hopLe = new List<DongChamCongHopLe>();
        var loi = new List<LoiDongImportDto>();
        var daGap = new HashSet<(string, DateOnly, DateTime?, DateTime?)>();
        for (var i = 0; i < dongDuLieu.Count; i++)
        {
            var o = dongDuLieu[i];
            var soDong = i + 2;
            string Cot(int c) => c < o.Count ? o[c].Trim() : "";
            if (Enumerable.Range(0, TieuDe.Count).All(c => Cot(c).Length == 0)) continue; // dòng trống

            var ma = Cot(0).ToUpperInvariant();
            if (!nhanVien.TryGetValue(ma, out var nv)) { loi.Add(new(soDong, CotMa, "L01")); continue; }
            if (DocNgay(Cot(1)) is not DateOnly ngay) { loi.Add(new(soDong, CotNgay, "L02")); continue; }
            var (okVao, vao) = DocGio(Cot(2));
            var (okRa, ra) = DocGio(Cot(3));
            if (!okVao || !okRa || (vao is null && ra is null)) { loi.Add(new(soDong, okVao ? CotRa : CotVao, "L03")); continue; }

            var tVao = vao is TimeOnly v ? ngay.ToDateTime(v) : (DateTime?)null;
            var tRa = ra is TimeOnly r ? (vao is TimeOnly v2 && r <= v2 ? ngay.AddDays(1) : ngay).ToDateTime(r) : (DateTime?)null;
            if (!daGap.Add((ma, ngay, tVao, tRa))) { loi.Add(new(soDong, null, "L04")); continue; }
            if (kyDaChot.ThuocKhoang(ngay)) { loi.Add(new(soDong, CotNgay, "L05")); continue; }
            if (ngay < nv.NgayVaoLam || (nv.NgayNghiViec is DateOnly nghi && ngay > nghi)) { loi.Add(new(soDong, CotNgay, "L06")); continue; }
            if (ngay > homNay) { loi.Add(new(soDong, CotNgay, "L07")); continue; }
            hopLe.Add(new DongChamCongHopLe(soDong, nv.Id, ngay, tVao, tRa));
        }
        return (hopLe, loi);
    }

    private static readonly string[] DinhDangNgay = ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"];
    private static readonly string[] DinhDangGio = ["HH:mm", "H:mm", "HH:mm:ss", "H:mm:ss"];

    /// <summary>"dd/MM/yyyy" (hoặc yyyy-MM-dd) hoặc số ngày Excel (1900 date system).</summary>
    public static DateOnly? DocNgay(string s)
    {
        if (DateOnly.TryParseExact(s, DinhDangNgay, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)) return d;
        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var so) && so is >= 1 and < 2958466
            ? DateOnly.FromDateTime(DateTime.FromOADate(Math.Floor(so)))
            : null;
    }

    /// <summary>Ô trống ⇒ (true, null); "HH:mm" hoặc phần ngày Excel [0, 1) ⇒ giờ; khác ⇒ (false, null).</summary>
    public static (bool Ok, TimeOnly? Gio) DocGio(string s)
    {
        if (s.Length == 0) return (true, null);
        if (TimeOnly.TryParseExact(s, DinhDangGio, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
            return (true, new TimeOnly(t.Hour, t.Minute));
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var so) && so is >= 0 and < 1)
        {
            var phut = (int)Math.Round(so * 24 * 60, MidpointRounding.AwayFromZero);
            return phut < 24 * 60 ? (true, new TimeOnly(phut / 60, phut % 60)) : (false, null);
        }
        return (false, null);
    }

    private static string Chuan(string s) => ChuoiTiengViet.BoDau(s).Replace(" ", "", StringComparison.Ordinal).ToUpperInvariant();
}
