using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.TangCa;

/// <summary>Bộ hệ số OT đọc theo ngày hiệu lực = NgayOT (02 §5.2). Giá trị dạng thập phân: 1.5 = 150%.</summary>
public sealed record HeSoOT(
    decimal NgayThuong, decimal NghiTuan, decimal Le, decimal PhuTroiDem, decimal PhuTroiDemOt, TimeOnly DemTu, TimeOnly DemDen)
{
    public static readonly HeSoOT MacDinh = new(1.5m, 2m, 3m, 0.3m, 0.2m, new TimeOnly(22, 0), new TimeOnly(6, 0));
}

/// <summary>Một đoạn OT – thời điểm giờ địa phương (Kind Unspecified).</summary>
public sealed record DoanOT(DateTime TuLuc, DateTime DenLuc, DateOnly NgayLich, LoaiOT LoaiNgay, bool LaDem, decimal SoGio,
    decimal HeSo)
{
    public decimal GioQuyDoi => Math.Round(SoGio * HeSo, 2);
}

/// <summary>Tổng hợp bộ đoạn ghi lên phiếu.</summary>
public sealed record TongPhanDoan(decimal SoGio, decimal SoGioDem, LoaiOT LoaiOT, decimal GioQuyDoi);

/// <summary>
/// Engine phân đoạn OT (module-4/02 §5.2 – phương án A của phân tích §9.3): cắt tại 00:00 và khung đêm,
/// mỗi đoạn lấy loại ngày của ngày lịch chứa nó; hệ số đêm = H_OT + phụ trội đêm + phụ trội đêm OT × H_ngày.
/// </summary>
public static class PhanDoanOT
{
    /// <param name="batDau">Bắt đầu (giờ địa phương).</param>
    /// <param name="ketThuc">Kết thúc (giờ địa phương, &gt; bắt đầu).</param>
    /// <param name="loaiNgay">Loại ngày theo lịch của NV cho từng ngày lịch.</param>
    /// <param name="ngayCoOTBanNgay">Ngày (thường) đã có OT ban ngày từ phiếu khác của NV (BR-OT-09).</param>
    public static IReadOnlyList<DoanOT> Tinh(DateTime batDau, DateTime ketThuc, Func<DateOnly, LoaiOT> loaiNgay,
        IReadOnlySet<DateOnly> ngayCoOTBanNgay, HeSoOT hs)
    {
        if (ketThuc <= batDau) return [];
        var moc = new SortedSet<DateTime> { batDau, ketThuc };
        for (var d = DateOnly.FromDateTime(batDau); d.ToDateTime(TimeOnly.MinValue) < ketThuc; d = d.AddDays(1))
            foreach (var t in new[] { TimeOnly.MinValue, hs.DemTu, hs.DemDen })
            {
                var m = d.ToDateTime(t);
                if (m > batDau && m < ketThuc) moc.Add(m);
            }

        var gop = new List<(DateTime Tu, DateTime Den, DateOnly Ngay, LoaiOT Loai, bool Dem)>();
        var ds = moc.ToList();
        for (var i = 0; i < ds.Count - 1; i++)
        {
            var ngay = DateOnly.FromDateTime(ds[i]);
            var doan = (Tu: ds[i], Den: ds[i + 1], Ngay: ngay, Loai: loaiNgay(ngay), Dem: LaDem(TimeOnly.FromDateTime(ds[i]), hs));
            if (gop.Count > 0 && gop[^1] is var cuoi && cuoi.Den == doan.Tu && cuoi.Ngay == doan.Ngay
                && cuoi.Loai == doan.Loai && cuoi.Dem == doan.Dem)
                gop[^1] = cuoi with { Den = doan.Den };
            else gop.Add(doan);
        }

        var banNgay = new HashSet<DateOnly>(ngayCoOTBanNgay);
        foreach (var g in gop.Where(g => !g.Dem && g.Loai == LoaiOT.NgayThuong)) banNgay.Add(g.Ngay);
        return [.. gop.Select(g => new DoanOT(g.Tu, g.Den, g.Ngay, g.Loai, g.Dem, SoGio(g.Tu, g.Den),
            HeSo(g.Loai, g.Dem, banNgay.Contains(g.Ngay), hs)))];
    }

    public static bool LaDem(TimeOnly t, HeSoOT hs) => hs.DemTu > hs.DemDen
        ? t >= hs.DemTu || t < hs.DemDen
        : t >= hs.DemTu && t < hs.DemDen;

    /// <param name="coOTBanNgay">Chỉ có nghĩa với ngày thường: ngày đó có OT ban ngày ⇒ H_ngày = hệ số OT ngày thường.</param>
    public static decimal HeSo(LoaiOT loai, bool laDem, bool coOTBanNgay, HeSoOT hs)
    {
        var hOt = loai switch
        {
            LoaiOT.NgayLe => hs.Le,
            LoaiOT.NgayNghiTuan => hs.NghiTuan,
            _ => hs.NgayThuong,
        };
        if (!laDem) return hOt;
        var hNgay = loai == LoaiOT.NgayThuong ? (coOTBanNgay ? hs.NgayThuong : 1m) : hOt;
        return Math.Round(hOt + hs.PhuTroiDem + hs.PhuTroiDemOt * hNgay, 2);
    }

    public static decimal SoGio(DateTime tu, DateTime den) => Math.Round((decimal)(den - tu).TotalMinutes / 60m, 2);

    public static LoaiOT TuLoaiNgay(LoaiNgayLich loai) => loai switch
    {
        LoaiNgayLich.Le => LoaiOT.NgayLe,
        LoaiNgayLich.NghiTuan => LoaiOT.NgayNghiTuan,
        _ => LoaiOT.NgayThuong,
    };

    /// <summary>Tổng giờ, giờ đêm, loại có nhiều giờ nhất (bằng nhau ⇒ loại cao hơn), giờ × hệ số.</summary>
    public static TongPhanDoan Tong(IReadOnlyCollection<DoanOT> ds) => new(
        ds.Sum(x => x.SoGio), ds.Where(x => x.LaDem).Sum(x => x.SoGio),
        ds.Count == 0 ? LoaiOT.NgayThuong
            : ds.GroupBy(x => x.LoaiNgay).OrderByDescending(g => g.Sum(x => x.SoGio)).ThenByDescending(g => g.Key).First().Key,
        ds.Sum(x => x.GioQuyDoi));
}
