using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using HotelHR.Application.Common;
using HotelHR.Application.Common.VanBan;
using HotelHR.Infrastructure.VanBan;

namespace HotelHR.Tests.Infrastructure;

/// <summary>Bộ trộn OpenXML (B3C.0–B3C.1): chuẩn hóa run, lặp dòng bảng, điều kiện, chân trang (TC-MAU-02, 03, TC-IN-02, 03).</summary>
public class TronVanBanTests
{
    private readonly TronVanBanOpenXml _tron = new();

    private static DuLieuTron DuLieu(int soPhuCap, string? ngayHetHan = "31/12/2027") => new(
        new Dictionary<string, string?>
        {
            ["HD.So"] = "HD-2026-00001", ["HD.NgayHetHan"] = ngayHetHan, ["NLD.HoTen"] = "Nguyễn Văn A",
            ["HD.LuongCoBan"] = "12.500.000", ["HD.LuongCoBan:chu"] = "Mười hai triệu năm trăm nghìn đồng",
        },
        new Dictionary<string, IReadOnlyList<IReadOnlyDictionary<string, string?>>>
        {
            ["PhuCap"] = [.. Enumerable.Range(1, soPhuCap).Select(i =>
                (IReadOnlyDictionary<string, string?>)new Dictionary<string, string?> { ["STT"] = $"{i}", ["Ten"] = $"PC{i}" })],
        });

