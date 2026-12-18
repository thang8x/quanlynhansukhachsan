namespace HotelHR.Domain.Common;

/// <summary>Định dạng mã tự sinh (BR-01): tiền tố + số thứ tự đệm 0. Không tái sử dụng mã của bản ghi đã xóa mềm.</summary>
public static class DinhDangMa
{
    public const string TienToNhanVien = "NV";
    public const int SoChuSoNhanVien = 6;

    public const string TienToHoSoTuyenDung = "UV";
    public const int SoChuSoHoSoTuyenDung = 6;

    /// <summary>Số phiếu nhu cầu đánh lại từ 0001 mỗi năm: <c>YCTD-2026-0001</c>.</summary>
    public static string TienToPhieuNhuCau(int nam) => $"YCTD-{nam}-";
    public const int SoChuSoPhieuNhuCau = 4;
}
