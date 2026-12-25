using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.TangCa;

/// <summary>Tham số trần OT theo ngày hiệu lực = NgayOT.</summary>
public sealed record ThamSoTranOT(
    decimal TranThang, decimal TranNam, decimal TranNgayTyLe, decimal TranNgayGio, decimal CanhBaoTyLe, bool LeTrongCaTinhTran)
{
    public static readonly ThamSoTranOT MacDinh = new(40m, 200m, 0.5m, 12m, 0.8m, true);
}

/// <summary>Giờ OT đã có của NV (đoạn của phiếu ChoDuyet / ChoGMDuyet / DaDuyet khác).</summary>
public sealed record GioOTDaCo(DateOnly NgayLich, LoaiOT LoaiNgay, decimal SoGio, bool LaLamLeTrongCa);

/// <summary>Giờ OT một ngày lịch so với trần ngày.</summary>
public sealed record GioOTNgayDto(DateOnly Ngay, decimal Gio, decimal Tran);

/// <summary>Trạng thái trần của NV sau khi cộng phiếu (module-4/04 <c>TranOT</c>).</summary>
public sealed record TranOTDto(decimal GioThang, decimal TranThang, decimal GioNam, decimal TranNam,
    IReadOnlyList<GioOTNgayDto> GioNgay)
{
    public static readonly TranOTDto Rong = new(0, 0, 0, 0, []);
}

/// <summary>Kết quả kiểm trần: <see cref="MaLoi"/> null = đạt.</summary>
public sealed record KetQuaTranOT(TranOTDto Tran, bool CanDuyetCap2, string? MaLoi);

/// <summary>Kiểm trần OT ngày / tháng / năm (module-4/02 §5.3, BR-OT-04…06) – hàm thuần.</summary>
public static class TranOT
{
    /// <param name="daCo">Đoạn của các phiếu khác còn hiệu lực.</param>
    /// <param name="moi">Đoạn của phiếu đang lập / duyệt.</param>
    /// <param name="gioChuan">Giờ chuẩn theo ngày lịch (0 ⇒ ngày nghỉ tuần / lễ).</param>
    public static KetQuaTranOT Kiem(IReadOnlyList<GioOTDaCo> daCo, IReadOnlyList<DoanOT> moi, bool laLamLeTrongCa,
        Func<DateOnly, decimal> gioChuan, ThamSoTranOT ts)
    {
        var tatCa = daCo.Concat(moi.Select(d => new GioOTDaCo(d.NgayLich, d.LoaiNgay, d.SoGio, laLamLeTrongCa))).ToList();
        string? loi = null;

        var gioNgay = new List<GioOTNgayDto>();
        foreach (var ngay in moi.Select(d => d.NgayLich).Distinct().Order())
        {
            var gio = tatCa.Where(x => x.NgayLich == ngay).Sum(x => x.SoGio);
            var gc = gioChuan(ngay);
            var tran = gc > 0 ? Math.Min(gc * ts.TranNgayTyLe, ts.TranNgayGio - gc) : ts.TranNgayGio;
            // Phiếu làm lễ trong ca: không áp trần 50% – vẫn ≤ trần giờ / ngày.
            if (laLamLeTrongCa && moi.Any(d => d.NgayLich == ngay && d.LoaiNgay == LoaiOT.NgayLe)) tran = ts.TranNgayGio;
            gioNgay.Add(new GioOTNgayDto(ngay, gio, tran));
            if (gio > tran) loi ??= MaLoiNghiPhep.OTVuotTranNgay;
        }

        var tinhTran = tatCa.Where(x => ts.LeTrongCaTinhTran || !(x.LaLamLeTrongCa && x.LoaiNgay == LoaiOT.NgayLe)).ToList();
        var thangs = moi.Select(d => (d.NgayLich.Year, d.NgayLich.Month)).Distinct().ToList();
        var nams = thangs.Select(t => t.Year).Distinct().ToList();
        decimal GioThang((int Y, int M) t) => tinhTran.Where(x => x.NgayLich.Year == t.Y && x.NgayLich.Month == t.M).Sum(x => x.SoGio);
        decimal GioNam(int y) => tinhTran.Where(x => x.NgayLich.Year == y).Sum(x => x.SoGio);

        if (thangs.Any(t => GioThang(t) > ts.TranThang)) loi ??= MaLoiNghiPhep.OTVuotTranThang;
        if (nams.Any(y => GioNam(y) > ts.TranNam)) loi ??= MaLoiNghiPhep.OTVuotTranNam;
        var cap2 = thangs.Any(t => GioThang(t) >= ts.CanhBaoTyLe * ts.TranThang)
            || nams.Any(y => GioNam(y) >= ts.CanhBaoTyLe * ts.TranNam);

        var thangDau = thangs.Count > 0 ? thangs.Min() : (0, 0);
        var tranDto = new TranOTDto(thangs.Count > 0 ? GioThang(thangDau) : 0, ts.TranThang,
            nams.Count > 0 ? GioNam(nams.Min()) : 0, ts.TranNam, gioNgay);
        return new KetQuaTranOT(tranDto, cap2, loi);
    }
}
