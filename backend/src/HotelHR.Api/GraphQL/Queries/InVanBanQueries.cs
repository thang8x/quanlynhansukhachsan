using HotChocolate.Authorization;
using HotelHR.Application.Services.HopDongLaoDong.InVanBan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Queries;

/// <summary>Mẫu văn bản & in trình ký – đợt 3C (module-3/04 §2; analyze/mau-van-ban, in-trinh-ky).</summary>
[QueryType]
public static class InVanBanQueries
{
    /// <summary>HOP_DONG.QUAN_LY hoặc MAU_VAN_BAN.QUAN_LY (kiểm trong service). loaiHopDong ⇒ gồm cả mẫu áp mọi loại.</summary>
    [Authorize]
    public static Task<IReadOnlyList<MauVanBanDto>> GetDanhSachMauVanBanAsync(
        LoaiVanBan? loaiVanBan, LoaiHopDong? loaiHopDong, bool? dangHoatDong, IMauVanBanService s, CancellationToken ct)
        => s.DanhSachAsync(loaiVanBan, loaiHopDong, dangHoatDong, ct);

    [Authorize(Policy = DanhSachQuyen.MauVanBanQuanLy)]
    public static Task<ChiTietMauVanBanDto> GetChiTietMauVanBanAsync(int id, IMauVanBanService s, CancellationToken ct)
        => s.ChiTietAsync(id, ct);

    /// <summary>Danh mục trường trộn trong code (06 B3C.1) – ô sao chép trên trang mẫu.</summary>
    [Authorize]
    public static IReadOnlyList<TruongTronDto> GetTruongTronMauVanBan(LoaiVanBan loaiVanBan)
        => DanhMucTruongTron.Theo(loaiVanBan);

    /// <summary>Chuẩn bị trang in (API-IN-301): mẫu khả dụng, mặc định, trường thiếu dữ liệu.</summary>
    [Authorize(Policy = DanhSachQuyen.HopDongQuanLy)]
    public static Task<ThongTinInDto> GetThongTinInAsync(
        int hopDongId, int? mauVanBanId, int? nguoiKyDaiDienId, IInVanBanService s, CancellationToken ct)
        => s.ThongTinInAsync(hopDongId, mauVanBanId, nguoiKyDaiDienId, ct);
}
