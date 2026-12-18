namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>Che trường nhạy cảm (D4, FR-NV-08): giữ 4 ký tự cuối, phần còn lại thay bằng <c>•</c>.</summary>
public static class CheThongTin
{
    public const int SoKyTuGiuLai = 4;
    public const char KyTuChe = '•';

    public static string? Che(string? giaTri)
    {
        if (string.IsNullOrEmpty(giaTri)) return giaTri;
        if (giaTri.Length <= SoKyTuGiuLai) return new string(KyTuChe, giaTri.Length);
        return new string(KyTuChe, giaTri.Length - SoKyTuGiuLai) + giaTri[^SoKyTuGiuLai..];
    }
}
