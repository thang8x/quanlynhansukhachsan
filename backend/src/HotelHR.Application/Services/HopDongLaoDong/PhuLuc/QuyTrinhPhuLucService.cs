using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.PhuLuc;

/// <summary>
/// Trình – duyệt – trả lại – thu hồi – hủy phụ lục (API-PL-005), cùng khuôn HĐ 3B. Phụ lục sinh từ QĐ không thu hồi được.
/// Thu hồi / hủy vô hiệu mọi bản in của phụ lục.
/// </summary>
public interface IQuyTrinhPhuLucService
{
    Task<PhuLucDto> TrinhDuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default);
    Task<PhuLucDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default);
    Task<PhuLucDto> TraLaiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);
    Task<PhuLucDto> ThuHoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);
    Task<PhuLucDto> HuyAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);
}

public sealed class QuyTrinhPhuLucService(
    IAppDbContext db, IPhamViDuLieuService phamVi, ICurrentUser user, KiemTraPhuLuc kiemTra, LichSuHopDong lichSu,
    IPhuLucTruyVanService truyVan, TimeProvider time) : IQuyTrinhPhuLucService
{
    public async Task<PhuLucDto> TrinhDuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default)
    {
        var (pl, truoc) = await ChuyenAsync(id, rowVersion, HanhDongHopDong.TrinhDuyet, DanhSachQuyen.HopDongQuanLy, ct);
        await kiemTra.KiemTraAsync(pl.HopDong, pl.Id, LenhTu(pl), ct);
        pl.LyDoTraLai = null;
        return await LuuAsync(pl, HanhDongHopDong.TrinhDuyet, truoc, yKien, ct);
    }

    public async Task<PhuLucDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default)
    {
        var (pl, truoc) = await ChuyenAsync(id, rowVersion, HanhDongHopDong.Duyet, DanhSachQuyen.HopDongDuyet, ct);
        pl.NguoiDuyetId = user.Id;
        pl.NgayDuyet = time.GetUtcNow().UtcDateTime;
        return await LuuAsync(pl, HanhDongHopDong.Duyet, truoc, yKien, ct);
    }

    public async Task<PhuLucDto> TraLaiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default)
    {
        var ly = BatBuocLyDo(lyDo);
        var (pl, truoc) = await ChuyenAsync(id, rowVersion, HanhDongHopDong.TraLai, DanhSachQuyen.HopDongDuyet, ct);
        pl.LyDoTraLai = ly;
        return await LuuAsync(pl, HanhDongHopDong.TraLai, truoc, ly, ct);
    }

    public async Task<PhuLucDto> ThuHoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default)
    {
        var ly = BatBuocLyDo(lyDo);
        var (pl, truoc) = await ChuyenAsync(id, rowVersion, HanhDongHopDong.ThuHoi, DanhSachQuyen.HopDongQuanLy, ct);
        if (pl.NguonTao == NguonTaoHopDong.QuyetDinh)
            throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai,
                "Phụ lục sinh từ quyết định không thu hồi được – hủy quyết định nếu cần.");
        pl.NguoiDuyetId = null;
        pl.NgayDuyet = null;
        await HuyPhuLucHopDong.VoHieuBanInAsync(db, [pl.Id], ct);
        return await LuuAsync(pl, HanhDongHopDong.ThuHoi, truoc, ly, ct);
    }

    public async Task<PhuLucDto> HuyAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default)
    {
        var ly = BatBuocLyDo(lyDo);
        var (pl, truoc) = await ChuyenAsync(id, rowVersion, HanhDongHopDong.Huy, DanhSachQuyen.HopDongQuanLy, ct);
        pl.LyDoHuy = ly;
        await HuyPhuLucHopDong.VoHieuBanInAsync(db, [pl.Id], ct);
        return await LuuAsync(pl, HanhDongHopDong.Huy, truoc, ly, ct);
    }

    public static PhuLucLenh LenhTu(PhuLucHopDong pl) => new(
        pl.NgayKy, pl.NgayHieuLuc, pl.LuongCoBanMoi, pl.LuongHieuQuaMoi, pl.LuongDongBaoHiemMoi,
        [.. pl.PhuCapDeXuat.Select(p => new PhuCapLenh(p.LoaiPhuCapId, p.SoTienMoi, p.TyLeMoi))], pl.NoiDung, pl.ChucDanhMoiId);

    private async Task<(PhuLucHopDong Pl, TrangThaiHopDong Truoc)> ChuyenAsync(
        int id, string rowVersion, HanhDongHopDong hanhDong, string quyen, CancellationToken ct)
    {
        var pl = await db.PhuLucHopDong.Include(p => p.HopDong).Include(p => p.PhuCapDeXuat)
            .FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Phụ lục không tồn tại.");
        await phamVi.DamBaoTrongPhamViAsync(pl.HopDong.NhanVienId, quyen, ct);
        db.KiemTra(pl, rowVersion);
        var truoc = pl.TrangThai;
        if (MayTrangThaiHopDong.LaLuuTru(truoc))
            throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai,
                "Thao tác không thực hiện được ở trạng thái hiện tại.");
        pl.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, hanhDong);
        return (pl, truoc);
    }

    private async Task<PhuLucDto> LuuAsync(
        PhuLucHopDong pl, HanhDongHopDong hanhDong, TrangThaiHopDong truoc, string? yKien, CancellationToken ct)
    {
        lichSu.PhuLuc(pl, hanhDong, truoc, yKien);
        await db.LuuCoKiemTraAsync(ct);
        return await truyVan.ChiTietAsync(pl.Id, ct);
    }

    private static string BatBuocLyDo(string? lyDo) =>
        string.IsNullOrWhiteSpace(lyDo)
            ? throw new LoiNghiepVuException(MaLoiHopDong.ThieuLyDo, "Vui lòng nhập lý do.")
            : KiemTra.TuyChon(lyDo, "lý do", LichSuHopDong.DoDaiYKien)!;
}

