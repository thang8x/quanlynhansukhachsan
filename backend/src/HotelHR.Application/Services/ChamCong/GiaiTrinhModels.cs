using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>
/// Đơn giải trình chấm công (module-5/04 §1 <c>DonGiaiTrinhChamCong</c>) – cài đặt <c>DonTuChung</c>.
/// Giờ đề nghị UTC. <c>NgayCong</c> nạp ở tầng GraphQL theo <see cref="NgayCongId"/>.
/// </summary>
public sealed record DonGiaiTrinhDto(
    int Id, int NhanVienId, int? NguoiLapId, TrangThaiDon TrangThai, DateTime NgayGui, string? LyDo, bool CanDuyetCap2,
    ThaoTacDonDto ThaoTac, byte[] RowVersionGoc, int NgayCongId, DateOnly Ngay, DateTime? GioVaoDeNghi, DateTime? GioRaDeNghi)
    : IDonTuChung
{
    public LoaiDon LoaiDon => LoaiDon.GiaiTrinhChamCong;
}

/// <summary>Lệnh gửi giải trình (04 §5 <c>guiGiaiTrinhChamCong</c>): giờ UTC, ít nhất một giờ.</summary>
public sealed record GuiGiaiTrinhLenh(int NgayCongId, DateTime? GioVaoDeNghi, DateTime? GioRaDeNghi, string? LyDo);
