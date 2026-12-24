namespace HotelHR.Application.Common.VanBan;

/// <summary>Cấu hình in văn bản (NFR-34, D5) – section <c>InVanBan</c> trong appsettings.</summary>
public sealed class InVanBanOptions
{
    public const string Section = "InVanBan";

    /// <summary>Đường dẫn <c>soffice</c> (LibreOffice). Rỗng ⇒ tắt xuất PDF, chỉ trả .docx kèm W6006.</summary>
    public string? BoChuyenPdf { get; set; }

    /// <summary>Thời gian chờ chuyển PDF tối đa (giây).</summary>
    public int ThoiGianChoGiay { get; set; } = 20;
}
