using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>Phần cấu hình: khoản, biểu thuế, tham số, lương TTV vùng – thiếu ⇒ dừng lần tính (02 §4.6).</summary>
public sealed partial class NapDuLieuLuong
{
    /// <summary>Tham số bắt buộc engine dùng (03 §4 cột "Bắt buộc" + 3 mã M4 dùng lại).</summary>
    internal static readonly IReadOnlyList<string> ThamSoBatBuoc =
    [
        MaThamSo.OtGioChuanNgay, MaThamSo.OtPhuTroiDem, MaThamSo.LuongCoSo, MaThamSo.BhTranHeSo,
        MaThamSo.BhTyLeBhxhNld, MaThamSo.BhTyLeBhytNld, MaThamSo.BhTyLeBhtnNld, MaThamSo.BhNguongTamDungNgay,
        MaThamSo.ThueGiamTruBanThan, MaThamSo.ThueGiamTruNpt, MaThamSo.ThueTyLeKhongCuTru, MaThamSo.ThueTyLeKhauTru10,
        MaThamSo.ThueNguongKhauTru10, MaThamSo.DoanPhiBat, MaThamSo.DoanPhiTyLe, MaThamSo.DoanPhiTran, MaThamSo.SvcHinhThucChiTra,
    ];

    private sealed record CauHinhKy(ThamSoKy ThamSo, IReadOnlyList<BacThueTinh> BieuThue,
        IReadOnlyDictionary<string, KhoanDinhNghia> Khoan, IReadOnlyDictionary<string, string> ThamSoGoc);

    private async Task<CauHinhKy> NapCauHinhAsync(DateOnly denNgay, CancellationToken ct)
    {
        var thieu = new List<string>();

        var khoan = await db.KhoanLuong.AsNoTracking()
            .Select(k => new KhoanDinhNghia(k.Id, k.Ma, k.Ten, k.Loai, k.ChiuThue, k.TinhBaoHiem))
            .ToListAsync(ct);
        var theoMa = khoan.ToDictionary(k => k.Ma, StringComparer.Ordinal);
        thieu.AddRange(MaKhoanHeThong.BatBuoc.Where(m => !theoMa.ContainsKey(m)));

        var bac = await db.BieuThueTNCN.AsNoTracking().Where(b => b.NgayHieuLuc <= denNgay)
            .Select(b => new { b.NgayHieuLuc, b.Bac, b.ThuNhapTu, b.ThuNhapDen, b.ThueSuat })
            .ToListAsync(ct);
        var ngayBieu = bac.Count > 0 ? bac.Max(b => b.NgayHieuLuc) : (DateOnly?)null;
        var bieuThue = bac.Where(b => b.NgayHieuLuc == ngayBieu).OrderBy(b => b.Bac)
            .Select(b => new BacThueTinh(b.Bac, b.ThuNhapTu, b.ThuNhapDen, b.ThueSuat)).ToList();
        if (bieuThue.Count == 0) thieu.Add("BIEU_THUE_TNCN");

        var dsMa = ThamSoBatBuoc.ToList();
        var thamSo = (await db.ThamSoHeThong.AsNoTracking()
                .Where(t => dsMa.Contains(t.Ma) && t.NgayHieuLuc <= denNgay)
                .Select(t => new { t.Ma, t.GiaTri, t.NgayHieuLuc })
                .ToListAsync(ct))
            .GroupBy(t => t.Ma)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(t => t.NgayHieuLuc).First().GiaTri, StringComparer.Ordinal);
        thieu.AddRange(ThamSoBatBuoc.Where(m => !thamSo.ContainsKey(m) || !HopLe(m, thamSo[m])));

        if (thieu.Count > 0)
            throw new LoiNghiepVuException(MaLoiLuong.CauHinhLuongThieu, "Thiếu cấu hình lương để tính.", [.. thieu.Distinct()]);

        var vung = await db.ThongTinDonVi.AsNoTracking().Select(t => (VungLuongToiThieu?)t.Vung).FirstOrDefaultAsync(ct)
            ?? VungLuongToiThieu.I;
        var ttv = await db.LuongToiThieuVung.AsNoTracking()
            .Where(l => l.Vung == vung && l.NgayHieuLuc <= denNgay)
            .OrderByDescending(l => l.NgayHieuLuc).Select(l => (decimal?)l.MucThang).FirstOrDefaultAsync(ct);

        decimal So(string ma) => decimal.Parse(thamSo[ma], NumberStyles.Number, CultureInfo.InvariantCulture);
        var ts = new ThamSoKy(
            So(MaThamSo.OtGioChuanNgay), So(MaThamSo.OtPhuTroiDem), So(MaThamSo.LuongCoSo), So(MaThamSo.BhTranHeSo),
            So(MaThamSo.BhTyLeBhxhNld), So(MaThamSo.BhTyLeBhytNld), So(MaThamSo.BhTyLeBhtnNld), So(MaThamSo.BhNguongTamDungNgay),
            So(MaThamSo.ThueGiamTruBanThan), So(MaThamSo.ThueGiamTruNpt), So(MaThamSo.ThueTyLeKhongCuTru), So(MaThamSo.ThueTyLeKhauTru10),
            So(MaThamSo.ThueNguongKhauTru10), bool.Parse(thamSo[MaThamSo.DoanPhiBat]), So(MaThamSo.DoanPhiTyLe), So(MaThamSo.DoanPhiTran),
            thamSo[MaThamSo.SvcHinhThucChiTra].Equals(ThamSoLuongDinhNghia.SvcChiRieng, StringComparison.OrdinalIgnoreCase)
                ? HinhThucChiSVC.ChiRieng : HinhThucChiSVC.GopKyLuong,
            ttv);

        var goc = new Dictionary<string, string>(thamSo, StringComparer.Ordinal)
        {
            ["VUNG"] = vung.ToString(),
            ["LUONG_TOI_THIEU_VUNG"] = ttv?.ToString("0", CultureInfo.InvariantCulture) ?? "",
            ["BIEU_THUE_NGAY_HIEU_LUC"] = ngayBieu!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
        return new CauHinhKy(ts, bieuThue, theoMa, goc);
    }

    /// <summary>Giá trị đọc được (bool / lựa chọn / số dương với giờ chuẩn).</summary>
    private static bool HopLe(string ma, string giaTri) => ma switch
    {
        MaThamSo.DoanPhiBat => bool.TryParse(giaTri, out _),
        MaThamSo.SvcHinhThucChiTra => giaTri.ToUpperInvariant() is ThamSoLuongDinhNghia.SvcGopKyLuong or ThamSoLuongDinhNghia.SvcChiRieng,
        MaThamSo.OtGioChuanNgay => decimal.TryParse(giaTri, NumberStyles.Number, CultureInfo.InvariantCulture, out var g) && g > 0,
        _ => decimal.TryParse(giaTri, NumberStyles.Number, CultureInfo.InvariantCulture, out _),
    };
}
