using HotelHR.Application.Services.NghiPhep.CapPhep;

namespace HotelHR.Application.Services.NghiPhep.NghiViec;

/// <summary>
/// Định mức phép theo tỷ lệ khi nghỉ việc (module-4/02 §7 bước 2, NĐ 145 Đ.66) – hàm thuần.
/// Tháng đủ điều kiện: số ngày lịch thuộc thời gian làm việc / số ngày của tháng ≥ <c>PHEP_THANG_DU_DIEU_KIEN_TY_LE</c>.
/// </summary>
public static class TyLePhepNghiViec
{
    /// <summary>Số tháng đủ điều kiện của năm <paramref name="nam"/> trong [ngày vào làm, ngày nghỉ].</summary>
    public static int SoThangDuDieuKien(DateOnly ngayVaoLam, DateOnly ngayNghi, int nam, decimal tyLe)
    {
        var dem = 0;
        for (var thang = 1; thang <= 12; thang++)
        {
            var dau = new DateOnly(nam, thang, 1);
            var cuoi = dau.AddMonths(1).AddDays(-1);
            var tu = ngayVaoLam > dau ? ngayVaoLam : dau;
            var den = ngayNghi < cuoi ? ngayNghi : cuoi;
            if (den < tu) continue;
            var soNgay = den.DayNumber - tu.DayNumber + 1;
            if (soNgay >= tyLe * (cuoi.DayNumber - dau.DayNumber + 1)) dem++;
        }
        return dem;
    }

    /// <summary>Định mức tỷ lệ = định mức năm (gồm thâm niên) / 12 × số tháng đủ điều kiện, làm tròn ngày (≥ 0,5 lên).</summary>
    public static decimal DinhMucTyLe(decimal dinhMucNam, int soThang) =>
        KeHoachCapPhep.LamTron(dinhMucNam * soThang / 12m);

    /// <summary>
    /// Điều chỉnh = tỷ lệ − đã cấp; phần giảm không làm khả dụng năm nay &lt; 0 (đã nghỉ vượt ⇒ không trừ thêm).
    /// </summary>
    public static decimal DieuChinh(decimal dinhMucTyLe, decimal daCap, decimal khaDungNamNay)
    {
        var dc = dinhMucTyLe - daCap;
        return dc >= 0 ? dc : Math.Max(dc, -Math.Max(0, khaDungNamNay));
    }
}
