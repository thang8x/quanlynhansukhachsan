using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Entities;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Kết quả tiếp nhận (04 §8, §14): NV tóm tắt + QĐ tiếp nhận nháp + gợi ý tài khoản.</summary>
[ObjectType<KetQuaTiepNhanDto>]
public static partial class KetQuaTiepNhanType
{
    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] KetQuaTiepNhanDto k, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(k.NhanVienId, ct);

    public static Task<QuyetDinhDto> GetQuyetDinhTiepNhanAsync(
        [Parent] KetQuaTiepNhanDto k, IQuyetDinhTruyVanService s, CancellationToken ct)
        => s.ChiTietAsync(k.QuyetDinhTiepNhanId, ct);

    /// <summary>HĐ nháp sinh khi tiếp nhận (3D); null khi người gọi không xem được HĐ (vẫn có <c>hopDongNhapId</c>).</summary>
    public static async Task<HotelHR.Application.Services.HopDongLaoDong.HopDongDto?> GetHopDongNhapAsync(
        [Parent] KetQuaTiepNhanDto k, IHopDongTheoIdDataLoader l, CancellationToken ct)
        => k.HopDongNhapId is int id ? await l.LoadAsync(id, ct) : null;
}

[ExtendObjectType<HoSoTuyenDungDto>]
public static class HoSoTuyenDungTiepNhanExtension
{
    /// <summary>Mã trường còn thiếu (DE_NGHI_DONG_Y, SO_CCCD, …) – FE hiện checklist trước khi bấm Tiếp nhận. Chỉ màn chi tiết.</summary>
    public static async Task<IReadOnlyList<string>> GetTruongConThieuDeTiepNhanAsync(
        [Parent] HoSoTuyenDungDto h, ITiepNhanService s, IHoSoTuyenDungTruyVanService truyVan, CancellationToken ct)
        => truyVan.XemDuocNhanViec ? await s.TruongConThieuAsync(h.Id, ct) : [];
}

[ObjectType<NguonTuyenDungNhanVienDto>]
public static partial class NguonTuyenDungNhanVienType
{
    public static Task<DanhMucDto> GetNguonUngTuyenAsync(
        [Parent] NguonTuyenDungNhanVienDto n, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(n.NguonUngTuyenId, ct);
}

[ExtendObjectType<NhanVien>]
public static class NhanVienNguonTuyenDungExtension
{
    /// <summary>Hồ sơ tuyển dụng gần nhất (null = tạo trực tiếp) – chỉ đọc (PRD §3.3).</summary>
    public static async Task<NguonTuyenDungNhanVienDto?> GetNguonTuyenDungAsync(
        [Parent] NhanVien nv, INguonTuyenDungTheoHoSoDataLoader l, CancellationToken ct)
        => nv.HoSoTuyenDungId is int id ? await l.LoadAsync(id, ct) : null;
}

[ObjectType<NguonTuyenDungThongKeDto>]
public static partial class NguonTuyenDungThongKeType
{
    public static Task<DanhMucDto> GetNguonUngTuyenAsync(
        [Parent] NguonTuyenDungThongKeDto n, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(n.NguonUngTuyenId, ct);
}
