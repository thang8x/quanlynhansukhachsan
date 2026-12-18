using Microsoft.AspNetCore.Identity;

namespace HotelHR.Infrastructure.Identity;

/// <summary>Diễn giải lỗi chính sách mật khẩu của Identity sang tiếng Việt (đọc ngưỡng từ cấu hình, không hardcode).</summary>
internal static class ChinhSachMatKhau
{
    public static string MoTaLoi(IEnumerable<IdentityError> loi, PasswordOptions chinhSach)
    {
        var yeuCau = loi
            .Select(e => e.Code switch
            {
                nameof(IdentityErrorDescriber.PasswordTooShort) => $"tối thiểu {chinhSach.RequiredLength} ký tự",
                nameof(IdentityErrorDescriber.PasswordRequiresUpper) => "có chữ hoa",
                nameof(IdentityErrorDescriber.PasswordRequiresLower) => "có chữ thường",
                nameof(IdentityErrorDescriber.PasswordRequiresDigit) => "có chữ số",
                nameof(IdentityErrorDescriber.PasswordRequiresNonAlphanumeric) => "có ký tự đặc biệt",
                nameof(IdentityErrorDescriber.PasswordRequiresUniqueChars) =>
                    $"có ít nhất {chinhSach.RequiredUniqueChars} ký tự khác nhau",
                _ => null,
            })
            .OfType<string>()
            .Distinct()
            .ToList();

        return yeuCau.Count == 0
            ? "Mật khẩu mới chưa đạt yêu cầu."
            : $"Mật khẩu mới chưa đạt yêu cầu: {string.Join(", ", yeuCau)}.";
    }
}
