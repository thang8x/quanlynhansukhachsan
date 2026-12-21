using HotChocolate.Authorization;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Tiếp nhận / hủy tiếp nhận ứng viên – một transaction (02 §8.4–8.5).</summary>
[MutationType]
public static class TiepNhanMutations
{
    /// <summary>
    /// Thiếu trường ⇒ THIEU_THONG_TIN_TIEP_NHAN (message liệt kê mã trường, như truongConThieuDeTiepNhan);
    /// CCCD trùng NV đã nghỉ ⇒ tái tuyển (giữ mã NV cũ); phiếu đã đủ ⇒ PHIEU_NHU_CAU_DA_DU_SO_LUONG.
    /// </summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaTiepNhanDto> TiepNhanUngVienAsync(
        int hoSoTuyenDungId, int boPhanId, int chucDanhId, int? capBacId, int? quanLyTrucTiepId, DateOnly ngayVaoLam,
        LoaiHinhLamViec loaiHinhLamViec, NhomLaoDong nhomLaoDong, string rowVersionHoSo, string rowVersionPhieu,
        ITiepNhanService s, CancellationToken ct)
        => s.TiepNhanAsync(new TiepNhanUngVienLenh(hoSoTuyenDungId, boPhanId, chucDanhId, capBacId, quanLyTrucTiepId,
            ngayVaoLam, loaiHinhLamViec, nhomLaoDong, rowVersionHoSo, rowVersionPhieu), ct);

    /// <summary>QĐ tiếp nhận đã áp dụng ⇒ KHONG_THE_HUY_TIEP_NHAN.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HoSoTuyenDungDto> HuyTiepNhanUngVienAsync(
        int hoSoTuyenDungId, string lyDo, string rowVersion, IHuyTiepNhanService s, CancellationToken ct)
        => s.HuyAsync(new HuyTiepNhanUngVienLenh(hoSoTuyenDungId, lyDo, rowVersion), ct);
}

[MutationType]
public static class AnDanhMutations
{
    /// <summary>Theo yêu cầu ứng viên (BR-26) – chỉ hồ sơ đã "không tuyển"; không hoàn tác được.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HoSoTuyenDungDto> AnDanhHoSoTuyenDungAsync(
        int id, IAnDanhHoSoTuyenDungService s, CancellationToken ct)
        => s.AnDanhAsync(id, ct);
}
