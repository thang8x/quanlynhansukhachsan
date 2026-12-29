using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong;

/// <summary>
/// Import biến động lương từ Excel (FR-BD-02 – M6-AN-02 BD-03): tất cả hoặc không; lỗi theo dòng, dòng trùng chỉ cảnh báo;
/// <c>kiemTraTruoc</c> = chạy thử không ghi.
/// </summary>
public interface IImportBienDongLuongService
{
    Task<KetQuaImportBienDongDto> ImportAsync(int kyLuongId, TepBienDong tep, bool kiemTraTruoc, CancellationToken ct = default);
    TepXuatDto TepMau();
}

public sealed class ImportBienDongLuongService(IAppDbContext db, ICurrentUser user, IThamSoService thamSo,
    TrangThaiKyLuongLuong trangThai, KhoTepXuat kho) : IImportBienDongLuongService
{
    public const long KichThuocToiDa = 5 * 1024 * 1024;
    public static readonly IReadOnlyList<string> TieuDe = ["MaNhanVien", "MaKhoan", "SoTien", "GhiChu", "KyGoc"];

    private sealed record DongHopLe(int Dong, int NhanVienId, int KhoanLuongId, decimal SoTien, int? KyGocId, string? GhiChu);

    public async Task<KetQuaImportBienDongDto> ImportAsync(int kyLuongId, TepBienDong tep, bool kiemTraTruoc, CancellationToken ct = default)
    {
        if (!tep.TenFile.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) || tep.KichThuoc is <= 0 or > KichThuocToiDa)
            throw TepKhongHopLe();
        var ky = await trangThai.DamBaoNhapLieuAsync(kyLuongId, ct);
        var bang = await DocAsync(tep.NoiDung, ct);
        if (bang.Count == 0 || !DungTieuDe(bang[0]))
            throw new LoiNghiepVuException(MaLoiLuong.TepSaiMau, "Tiêu đề cột không đúng mẫu.");
        var toiDa = await thamSo.LaySoNguyenAsync(MaThamSo.LuongImportToiDaDong, ky.DenNgay, ct);
        var duLieu = bang.Skip(1).Select((d, i) => (Dong: i + 2, O: d)).Where(x => x.O.Any(o => o.Trim().Length > 0)).ToList();
        if (duLieu.Count > toiDa)
            throw new LoiNghiepVuException(MaLoiLuong.TepQuaNhieuDong, $"Tệp vượt {toiDa} dòng.", [$"{toiDa}"]);

        var (hopLe, loi) = await KiemTraAsync(ky, duLieu, ct);
        var canhBao = await DongTrungAsync(kyLuongId, hopLe, ct);
        var ghi = loi.Count == 0 && !kiemTraTruoc && hopLe.Count > 0;
        if (ghi)
            await db.TrongTransactionAsync(async c =>
            {
                await db.KhoaUngDungAsync(TrangThaiKyLuongLuong.TaiNguyenKhoa(kyLuongId), c);
                await trangThai.DamBaoNhapLieuAsync(kyLuongId, c);
                foreach (var h in hopLe)
                    db.BienDongLuong.Add(new BienDongLuong
                    {
                        KyLuongId = kyLuongId, NhanVienId = h.NhanVienId, KhoanLuongId = h.KhoanLuongId, SoTien = h.SoTien,
                        KyGocId = h.KyGocId, GhiChu = h.GhiChu, Nguon = NguonBienDong.ImportExcel,
                    });
                await trangThai.DanhDauTinhLaiAsync(kyLuongId, c);
                await db.LuuCoKiemTraAsync(c);
                return true;
            }, ct);
        return new KetQuaImportBienDongDto(duLieu.Count, hopLe.Count, ghi, loi, canhBao);
    }

    public TepXuatDto TepMau()
    {
        var bytes = XlsxDonGian.Tao("BienDongLuong", TieuDe,
            [new[] { "NV0001", "THUONG", "1000000", "Thưởng doanh số", "" }, new[] { "NV0002", "TRUY_LINH", "250000", "", "10/2026" }]);
        return kho.Luu(user.Id ?? 0, "mau-import-bien-dong-luong.xlsx", XlsxDonGian.KieuNoiDung, bytes);
    }

    public static bool DungTieuDe(IReadOnlyList<string> dong) =>
        dong.Count >= TieuDe.Count && TieuDe.Select((t, i) => string.Equals(dong[i].Trim(), t, StringComparison.OrdinalIgnoreCase)).All(x => x);

    /// <summary>Số tiền dạng số (ô Excel kiểu số – bất biến văn hóa); không nhận dấu phân cách nghìn.</summary>
    public static decimal? DocSoTien(string o) =>
        decimal.TryParse(o.Trim(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var v)
            ? v : null;

    /// <summary>Kỳ gốc "MM/yyyy" ⇒ (năm, tháng).</summary>
    public static (int Nam, int Thang)? DocKyGoc(string o) =>
        DateOnly.TryParseExact("01/" + o.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? (d.Year, d.Month) : null;

    private async Task<(List<DongHopLe>, List<LoiDongImportDto>)> KiemTraAsync(
        KyLuong ky, List<(int Dong, IReadOnlyList<string> O)> duLieu, CancellationToken ct)
    {
        static string O(IReadOnlyList<string> d, int i) => i < d.Count ? d[i].Trim() : "";
        var maNv = duLieu.Select(d => O(d.O, 0).ToUpperInvariant()).Where(m => m.Length > 0).Distinct().ToList();
        var nhanVien = await db.NhanVien.AsNoTracking().Where(n => maNv.Contains(n.MaNhanVien))
            .Select(n => new { n.MaNhanVien, V = new NhanVienBienDong(n.Id, n.NgayVaoLam, n.NgayNghiViec) })
            .ToDictionaryAsync(x => x.MaNhanVien.ToUpperInvariant(), x => x.V, ct);
        var khoan = (await db.KhoanLuong.AsNoTracking().ToListAsync(ct)).ToDictionary(k => k.Ma.ToUpperInvariant());
        var kyGoc = await db.KyLuong.AsNoTracking().Where(k => k.DenNgay < ky.TuNgay)
            .Select(k => new { k.Nam, k.Thang, V = new KyGocBienDong(k.Id, k.DenNgay, k.TrangThai) })
            .ToDictionaryAsync(k => (k.Nam, k.Thang), k => k.V, ct);

        var hopLe = new List<DongHopLe>();
        var loi = new List<LoiDongImportDto>();
        foreach (var (dong, o) in duLieu)
        {
            var nv = nhanVien.GetValueOrDefault(O(o, 0).ToUpperInvariant());
            var k = khoan.GetValueOrDefault(O(o, 1).ToUpperInvariant());
            var soTien = DocSoTien(O(o, 2));
            var ghiChu = O(o, 3) is { Length: > 0 } g ? g : null;
            var kyGocTxt = O(o, 4);
            var kyGocNt = kyGocTxt.Length == 0 ? null : DocKyGoc(kyGocTxt);
            var kg = kyGocNt is { } nt ? kyGoc.GetValueOrDefault(nt) : null;

            var truocLoi = loi.Count;
            void Them(string cot, string? ma) { if (ma is not null) loi.Add(new LoiDongImportDto(dong, cot, ma)); }
            Them(TieuDe[0], nv is null ? MaLoiLuong.DongNhanVienKhongTonTai : null);
            Them(TieuDe[1], KiemTraBienDong.Khoan(k));
            Them(TieuDe[2], soTien is { } st ? KiemTraBienDong.SoTien(st) : MaLoiLuong.SoTienKhongHopLe);
            Them(TieuDe[3], ghiChu is { Length: > BienDongLuongService.DoDaiGhiChu } ? KiemTra.MaLoi : null);
            if (k is not null && KiemTraBienDong.Khoan(k) is null)
            {
                // Ô kỳ gốc có giá trị nhưng sai định dạng / không có kỳ ⇒ -1 ⇒ báo THIEU_KY_GOC.
                var kyGocId = kyGocTxt.Length == 0 ? (int?)null : kg?.Id ?? -1;
                Them(TieuDe[4], KiemTraBienDong.KyGoc(k, kg, kyGocId, ky));
                if (nv is not null) Them(TieuDe[0], KiemTraBienDong.NhanVien(nv, k, ky));
            }
            if (loi.Count == truocLoi)
                hopLe.Add(new DongHopLe(dong, nv!.Id, k!.Id, soTien!.Value, kg?.Id, ghiChu));
        }
        return (hopLe, loi);
    }

    /// <summary>Cảnh báo W9037: trùng NV + khoản + số tiền trong tệp hoặc với biến động đã có của kỳ.</summary>
    private async Task<List<LoiDongImportDto>> DongTrungAsync(int kyLuongId, List<DongHopLe> hopLe, CancellationToken ct)
    {
        if (hopLe.Count == 0) return [];
        var nvIds = hopLe.Select(h => h.NhanVienId).Distinct().ToList();
        var daCo = (await db.BienDongLuong.AsNoTracking().Where(b => b.KyLuongId == kyLuongId && nvIds.Contains(b.NhanVienId))
            .Select(b => new { b.NhanVienId, b.KhoanLuongId, b.SoTien }).ToListAsync(ct))
            .Select(b => (b.NhanVienId, b.KhoanLuongId, b.SoTien)).ToHashSet();
        var trongTep = new HashSet<(int, int, decimal)>();
        var kq = new List<LoiDongImportDto>();
        foreach (var h in hopLe)
        {
            var khoa = (h.NhanVienId, h.KhoanLuongId, h.SoTien);
            if (!trongTep.Add(khoa) || daCo.Contains(khoa)) kq.Add(new LoiDongImportDto(h.Dong, null, MaLoiLuong.DongTrung));
        }
        return kq;
    }

    private static async Task<IReadOnlyList<IReadOnlyList<string>>> DocAsync(Stream tep, CancellationToken ct)
    {
        using var ms = new MemoryStream();
        await tep.CopyToAsync(ms, ct);
        ms.Position = 0;
        try
        {
            return XlsxDocDonGian.Doc(ms, int.MaxValue);
        }
        catch (InvalidDataException)
        {
            throw TepKhongHopLe();
        }
    }

    private static LoiNghiepVuException TepKhongHopLe() =>
        new(MaLoiLuong.TepKhongHopLe, "Tệp không phải .xlsx hợp lệ hoặc vượt 5 MB.");
}