/// <summary>
/// Hệ thống hủy phụ lục chưa hiệu lực (Nháp…Đã ký) khi hủy / chấm dứt HĐ cha hoặc hủy QĐ sinh phụ lục (02 §7).
/// Không lưu – người gọi lưu trong cùng giao dịch.
/// </summary>
public sealed class HuyPhuLucHopDong(IAppDbContext db, LichSuHopDong lichSu)
{
    private static readonly TrangThaiHopDong[] ChuaHieuLuc =
        [TrangThaiHopDong.Nhap, TrangThaiHopDong.ChoDuyet, TrangThaiHopDong.ChoKy, TrangThaiHopDong.DaKy];

    public Task<int> TheoHopDongAsync(int hopDongId, string lyDo, CancellationToken ct) =>
        HuyAsync(db.PhuLucHopDong.Where(p => p.HopDongId == hopDongId), lyDo, ct);

    public Task<int> TheoQuyetDinhAsync(int quyetDinhId, string lyDo, CancellationToken ct) =>
        HuyAsync(db.PhuLucHopDong.Where(p => p.QuyetDinhId == quyetDinhId), lyDo, ct);

    private async Task<int> HuyAsync(IQueryable<PhuLucHopDong> q, string lyDo, CancellationToken ct)
    {
        var ds = await q.Where(p => ChuaHieuLuc.Contains(p.TrangThai)).ToListAsync(ct);
        foreach (var pl in ds)
        {
            var truoc = pl.TrangThai;
            pl.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, HanhDongHopDong.Huy);
            pl.LyDoHuy = lyDo;
            lichSu.PhuLuc(pl, HanhDongHopDong.Huy, truoc, lyDo);
        }
        await VoHieuBanInAsync(db, [.. ds.Select(p => p.Id)], ct);
        return ds.Count;
    }

    public static async Task VoHieuBanInAsync(IAppDbContext db, IReadOnlyCollection<int> dsPhuLucId, CancellationToken ct)
    {
        if (dsPhuLucId.Count == 0) return;
        foreach (var ls in await db.LichSuInVanBan
                     .Where(l => l.PhuLucHopDongId != null && dsPhuLucId.Contains(l.PhuLucHopDongId.Value) && l.ConHieuLuc)
                     .ToListAsync(ct))
            ls.ConHieuLuc = false;
    }
}
