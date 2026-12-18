using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;

namespace HotelHR.Application.Common.Xuat;

/// <summary>
/// Ghi tệp .xlsx một sheet (Office Open XML tối giản) bằng thư viện chuẩn – không thêm phụ thuộc NuGet.
/// Mọi ô là chuỗi (inline string) để giữ nguyên số 0 đầu của mã/CCCD/SĐT; dòng tiêu đề in đậm, cố định khi cuộn.
/// </summary>
public static class XlsxDonGian
{
    public const string KieuNoiDung = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    public static byte[] Tao(string tenSheet, IReadOnlyList<string> tieuDe, IEnumerable<IReadOnlyList<string?>> dong)
    {
        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
        {
            Ghi(zip, "[Content_Types].xml", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/><Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/><Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/></Types>
                """);
            Ghi(zip, "_rels/.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/></Relationships>
                """);
            Ghi(zip, "xl/workbook.xml", $"""
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><sheets><sheet name="{Xml(tenSheet)}" sheetId="1" r:id="rId1"/></sheets></workbook>
                """);
            Ghi(zip, "xl/_rels/workbook.xml.rels", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/><Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/></Relationships>
                """);
            Ghi(zip, "xl/styles.xml", """
                <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
                <styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><fonts count="2"><font><sz val="11"/><name val="Calibri"/></font><font><b/><sz val="11"/><name val="Calibri"/></font></fonts><fills count="2"><fill><patternFill patternType="none"/></fill><fill><patternFill patternType="gray125"/></fill></fills><borders count="1"><border/></borders><cellStyleXfs count="1"><xf/></cellStyleXfs><cellXfs count="2"><xf/><xf fontId="1" applyFont="1"/></cellXfs></styleSheet>
                """);
            Ghi(zip, "xl/worksheets/sheet1.xml", Sheet(tieuDe, dong));
        }
        return ms.ToArray();
    }

    private static string Sheet(IReadOnlyList<string> tieuDe, IEnumerable<IReadOnlyList<string?>> dsDong)
    {
        var sb = new StringBuilder("""<?xml version="1.0" encoding="UTF-8" standalone="yes"?><worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">""");
        sb.Append("""<sheetViews><sheetView workbookViewId="0"><pane ySplit="1" topLeftCell="A2" activePane="bottomLeft" state="frozen"/></sheetView></sheetViews>""");
        sb.Append("<cols>");
        for (var i = 1; i <= tieuDe.Count; i++) sb.Append(CultureInfo.InvariantCulture, $"""<col min="{i}" max="{i}" width="20" customWidth="1"/>""");
        sb.Append("</cols><sheetData>");
        Dong(sb, 1, tieuDe, kieu: 1);
        var so = 2;
        foreach (var d in dsDong) Dong(sb, so++, d, kieu: 0);
        sb.Append("</sheetData></worksheet>");
        return sb.ToString();
    }

    private static void Dong(StringBuilder sb, int so, IReadOnlyList<string?> o, int kieu)
    {
        sb.Append(CultureInfo.InvariantCulture, $"""<row r="{so}">""");
        for (var i = 0; i < o.Count; i++)
        {
            if (string.IsNullOrEmpty(o[i])) continue;
            sb.Append(CultureInfo.InvariantCulture, $"""<c r="{TenCot(i)}{so}" t="inlineStr" s="{kieu}"><is><t xml:space="preserve">{Xml(o[i]!)}</t></is></c>""");
        }
        sb.Append("</row>");
    }

    /// <summary>0 → A, 25 → Z, 26 → AA.</summary>
    public static string TenCot(int chiSo)
    {
        var ten = "";
        for (var n = chiSo + 1; n > 0; n = (n - 1) / 26) ten = (char)('A' + (n - 1) % 26) + ten;
        return ten;
    }

    private static string Xml(string s) => SecurityElement.Escape(s);

    private static void Ghi(ZipArchive zip, string ten, string noiDung)
    {
        using var w = new StreamWriter(zip.CreateEntry(ten, CompressionLevel.Optimal).Open(), new UTF8Encoding(false));
        w.Write(noiDung.Trim());
    }
}
