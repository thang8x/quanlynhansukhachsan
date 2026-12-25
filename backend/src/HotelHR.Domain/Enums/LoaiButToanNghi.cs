namespace HotelHR.Domain.Enums;

/// <summary>Loại bút toán sổ cái số dư nghỉ (PRD §6.2, §6.5, §6.6).</summary>
public enum LoaiButToanNghi
{
    CapPhep = 1,
    TamGiu = 2,
    HoanTamGiu = 3,
    Tru = 4,
    HoanLai = 5,
    HuyPhepTon = 6,
    QuyDoiOT = 7,
    ChuyenTienHetHan = 8,
    ThanhToanNghiViec = 9,
    DieuChinh = 10,
    /// <summary>Phép tồn còn lại quy đổi tiền khi HR chốt tồn kỳ phép năm (v0.13, thay <see cref="HuyPhepTon"/>).</summary>
    QuyDoiTienPhepTon = 11,
}
