using System.Globalization;
using HotelHR.Application.Common;
using HotelHR.Domain.Common;

namespace HotelHR.Application.Services.Luong;

/// <summary>Kiểu giá trị tham số lương (chuỗi ổn định trả cho FE chọn control).</summary>
public static class KieuThamSo
{
    public const string Tien = "TIEN";
    public const string PhanTram = "PHAN_TRAM";
    public const string So = "SO";
    public const string SoNguyen = "SO_NGUYEN";
    public const string Bool = "BOOL";
    public const string LuaChon = "LUA_CHON";
}

public sealed record DinhNghiaThamSo(string Ma, string Ten, string Kieu, decimal? ToiThieu = null, decimal? ToiDa = null,
    IReadOnlyList<string>? LuaChon = null);

/// <summary>
/// Danh sách trắng tham số nhóm lương (Q-AN01-01, module-6/03 §4) – chỉ các mã này sửa được qua
/// <c>capNhatThamSoLuong</c>. Dùng lại 3 mã M4 (giờ chuẩn, phụ trội đêm, ngưỡng tạm dừng BH).
/// </summary>
public static class ThamSoLuongDinhNghia
{
    public const string SvcGopKyLuong = "GOP_KY_LUONG";
    public const string SvcChiRieng = "CHI_RIENG";

    public static readonly IReadOnlyList<DinhNghiaThamSo> TatCa =
    [
        new(MaThamSo.LuongCoSo, "Lương cơ sở", KieuThamSo.Tien, 1, 1_000_000_000),
        new(MaThamSo.BhTranHeSo, "Hệ số trần lương đóng BH", KieuThamSo.So, 1, 100),
        new(MaThamSo.BhTyLeBhxhNld, "BHXH người lao động", KieuThamSo.PhanTram, 0, 100),
        new(MaThamSo.BhTyLeBhytNld, "BHYT người lao động", KieuThamSo.PhanTram, 0, 100),
        new(MaThamSo.BhTyLeBhtnNld, "BHTN người lao động", KieuThamSo.PhanTram, 0, 100),
        new(MaThamSo.BhTyLeBhxhDn, "BHXH doanh nghiệp", KieuThamSo.PhanTram, 0, 100),
        new(MaThamSo.BhTyLeBhytDn, "BHYT doanh nghiệp", KieuThamSo.PhanTram, 0, 100),
        new(MaThamSo.BhTyLeBhtnDn, "BHTN doanh nghiệp", KieuThamSo.PhanTram, 0, 100),
        new(MaThamSo.BhNguongTamDungNgay, "Ngưỡng ngày nghỉ tạm dừng BH", KieuThamSo.SoNguyen, 1, 31),
        new(MaThamSo.ThueGiamTruBanThan, "Giảm trừ bản thân", KieuThamSo.Tien, 0, 1_000_000_000),
        new(MaThamSo.ThueGiamTruNpt, "Giảm trừ người phụ thuộc", KieuThamSo.Tien, 0, 1_000_000_000),
        new(MaThamSo.ThueTyLeKhongCuTru, "Thuế suất không cư trú", KieuThamSo.PhanTram, 0, 100),
        new(MaThamSo.ThueTyLeKhauTru10, "Tỷ lệ khấu trừ HĐ dưới 3 tháng", KieuThamSo.PhanTram, 0, 100),
        new(MaThamSo.ThueNguongKhauTru10, "Ngưỡng khấu trừ 10%", KieuThamSo.Tien, 0, 1_000_000_000),
        new(MaThamSo.DoanPhiBat, "Khấu trừ đoàn phí", KieuThamSo.Bool),
        new(MaThamSo.DoanPhiTyLe, "Tỷ lệ đoàn phí", KieuThamSo.PhanTram, 0, 100),
        new(MaThamSo.DoanPhiTran, "Đoàn phí tối đa", KieuThamSo.Tien, 0, 1_000_000_000),
        new(MaThamSo.OtGioChuanNgay, "Giờ chuẩn một ngày", KieuThamSo.So, 1, 24),
        new(MaThamSo.OtPhuTroiDem, "Phụ trội làm đêm (hệ số)", KieuThamSo.So, 0, 5),
        new(MaThamSo.LuongTruDiMuon, "Trừ lương đi muộn / về sớm", KieuThamSo.Bool),
        new(MaThamSo.LuongImportToiDaDong, "Số dòng import tối đa", KieuThamSo.SoNguyen, 1, 100_000),
        new(MaThamSo.LuongBaoCaoToiDaKy, "Số kỳ báo cáo tối đa", KieuThamSo.SoNguyen, 1, 60),
        new(MaThamSo.SvcHinhThucChiTra, "Hình thức chi service charge", KieuThamSo.LuaChon, LuaChon: [SvcGopKyLuong, SvcChiRieng]),
    ];

    private static readonly Dictionary<string, DinhNghiaThamSo> TheoMa = TatCa.ToDictionary(x => x.Ma);

    public static DinhNghiaThamSo Tim(string ma) => TheoMa.GetValueOrDefault(ma)
        ?? throw new LoiNghiepVuException(MaLoiLuong.ThamSoKhongThuocNhomLuong, "Tham số không thuộc nhóm lương.");

    /// <summary>Chuẩn hóa giá trị theo kiểu (số: InvariantCulture, bool: chữ thường) – sai ⇒ E9008.</summary>
    public static string ChuanHoa(DinhNghiaThamSo d, string? giaTri)
    {
        var v = (giaTri ?? "").Trim();
        switch (d.Kieu)
        {
            case KieuThamSo.Bool:
                return bool.TryParse(v, out var b) ? (b ? "true" : "false") : throw Loi();
            case KieuThamSo.LuaChon:
                var lc = v.ToUpperInvariant();
                return d.LuaChon is { } ds && ds.Contains(lc) ? lc : throw Loi();
            default:
                if (!decimal.TryParse(v, NumberStyles.Number, CultureInfo.InvariantCulture, out var so)) throw Loi();
                var nguyen = d.Kieu is KieuThamSo.SoNguyen or KieuThamSo.Tien;
                if (nguyen && so != decimal.Truncate(so) || d.ToiThieu is { } min && so < min || d.ToiDa is { } max && so > max)
                    throw Loi();
                return so.ToString(nguyen ? "0" : "0.####", CultureInfo.InvariantCulture);
        }
    }

    private static LoiNghiepVuException Loi() =>
        new(MaLoiLuong.GiaTriThamSoKhongHopLe, "Giá trị tham số không đúng kiểu hoặc ngoài khoảng cho phép.");
}
