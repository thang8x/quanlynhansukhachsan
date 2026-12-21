namespace HotelHR.Domain.Enums;

/// <summary>Trạng thái đề nghị tuyển dụng (module-2/02 §8.3). <c>Nhap, ChoDuyet, DaGui</c> (1–3) là "đang mở" – dùng trong unique index lọc.</summary>
public enum TrangThaiDeNghi
{
    Nhap = 1,
    ChoDuyet = 2,
    DaGui = 3,
    DongY = 4,
    TuChoi = 5,
    DaHuy = 6,
}
