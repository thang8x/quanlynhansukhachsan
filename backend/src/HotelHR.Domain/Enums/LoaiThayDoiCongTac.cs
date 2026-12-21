namespace HotelHR.Domain.Enums;

/// <summary>Loại thay đổi ghi vào lịch sử công tác (PRD §3.3).</summary>
public enum LoaiThayDoiCongTac
{
    TiepNhan = 1,
    DieuChuyen = 2,
    ThayDoiChucDanh = 3,
    ThayDoiCapBac = 4,
    ThayDoiNhomLaoDong = 5,
    NghiViec = 6,
    /// <summary>Tiếp nhận lại người đã nghỉ việc (FR-TD-12) – GhiChu lưu snapshot nghỉ việc cũ (JSON).</summary>
    TaiTuyen = 7,
}
