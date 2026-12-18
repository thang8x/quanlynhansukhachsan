using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;

namespace HotelHR.Infrastructure.Identity;

/// <summary>
/// Sinh mật khẩu tạm ngẫu nhiên (CSPRNG) thỏa chính sách mật khẩu cấu hình của Identity (FR-TK-02/04).
/// Bỏ ký tự dễ nhầm (0/O, 1/l/I) vì HR đọc/nhắn cho nhân viên.
/// </summary>
internal static class MatKhauTam
{
    private const string Hoa = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Thuong = "abcdefghijkmnpqrstuvwxyz";
    private const string So = "23456789";
    private const string DacBiet = "@#$%&*!?";
    private const int DoDaiToiThieu = 12;

    public static string Sinh(PasswordOptions chinhSach)
    {
        var doDai = Math.Max(DoDaiToiThieu, chinhSach.RequiredLength);
        // Luôn có đủ 4 nhóm ký tự – đạt mọi tổ hợp Require* của Identity.
        var kyTu = new List<char> { Chon(Hoa), Chon(Thuong), Chon(So), Chon(DacBiet) };
        const string tatCa = Hoa + Thuong + So + DacBiet;
        while (kyTu.Count < doDai || kyTu.Distinct().Count() < chinhSach.RequiredUniqueChars)
            kyTu.Add(Chon(tatCa));

        // Trộn Fisher–Yates bằng CSPRNG.
        for (var i = kyTu.Count - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(i + 1);
            (kyTu[i], kyTu[j]) = (kyTu[j], kyTu[i]);
        }
        return new string([.. kyTu]);
    }

    private static char Chon(string nguon) => nguon[RandomNumberGenerator.GetInt32(nguon.Length)];
}
