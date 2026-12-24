using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.HopDongLaoDong.LuongApDung;

/// <summary>Phụ cấp áp dụng tại ngày (analyze/luong-ap-dung API-LG-001): đúng một trong số tiền / tỷ lệ; không quy đổi % ra tiền.</summary>
/// <param name="PhuLucHopDongId">Nguồn: null = HĐ gốc.</param>
public sealed record PhuCapApDungDto(
    int LoaiPhuCapId, string TenLoaiPhuCap, decimal? SoTien, decimal? TyLe, DonViTinhPhuCap DonViTinh,
    CoSoTinhPhuCap? CoSoTinh, CachTinhPhuCap CachTinh, bool TinhBaoHiem, DateOnly TuNgay, int? PhuLucHopDongId);

/// <summary>Lương áp dụng một ngày = HĐ + phụ lục hiệu lực mới nhất (02 §11). Lương thỏa thuận = CB + HQ (BR-45).</summary>
/// <param name="PhuLucNguonId">Phụ lục mới nhất có hiệu lực ≤ ngày; null = mức gốc HĐ.</param>
public sealed record LuongApDungDto(
    DateOnly Ngay, int NhanVienId, int HopDongId, int? PhuLucNguonId, decimal LuongCoBan, decimal LuongHieuQua,
    decimal LuongDongBaoHiem, HinhThucTraLuong HinhThucTraLuong, int ChucDanhId, IReadOnlyList<PhuCapApDungDto> PhuCap)
{
    public decimal LuongThoaThuan => LuongCoBan + LuongHieuQua;

    /// <summary>Hai mức giống nhau (bỏ qua ngày / văn bản nguồn) – dùng gộp đoạn liền kề (Q-3D-16).</summary>
    public bool CungMuc(LuongApDungDto k) =>
        HopDongId == k.HopDongId && LuongCoBan == k.LuongCoBan && LuongHieuQua == k.LuongHieuQua
        && LuongDongBaoHiem == k.LuongDongBaoHiem && HinhThucTraLuong == k.HinhThucTraLuong && ChucDanhId == k.ChucDanhId
        && PhuCap.Select(p => (p.LoaiPhuCapId, p.SoTien, p.TyLe))
            .SequenceEqual(k.PhuCap.Select(p => (p.LoaiPhuCapId, p.SoTien, p.TyLe)));
}

/// <summary>Đoạn mức lương không đổi [TuNgay, DenNgay] (inclusive) – <c>Luong.Ngay</c> = <see cref="TuNgay"/>.</summary>
public sealed record DoanLuongApDungDto(DateOnly TuNgay, DateOnly DenNgay, LuongApDungDto Luong);
