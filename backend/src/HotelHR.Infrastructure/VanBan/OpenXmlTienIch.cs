using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace HotelHR.Infrastructure.VanBan;

/// <summary>Thao tác OpenXML dùng chung cho bộ trộn: chuẩn hóa run, thay thẻ, chân trang.</summary>
internal static partial class OpenXmlTienIch
{
    [GeneratedRegex(@"\{\{\s*([^{}]+?)\s*\}\}")]
    public static partial Regex The();

    /// <summary>Gốc nội dung: thân văn bản, mọi header, footer.</summary>
    public static IEnumerable<OpenXmlPartRootElement> CacGoc(WordprocessingDocument d)
    {
        var main = d.MainDocumentPart ?? throw new InvalidDataException("Thiếu phần nội dung chính.");
        if (main.Document is { } doc) yield return doc;
        foreach (var h in main.HeaderParts) if (h.Header is { } x) yield return x;
        foreach (var f in main.FooterParts) if (f.Footer is { } y) yield return y;
    }

    /// <summary>
    /// Word hay tách <c>{{HD.So}}</c> thành nhiều run (gõ sửa, kiểm chính tả). Gom mỗi thẻ về run chứa ký tự đầu;
    /// phần chữ sau thẻ giữ ở run cũ (giữ định dạng). Duyệt thẻ từ cuối lên nên vị trí phía trước không đổi.
    /// </summary>
    public static void ChuanHoa(Paragraph p)
    {
        var texts = p.Descendants<Text>().ToList();
        if (texts.Count < 2) return;
        var full = string.Concat(texts.Select(t => t.Text));
        if (!full.Contains("{{", StringComparison.Ordinal)) return;

        var dau = new int[texts.Count];
        for (int i = 0, pos = 0; i < texts.Count; pos += texts[i].Text.Length, i++) dau[i] = pos;

        foreach (var m in The().Matches(full).Reverse())
        {
            int s = m.Index, e = m.Index + m.Length - 1;
            int ti = ViTri(texts, dau, s), tj = ViTri(texts, dau, e);
            if (ti == tj) continue;
            var a = texts[ti];
            var b = texts[tj];
            var truoc = a.Text[..(s - dau[ti])];
            var sau = b.Text[(e - dau[tj] + 1)..];
            for (var k = ti + 1; k < tj; k++) texts[k].Text = "";
            b.Text = sau;
            a.Text = truoc + m.Value;
            GiuKhoangTrang(a);
            GiuKhoangTrang(b);
        }
    }

    private static int ViTri(List<Text> texts, int[] dau, int x)
    {
        for (var i = texts.Count - 1; i >= 0; i--)
            if (dau[i] <= x && x < dau[i] + texts[i].Text.Length) return i;
        throw new InvalidOperationException("Vị trí thẻ nằm ngoài đoạn văn.");
    }

    public static void GiuKhoangTrang(Text t) => t.Space = SpaceProcessingModeValues.Preserve;

    /// <summary>Thay mọi thẻ trong một phần tử; <paramref name="giaTri"/> trả null ⇒ giữ nguyên thẻ.</summary>
    public static void ThayThe(OpenXmlElement goc, Func<string, string?> giaTri)
    {
        foreach (var t in goc.Descendants<Text>().ToList())
        {
            if (!t.Text.Contains("{{", StringComparison.Ordinal)) continue;
            var moi = The().Replace(t.Text, m => giaTri(m.Groups[1].Value) ?? m.Value);
            if (moi == t.Text) continue;
            DatChu(t, moi);
        }
    }

    /// <summary>Gán chữ, xuống dòng (<c>\n</c>) thành &lt;w:br/&gt; trong cùng run.</summary>
    private static void DatChu(Text t, string chu)
    {
        var dong = chu.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        t.Text = dong[0];
        GiuKhoangTrang(t);
        OpenXmlElement sau = t;
        foreach (var d in dong.Skip(1))
        {
            var br = new Break();
            sau.InsertAfterSelf(br);
            var tt = new Text(d);
            GiuKhoangTrang(tt);
            br.InsertAfterSelf(tt);
            sau = tt;
        }
    }

    /// <summary>Xóa chuỗi thẻ (vd. <c>{{#PhuCap}}</c>) khỏi mọi đoạn chữ trong phần tử.</summary>
    public static void XoaChuoi(OpenXmlElement goc, string chuoi)
    {
        foreach (var t in goc.Descendants<Text>())
            if (t.Text.Contains(chuoi, StringComparison.Ordinal)) t.Text = t.Text.Replace(chuoi, "", StringComparison.Ordinal);
    }

    /// <summary>Thêm dòng nhận diện vào mọi footer; văn bản chưa có footer ⇒ tạo footer mặc định cho mọi section.</summary>
    public static void ThemChanTrang(WordprocessingDocument d, string noiDung)
    {
        var main = d.MainDocumentPart!;
        if (!main.FooterParts.Any())
        {
            var fp = main.AddNewPart<FooterPart>();
            fp.Footer = new Footer();
            var id = main.GetIdOfPart(fp);
            var body = main.Document!.Body!;
            var dsSection = body.Descendants<SectionProperties>().ToList();
            if (dsSection.Count == 0)
            {
                var sp = new SectionProperties();
                body.Append(sp);
                dsSection.Add(sp);
            }
            foreach (var sp in dsSection)
                sp.PrependChild(new FooterReference { Type = HeaderFooterValues.Default, Id = id });
        }
        foreach (var fp in main.FooterParts)
        {
            fp.Footer ??= new Footer();
            fp.Footer.Append(DoanChanTrang(noiDung));
        }
    }

    private static Paragraph DoanChanTrang(string noiDung)
    {
        var t = new Text(noiDung);
        GiuKhoangTrang(t);
        return new Paragraph(
            new ParagraphProperties(new Justification { Val = JustificationValues.Right }),
            new Run(new RunProperties(new FontSize { Val = "16" }, new Italic()), t));
    }

    /// <summary>Đoạn văn mới (mẫu khởi đầu) – Times New Roman.</summary>
    public static Paragraph Doan(string noiDung, bool dam, bool canGiua, int coChu)
    {
        var rp = new RunProperties(
            new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman", ComplexScript = "Times New Roman" },
            new FontSize { Val = (coChu * 2).ToString(System.Globalization.CultureInfo.InvariantCulture) });
        if (dam) rp.Append(new Bold());
        var t = new Text(noiDung);
        GiuKhoangTrang(t);
        var pp = new ParagraphProperties(new SpacingBetweenLines { After = "80" });
        if (canGiua) pp.Append(new Justification { Val = JustificationValues.Center });
        return new Paragraph(pp, new Run(rp, t));
    }

    public static Table Bang(IReadOnlyList<IReadOnlyList<string>> dong, bool coTieuDe)
    {
        static BorderType Vien<T>() where T : BorderType, new() => new T { Val = BorderValues.Single, Size = 4 };
        var bang = new Table(new TableProperties(
            new TableWidth { Type = TableWidthUnitValues.Pct, Width = "5000" },
            new TableBorders(Vien<TopBorder>(), Vien<BottomBorder>(), Vien<LeftBorder>(), Vien<RightBorder>(),
                Vien<InsideHorizontalBorder>(), Vien<InsideVerticalBorder>())));
        for (var i = 0; i < dong.Count; i++)
            bang.Append(new TableRow(dong[i].Select(o => new TableCell(Doan(o, coTieuDe && i == 0, false, 11)))));
        return bang;
    }
}
