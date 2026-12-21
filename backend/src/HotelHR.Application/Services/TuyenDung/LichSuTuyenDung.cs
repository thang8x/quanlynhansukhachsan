using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Ghi <c>LichSuXuLyTuyenDung</c> cho mọi chuyển trạng thái (BR-20, 02 §8.1).</summary>
public sealed class LichSuTuyenDung(IAppDbContext db, ICurrentUser user, TimeProvider time)
{
    public const int DoDaiYKien = 1000;

    public void Phieu(PhieuNhuCauTuyenDung p, HanhDongTuyenDung hanhDong, TrangThaiPhieuNhuCau? truoc, string? yKien) =>
        Them(new LichSuXuLyTuyenDung { PhieuNhuCauTuyenDung = p }, hanhDong, (int?)truoc, (int)p.TrangThai, yKien);

    /// <summary>Phiếu được cập nhật bằng ExecuteUpdate (không theo dõi) – ghi theo Id.</summary>
    public void PhieuTheoId(int phieuId, HanhDongTuyenDung hanhDong, TrangThaiPhieuNhuCau truoc, TrangThaiPhieuNhuCau sau, string? yKien) =>
        Them(new LichSuXuLyTuyenDung { PhieuNhuCauTuyenDungId = phieuId }, hanhDong, (int)truoc, (int)sau, yKien);

    public void HoSo(HoSoTuyenDung h, HanhDongTuyenDung hanhDong, TrangThaiHoSoTuyenDung? truoc, string? yKien) =>
        Them(new LichSuXuLyTuyenDung { HoSoTuyenDung = h }, hanhDong, (int?)truoc, (int)h.TrangThai, yKien);

    public void DeNghi(DeNghiTuyenDung d, HanhDongTuyenDung hanhDong, TrangThaiDeNghi? truoc, string? yKien) =>
        Them(new LichSuXuLyTuyenDung { DeNghiTuyenDung = d }, hanhDong, (int?)truoc, (int)d.TrangThai, yKien);

    private void Them(LichSuXuLyTuyenDung ls, HanhDongTuyenDung hanhDong, int? truoc, int sau, string? yKien)
    {
        ls.HanhDong = hanhDong;
        ls.TrangThaiTruoc = truoc;
        ls.TrangThaiSau = sau;
        ls.NguoiThucHienId = user.Id;
        ls.ThoiDiem = time.GetUtcNow().UtcDateTime;
        ls.YKien = KiemTra.TuyChon(yKien, "ý kiến", DoDaiYKien);
        db.LichSuXuLyTuyenDung.Add(ls);
    }

    /// <summary>BR-20: trả lại / từ chối / loại bắt buộc ý kiến hoặc lý do.</summary>
    public static string BatBuocYKien(string? yKien) =>
        string.IsNullOrWhiteSpace(yKien)
            ? throw new LoiNghiepVuException(MaLoiTuyenDung.ThieuYKien, "Vui lòng nhập ý kiến / lý do.")
            : KiemTra.BatBuoc(yKien, "ý kiến", DoDaiYKien);
}
