using System.Linq.Expressions;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.HopDongLaoDong.PhuLuc;

/// <summary>
/// Nội dung phụ lục lập tay / sửa nháp (analyze/phu-luc-hop-dong API-PL-002). Trường "…Moi" null = không đổi;
/// phụ cấp mức 0 = bỏ. Phụ lục tay không đổi chức danh (Q-3D-07) – chỉ phụ lục sinh từ QĐ có <see cref="ChucDanhMoiId"/>.
/// </summary>
public sealed record PhuLucLenh(
    DateOnly NgayKy, DateOnly NgayHieuLuc, decimal? LuongCoBanMoi, decimal? LuongHieuQuaMoi, decimal? LuongDongBaoHiemMoi,
    IReadOnlyList<PhuCapLenh> PhuCap, string? NoiDung, int? ChucDanhMoiId = null);

/// <summary>Phụ cấp đề xuất của phụ lục kèm thuộc tính loại để hiển thị.</summary>
public sealed record PhuCapDeXuatDto(
    int LoaiPhuCapId, string TenLoaiPhuCap, decimal? SoTienMoi, decimal? TyLeMoi, DonViTinhPhuCap DonViTinh,
    CoSoTinhPhuCap? CoSoTinh);

public sealed class PhuLucCoAnLuong
{
    public required PhuLucHopDong X { get; init; }
    public bool An { get; init; }
}

/// <summary>Phụ lục (04 §1, hiệu chỉnh 3D) – khi <see cref="AnLuong"/> mọi trường lương = null (BR-44).</summary>
public sealed record PhuLucDto(
    int Id, string SoPhuLuc, int SoThuTu, int HopDongId, int NhanVienId, TrangThaiHopDong TrangThai,
    NguonTaoHopDong NguonTao, DateOnly NgayKy, DateOnly NgayHieuLuc, bool AnLuong, decimal? LuongCoBanMoi,
    decimal? LuongHieuQuaMoi, decimal? LuongDongBaoHiemMoi, int? ChucDanhMoiId, int? QuyetDinhId, string? NoiDung,
    int? NguoiDuyetId, DateTime? NgayDuyet, string? LyDoTraLai, string? LyDoHuy, DateTime? NgayXacNhanKy,
    int? LichSuInDaKyId, DateTime NgayTao, byte[] RowVersionGoc)
{
    public static readonly Expression<Func<PhuLucCoAnLuong, PhuLucDto>> ChieuTu = t => new PhuLucDto(
        t.X.Id, t.X.SoPhuLuc, t.X.SoThuTu, t.X.HopDongId, t.X.HopDong.NhanVienId, t.X.TrangThai, t.X.NguonTao,
        t.X.NgayKy, t.X.NgayHieuLuc, t.An, t.An ? null : t.X.LuongCoBanMoi, t.An ? null : t.X.LuongHieuQuaMoi,
        t.An ? null : t.X.LuongDongBaoHiemMoi, t.X.ChucDanhMoiId, t.X.QuyetDinhId, t.X.NoiDung, t.X.NguoiDuyetId,
        t.X.NgayDuyet, t.X.LyDoTraLai, t.X.LyDoHuy, t.X.NgayXacNhanKy, t.X.LichSuInDaKyId, t.X.NgayTao, t.X.RowVersion);
}

/// <summary>Kết quả lập / sửa phụ lục: phụ lục + mã cảnh báo không chặn.</summary>
public sealed record KetQuaLuuPhuLucDto(PhuLucDto PhuLuc, IReadOnlyList<string> CanhBao);

/// <summary>Kết quả xác nhận đã ký phụ lục (như HĐ 3C).</summary>
public sealed record KetQuaXacNhanKyPhuLucDto(PhuLucDto PhuLuc, bool DaKichHoat, IReadOnlyList<string> CanhBao);

/// <summary>Mức đang áp dụng của HĐ trước ngày hiệu lực phụ lục – so sánh "có thay đổi".</summary>
public sealed record MucHopDongHienTai(
    decimal LuongCoBan, decimal LuongHieuQua, decimal LuongDongBaoHiem, int ChucDanhId,
    IReadOnlyDictionary<int, (decimal? SoTien, decimal? TyLe)> PhuCap);
