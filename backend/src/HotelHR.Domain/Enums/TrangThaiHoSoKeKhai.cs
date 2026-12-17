namespace HotelHR.Domain.Enums;

/// <summary>Vòng đời hồ sơ kê khai – đã nộp thì bất biến, sửa bằng hồ sơ bổ sung (PRD §7.7).</summary>
public enum TrangThaiHoSoKeKhai
{
    Nhap = 1,
    DaChot = 2,
    DaXuatFile = 3,
    DaNop = 4,
    DaCoKetQua = 5,
    BiTraLai = 6,
}
