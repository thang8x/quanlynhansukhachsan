using System.Text;

namespace HotelHR.Application.Common.VanBan;

/// <summary>Đọc số tiền VND bằng chữ cho văn bản in (bộ định dạng <c>:chu</c>, NFR-35): 12.500.000 ⇒ "Mười hai triệu năm trăm nghìn đồng".</summary>
public static class SoTienBangChu
{
    private static readonly string[] So = ["không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín"];
    private static readonly string[] DonViNhom = ["", "nghìn", "triệu", "tỷ", "nghìn tỷ", "triệu tỷ"];

    public static string Doc(decimal soTien)
    {
        var so = (long)Math.Round(Math.Abs(soTien), 0, MidpointRounding.AwayFromZero);
        if (so == 0) return "Không đồng";

        var nhom = new List<int>();
        for (var x = so; x > 0; x /= 1000) nhom.Add((int)(x % 1000));
        if (nhom.Count > DonViNhom.Length) throw new ArgumentOutOfRangeException(nameof(soTien));

        var sb = new StringBuilder();
        for (var i = nhom.Count - 1; i >= 0; i--)
        {
            if (nhom[i] == 0) continue;
            var doc = DocBaChuSo(nhom[i], dayDu: i < nhom.Count - 1);
            sb.Append(doc);
            if (DonViNhom[i].Length > 0) sb.Append(' ').Append(DonViNhom[i]);
            sb.Append(' ');
        }
        var kq = (soTien < 0 ? "âm " : "") + sb.ToString().Trim() + " đồng";
        return char.ToUpperInvariant(kq[0]) + kq[1..];
    }

    /// <param name="dayDu">Nhóm không đứng đầu ⇒ đọc cả "không trăm", "lẻ" (1.005 ⇒ "một nghìn không trăm lẻ năm").</param>
    private static string DocBaChuSo(int n, bool dayDu)
    {
        int tram = n / 100, chuc = n / 10 % 10, donVi = n % 10;
        var phan = new List<string>();
        if (tram > 0 || dayDu) phan.Add($"{So[tram]} trăm");

        if (chuc == 0)
        {
            if (donVi > 0 && phan.Count > 0) phan.Add("lẻ");
        }
        else
        {
            phan.Add(chuc == 1 ? "mười" : $"{So[chuc]} mươi");
        }

        if (donVi > 0)
            phan.Add(donVi switch
            {
                1 when chuc > 1 => "mốt",
                5 when chuc > 0 => "lăm",
                _ => So[donVi],
            });
        return string.Join(' ', phan);
    }
}
