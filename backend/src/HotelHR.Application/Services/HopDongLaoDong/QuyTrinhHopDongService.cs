using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>
/// Trình – duyệt – trả lại – thu hồi – hủy HĐ (FR-HD-06…09, BR-38, BR-42 – analyze/quy-trinh-duyet API-HD-101…105).
/// Mọi lệnh: phạm vi, khóa lạc quan, máy trạng thái, một dòng lịch sử, một lần lưu.
/// Thu hồi / hủy vô hiệu mọi bản in trình ký của HĐ (3C – hoàn tất Q7).
/// </summary>
public interface IQuyTrinhHopDongService
{
    /// <summary>Nháp → chờ duyệt; kiểm lại toàn bộ BR như khi tạo.</summary>
    Task<HopDongDto> TrinhDuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default);

    /// <summary>Chờ duyệt → chờ ký; ghi người / thời điểm duyệt, không kiểm lại BR (V-DUYET-02).</summary>
    Task<HopDongDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default);

    Task<HopDongDto> TraLaiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);

    /// <summary>Chờ ký → nháp; xóa người / ngày duyệt trên HĐ, lịch sử vẫn giữ (V-DUYET-04).</summary>
    Task<HopDongDto> ThuHoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);

    /// <summary>Nháp / chờ duyệt / chờ ký / đã ký → đã hủy; HĐ lưu trữ ⇒ lỗi trạng thái (BR-42).</summary>
    Task<HopDongDto> HuyAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);
}

public sealed class QuyTrinhHopDongService(
    IAppDbContext db, IPhamViDuLieuService phamVi, ICurrentUser user, KiemTraHopDongCsdl kiemTra,
    LichSuHopDong lichSu, IHopDongTruyVanService truyVan, PhuLuc.HuyPhuLucHopDong huyPhuLuc, TimeProvider time)
    : IQuyTrinhHopDongService
{
    public async Task<HopDongDto> TrinhDuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default)
    {
        var (hd, truoc) = await ChuyenAsync(id, rowVersion, HanhDongHopDong.TrinhDuyet, DanhSachQuyen.HopDongQuanLy, ct);
        await kiemTra.KiemTraAsync(hd.NhanVienId, hd.Id, ThongTinHopDongLenh.Tu(hd), ct);
        hd.LyDoTraLai = null;
        return await LuuAsync(hd, HanhDongHopDong.TrinhDuyet, truoc, yKien, ct);
    }

    public async Task<HopDongDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default)
    {
        var (hd, truoc) = await ChuyenAsync(id, rowVersion, HanhDongHopDong.Duyet, DanhSachQuyen.HopDongDuyet, ct);
        hd.NguoiDuyetId = user.Id;
        hd.NgayDuyet = time.GetUtcNow().UtcDateTime;
        return await LuuAsync(hd, HanhDongHopDong.Duyet, truoc, yKien, ct);
    }

    public async Task<HopDongDto> TraLaiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default)
    {
        var ly = BatBuocLyDo(lyDo);
        var (hd, truoc) = await ChuyenAsync(id, rowVersion, HanhDongHopDong.TraLai, DanhSachQuyen.HopDongDuyet, ct);
        hd.LyDoTraLai = ly;
        return await LuuAsync(hd, HanhDongHopDong.TraLai, truoc, ly, ct);
    }

    public async Task<HopDongDto> ThuHoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default)
    {
        var ly = BatBuocLyDo(lyDo);
        var (hd, truoc) = await ChuyenAsync(id, rowVersion, HanhDongHopDong.ThuHoi, DanhSachQuyen.HopDongQuanLy, ct);
        hd.NguoiDuyetId = null;
        hd.NgayDuyet = null;
        await VoHieuBanInAsync(hd.Id, ct);
        return await LuuAsync(hd, HanhDongHopDong.ThuHoi, truoc, ly, ct);
    }

    public async Task<HopDongDto> HuyAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default)
    {
        var ly = BatBuocLyDo(lyDo);
        var (hd, truoc) = await ChuyenAsync(id, rowVersion, HanhDongHopDong.Huy, DanhSachQuyen.HopDongQuanLy, ct);
        hd.LyDoHuy = ly;
        await VoHieuBanInAsync(hd.Id, ct);
        await huyPhuLuc.TheoHopDongAsync(hd.Id, $"Hủy theo hợp đồng {hd.SoHopDong}", ct); // 02 §7
        return await LuuAsync(hd, HanhDongHopDong.Huy, truoc, ly, ct);
    }

    /// <summary>Tải HĐ (kèm phụ cấp cho kiểm tra BR), kiểm phạm vi + rowVersion, chuyển trạng thái theo máy.</summary>
    private async Task<(HopDong Hd, TrangThaiHopDong Truoc)> ChuyenAsync(
        int id, string rowVersion, HanhDongHopDong hanhDong, string quyen, CancellationToken ct)
    {
        var hd = await db.HopDong.Include(h => h.PhuCap).FirstOrDefaultAsync(h => h.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Hợp đồng không tồn tại.");
        await phamVi.DamBaoTrongPhamViAsync(hd.NhanVienId, quyen, ct);
        db.KiemTra(hd, rowVersion);
        var truoc = hd.TrangThai;
        hd.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, hanhDong);
        return (hd, truoc);
    }

    private async Task<HopDongDto> LuuAsync(
        HopDong hd, HanhDongHopDong hanhDong, TrangThaiHopDong truoc, string? yKien, CancellationToken ct)
    {
        lichSu.HopDong(hd, hanhDong, truoc, yKien);
        await db.LuuCoKiemTraAsync(ct);
        return await truyVan.ChiTietAsync(hd.Id, ct);
    }

    /// <summary>Bản in cũ không còn giá trị trình ký (02 §2) – vẫn tải lại được để đối chiếu.</summary>
    private async Task VoHieuBanInAsync(int hopDongId, CancellationToken ct)
    {
        foreach (var ls in await db.LichSuInVanBan.Where(l => l.HopDongId == hopDongId && l.ConHieuLuc).ToListAsync(ct))
            ls.ConHieuLuc = false;
    }

    private static string BatBuocLyDo(string? lyDo) =>
        string.IsNullOrWhiteSpace(lyDo)
            ? throw new LoiNghiepVuException(MaLoiHopDong.ThieuLyDo, "Vui lòng nhập lý do.")
            : KiemTra.TuyChon(lyDo, "lý do", LichSuHopDong.DoDaiYKien)!;
}
