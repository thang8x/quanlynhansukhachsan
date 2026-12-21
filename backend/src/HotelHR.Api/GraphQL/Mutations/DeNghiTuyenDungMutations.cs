using HotChocolate.Authorization;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Đề nghị tuyển dụng (02 §8.3).</summary>
[MutationType]
public static class DeNghiTuyenDungMutations
{
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DeNghiTuyenDungDto> TaoDeNghiTuyenDungAsync(
        int hoSoTuyenDungId, int boPhanId, int chucDanhId, int? capBacId, LoaiHinhLamViec loaiHinhLamViec,
        NhomLaoDong nhomLaoDong, decimal luongThuViec, decimal luongChinhThuc, int soNgayThuViec,
        DateOnly ngayVaoLamDuKien, DateOnly hanPhanHoi, string? ghiChu, IDeNghiTuyenDungService s, CancellationToken ct)
        => s.TaoAsync(new TaoDeNghiTuyenDungLenh(hoSoTuyenDungId, new ThongTinDeNghiLenh(boPhanId, chucDanhId, capBacId,
            loaiHinhLamViec, nhomLaoDong, luongThuViec, luongChinhThuc, soNgayThuViec, ngayVaoLamDuKien, hanPhanHoi, ghiChu)), ct);

    /// <summary>Chỉ khi nháp (gồm đề nghị GM trả lại).</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DeNghiTuyenDungDto> CapNhatDeNghiTuyenDungAsync(
        int id, string rowVersion, int boPhanId, int chucDanhId, int? capBacId, LoaiHinhLamViec loaiHinhLamViec,
        NhomLaoDong nhomLaoDong, decimal luongThuViec, decimal luongChinhThuc, int soNgayThuViec,
        DateOnly ngayVaoLamDuKien, DateOnly hanPhanHoi, string? ghiChu, IDeNghiTuyenDungService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatDeNghiTuyenDungLenh(id, rowVersion, new ThongTinDeNghiLenh(boPhanId, chucDanhId,
            capBacId, loaiHinhLamViec, nhomLaoDong, luongThuViec, luongChinhThuc, soNgayThuViec, ngayVaoLamDuKien,
            hanPhanHoi, ghiChu)), ct);

    /// <summary>canDuyet (BR-23) ⇒ CHO_DUYET; ngược lại ⇒ DA_GUI.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DeNghiTuyenDungDto> GuiDeNghiTuyenDungAsync(
        int id, string? yKien, string rowVersion, IDeNghiTuyenDungService s, CancellationToken ct)
        => s.GuiAsync(new XuLyDeNghiTuyenDungLenh(id, yKien, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DeNghiTuyenDungDto> HuyDeNghiTuyenDungAsync(
        int id, string? yKien, string rowVersion, IDeNghiTuyenDungService s, CancellationToken ct)
        => s.HuyAsync(new XuLyDeNghiTuyenDungLenh(id, yKien, rowVersion), ct);

    /// <summary>dongY ⇒ hồ sơ NHAN_VIEC; từ chối ⇒ hồ sơ KHONG_TUYEN (lý do TU_CHOI_DE_NGHI).</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DeNghiTuyenDungDto> GhiNhanPhanHoiDeNghiAsync(
        int id, bool dongY, string? ghiChu, string rowVersion, IDeNghiTuyenDungService s, CancellationToken ct)
        => s.GhiNhanPhanHoiAsync(new GhiNhanPhanHoiDeNghiLenh(id, dongY, ghiChu, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DeNghiTuyenDungDto> DuyetDeNghiTuyenDungAsync(
        int id, string? yKien, string rowVersion, IDeNghiTuyenDungService s, CancellationToken ct)
        => s.DuyetAsync(new XuLyDeNghiTuyenDungLenh(id, yKien, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungDuyet)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<DeNghiTuyenDungDto> TraLaiDeNghiTuyenDungAsync(
        int id, string yKien, string rowVersion, IDeNghiTuyenDungService s, CancellationToken ct)
        => s.TraLaiAsync(new XuLyDeNghiTuyenDungLenh(id, yKien, rowVersion), ct);
}
