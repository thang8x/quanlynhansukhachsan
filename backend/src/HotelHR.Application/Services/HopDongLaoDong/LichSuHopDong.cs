using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>Ghi <c>LichSuXuLyHopDong</c> cho mọi thao tác trên HĐ (module-3/02 §3, khuôn <c>LichSuTuyenDung</c>).</summary>
public sealed class LichSuHopDong(IAppDbContext db, ICurrentUser user, TimeProvider time)
{
    public const int DoDaiYKien = 1000;

    /// <param name="truoc">null = lần tạo (V-LAP-07).</param>
    public void HopDong(HopDong hd, HanhDongHopDong hanhDong, TrangThaiHopDong? truoc, string? yKien = null) =>
        db.LichSuXuLyHopDong.Add(new LichSuXuLyHopDong
        {
            HopDong = hd,
            HanhDong = hanhDong,
            TuTrangThai = truoc,
            DenTrangThai = hd.TrangThai,
            NguoiThucHienId = user.Id,
            ThoiDiem = time.GetUtcNow().UtcDateTime,
            YKien = KiemTra.TuyChon(yKien, "ý kiến", DoDaiYKien),
        });

    /// <summary>Lịch sử phụ lục – cùng bảng, gắn <c>PhuLucHopDongId</c> (CK đúng một nguồn).</summary>
    public void PhuLuc(PhuLucHopDong pl, HanhDongHopDong hanhDong, TrangThaiHopDong? truoc, string? yKien = null) =>
        db.LichSuXuLyHopDong.Add(new LichSuXuLyHopDong
        {
            PhuLucHopDong = pl,
            HanhDong = hanhDong,
            TuTrangThai = truoc,
            DenTrangThai = pl.TrangThai,
            NguoiThucHienId = user.Id,
            ThoiDiem = time.GetUtcNow().UtcDateTime,
            YKien = KiemTra.TuyChon(yKien, "ý kiến", DoDaiYKien),
        });
}
