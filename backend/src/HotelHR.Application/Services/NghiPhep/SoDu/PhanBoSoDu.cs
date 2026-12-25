using System.Globalization;
using HotelHR.Application.Common;

namespace HotelHR.Application.Services.NghiPhep.SoDu;

/// <summary>Một ngày nghỉ cần trừ quỹ: số ngày (phép năm, 0,5 / 1) hoặc số giờ (nghỉ bù).</summary>
public readonly record struct NgayTru(DateOnly Ngay, decimal SoLuong);

/// <summary>Phần phân bổ vào quỹ phép của một năm.</summary>
public sealed record PhanBoPhep(int NamPhep, decimal SoLuong, DateOnly? NgayHetHan);

/// <summary>Bút toán cộng nghỉ bù còn lại (nguồn) – module-4/04 <c>NguonNghiBu</c>.</summary>
public sealed record NguonBu(int ButToanId, DateOnly NgayHieuLuc, DateOnly HanDung, decimal ConLai, int? DonTuId);

/// <summary>Phần phân bổ tiêu một nguồn nghỉ bù.</summary>
public sealed record PhanBoBu(int ButToanGocId, decimal SoGio, DateOnly HanDung);

/// <summary>
/// Phân bổ khi trừ quỹ (module-4/02 §3.2) – logic thuần, không đọc CSDL.
/// Phép: tồn năm trước trước (khi ngày nghỉ ≤ hạn tồn), phần còn lại từ năm của ngày nghỉ.
/// Nghỉ bù: FIFO theo hạn, chỉ nguồn còn hạn tới ngày nghỉ cuối.
/// </summary>
public static class PhanBoSoDu
{
    /// <param name="khaDung">Khả dụng theo năm phép (đã trừ tạm giữ / đã dùng).</param>
    /// <param name="hanTon">Hạn dùng tồn của năm phép n (thường 31/03/n+1).</param>
    /// <param name="daCap">Năm phép n đã có bút toán cấp chưa (phân biệt E7023 với E7002).</param>
    public static IReadOnlyList<PhanBoPhep> PhanBoPhepNam(IEnumerable<NgayTru> ngay,
        IReadOnlyDictionary<int, decimal> khaDung, Func<int, DateOnly> hanTon, Func<int, bool> daCap)
    {
        var con = new Dictionary<int, decimal>(khaDung);
        var ketQua = new Dictionary<int, decimal>();
        foreach (var d in ngay.Where(x => x.SoLuong > 0).OrderBy(x => x.Ngay))
        {
            var q = d.SoLuong;
            var nam = d.Ngay.Year;
            if (d.Ngay <= hanTon(nam - 1))
            {
                var lay = Math.Min(q, Math.Max(0, con.GetValueOrDefault(nam - 1)));
                if (lay > 0)
                {
                    Cong(con, ketQua, nam - 1, lay);
                    q -= lay;
                }
            }
            if (q <= 0) continue;
            if (!daCap(nam))
                throw new LoiNghiepVuException(MaLoiNghiPhep.QuyPhepNamSauChuaCap,
                    $"Quỹ phép năm {nam} chưa được cấp.", [nam.ToString(CultureInfo.InvariantCulture)]);
            var hien = Math.Max(0, con.GetValueOrDefault(nam));
            if (hien < q)
                throw new LoiNghiepVuException(MaLoiNghiPhep.SoDuPhepKhongDu, "Số dư phép năm không đủ.",
                    [TongKhaDung(con, d.Ngay, hanTon).ToString(CultureInfo.InvariantCulture)]);
            Cong(con, ketQua, nam, q);
        }
        return [.. ketQua.OrderBy(k => k.Key).Select(k => new PhanBoPhep(k.Key, k.Value, null))];
    }

    /// <summary>Tiêu các nguồn còn hạn (hạn ≥ <paramref name="ngayCuoi"/>) theo hạn tăng dần; thiếu ⇒ E7018.</summary>
    public static IReadOnlyList<PhanBoBu> PhanBoNghiBu(IEnumerable<NguonBu> nguon, DateOnly ngayCuoi, decimal gio)
    {
        var ketQua = new List<PhanBoBu>();
        var can = gio;
        foreach (var n in nguon.Where(x => x.ConLai > 0 && x.HanDung >= ngayCuoi)
                     .OrderBy(x => x.HanDung).ThenBy(x => x.ButToanId))
        {
            if (can <= 0) break;
            var lay = Math.Min(can, n.ConLai);
            ketQua.Add(new PhanBoBu(n.ButToanId, lay, n.HanDung));
            can -= lay;
        }
        if (can > 0)
        {
            var co = gio - can;
            throw new LoiNghiepVuException(MaLoiNghiPhep.SoDuNghiBuKhongDu, "Số giờ nghỉ bù còn hạn không đủ.",
                [co.ToString(CultureInfo.InvariantCulture)]);
        }
        return ketQua;
    }

    /// <summary>Khả dụng dùng được tại ngày <paramref name="ngay"/>: năm hiện tại + tồn năm trước nếu còn hạn.</summary>
    public static decimal TongKhaDung(IReadOnlyDictionary<int, decimal> khaDung, DateOnly ngay, Func<int, DateOnly> hanTon)
    {
        var tong = Math.Max(0, khaDung.GetValueOrDefault(ngay.Year));
        if (ngay <= hanTon(ngay.Year - 1)) tong += Math.Max(0, khaDung.GetValueOrDefault(ngay.Year - 1));
        return tong;
    }

    private static void Cong(Dictionary<int, decimal> con, Dictionary<int, decimal> ketQua, int nam, decimal soLuong)
    {
        con[nam] = con.GetValueOrDefault(nam) - soLuong;
        ketQua[nam] = ketQua.GetValueOrDefault(nam) + soLuong;
    }
}
