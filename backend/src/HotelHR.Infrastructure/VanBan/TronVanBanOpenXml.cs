using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using HotelHR.Application.Common;
using HotelHR.Application.Common.VanBan;
using static HotelHR.Infrastructure.VanBan.OpenXmlTienIch;

namespace HotelHR.Infrastructure.VanBan;

/// <summary>Trộn mẫu .docx bằng OpenXML SDK (D4) – cú pháp xem <see cref="ITronVanBan"/>.</summary>
public sealed class TronVanBanOpenXml : ITronVanBan
{
    public const string MaLoiKhongDocDuoc = "MAU_KHONG_DOC_DUOC";
    public const string MaLoiVongLap = "MAU_VONG_LAP_KHONG_HOP_LE";

    /// <summary>Thẻ mở / đóng khối: <c>#Ten</c> lặp, <c>?Ten</c> điều kiện, <c>/Ten</c> đóng.</summary>
    private sealed record Moc(Text Chu, Paragraph Doan, char Loai, string Ten, string Nguyen);

    public KetQuaPhanTichMau PhanTich(byte[] docx)
    {
        using var ms = new MemoryStream();
        ms.Write(docx);
        var the = new List<TheTron>();
        try
        {
            using (var d = WordprocessingDocument.Open(ms, true))
            {
                if (d.MainDocumentPart?.VbaProjectPart is not null) throw LoiKhongDoc();
                foreach (var goc in CacGoc(d))
                {
                    foreach (var p in goc.Descendants<Paragraph>()) ChuanHoa(p);
                    KiemTraKhoi(goc, the);
                }
                d.Save();
            }
        }
#pragma warning disable CA1031 // mọi lỗi đọc gói OpenXML (FileFormatException, XmlException…) = tệp không đọc được
        catch (Exception ex) when (ex is not LoiNghiepVuException and not OutOfMemoryException)
#pragma warning restore CA1031
        {
            throw LoiKhongDoc();
        }
        return new KetQuaPhanTichMau(ms.ToArray(), the);
    }

    public byte[] Tron(byte[] mau, DuLieuTron duLieu, string? chanTrang)
    {
        using var ms = new MemoryStream();
        ms.Write(mau);
        using (var d = WordprocessingDocument.Open(ms, true))
        {
            foreach (var goc in CacGoc(d).ToList())
            {
                foreach (var p in goc.Descendants<Paragraph>()) ChuanHoa(p);
                MoRongVongLap(goc, duLieu);
                XuLyDieuKien(goc, duLieu);
                ThayThe(goc, ten => GiaTri(ten, duLieu.Truong, null));
            }
            if (chanTrang is not null) ThemChanTrang(d, chanTrang);
            d.Save();
        }
        return ms.ToArray();
    }

