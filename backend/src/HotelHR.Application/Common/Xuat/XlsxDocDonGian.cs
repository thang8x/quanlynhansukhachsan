using System.Globalization;
using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;

namespace HotelHR.Application.Common.Xuat;

/// <summary>
/// Đọc sheet đầu tiên của tệp .xlsx thành bảng chuỗi (đối xứng <see cref="XlsxDonGian"/>) bằng thư viện chuẩn.
/// Hỗ trợ ô sharedStrings, inlineStr, số (giữ dạng chữ, dấu chấm thập phân), boolean. Công thức lấy giá trị đã lưu.
/// Tệp hỏng / không phải xlsx ⇒ <see cref="InvalidDataException"/>.
/// </summary>
public static class XlsxDocDonGian
{
    private static readonly XNamespace Ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace NsR = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly XNamespace NsPkg = "http://schemas.openxmlformats.org/package/2006/relationships";

    /// <summary>Danh sách dòng (dòng 1 = tiêu đề); mỗi dòng đủ cột tới ô cuối có dữ liệu, ô trống = "".</summary>
    public static IReadOnlyList<IReadOnlyList<string>> Doc(Stream tep, int toiDaDong = 5000)
    {
        try
        {
            using var zip = new ZipArchive(tep, ZipArchiveMode.Read, leaveOpen: true);
            var chuoiChung = DocChuoiChung(zip);
            var sheet = DocXml(zip, DuongDanSheetDau(zip))
                ?? throw new InvalidDataException("Không tìm thấy sheet.");
            var ketQua = new List<IReadOnlyList<string>>();
            foreach (var row in sheet.Descendants(Ns + "row"))
            {
                if (ketQua.Count >= toiDaDong) throw new InvalidDataException("Tệp vượt số dòng cho phép.");
                var soDong = (int?)row.Attribute("r") ?? ketQua.Count + 1;
                while (ketQua.Count < soDong - 1) ketQua.Add([]);
                var o = new List<string>();
                foreach (var c in row.Elements(Ns + "c"))
                {
                    var cot = c.Attribute("r") is { } r ? ChiSoCot(r.Value) : o.Count;
                    while (o.Count < cot) o.Add("");
                    o.Add(GiaTri(c, chuoiChung));
                }
                ketQua.Add(o);
            }
            return ketQua;
        }
        catch (Exception ex) when (ex is XmlException or InvalidOperationException or FormatException)
        {
            throw new InvalidDataException("Tệp .xlsx không hợp lệ.", ex);
        }
    }

    /// <summary>"AB12" → 27.</summary>
    public static int ChiSoCot(string thamChieu)
    {
        var n = 0;
        foreach (var ch in thamChieu.TakeWhile(char.IsLetter)) n = n * 26 + (char.ToUpperInvariant(ch) - 'A' + 1);
        return n - 1;
    }

    private static string GiaTri(XElement c, IReadOnlyList<string> chuoiChung)
    {
        var kieu = (string?)c.Attribute("t");
        if (kieu == "inlineStr") return string.Concat(c.Descendants(Ns + "t").Select(t => t.Value));
        var v = c.Element(Ns + "v")?.Value ?? "";
        return kieu switch
        {
            "s" when int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i)
                && i >= 0 && i < chuoiChung.Count => chuoiChung[i],
            "b" => v == "1" ? "TRUE" : "FALSE",
            _ => v,
        };
    }

    private static List<string> DocChuoiChung(ZipArchive zip)
    {
        var xml = DocXml(zip, "xl/sharedStrings.xml");
        return xml is null
            ? []
            : [.. xml.Root!.Elements(Ns + "si").Select(si => string.Concat(si.Descendants(Ns + "t").Select(t => t.Value)))];
    }

    private static string DuongDanSheetDau(ZipArchive zip)
    {
        var wb = DocXml(zip, "xl/workbook.xml") ?? throw new InvalidDataException("Thiếu workbook.");
        var rid = (string?)wb.Descendants(Ns + "sheet").FirstOrDefault()?.Attribute(NsR + "id");
        var rels = DocXml(zip, "xl/_rels/workbook.xml.rels");
        var dich = rels?.Root!.Elements(NsPkg + "Relationship").FirstOrDefault(r => (string?)r.Attribute("Id") == rid)
            ?.Attribute("Target")?.Value ?? "worksheets/sheet1.xml";
        return dich.StartsWith('/') ? dich.TrimStart('/') : "xl/" + dich;
    }

    private static XDocument? DocXml(ZipArchive zip, string ten)
    {
        var entry = zip.GetEntry(ten);
        if (entry is null) return null;
        using var s = entry.Open();
        var cfg = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        using var r = XmlReader.Create(s, cfg);
        return XDocument.Load(r);
    }
}
