using System.Linq.Expressions;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.TuyenDung;

// Hậu tố "Dto" bỏ khi đặt tên type GraphQL; "Lenh" → "…Input".

/// <summary>Nội dung phiếu dùng chung cho lập / sửa (module-2/01 §5.2).</summary>
public sealed record ThongTinPhieuNhuCauLenh(
    int BoPhanId, int ChucDanhId, int? CapBacId, int SoLuong, LoaiHinhLamViec LoaiHinhLamViec, NhomLaoDong NhomLaoDong,
    LyDoTuyenDung LyDo, int? NhanVienThayTheId, DateOnly? ThoiVuTuNgay, DateOnly? ThoiVuDenNgay, string MoTaCongViec,
    int? TrinhDoToiThieuId, string? YeuCauKinhNghiem, string? YeuCauNgoaiNgu, string? YeuCauChungChi,
    decimal? LuongDuKienTu, decimal? LuongDuKienDen, DateOnly NgayCanCo);

public sealed record CapNhatPhieuNhuCauLenh(int Id, string RowVersion, ThongTinPhieuNhuCauLenh ThongTin);

/// <summary>Chuyển trạng thái phiếu kèm ý kiến (bắt buộc khi trả lại / từ chối – BR-20).</summary>
public sealed record XuLyPhieuNhuCauLenh(int Id, string? YKien, string RowVersion);

public sealed record ThamDinhPhieuNhuCauLenh(int Id, KetQuaThamDinh KetQua, string? YKien, string RowVersion);

/// <param name="CanToiXuLy">HR: chờ thẩm định · GM: chờ duyệt · người đề xuất: phiếu của mình bị trả lại.</param>
public sealed record BoLocPhieuNhuCau(
    string? TimKiem, IReadOnlyList<TrangThaiPhieuNhuCau>? TrangThai, int? BoPhanId, bool CanToiXuLy);

public sealed record SoLuongTheoTrangThaiPhieuDto(TrangThaiPhieuNhuCau TrangThai, int SoLuong);

public sealed record SoLuongPhieuNhuCauDto(int CanToiXuLy, IReadOnlyList<SoLuongTheoTrangThaiPhieuDto> TheoTrangThai);

/// <summary>Căn cứ thẩm định cho HR/GM (module-2/02 §8.1).</summary>
/// <param name="SoDangLam">NV chưa nghỉ cùng bộ phận + chức danh.</param>
/// <param name="SoDangTuyenPhieuKhac">Số còn thiếu ở phiếu khác cùng bộ phận + chức danh đang xử lý / đang tuyển.</param>
/// <param name="SoSapNghi">NV cùng bộ phận + chức danh có QĐ thôi việc chưa áp dụng.</param>
public sealed record ThongTinThamDinhPhieuDto(int SoDangLam, int SoDangTuyenPhieuKhac, int SoSapNghi);

/// <summary>Tiến độ phiếu từ <c>vw_TienDoTuyenDung</c>.</summary>
public sealed record TienDoTuyenDungDto(
    int SoLuong, int SoDaTiepNhan, int SoMoi, int SoSangLoc, int SoPhongVan, int SoDeNghi, int SoNhanViec,
    int SoKhongTuyen)
{
    public int SoHoSoDangMo => SoMoi + SoSangLoc + SoPhongVan + SoDeNghi + (SoNhanViec - SoDaTiepNhan);
}

/// <summary>Một dòng lịch sử xử lý; trạng thái là giá trị int của enum tương ứng loại đối tượng (có <c>DeNghiTuyenDungId</c> ⇒ <c>TrangThaiDeNghi</c>).</summary>
public sealed record LichSuXuLyTuyenDungDto(
    int Id, int? DeNghiTuyenDungId, HanhDongTuyenDung HanhDong, int? TrangThaiTruoc, int TrangThaiSau, int? NguoiThucHienId,
    DateTime ThoiDiem, string? YKien);

public sealed record PhieuNhuCauDto(
    int Id, string SoPhieu, DateOnly NgayLap, int NguoiDeXuatId, int BoPhanId, int ChucDanhId, int? CapBacId,
    int SoLuong, int SoDaTiepNhan, LoaiHinhLamViec LoaiHinhLamViec, NhomLaoDong NhomLaoDong, LyDoTuyenDung LyDo,
    int? NhanVienThayTheId, DateOnly? ThoiVuTuNgay, DateOnly? ThoiVuDenNgay, string MoTaCongViec,
    int? TrinhDoToiThieuId, string? YeuCauKinhNghiem, string? YeuCauNgoaiNgu, string? YeuCauChungChi,
    decimal? LuongDuKienTu, decimal? LuongDuKienDen, DateOnly NgayCanCo, TrangThaiPhieuNhuCau TrangThai,
    int? NguoiDuyetId, DateTime? NgayDuyet, DateTime NgayTao, byte[] RowVersionGoc)
{
    public static readonly Expression<Func<PhieuNhuCauTuyenDung, PhieuNhuCauDto>> ChieuTu = p => new PhieuNhuCauDto(
        p.Id, p.SoPhieu, p.NgayLap, p.NguoiDeXuatId, p.BoPhanId, p.ChucDanhId, p.CapBacId, p.SoLuong, p.SoDaTiepNhan,
        p.LoaiHinhLamViec, p.NhomLaoDong, p.LyDo, p.NhanVienThayTheId, p.ThoiVuTuNgay, p.ThoiVuDenNgay, p.MoTaCongViec,
        p.TrinhDoToiThieuId, p.YeuCauKinhNghiem, p.YeuCauNgoaiNgu, p.YeuCauChungChi, p.LuongDuKienTu, p.LuongDuKienDen,
        p.NgayCanCo, p.TrangThai, p.NguoiDuyetId, p.NgayDuyet, p.NgayTao, p.RowVersion);

    private static readonly Func<PhieuNhuCauTuyenDung, PhieuNhuCauDto> Bien = ChieuTu.Compile();

    public static PhieuNhuCauDto Tu(PhieuNhuCauTuyenDung p) => Bien(p);
}
