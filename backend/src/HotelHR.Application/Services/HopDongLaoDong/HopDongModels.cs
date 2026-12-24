using System.Linq.Expressions;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.HopDongLaoDong;

// Hậu tố "Dto" bỏ khi đặt tên type GraphQL; hậu tố "Lenh" của input lồng ⇒ "…Input" (HotelHRNamingConventions).

/// <summary>
/// Phụ cấp nhập trong HĐ (module-3/04 §3 – <c>PhuCapInput</c>). Đúng một trong hai giá trị theo đơn vị tính của loại:
/// <see cref="SoTien"/> (mỗi kỳ – tháng / ngày công / giờ / quý) hoặc <see cref="TyLe"/> (% trên cơ sở tính).
/// </summary>
public sealed record PhuCapLenh(int LoaiPhuCapId, decimal? SoTien, decimal? TyLe);

/// <summary>Nội dung HĐ dùng chung cho tạo / sửa nháp (module-3/04 §3, 01 §5.1; analyze/dieu-chinh-lap-hop-dong).</summary>
/// <param name="NhomLaoDong">null ⇒ lấy theo hồ sơ nhân viên.</param>
/// <param name="LuongCoBan">HĐ thử việc: bị tính lại = <see cref="LuongCoBanChinhThuc"/> × <see cref="TyLeLuongThuViec"/>.</param>
public sealed record ThongTinHopDongLenh(
    LoaiHopDong Loai, int? HopDongTruocId, DateOnly NgayKy, DateOnly NgayHieuLuc, DateOnly? NgayHetHan,
    int ChucDanhId, int BoPhanId, NhomLaoDong? NhomLaoDong, HinhThucTraLuong HinhThucTraLuong,
    decimal LuongCoBan, decimal LuongHieuQua, decimal? TyLeLuongThuViec, decimal? LuongCoBanChinhThuc,
    decimal? LuongHieuQuaChinhThuc, decimal LuongDongBaoHiem, IReadOnlyList<PhuCapLenh> PhuCap,
    string? DiaDiemLamViec, string? ThoiGioLamViec, string? GhiChu)
{
    public bool LaThuViec => Loai == LoaiHopDong.ThuViec;

    /// <summary>Lương thỏa thuận chính thức dự kiến = CB + HQ chính thức (chỉ HĐ thử việc).</summary>
    public decimal? LuongChinhThucDuKien =>
        LaThuViec && LuongCoBanChinhThuc is { } cb ? cb + (LuongHieuQuaChinhThuc ?? 0) : null;

    /// <summary>
    /// HĐ thử việc: lương thực trả = lương chính thức × tỷ lệ, làm tròn 2 chữ số thập phân (Q4). Loại khác: bỏ các trường
    /// chỉ dùng cho thử việc.
    /// </summary>
    public ThongTinHopDongLenh ChuanHoa()
    {
        if (!LaThuViec)
            return this with { TyLeLuongThuViec = null, LuongCoBanChinhThuc = null, LuongHieuQuaChinhThuc = null };
        if (LuongCoBanChinhThuc is not { } cb || TyLeLuongThuViec is not { } tl) return this;
        var hq = LuongHieuQuaChinhThuc ?? 0;
        return this with
        {
            LuongHieuQuaChinhThuc = hq,
            LuongCoBan = TheoTyLe(cb, tl),
            LuongHieuQua = TheoTyLe(hq, tl),
        };
    }

    public static decimal TheoTyLe(decimal goc, decimal tyLe) =>
        Math.Round(goc * tyLe / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>Nội dung đang lưu của HĐ (kèm phụ cấp gốc đã nạp) – kiểm lại BR khi trình duyệt (FR-HD-06).</summary>
    public static ThongTinHopDongLenh Tu(HopDong x) => new(
        x.Loai, x.HopDongTruocId, x.NgayKy, x.NgayHieuLuc, x.NgayHetHan, x.ChucDanhId, x.BoPhanId, x.NhomLaoDong,
        x.HinhThucTraLuong, x.LuongCoBan, x.LuongHieuQua, x.TyLeLuongThuViec, x.LuongCoBanChinhThuc,
        x.LuongHieuQuaChinhThuc, x.LuongDongBaoHiem,
        [.. x.PhuCap.Where(p => p.PhuLucHopDongId == null).Select(p => new PhuCapLenh(p.LoaiPhuCapId, p.SoTien, p.TyLe))],
        x.DiaDiemLamViec, x.ThoiGioLamViec, x.GhiChu);
}

/// <summary>Phụ cấp trên HĐ kèm thuộc tính loại để hiển thị "/tháng", "% lương cơ bản"…</summary>
public sealed record HopDongPhuCapDto(
    int LoaiPhuCapId, string TenLoaiPhuCap, decimal? SoTien, decimal? TyLe, DonViTinhPhuCap DonViTinh,
    CoSoTinhPhuCap? CoSoTinh, CachTinhPhuCap CachTinh, bool TinhBaoHiem);

/// <summary>HĐ kèm cờ ẩn lương đã tính – bước trung gian để EF dịch <see cref="HopDongDto.ChieuTu"/> thành SQL.</summary>
public sealed class HopDongCoAnLuong
{
    public required HopDong X { get; init; }
    public bool An { get; init; }
}

/// <summary>
/// Hợp đồng (module-3/04 §1) – phần đợt 3B. Khi <see cref="AnLuong"/> các trường lương = null; phụ cấp (DataLoader)
/// trả rỗng (BR-44). Lương được che ngay trong truy vấn, không chỉ ở giao diện.
/// </summary>
/// <param name="NhanVienId">Nội bộ – GraphQL lộ ra <c>nhanVien</c> (tương tự các Id khác).</param>
public sealed record HopDongDto(
    int Id, string SoHopDong, int NhanVienId, LoaiHopDong Loai, TrangThaiHopDong TrangThai, NguonTaoHopDong NguonTao,
    DateOnly NgayKy, DateOnly NgayHieuLuc, DateOnly? NgayHetHan, int ChucDanhId, int BoPhanId, NhomLaoDong NhomLaoDong,
    HinhThucTraLuong HinhThucTraLuong, bool AnLuong, decimal? LuongCoBan, decimal? LuongHieuQua, decimal? LuongThoaThuan,
    decimal? LuongDongBaoHiem, decimal? LuongChinhThucDuKien, decimal? LuongCoBanChinhThuc, decimal? LuongHieuQuaChinhThuc,
    decimal? TyLeLuongThuViec,
    string? DiaDiemLamViec, string? ThoiGioLamViec, int? HopDongTruocId, int? NguoiDuyetId, DateTime? NgayDuyet,
    string? LyDoTraLai, string? LyDoHuy, string? GhiChu, DateTime NgayTao, byte[] RowVersionGoc,
    DateTime? NgayXacNhanKy = null, int? LichSuInDaKyId = null, DateOnly? NgayChamDut = null,
    LyDoChamDutHopDong? LyDoChamDutLoai = null, string? LyDoChamDut = null, int? QuyetDinhChamDutId = null)
{
    public static readonly Expression<Func<HopDongCoAnLuong, HopDongDto>> ChieuTu = t => new HopDongDto(
        t.X.Id, t.X.SoHopDong, t.X.NhanVienId, t.X.Loai, t.X.TrangThai, t.X.NguonTao, t.X.NgayKy, t.X.NgayHieuLuc,
        t.X.NgayHetHan, t.X.ChucDanhId, t.X.BoPhanId, t.X.NhomLaoDong, t.X.HinhThucTraLuong, t.An,
        t.An ? null : t.X.LuongCoBan, t.An ? null : t.X.LuongHieuQua,
        t.An ? null : t.X.LuongCoBan + t.X.LuongHieuQua, t.An ? null : t.X.LuongDongBaoHiem,
        t.An ? null : t.X.LuongChinhThucDuKien, t.An ? null : t.X.LuongCoBanChinhThuc,
        t.An ? null : t.X.LuongHieuQuaChinhThuc, t.An ? null : t.X.TyLeLuongThuViec,
        t.X.DiaDiemLamViec, t.X.ThoiGioLamViec, t.X.HopDongTruocId, t.X.NguoiDuyetId, t.X.NgayDuyet,
        t.X.LyDoTraLai, t.X.LyDoHuy, t.X.GhiChu, t.X.NgayTao, t.X.RowVersion, t.X.NgayXacNhanKy, t.X.LichSuInDaKyId,
        t.X.NgayChamDut, t.X.LyDoChamDutLoai, t.X.LyDoChamDut, t.X.QuyetDinhChamDutId);

    private static readonly Func<HopDongCoAnLuong, HopDongDto> ChieuBienDich = ChieuTu.Compile();

    public static HopDongDto Tu(HopDong x, bool anLuong) => ChieuBienDich(new HopDongCoAnLuong { X = x, An = anLuong });
}

/// <summary>Một dòng lịch sử xử lý HĐ (module-3/03 – <c>LichSuXuLyHopDong</c>).</summary>
public sealed record LichSuXuLyHopDongDto(
    int Id, HanhDongHopDong HanhDong, TrangThaiHopDong? TuTrangThai, TrangThaiHopDong DenTrangThai,
    int? NguoiThucHienId, DateTime ThoiDiem, string? YKien);

/// <summary>Bộ lọc danh sách HĐ – tham số rời theo khuôn M2 (V-TC-04).</summary>
/// <param name="SapHetHanTrongNgay">Chỉ HĐ hiệu lực có ngày hết hạn ≤ hôm nay + n (tab "Sắp hết hạn").</param>
public sealed record BoLocHopDong(
    string? TimKiem, IReadOnlyList<TrangThaiHopDong>? TrangThai, IReadOnlyList<LoaiHopDong>? Loai, int? BoPhanId,
    int? NhanVienId, int? SapHetHanTrongNgay, NhomLaoDong? NhomLaoDong = null);

public sealed record SoLuongHopDongTheoTrangThaiDto(TrangThaiHopDong TrangThai, int SoLuong);

/// <summary>Đếm cho tab danh sách (V-TC-06): theo trạng thái + số HĐ hiệu lực sắp hết hạn.</summary>
public sealed record DemHopDongDto(IReadOnlyList<SoLuongHopDongTheoTrangThaiDto> TheoTrangThai, int SapHetHan);

/// <summary>Kết quả tạo / sửa HĐ nháp: HĐ + mã cảnh báo không chặn (V-LAP-03).</summary>
public sealed record KetQuaLuuHopDongDto(HopDongDto HopDong, IReadOnlyList<string> CanhBao);

public sealed record PhuCapGoiYDto(int LoaiPhuCapId, decimal? SoTien, decimal? TyLe);

/// <summary>Gợi ý khi mở form lập / tái ký (module-3/04 §1, 02 §3) – phần đợt 3B.</summary>
/// <param name="HopDongHienHanhId">Nội bộ – GraphQL lộ ra <c>hopDongHienHanh</c>.</param>
/// <param name="LuongToiThieuVung">Mức tháng; 0 khi chưa cấu hình bảng lương tối thiểu vùng.</param>
/// <param name="LuongCoBanGoiY">Lương chính thức (CB) của HĐ gốc – HĐ gốc thử việc lấy lương chính thức dự kiến.</param>
/// <param name="ThoiGioLamViecGoiY">Theo nhóm lao động từ thông tin đơn vị.</param>
/// <param name="ThoiGioLamViecBo">Mặc định của từng nhóm – form điền lại khi HR đổi nhóm trên HĐ.</param>
public sealed record GoiYHopDongDto(
    LoaiHopDong LoaiGoiY, IReadOnlyList<LoaiHopDong> LoaiBiKhoa, IReadOnlyList<string> LyDo, int? HopDongHienHanhId,
    int SoLanXacDinhThoiHanLienTiep, DateOnly NgayHieuLucGoiY, DateOnly? NgayHetHanGoiY, int SoNgayThuViecToiDa,
    int ChucDanhId, int BoPhanId, decimal LuongToiThieuVung, decimal MucGioToiThieuVung, decimal? LuongCoBanGoiY,
    decimal? LuongHieuQuaGoiY, decimal? LuongDongBaoHiemGoiY, IReadOnlyList<PhuCapGoiYDto> PhuCapGoiY,
    NhomLaoDong NhomLaoDongGoiY, string? ThoiGioLamViecGoiY, decimal TyLeLuongThuViecToiThieu,
    string? ThoiGioLamViecBo, string? ThoiGioLamViecXoayCa);
