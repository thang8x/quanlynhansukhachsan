namespace HotelHR.Domain.Enums;

/// <summary>Nguồn dữ liệu chấm công (PRD §5.5).</summary>
public enum NguonChamCong
{
    ImportExcel = 1,
    NhapTay = 2,
    MayChamCong = 3,
    /// <summary>Log sinh từ đơn giải trình chấm công đã duyệt (module-5/02 §8).</summary>
    GiaiTrinh = 4,
}
