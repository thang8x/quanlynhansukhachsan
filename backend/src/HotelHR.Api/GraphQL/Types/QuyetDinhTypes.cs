using HotelHR.Api.GraphQL.DataLoaders;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Application.Services.QuyetDinh;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Types;

/// <summary>Quyết định nhân sự (04 §7): quan hệ nạp theo lô; hành động theo trạng thái + quyền (D10).</summary>
[ObjectType<QuyetDinhDto>]
public static partial class QuyetDinhType
{
    static partial void Configure(IObjectTypeDescriptor<QuyetDinhDto> descriptor)
    {
        descriptor.Ignore(x => x.RowVersionGoc);
        descriptor.Ignore(x => x.LuongCoBanMoi);
        descriptor.Ignore(x => x.LuongHieuQuaMoi);
        descriptor.Ignore(x => x.LuongDongBaoHiemMoi);
        descriptor.Ignore(x => x.PhuLucHopDongId);
    }

    public static string GetRowVersion([Parent] QuyetDinhDto qd) => DongThoi.MaHoa(qd.RowVersionGoc);

    /// <summary>3D: ẩn lương / phụ cấp QĐ khi người xem không có <c>HOP_DONG.XEM_LUONG</c> với NV (trừ chính NV).</summary>
    public static async Task<bool> GetAnLuongAsync(
        [Parent] QuyetDinhDto qd, ICurrentUser user, IPhamViDuLieuService phamVi, CancellationToken ct)
        => user.NhanVienId != qd.NhanVienId
           && !await phamVi.CoTrongPhamViAsync(qd.NhanVienId, DanhSachQuyen.HopDongXemLuong, ct);

    public static async Task<decimal?> GetLuongCoBanMoiAsync(
        [Parent] QuyetDinhDto qd, ICurrentUser user, IPhamViDuLieuService phamVi, CancellationToken ct)
        => await GetAnLuongAsync(qd, user, phamVi, ct) ? null : qd.LuongCoBanMoi;

    public static async Task<decimal?> GetLuongHieuQuaMoiAsync(
        [Parent] QuyetDinhDto qd, ICurrentUser user, IPhamViDuLieuService phamVi, CancellationToken ct)
        => await GetAnLuongAsync(qd, user, phamVi, ct) ? null : qd.LuongHieuQuaMoi;

    public static async Task<decimal?> GetLuongDongBaoHiemMoiAsync(
        [Parent] QuyetDinhDto qd, ICurrentUser user, IPhamViDuLieuService phamVi, CancellationToken ct)
        => await GetAnLuongAsync(qd, user, phamVi, ct) ? null : qd.LuongDongBaoHiemMoi;

    public static async Task<IReadOnlyList<HotelHR.Application.Services.HopDongLaoDong.PhuLuc.PhuCapDeXuatDto>> GetPhuCapAsync(
        [Parent] QuyetDinhDto qd, ICurrentUser user, IPhamViDuLieuService phamVi, IPhuCapTheoQuyetDinhDataLoader l,
        CancellationToken ct)
        => await GetAnLuongAsync(qd, user, phamVi, ct) ? [] : await l.LoadAsync(qd.Id, ct) ?? [];

    /// <summary>Phụ lục sinh khi ký QĐ (3D); null khi chưa có hoặc ngoài phạm vi xem HĐ.</summary>
    public static async Task<HotelHR.Application.Services.HopDongLaoDong.PhuLuc.PhuLucDto?> GetPhuLucHopDongAsync(
        [Parent] QuyetDinhDto qd, IPhuLucTheoIdDataLoader l, CancellationToken ct)
        => qd.PhuLucHopDongId is int id ? await l.LoadAsync(id, ct) : null;

    public static string? GetBanScanUrl([Parent] QuyetDinhDto qd) =>
        qd.CoBanScan ? DuongDanTep.Tep(NguonTepQuyetDinh.MaLoai, qd.Id) : null;

    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] QuyetDinhDto qd, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(qd.NhanVienId, ct);

    public static async Task<BoPhanDto?> GetBoPhanMoiAsync(
        [Parent] QuyetDinhDto qd, IBoPhanTheoIdDataLoader l, CancellationToken ct)
        => qd.BoPhanMoiId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<BoPhanDto?> GetBoPhanChucVuAsync(
        [Parent] QuyetDinhDto qd, IBoPhanTheoIdDataLoader l, CancellationToken ct)
        => qd.BoPhanChucVuId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<ChucDanhDto?> GetChucDanhMoiAsync(
        [Parent] QuyetDinhDto qd, IChucDanhTheoIdDataLoader l, CancellationToken ct)
        => qd.ChucDanhMoiId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<CapBacDto?> GetCapBacMoiAsync(
        [Parent] QuyetDinhDto qd, ICapBacTheoIdDataLoader l, CancellationToken ct)
        => qd.CapBacMoiId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<ChucVuDto?> GetChucVuAsync(
        [Parent] QuyetDinhDto qd, IChucVuTheoIdDataLoader l, CancellationToken ct)
        => qd.ChucVuId is int id ? await l.LoadAsync(id, ct) : null;

    public static async Task<DanhMucDto?> GetLyDoNghiViecAsync(
        [Parent] QuyetDinhDto qd, IDanhMucTheoIdDataLoader l, CancellationToken ct)
        => qd.LyDoNghiViecId is int id ? await l.LoadAsync(id, ct) : null;

    public static IReadOnlyList<HanhDongQuyetDinh> GetHanhDongDuocPhep(
        [Parent] QuyetDinhDto qd, IQuyetDinhTruyVanService s)
        => s.HanhDongDuocPhep(qd);

    /// <summary>Công tác trước QĐ (tiếp nhận / điều chuyển / thôi việc) – chỉ dùng ở màn chi tiết (không nạp theo lô).</summary>
    public static Task<GiaTriCongTacDto?> GetGiaTriCuAsync(
        [Parent] QuyetDinhDto qd, IQuyetDinhTruyVanService s, CancellationToken ct)
        => s.GiaTriCuAsync(qd, ct);

    /// <summary>Bổ nhiệm đã áp dụng ⇒ gợi ý gán vai trò cho tài khoản NV (02 §7.2) – chỉ dùng ở màn chi tiết.</summary>
    public static Task<GoiYGanVaiTroDto?> GetGoiYGanVaiTroAsync(
        [Parent] QuyetDinhDto qd, IGoiYVaiTroService s, CancellationToken ct)
        => s.GoiYAsync(qd, ct);
}

[ObjectType<BoNhiemChucVuDto>]
public static partial class BoNhiemChucVuType
{
    public static Task<NhanVienTomTatDto> GetNhanVienAsync(
        [Parent] BoNhiemChucVuDto nk, INhanVienTomTatTheoIdDataLoader l, CancellationToken ct)
        => l.LoadRequiredAsync(nk.NhanVienId, ct);
}
