using HotChocolate.Authorization;
using HotelHR.Application.Services.HopDongLaoDong;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Mẫu văn bản, in trình ký, xác nhận đã ký, kích hoạt – đợt 3C (module-3/04 §3–§5).</summary>
[MutationType]
public static class InVanBanMutations
{
    // ── Mẫu văn bản (FR-MAU-01…07) ──
    [Authorize(Policy = DanhSachQuyen.MauVanBanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<KetQuaLuuMauVanBanDto> TaiLenMauVanBanAsync(
        string ten, LoaiVanBan loaiVanBan, LoaiHopDong? loaiHopDong, bool laMacDinh, string? ghiChu, IFile tep,
        IMauVanBanService s, CancellationToken ct)
    {
        await using var noiDung = tep.OpenReadStream();
        return await s.TaiLenAsync(new ThongTinMauVanBanLenh(ten, loaiVanBan, loaiHopDong, laMacDinh, ghiChu),
            new TepTaiLen(tep.Name, tep.Length ?? noiDung.Length, noiDung), ct);
    }

    [Authorize(Policy = DanhSachQuyen.MauVanBanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<KetQuaLuuMauVanBanDto> TaiLenPhienBanMauVanBanAsync(
        int mauVanBanId, string rowVersion, IFile tep, string? ghiChuThayDoi, IMauVanBanService s, CancellationToken ct)
    {
        await using var noiDung = tep.OpenReadStream();
        return await s.TaiLenPhienBanAsync(mauVanBanId, rowVersion,
            new TepTaiLen(tep.Name, tep.Length ?? noiDung.Length, noiDung), ghiChuThayDoi, ct);
    }

    [Authorize(Policy = DanhSachQuyen.MauVanBanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<MauVanBanDto> CapNhatMauVanBanAsync(
        int id, string rowVersion, string ten, LoaiHopDong? loaiHopDong, string? ghiChu, IMauVanBanService s,
        CancellationToken ct)
        => s.CapNhatAsync(id, rowVersion, ten, loaiHopDong, ghiChu, ct);

    [Authorize(Policy = DanhSachQuyen.MauVanBanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<MauVanBanDto> DatMauVanBanMacDinhAsync(
        int id, string rowVersion, IMauVanBanService s, CancellationToken ct)
        => s.DatMacDinhAsync(id, rowVersion, ct);

    [Authorize(Policy = DanhSachQuyen.MauVanBanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<MauVanBanDto> DoiTrangThaiMauVanBanAsync(
        int id, string rowVersion, bool dangHoatDong, IMauVanBanService s, CancellationToken ct)
        => s.DoiTrangThaiAsync(id, rowVersion, dangHoatDong, ct);

    /// <summary>Xóa mềm mẫu chưa từng in – trả Id.</summary>
    [Authorize(Policy = DanhSachQuyen.MauVanBanQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<int> XoaMauVanBanAsync(int id, string rowVersion, IMauVanBanService s, CancellationToken ct)
        => s.XoaAsync(id, rowVersion, ct);

    // ── In trình ký (FR-IN-01…04) ──
    /// <summary>Trả link tải một lần <c>duongDanTai</c>; lỗi THIEU_DU_LIEU_IN kèm <c>chiTiet</c> = mã trường thiếu.</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaInVanBanDto> InTrinhKyHopDongAsync(
        int hopDongId, int mauVanBanId, int nguoiKyDaiDienId, DinhDangIn dinhDang, IInVanBanService s, CancellationToken ct)
        => s.InTrinhKyAsync(new InTrinhKyLenh(hopDongId, mauVanBanId, nguoiKyDaiDienId, dinhDang), ct);

    // ── Xác nhận đã ký, kích hoạt (FR-IN-05, FR-HD-11) – bản cơ bản chưa nhận scan ──
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<KetQuaXacNhanKyDto> XacNhanDaKyHopDongAsync(
        int id, string rowVersion, DateOnly ngayKyThucTe, int? lichSuInId, IKyHopDongService s, CancellationToken ct)
        => s.XacNhanDaKyAsync(id, rowVersion, ngayKyThucTe, lichSuInId, ct);

    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HopDongDto> KichHoatHopDongAsync(int id, string rowVersion, IKyHopDongService s, CancellationToken ct)
        => s.KichHoatAsync(id, rowVersion, ct);
}
