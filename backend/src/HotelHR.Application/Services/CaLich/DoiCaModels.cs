using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Ô lịch trong đơn đổi ca (ngày + ca tại thời điểm đọc).</summary>
public sealed record OLichDoiCaDto(int Id, DateOnly Ngay, int CaId, string MaCa, string? MauHienThi);

/// <summary>
/// Đơn đổi / nhường ca (module-5/04 §1 <c>DonDoiCa</c>) – cài đặt <c>DonTuChung</c>. <c>LichB = null</c> ⇒ nhường ca.
/// <c>ChoNguoiNhan</c>: chờ B đồng ý (chưa vào hộp duyệt TBP). <c>NguoiNhanXuLy</c>: người xem là B và đơn đang chờ B.
/// </summary>
public sealed record DonDoiCaDto(
    int Id, int NhanVienId, int? NguoiLapId, TrangThaiDon TrangThai, DateTime NgayGui, string? LyDo, bool CanDuyetCap2,
    ThaoTacDonDto ThaoTac, byte[] RowVersionGoc, OLichDoiCaDto LichA, int NhanVienNhanId, OLichDoiCaDto? LichB,
    DateTime? ThoiDiemNguoiNhanDongY, bool ChoNguoiNhan, bool NguoiNhanXuLy) : IDonTuChung
{
    public LoaiDon LoaiDon => LoaiDon.DoiCa;
    public bool LaNhuongCa => LichB is null;

    public static OLichDoiCaDto O(LichLamViec l) => new(l.Id, l.Ngay, l.CaId, l.Ca.Ma, l.Ca.MauHienThi);
}

public sealed record GuiDoiCaLenh(int LichLamViecId, int NhanVienNhanId, int? LichLamViecDoiId, string? LyDo);

/// <summary>Đồng nghiệp cùng bộ phận có thể nhận đổi / nhường ca: ca đã công bố trong 31 ngày tới.</summary>
public sealed record UngVienDoiCaDto(
    int NhanVienId, string MaNhanVien, string HoTen, bool CoCaLamNgayDo, IReadOnlyList<OLichDoiCaDto> Lich);
