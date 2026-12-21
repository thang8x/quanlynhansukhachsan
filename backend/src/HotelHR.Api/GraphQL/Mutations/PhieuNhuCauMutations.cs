using HotChocolate.Authorization;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Vòng đời phiếu nhu cầu (02 §8.1). Vai trò từng bước kiểm thêm ở <see cref="IQuyTrinhDuyetTuyenDung"/>.</summary>
[MutationType]
public static class PhieuNhuCauMutations
{
    [Authorize(Policy = DanhSachQuyen.TuyenDungDeXuat)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhieuNhuCauDto> TaoPhieuNhuCauTuyenDungAsync(
        int boPhanId, int chucDanhId, int? capBacId, int soLuong, LoaiHinhLamViec loaiHinhLamViec, NhomLaoDong nhomLaoDong,
        LyDoTuyenDung lyDo, int? nhanVienThayTheId, DateOnly? thoiVuTuNgay, DateOnly? thoiVuDenNgay, string moTaCongViec,
        int? trinhDoToiThieuId, string? yeuCauKinhNghiem, string? yeuCauNgoaiNgu, string? yeuCauChungChi,
        decimal? luongDuKienTu, decimal? luongDuKienDen, DateOnly ngayCanCo, IPhieuNhuCauService s, CancellationToken ct)
        => s.TaoAsync(new ThongTinPhieuNhuCauLenh(boPhanId, chucDanhId, capBacId, soLuong, loaiHinhLamViec, nhomLaoDong,
            lyDo, nhanVienThayTheId, thoiVuTuNgay, thoiVuDenNgay, moTaCongViec, trinhDoToiThieuId, yeuCauKinhNghiem,
            yeuCauNgoaiNgu, yeuCauChungChi, luongDuKienTu, luongDuKienDen, ngayCanCo), ct);

    /// <summary>Chỉ khi nháp (gồm phiếu bị trả lại).</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungDeXuat)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhieuNhuCauDto> CapNhatPhieuNhuCauTuyenDungAsync(
        int id, string rowVersion, int boPhanId, int chucDanhId, int? capBacId, int soLuong,
        LoaiHinhLamViec loaiHinhLamViec, NhomLaoDong nhomLaoDong, LyDoTuyenDung lyDo, int? nhanVienThayTheId,
        DateOnly? thoiVuTuNgay, DateOnly? thoiVuDenNgay, string moTaCongViec, int? trinhDoToiThieuId,
        string? yeuCauKinhNghiem, string? yeuCauNgoaiNgu, string? yeuCauChungChi, decimal? luongDuKienTu,
        decimal? luongDuKienDen, DateOnly ngayCanCo, IPhieuNhuCauService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatPhieuNhuCauLenh(id, rowVersion, new ThongTinPhieuNhuCauLenh(boPhanId, chucDanhId,
            capBacId, soLuong, loaiHinhLamViec, nhomLaoDong, lyDo, nhanVienThayTheId, thoiVuTuNgay, thoiVuDenNgay,
            moTaCongViec, trinhDoToiThieuId, yeuCauKinhNghiem, yeuCauNgoaiNgu, yeuCauChungChi, luongDuKienTu,
            luongDuKienDen, ngayCanCo)), ct);

    /// <summary>TBP lập ⇒ chờ thẩm định; người có TUYEN_DUNG.QUAN_LY gửi ⇒ thẳng chờ GM duyệt.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungDeXuat)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhieuNhuCauDto> GuiPhieuNhuCauTuyenDungAsync(
        int id, string? yKien, string rowVersion, IPhieuNhuCauService s, CancellationToken ct)
        => s.GuiAsync(new XuLyPhieuNhuCauLenh(id, yKien, rowVersion), ct);

    /// <summary>Bắt buộc lý do. Nháp / chờ thẩm định: người đề xuất; đang tuyển: HR và chưa ai được tiếp nhận.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungDeXuat)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhieuNhuCauDto> HuyPhieuNhuCauTuyenDungAsync(
        int id, string yKien, string rowVersion, IPhieuNhuCauService s, CancellationToken ct)
        => s.HuyAsync(new XuLyPhieuNhuCauLenh(id, yKien, rowVersion), ct);

    /// <summary>DAT ⇒ chờ duyệt; TRA_LAI ⇒ nháp; TU_CHOI ⇒ từ chối (hai kết quả sau bắt buộc ý kiến).</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhieuNhuCauDto> ThamDinhPhieuNhuCauTuyenDungAsync(
        int id, KetQuaThamDinh ketQua, string? yKien, string rowVersion, IPhieuNhuCauService s, CancellationToken ct)
        => s.ThamDinhAsync(new ThamDinhPhieuNhuCauLenh(id, ketQua, yKien, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhieuNhuCauDto> TamDungPhieuNhuCauTuyenDungAsync(
        int id, string? yKien, string rowVersion, IPhieuNhuCauService s, CancellationToken ct)
        => s.TamDungAsync(new XuLyPhieuNhuCauLenh(id, yKien, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhieuNhuCauDto> MoLaiPhieuNhuCauTuyenDungAsync(
        int id, string? yKien, string rowVersion, IPhieuNhuCauService s, CancellationToken ct)
        => s.MoLaiAsync(new XuLyPhieuNhuCauLenh(id, yKien, rowVersion), ct);

    /// <summary>Đóng sớm (đang tuyển / tạm dừng ⇒ hoàn thành). Hồ sơ còn mở không tự loại.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhieuNhuCauDto> DongPhieuNhuCauTuyenDungAsync(
        int id, string? yKien, string rowVersion, IPhieuNhuCauService s, CancellationToken ct)
        => s.DongAsync(new XuLyPhieuNhuCauLenh(id, yKien, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhieuNhuCauDto> DuyetPhieuNhuCauTuyenDungAsync(
        int id, string? yKien, string rowVersion, IPhieuNhuCauService s, CancellationToken ct)
        => s.DuyetAsync(new XuLyPhieuNhuCauLenh(id, yKien, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhieuNhuCauDto> TuChoiPhieuNhuCauTuyenDungAsync(
        int id, string yKien, string rowVersion, IPhieuNhuCauService s, CancellationToken ct)
        => s.TuChoiAsync(new XuLyPhieuNhuCauLenh(id, yKien, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhieuNhuCauDto> TraLaiPhieuNhuCauTuyenDungAsync(
        int id, string yKien, string rowVersion, IPhieuNhuCauService s, CancellationToken ct)
        => s.TraLaiAsync(new XuLyPhieuNhuCauLenh(id, yKien, rowVersion), ct);
}