    public byte[] TaoVanBan(IReadOnlyList<KhoiVanBan> khoi)
    {
        using var ms = new MemoryStream();
        using (var d = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document))
        {
            var main = d.AddMainDocumentPart();
            var body = new Body();
            foreach (var k in khoi)
                body.Append(k switch
                {
                    DoanVan x => Doan(x.NoiDung, x.Dam, x.CanGiua, x.CoChu),
                    BangVanBan x => (OpenXmlElement)Bang(x.Dong, x.CoTieuDe),
                    _ => throw new ArgumentOutOfRangeException(nameof(khoi)),
                });
            body.Append(new SectionProperties(new PageMargin
            {
                Top = 1134, Bottom = 1134, Left = 1701, Right = 1134, Header = 720, Footer = 720, Gutter = 0,
            }));
            main.Document = new Document(body);
            d.Save();
        }
        return ms.ToArray();
    }

    // ── Kiểm tra cấu trúc khối (FR-MAU-02) ──

    private static void KiemTraKhoi(OpenXmlPartRootElement goc, List<TheTron> the)
    {
        Moc? mo = null;
        foreach (var p in goc.Descendants<Paragraph>().ToList())
            foreach (var t in p.Descendants<Text>().ToList())
                foreach (System.Text.RegularExpressions.Match m in The().Matches(t.Text))
                {
                    var ten = m.Groups[1].Value;
                    switch (ten[0])
                    {
                        case '#' or '?':
                            if (mo is not null || ten.Length < 2) throw LoiVongLap(); // không lồng khối
                            mo = new Moc(t, p, ten[0], ten[1..], m.Value);
                            the.Add(new TheTron(ten, null));
                            break;
                        case '/':
                            if (mo is null || mo.Ten != ten[1..]) throw LoiVongLap();
                            KiemTraViTri(mo, p);
                            mo = null;
                            break;
                        default:
                            the.Add(new TheTron(ten, mo?.Loai == '#' ? mo.Ten : null));
                            break;
                    }
                }
        if (mo is not null) throw LoiVongLap();
    }

    /// <summary>Lặp: cùng một dòng bảng hoặc hai đoạn anh em; điều kiện: cùng đoạn hoặc hai đoạn anh em.</summary>
    private static void KiemTraViTri(Moc mo, Paragraph dong)
    {
        if (mo.Doan == dong)
        {
            if (mo.Loai == '#') throw LoiVongLap();
            return;
        }
        if (mo.Loai == '#' && mo.Doan.Ancestors<TableRow>().FirstOrDefault() is { } r
            && r == dong.Ancestors<TableRow>().FirstOrDefault()) return;
        if (mo.Doan.Parent != dong.Parent) throw LoiVongLap();
    }

    // ── Trộn ──

    private static List<Moc> CacMoc(OpenXmlElement goc) =>
        [.. from p in goc.Descendants<Paragraph>()
            from t in p.Descendants<Text>()
            from m in The().Matches(t.Text)
            let ten = m.Groups[1].Value
            where ten.Length > 1 && ten[0] is '#' or '?' or '/'
            select new Moc(t, p, ten[0], ten[1..], m.Value)];

    private static (Moc Mo, Moc Dong)? KhoiDau(OpenXmlElement goc, char loai)
    {
        var ds = CacMoc(goc);
        var mo = ds.FirstOrDefault(x => x.Loai == loai);
        if (mo is null) return null;
        var dong = ds.SkipWhile(x => x != mo).FirstOrDefault(x => x.Loai == '/' && x.Ten == mo.Ten)
            ?? throw LoiVongLap();
        return (mo, dong);
    }

    private static void MoRongVongLap(OpenXmlElement goc, DuLieuTron duLieu)
    {
        while (KhoiDau(goc, '#') is ({ } mo, { } dong))
        {
            if (mo.Doan == dong.Doan) throw LoiVongLap();
            var ds = duLieu.VongLap.TryGetValue(mo.Ten, out var x) ? x : [];
            var dongBang = mo.Doan.Ancestors<TableRow>().FirstOrDefault();
            List<OpenXmlElement> mau;
            OpenXmlElement neo;
            if (mo.Doan != dong.Doan && dongBang is not null && dongBang == dong.Doan.Ancestors<TableRow>().FirstOrDefault())
            {
                XoaChuoi(dongBang, mo.Nguyen);
                XoaChuoi(dongBang, dong.Nguyen);
                mau = [dongBang];
                neo = dongBang;
            }
            else
            {
                mau = [.. mo.Doan.ElementsAfter().TakeWhile(e => e != dong.Doan)];
                neo = mo.Doan;
            }

            foreach (var phanTu in ds)
            {
                var pt = KemTienTo(phanTu, mo.Ten);
                foreach (var e in mau)
                {
                    var ban = e.CloneNode(true);
                    ThayThe(ban, ten => GiaTri(ten, duLieu.Truong, pt));
                    neo.InsertBeforeSelf(ban);
                }
            }
            foreach (var e in mau) e.Remove();
            if (neo != dongBang)
            {
                mo.Doan.Remove();
                dong.Doan.Remove();
            }
        }
    }

    private static void XuLyDieuKien(OpenXmlElement goc, DuLieuTron duLieu)
    {
        while (KhoiDau(goc, '?') is ({ } mo, { } dong))
        {
            var hien = duLieu.Truong.TryGetValue(mo.Ten, out var v) && !string.IsNullOrWhiteSpace(v);
            if (mo.Doan == dong.Doan)
            {
                var texts = mo.Doan.Descendants<Text>().ToList();
                int i = texts.IndexOf(mo.Chu), j = texts.IndexOf(dong.Chu);
                if (hien || i < 0 || j < 0)
                {
                    XoaChuoi(mo.Doan, mo.Nguyen);
                    XoaChuoi(mo.Doan, dong.Nguyen);
                    continue;
                }
                var a = texts[i].Text.IndexOf(mo.Nguyen, StringComparison.Ordinal);
                var b = texts[j].Text.IndexOf(dong.Nguyen, StringComparison.Ordinal);
                if (i == j)
                {
                    texts[i].Text = texts[i].Text[..a] + texts[i].Text[(b + dong.Nguyen.Length)..];
                    continue;
                }
                texts[i].Text = texts[i].Text[..a];
                for (var k = i + 1; k < j; k++) texts[k].Text = "";
                texts[j].Text = texts[j].Text[(b + dong.Nguyen.Length)..];
                continue;
            }
            if (!hien)
                foreach (var e in mo.Doan.ElementsAfter().TakeWhile(e => e != dong.Doan).ToList()) e.Remove();
            mo.Doan.Remove();
            dong.Doan.Remove();
        }
    }

    /// <summary>Phần tử vòng lặp trước, rồi trường chung; <c>Ten:hoa</c> tự in hoa khi dữ liệu không có khóa riêng.</summary>
    private static string? GiaTri(
        string ten, IReadOnlyDictionary<string, string?> chung, IReadOnlyDictionary<string, string?>? phanTu)
    {
        if (Tim(ten, out var v)) return v ?? "";
        var hai = ten.LastIndexOf(':');
        if (hai <= 0 || !Tim(ten[..hai], out var goc)) return null;
        return ten[(hai + 1)..] == "hoa" ? (goc ?? "").ToUpper(System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) : goc ?? "";

        bool Tim(string k, out string? gt)
        {
            if (phanTu is not null && phanTu.TryGetValue(k, out gt)) return true;
            return chung.TryGetValue(k, out gt);
        }
    }

    /// <summary>Phần tử vòng lặp dùng được cả <c>{{Ten}}</c> lẫn <c>{{PhuCap.Ten}}</c>.</summary>
    private static Dictionary<string, string?> KemTienTo(IReadOnlyDictionary<string, string?> phanTu, string vongLap)
    {
        var d = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var (k, v) in phanTu)
        {
            d[k] = v;
            if (!k.StartsWith(vongLap + ".", StringComparison.Ordinal)) d.TryAdd($"{vongLap}.{k}", v);
        }
        return d;
    }

    private static LoiNghiepVuException LoiKhongDoc() =>
        new(MaLoiKhongDocDuoc, "Không đọc được tệp mẫu (không phải .docx hợp lệ hoặc có macro).");

    private static LoiNghiepVuException LoiVongLap() =>
        new(MaLoiVongLap, "Vòng lặp / điều kiện trong mẫu không đóng đúng hoặc đặt sai vị trí.");
}