    /// <summary>Đoạn văn có thẻ bị tách run như Word hay làm: "{{HD." + "So}}" (run thứ hai in đậm).</summary>
    private static byte[] MauTachRun(params OpenXmlElement[] them)
    {
        using var ms = new MemoryStream();
        using (var d = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document))
        {
            var body = new Body(new Paragraph(new Run(new Text("Số: {{HD.")), new Run(new RunProperties(new Bold()), new Text("So}} hết"))));
            foreach (var e in them) body.Append(e);
            d.AddMainDocumentPart().Document = new Document(body);
        }
        return ms.ToArray();
    }

    private static Paragraph P(string chu) => new(new Run(new Text(chu) { Space = SpaceProcessingModeValues.Preserve }));

    private static string Chu(byte[] docx, bool chanTrang = false)
    {
        using var d = WordprocessingDocument.Open(new MemoryStream(docx), false);
        var main = d.MainDocumentPart!;
        return chanTrang
            ? string.Concat(main.FooterParts.Select(f => f.Footer!.InnerText))
            : string.Join("|", main.Document!.Body!.Descendants<Paragraph>().Select(p => p.InnerText));
    }

    [Fact] // TC-MAU-02: run tách 2 → 1 trường, phần sau thẻ giữ định dạng
    public void Phan_tich_gom_run_tach_va_tron_dung()
    {
        var kq = _tron.PhanTich(MauTachRun(P("{{NLD.HoTen}} – {{HD.LuongCoBan:chu}} – {{TenNV}}")));
        Assert.Equal(["HD.So", "NLD.HoTen", "HD.LuongCoBan:chu", "TenNV"], kq.The.Select(t => t.Ten));

        var ra = Chu(_tron.Tron(kq.NoiDung, DuLieu(0), null));
        Assert.Equal("Số: HD-2026-00001 hết|Nguyễn Văn A – Mười hai triệu năm trăm nghìn đồng – {{TenNV}}", ra);
    }

    [Theory] // TC-IN-02: lặp trong dòng bảng – 3 phụ cấp ⇒ 3 dòng, 0 ⇒ dòng bị xóa
    [InlineData(3)]
    [InlineData(0)]
    public void Lap_dong_bang(int so)
    {
        var bang = new Table(
            new TableRow(new TableCell(P("STT")), new TableCell(P("Tên"))),
            new TableRow(new TableCell(P("{{#PhuCap}}{{STT}}")), new TableCell(P("{{PhuCap.Ten}}{{/PhuCap}}"))));
        var kq = _tron.PhanTich(MauTachRun(bang));
        Assert.Contains(kq.The, t => t is { Ten: "STT", VongLap: "PhuCap" });

        using var d = WordprocessingDocument.Open(new MemoryStream(_tron.Tron(kq.NoiDung, DuLieu(so), null)), false);
        var dong = d.MainDocumentPart!.Document!.Body!.Descendants<TableRow>().Select(r => r.InnerText).ToList();
        Assert.Equal(so + 1, dong.Count);
        if (so > 0) Assert.Equal("3PC3", dong[^1]);
    }

    [Fact] // Lặp đoạn văn giữa hai đoạn mốc
    public void Lap_doan_van()
    {
        var kq = _tron.PhanTich(MauTachRun(P("{{#PhuCap}}"), P("- {{Ten}}"), P("{{/PhuCap}}"), P("cuối")));
        Assert.Equal("Số: HD-2026-00001 hết|- PC1|- PC2|cuối", Chu(_tron.Tron(kq.NoiDung, DuLieu(2), null)));
    }

    [Theory] // TC-IN-03: điều kiện trong cùng đoạn – HĐ không xác định thời hạn ⇒ ẩn
    [InlineData("31/12/2027", "Từ 01/01 đến 31/12/2027.")]
    [InlineData(null, "Từ 01/01.")]
    public void Dieu_kien_trong_doan(string? ngayHetHan, string mongDoi)
    {
        var kq = _tron.PhanTich(MauTachRun(P("Từ 01/01{{?HD.NgayHetHan}} đến {{HD.NgayHetHan}}{{/HD.NgayHetHan}}.")));
        Assert.EndsWith(mongDoi, Chu(_tron.Tron(kq.NoiDung, DuLieu(0, ngayHetHan), null)));
    }

    [Fact]
    public void Dieu_kien_nhieu_doan_bi_xoa_khi_rong()
    {
        var kq = _tron.PhanTich(MauTachRun(P("{{?HD.NgayHetHan}}"), P("Có thời hạn"), P("{{/HD.NgayHetHan}}"), P("x")));
        Assert.Equal("Số: HD-2026-00001 hết|x", Chu(_tron.Tron(kq.NoiDung, DuLieu(0, null), null)));
    }

    [Theory] // TC-MAU-03: vòng lặp không đóng / lồng / sai vị trí
    [InlineData("{{#PhuCap}} chưa đóng")]
    [InlineData("{{#PhuCap}}{{STT}}{{/PhuCap}}")]
    [InlineData("{{/PhuCap}}")]
    [InlineData("{{?HD.So}}{{#PhuCap}}")]
    public void Chan_vong_lap_khong_hop_le(string doan)
    {
        var ex = Assert.Throws<LoiNghiepVuException>(() => _tron.PhanTich(MauTachRun(P(doan))));
        Assert.Equal(TronVanBanOpenXml.MaLoiVongLap, ex.Ma);
    }

    [Fact]
    public void Tep_khong_phai_docx_bi_chan() =>
        Assert.Equal(TronVanBanOpenXml.MaLoiKhongDocDuoc,
            Assert.Throws<LoiNghiepVuException>(() => _tron.PhanTich([1, 2, 3, 4])).Ma);

    [Fact] // FR-IN-03: chân trang nhận diện, tạo footer khi mẫu chưa có
    public void Them_chan_trang()
    {
        var ra = _tron.Tron(MauTachRun(), DuLieu(0), "HD-2026-00001 · Lần in 2 · Mã ABCD2345");
        Assert.Equal("HD-2026-00001 · Lần in 2 · Mã ABCD2345", Chu(ra, chanTrang: true));
    }

    [Fact] // Mẫu khởi đầu sinh từ danh mục phải tự qua được kiểm tra
    public void Mau_khoi_dau_hop_le()
    {
        var docx = _tron.TaoVanBan(HotelHR.Application.Services.HopDongLaoDong.InVanBan.MauKhoiDauHopDong.Khoi());
        var truong = HotelHR.Application.Services.HopDongLaoDong.InVanBan.PhanTichMauVanBan.DoiChieu(
            HotelHR.Domain.Enums.LoaiVanBan.HopDong, _tron.PhanTich(docx).The);
        Assert.Empty(truong.KhongNhanDien);
        Assert.Contains("NLD.SoCCCD", truong.HopLe);
        Assert.Contains("#PhuCap", truong.HopLe);
    }
}
