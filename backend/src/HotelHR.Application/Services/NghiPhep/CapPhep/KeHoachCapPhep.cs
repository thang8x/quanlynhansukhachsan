using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.CapPhep;

/// <summary>Một bút toán cấp phép đến hạn ghi (khóa <see cref="MaNguon"/> chống trùng – module-4/02 §3.1).</summary>
public sealed record ButToanCapDuKien(string MaNguon, LoaiButToanNghi Loai, decimal SoLuong, DateOnly NgayHieuLuc,
    string GhiChu);

/// <summary>
/// Định mức và kế hoạch cấp phép năm (module-4/02 §9 bước 1–3, BLLĐ Đ.113–114, NĐ 145 Đ.66) – hàm thuần.
/// </summary>
public static class KeHoachCapPhep
{
    /// <summary>Số năm làm việc tròn tính tới <paramref name="ngay"/>.</summary>
    public static int SoNamDu(DateOnly ngayVaoLam, DateOnly ngay)
    {
        var nam = ngay.Year - ngayVaoLam.Year;
        if (nam > 0 && ngayVaoLam.AddYears(nam) > ngay) nam--;
        return Math.Max(0, nam);
    }

    public static decimal LamTron(decimal soNgay) => Math.Round(soNgay, 0, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Định mức năm N = cơ bản + ⌊năm thâm niên tại 01/01/N / chu kỳ⌋; năm có mốc chu kỳ mới ở tháng m ⇒ cộng (12 − m)/12;
    /// làm tròn ngày (≥ 0,5 lên). VD vào 15/03/2021, cơ bản 12 ⇒ năm 2026 = 12 + 9/12 ⇒ 13 (TC-PN-02).
    /// </summary>
    public static decimal DinhMucNam(int coBan, DateOnly ngayVaoLam, int nam, int chuKyThamNien)
    {
        var dauNam = new DateOnly(nam, 1, 1);
        var soMoc = chuKyThamNien > 0 ? SoNamDu(ngayVaoLam, dauNam) / chuKyThamNien : 0;
        var them = 0m;
        if (chuKyThamNien > 0)
        {
            var mocTiep = ngayVaoLam.AddYears((soMoc + 1) * chuKyThamNien);
            if (mocTiep.Year == nam && mocTiep > dauNam) them = (12 - mocTiep.Month) / 12m;
        }
        return LamTron(coBan + soMoc + them);
    }

    /// <summary>
    /// Các bút toán cấp của năm <paramref name="nam"/> đã đến hạn tại <paramref name="homNay"/>.
    /// D12 = ngày vào làm + 12 tháng. D12 ≤ 01/01/N ⇒ <c>CAP:{N}</c> đủ định mức ngày 01/01.
    /// Ngược lại: tháng có ngày đầu tháng &lt; D12 ⇒ <c>TL:{N}-{MM}</c> = định mức / 12 khi sang tháng sau (tháng vào làm
    /// chỉ khi <paramref name="thangVaoLamDuDieuKien"/>); tháng có ngày đầu tháng ≥ D12 ⇒ gộp <c>CAP:{N}</c> từ D12;
    /// hết năm ⇒ <c>TRON:{N}</c> làm tròn tổng.
    /// </summary>
    public static IReadOnlyList<ButToanCapDuKien> LapKeHoach(DateOnly ngayVaoLam, decimal dinhMuc, int nam,
        DateOnly homNay, bool thangVaoLamDuDieuKien)
    {
        var dauNam = new DateOnly(nam, 1, 1);
        if (homNay < dauNam || ngayVaoLam > new DateOnly(nam, 12, 31)) return [];
        var d12 = ngayVaoLam.AddMonths(12);
        if (d12 <= dauNam)
            return [new($"CAP:{nam}", LoaiButToanNghi.CapPhep, dinhMuc, dauNam, $"Cấp phép năm {nam}")];

        var ketQua = new List<ButToanCapDuKien>();
        var tongDuKien = 0m;
        var moiThang = Math.Round(dinhMuc / 12m, 2, MidpointRounding.AwayFromZero);
        var soThangSauD12 = 0;
        for (var thang = 1; thang <= 12; thang++)
        {
            var dauThang = new DateOnly(nam, thang, 1);
            var cuoiThang = dauThang.AddMonths(1).AddDays(-1);
            if (dauThang >= d12) { soThangSauD12++; continue; }
            if (cuoiThang < ngayVaoLam) continue;
            var laThangVaoLam = ngayVaoLam > dauThang;
            if (laThangVaoLam && !thangVaoLamDuDieuKien) continue;
            tongDuKien += moiThang;
            if (homNay > cuoiThang)
                ketQua.Add(new($"TL:{nam}-{thang:D2}", LoaiButToanNghi.CapPhep, moiThang, cuoiThang.AddDays(1),
                    $"Tích lũy phép tháng {thang:D2}/{nam}"));
        }
        if (soThangSauD12 > 0)
        {
            var phanCon = Math.Round(dinhMuc * soThangSauD12 / 12m, 2, MidpointRounding.AwayFromZero);
            tongDuKien += phanCon;
            if (homNay >= d12)
                ketQua.Add(new($"CAP:{nam}", LoaiButToanNghi.CapPhep, phanCon, d12,
                    $"Cấp phép năm {nam} – {soThangSauD12} tháng sau tròn 12 tháng"));
        }
        var chenh = LamTron(tongDuKien) - tongDuKien;
        if (homNay > new DateOnly(nam, 12, 31) && chenh != 0)
            ketQua.Add(new($"TRON:{nam}", LoaiButToanNghi.DieuChinh, chenh, new DateOnly(nam, 12, 31),
                $"Làm tròn phép năm đầu {nam}"));
        return ketQua;
    }
}
