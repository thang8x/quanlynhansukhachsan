using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.CaLich;

public enum MucRangBuoc
{
    /// <summary>⛔ chặn lưu / công bố.</summary>
    Chan = 1,
    /// <summary>⚠️ cảnh báo, xác nhận được.</summary>
    CanhBao = 2,
}

/// <summary>Một vi phạm ràng buộc lịch (module-5/04 §1 <c>ViPhamRangBuoc</c>).</summary>
public sealed record ViPhamRangBuoc(
    string Ma, MucRangBuoc Muc, string MaThongBao, int? NhanVienId, DateOnly? Ngay, int? CaId,
    IReadOnlyList<string>? ChiTiet = null);

/// <summary>Ô lịch dự kiến sau thay đổi: <c>CaId = null</c> ⇒ xóa dòng.</summary>
public sealed record OLichDuKien(int NhanVienId, DateOnly Ngay, int? CaId);

public sealed record NhanVienRangBuoc(int Id, int BoPhanId, DateOnly NgayVaoLam, DateOnly? NgayNghiViec,
    NhomLaoDong NhomLaoDong = NhomLaoDong.XoayCa);

public sealed record CaRangBuoc(int Id, int? BoPhanId, bool LaCaNghi, CaDuLieu DuLieu, bool LaCaHanhChinh = false);

/// <summary>Dòng lịch đã có (mọi trạng thái) – kèm bộ phận làm việc khi điều động.</summary>
public sealed record OLichCo(int CaId, int? BoPhanLamViecId);

/// <summary>Tham số ràng buộc (module-5/03 §4) và trần OT tháng của M4.</summary>
public sealed record ThamSoRangBuoc(decimal NghiGiuaCaToiThieuGio, decimal NghiTuanToiThieuGio, decimal TranOTThang);

/// <summary>
/// Dữ liệu nạp một lần cho tập NV × khoảng ngày (02 §3.5) – <see cref="RangBuocLich"/> chỉ đọc, không truy vấn.
/// </summary>
public sealed record DuLieuRangBuoc(
    IReadOnlyDictionary<int, NhanVienRangBuoc> NhanVien,
    IReadOnlyDictionary<int, CaRangBuoc> Ca,
    IReadOnlyDictionary<(int NhanVienId, DateOnly Ngay), OLichCo> Lich,
    IReadOnlyDictionary<(int NhanVienId, DateOnly Ngay), BuoiNghi> NghiCoDon,
    IReadOnlyList<(int NhanVienId, DateOnly Tu, DateOnly? Den)> HopDong,
    IReadOnlyDictionary<int, DateOnly> ChungChiHetHanSomNhat,
    IReadOnlyDictionary<(int NhanVienId, int Nam, int Thang), decimal> GioOTThang,
    BangDinhBien DinhBien,
    IReadOnlySet<DateOnly> NgayLe,
    IReadOnlyList<(DateOnly Tu, DateOnly Den)> KyDaChot,
    ThamSoRangBuoc ThamSo);

/// <summary>Mã ràng buộc và mã thông báo (module-5/02 §3.5, 04 §8).</summary>
public static class MaRangBuoc
{
    public const string ChongCa = "RB-01";
    public const string NghiGiuaCa = "RB-02";
    public const string TrungNghiPhep = "RB-03";
    public const string NgoaiThoiGianLamViec = "RB-04";
    public const string KhongCoHopDong = "RB-05";
    public const string ChungChiHetHan = "RB-06";
    public const string NghiTuan = "RB-07";
    public const string TranOT = "RB-08";
    public const string DinhBien = "RB-09";
    public const string KyDaChot = "RB-10";
    public const string CaKhacBoPhan = "RB-11";
    /// <summary>Ca không hợp nhóm lao động: BO ngoài HC / OFF, xoay ca nhận HC, BO ngày lễ HC (D-M5-16).</summary>
    public const string SaiNhomLaoDong = "RB-12";
    /// <summary>NV BO quá 5 ngày HC trong tuần ISO.</summary>
    public const string BoVuotNgayHcTuan = "RB-13";
}
