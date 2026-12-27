using HotChocolate.Authorization;
using HotelHR.Application.Services.BangCongThang;
using HotelHR.Domain.Common;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Tổng hợp, xác nhận, chốt hợp nhất, mở khóa bảng công – đợt 5D (module-5/04 §6).</summary>
[MutationType]
public static class BangCongMutations
{
    /// <summary>E7006 khi kỳ không mở; TBP chỉ bộ phận mình. Trả trạng thái kỳ sau tổng hợp.</summary>
    [Authorize(Policy = DanhSachQuyen.BangCongXem)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<TrangThaiBangCongKyDto> TongHopBangCongAsync(int nam, int thang, int? boPhanId,
        IBangCongService s, IBangCongTruyVanService q, CancellationToken ct)
    {
        await s.TongHopAsync(nam, thang, boPhanId, ct);
        return await q.TrangThaiAsync(nam, thang, ct);
    }

    /// <summary>E7006, E8053. <c>rowVersion</c> nhận để tương thích hợp đồng (xác nhận lặp đã bị chặn bằng E8053).</summary>
    [Authorize(Policy = DanhSachQuyen.BangCongXacNhan)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<TrangThaiBoPhanBangCongDto> XacNhanBangCongBoPhanAsync(int nam, int thang, int boPhanId,
        string? ghiChu, string? rowVersion, IBangCongService s, IBangCongTruyVanService q, CancellationToken ct)
    {
        _ = rowVersion;
        await s.XacNhanAsync(nam, thang, boPhanId, ghiChu, ct);
        return (await q.TrangThaiAsync(nam, thang, ct)).BoPhan.First(b => b.BoPhan.Id == boPhanId);
    }

    /// <summary>E7006, E7021, E8050, E8051, E8054, E7026; còn cảnh báo và chưa xác nhận ⇒ Q8002 (`chiTiet` = mã W).</summary>
    [Authorize(Policy = DanhSachQuyen.BangCongChot)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<KetQuaChotBangCongDto> ChotBangCongAsync(int nam, int thang, string? lyDo, bool? xacNhanCanhBao,
        IChotKyService s, IBangCongTruyVanService q, CancellationToken ct)
    {
        var canhBao = await s.ChotAsync(nam, thang, lyDo, xacNhanCanhBao ?? false, ct);
        return new KetQuaChotBangCongDto(await q.TrangThaiAsync(nam, thang, ct), canhBao);
    }

    [Authorize(Policy = DanhSachQuyen.BangCongMoKhoa)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<TrangThaiBangCongKyDto> MoKhoaBangCongAsync(int nam, int thang, string lyDo,
        IChotKyService s, IBangCongTruyVanService q, CancellationToken ct)
    {
        await s.MoKhoaAsync(nam, thang, lyDo, ct);
        return await q.TrangThaiAsync(nam, thang, ct);
    }
}
