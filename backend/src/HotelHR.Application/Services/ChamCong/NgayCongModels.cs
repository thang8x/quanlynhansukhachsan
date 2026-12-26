using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>Phần nghỉ có đơn đã duyệt của ngày (đã gộp: sáng + chiều ⇒ cả ngày). <c>Sang</c> = buổi đầu ca.</summary>
public sealed record NghiTrongNgay(BuoiNghi Buoi, LoaiNghi Nhom);

/// <summary>Đầu vào engine ngày công (module-5/02 §4.1). Mọi mốc thời gian là giờ địa phương.</summary>
public sealed record DauVaoNgayCong(
    DateOnly Ngay,
    CaDuLieu Ca,
    int DungSaiDiMuonPhut,
    int DungSaiVeSomPhut,
    IReadOnlyList<DateTime> Log,
    NghiTrongNgay? Nghi,
    bool LaNgayLe,
    decimal GioOTCongNhan,
    DateTime BayGio);

/// <summary>Tham số <c>CC_*</c> + khung đêm (03 §4).</summary>
public sealed record ThamSoChamCong(
    int VaoTruocPhut, int VaoSauPhut, int RaTruocPhut, int RaSauPhut,
    bool TruToanBoKhiVuotDungSai, int OTPhatSinhToiThieuPhut, TimeOnly DemTu, TimeOnly DemDen);

/// <summary>Kết quả một ngày công (cột <c>NgayCong</c> 03 §2.4 + mã cảnh báo).</summary>
public sealed record KetQuaNgayCong(
    DateTime? GioVao,
    DateTime? GioRa,
    int PhutDiMuon,
    int PhutVeSom,
    decimal GioLamThucTe,
    decimal GioDem,
    decimal GioOTPhatSinh,
    decimal SoCong,
    decimal SoCongNghi,
    TrangThaiNgayCong TrangThai,
    decimal GioOTCongNhan,
    IReadOnlyList<string> CanhBao);

/// <summary>Mã cảnh báo ngày công (04 §8).</summary>
public static class MaCanhBaoNgayCong
{
    /// <summary>Làm ngày lễ chưa có phiếu OT lễ phủ ca.</summary>
    public const string LamLeChuaPhieu = "W8040";
    /// <summary>Có mặt ngày nghỉ (không lịch / OFF) – dòng ảo, không lưu vào <c>NgayCong</c>.</summary>
    public const string CoMatNgayNghi = "W8041";
    /// <summary>Đơn nghỉ cả ngày cho ngày đã có log đủ vào / ra (cảnh báo trên API M4, không chặn).</summary>
    public const string NghiCoLogDu = "W8042";

    /// <summary>W8042: có ngày nào trong <paramref name="ngay"/> mà ngày công của NV đã có cả giờ vào và giờ ra.</summary>
    public static Task<bool> CoNgayLogDuAsync(Common.IAppDbContext db, int nhanVienId, IReadOnlyCollection<DateOnly> ngay,
        CancellationToken ct) =>
        ngay.Count == 0 ? Task.FromResult(false)
            : Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AnyAsync(db.NgayCong, n => n.NhanVienId == nhanVienId
                && ngay.Contains(n.Ngay) && n.GioVaoThucTe != null && n.GioRaThucTe != null, ct);
}
