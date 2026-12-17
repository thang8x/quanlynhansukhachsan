namespace HotelHR.Domain.Enums;

/// <summary>Vòng đời quyết định: lập → ký → áp dụng (PRD §3.6).</summary>
public enum TrangThaiQuyetDinh
{
    Nhap = 1,
    DaKy = 2,
    DaApDung = 3,
    DaHuy = 4,
}
