using System.Security.Cryptography;
using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Common.VanBan;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

/// <summary>
/// In trình ký HĐ (FR-IN-01…04, D5–D7 – analyze/in-trinh-ky API-IN-301, 302, 304). In không đổi trạng thái HĐ;
/// mỗi lần in lưu tệp + ảnh chụp dữ liệu, chân trang "số HĐ · Lần in n · Mã …".
/// </summary>
public interface IInVanBanService
{
    Task<ThongTinInDto> ThongTinInAsync(int hopDongId, int? mauVanBanId, int? nguoiKyDaiDienId, CancellationToken ct = default);
    Task<KetQuaInVanBanDto> InTrinhKyAsync(InTrinhKyLenh lenh, CancellationToken ct = default);
    /// <summary>DataLoader <c>HopDong.lichSuIn</c> – lần in mới nhất trước.</summary>
    Task<ILookup<int, LichSuInVanBanDto>> LichSuInTheoHopDongAsync(IReadOnlyCollection<int> dsHopDongId, CancellationToken ct = default);
}

public sealed class InVanBanService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, INguoiKyDaiDienService nguoiKy,
    DuLieuTronHopDong duLieu, ITronVanBan tron, IBoChuyenPdf pdf, ILuuTruTep luuTru, KhoTepXuat kho,
    LichSuHopDong lichSu, TimeProvider time) : IInVanBanService
{
    public const string MaLoaiTep = "van-ban-in";
    private const string BangChuMa = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // bỏ 0/O/1/I dễ nhầm
    private const string KieuDocx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<ThongTinInDto> ThongTinInAsync(
        int hopDongId, int? mauVanBanId, int? nguoiKyDaiDienId, CancellationToken ct = default)
    {
        var hd = await HopDongChoKyAsync(hopDongId, false, ct);
        var dsMau = await db.MauVanBan.AsNoTracking()
            .Where(m => m.DangHoatDong && m.LoaiVanBan == LoaiVanBan.HopDong && (m.LoaiHopDong == null || m.LoaiHopDong == hd.Loai))
            .Select(m => m.Id).ToListAsync(ct);
        var mau = (await new MauVanBanServiceDoc(db).TheoIdAsync(dsMau, ct))
            .OrderByDescending(m => m.LoaiHopDong == hd.Loai).ThenByDescending(m => m.LaMacDinh).ThenBy(m => m.Ten).ToList();
        var mauId = mauVanBanId is int chon && mau.Any(m => m.Id == chon) ? chon : mau.FirstOrDefault()?.Id;

        var dsKy = await nguoiKy.DanhSachAsync(hd.NgayKy, ct);
        var kyId = nguoiKyDaiDienId is int k && dsKy.Any(x => x.Id == k) ? k
            : dsKy.FirstOrDefault(x => x.LaMacDinh)?.Id ?? dsKy.FirstOrDefault()?.Id;

        IReadOnlyList<string> thieu = [];
        if (mauId is int mId && kyId is int nkId)
        {
            var pb = await PhienBanHienTaiAsync(mId, ct);
            var tron = await duLieu.DungAsync(hd.Id, nkId, new ThongTinLanIn(time.HomNay(), null, null), ct);
            thieu = TruongThieu(pb, tron);
        }
        return new ThongTinInDto(hd.Id, mau, mauId, kyId, thieu, pdf.CoCauHinh,
            mau.Count == 0 ? [MaCanhBaoHopDong.ChuaCoMau] : []);
    }

    public async Task<KetQuaInVanBanDto> InTrinhKyAsync(InTrinhKyLenh lenh, CancellationToken ct = default)
    {
        var hd = await HopDongChoKyAsync(lenh.HopDongId, true, ct);
        var mau = await db.MauVanBan.AsNoTracking().FirstOrDefaultAsync(m => m.Id == lenh.MauVanBanId, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Mẫu văn bản không tồn tại.");
        if (!mau.DangHoatDong || mau.LoaiVanBan != LoaiVanBan.HopDong || (mau.LoaiHopDong is { } l && l != hd.Loai))
            throw new LoiNghiepVuException(MaLoiHopDong.MauKhongPhuHopLoai, "Mẫu không dùng được cho loại hợp đồng này.");
        await nguoiKy.KiemTraConHieuLucAsync(lenh.NguoiKyDaiDienId, hd.NgayKy, ct);

        var pb = await PhienBanHienTaiAsync(mau.Id, ct);
        var lanIn = (await db.LichSuInVanBan.Where(x => x.HopDongId == hd.Id).MaxAsync(x => (int?)x.LanIn, ct) ?? 0) + 1;
        var ma = await SinhMaAsync(ct);
        var tronLieu = await duLieu.DungAsync(hd.Id, lenh.NguoiKyDaiDienId, new ThongTinLanIn(time.HomNay(), lanIn, ma), ct);
        var thieu = TruongThieu(pb, tronLieu);
        if (thieu.Count > 0)
            throw new LoiNghiepVuException(MaLoiHopDong.ThieuDuLieuIn, "Thiếu dữ liệu bắt buộc để in.", thieu);

        await using var tepMau = await luuTru.MoDocAsync(pb.DuongDan, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.MauKhongDocDuoc, "Không đọc được tệp mẫu.");
        using var bo = new MemoryStream();
        await tepMau.CopyToAsync(bo, ct);
        var noiDung = tron.Tron(bo.ToArray(), tronLieu, $"{hd.SoHopDong} · Lần in {lanIn} · Mã {ma}");

        var canhBao = new List<string>();
        var dinhDang = DinhDangIn.Docx;
        if (lenh.DinhDang == DinhDangIn.Pdf)
        {
            if (await pdf.ChuyenAsync(noiDung, ct) is { } banPdf)
            {
                noiDung = banPdf;
                dinhDang = DinhDangIn.Pdf;
            }
            else canhBao.Add(MaCanhBaoHopDong.KhongChuyenDuocPdf);
        }

        var ten = ChuoiTiengViet.BoDau(hd.NhanVien.HoTen).Replace(" ", "", StringComparison.Ordinal);
        var tenFile = $"{hd.SoHopDong}_{ten}_lan{lanIn}.{(dinhDang == DinhDangIn.Pdf ? "pdf" : "docx")}";
        var duongDan = await luuTru.LuuAsync(MaLoaiTep, tenFile, new MemoryStream(noiDung), ct);
        var ls = new LichSuInVanBan
        {
            HopDongId = hd.Id, MauVanBanPhienBanId = pb.Id, NguoiKyDaiDienId = lenh.NguoiKyDaiDienId, LanIn = lanIn,
            MaTraCuu = ma, DinhDang = dinhDang, TenFile = tenFile, DuongDan = duongDan, KichThuoc = noiDung.LongLength,
            BamSha256 = PhanTichMauVanBan.Bam(noiDung), ConHieuLuc = true,
            DuLieuTron = JsonSerializer.Serialize(new { truong = tronLieu.Truong, vongLap = tronLieu.VongLap }, Json),
        };
        try
        {
            db.LichSuInVanBan.Add(ls);
            lichSu.HopDong(hd, HanhDongHopDong.InTrinhKy, hd.TrangThai, $"Lần in {lanIn} – mã {ma}");
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            // Hai người in cùng lúc ⇒ trùng (HĐ, lần in): báo tải lại, bấm in lần nữa.
            await luuTru.XoaAsync(duongDan, CancellationToken.None);
            throw new LoiNghiepVuException(DongThoi.MaLoi, "Hợp đồng vừa được in bởi người khác. Vui lòng thử lại.");
        }
        catch
        {
            await luuTru.XoaAsync(duongDan, CancellationToken.None);
            throw;
        }

        var tai = kho.Luu(user.Id ?? 0, tenFile, dinhDang == DinhDangIn.Pdf ? "application/pdf" : KieuDocx, noiDung);
        var dto = (await LichSuInTheoHopDongAsync([hd.Id], ct))[hd.Id].First(x => x.Id == ls.Id);
        return new KetQuaInVanBanDto(dto, tai.DuongDanTai, tenFile, canhBao);
    }

    public async Task<ILookup<int, LichSuInVanBanDto>> LichSuInTheoHopDongAsync(
        IReadOnlyCollection<int> dsHopDongId, CancellationToken ct = default) =>
        (await db.LichSuInVanBan.AsNoTracking()
            .Where(l => l.HopDongId != null && dsHopDongId.Contains(l.HopDongId.Value))
            .OrderByDescending(l => l.LanIn)
            .Select(l => new LichSuInVanBanDto(l.Id, l.HopDongId, l.LanIn, l.MaTraCuu, l.DinhDang, l.TenFile, l.KichThuoc,
                l.ConHieuLuc, l.HopDong!.LichSuInDaKyId == l.Id, l.MauVanBanPhienBan.MauVanBan.Ten,
                l.MauVanBanPhienBan.PhienBan, l.NguoiKyDaiDien.HoTen, l.NguoiKyDaiDien.ChucVu, l.NgayTao, l.NguoiTao,
                "/tep/" + MaLoaiTep + "/" + l.Id))
            .ToListAsync(ct))
        .ToLookup(x => x.HopDongId!.Value);

    /// <summary>HĐ trong phạm vi quản lý; nháp / chờ duyệt ⇒ E6012; khác chờ ký ⇒ lỗi trạng thái.</summary>
    private async Task<HopDong> HopDongChoKyAsync(int id, bool theoDoi, CancellationToken ct)
    {
        var q = db.HopDong.Include(h => h.NhanVien).AsQueryable();
        var hd = await (theoDoi ? q : q.AsNoTracking()).FirstOrDefaultAsync(h => h.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Hợp đồng không tồn tại.");
        await phamVi.DamBaoTrongPhamViAsync(hd.NhanVienId, DanhSachQuyen.HopDongQuanLy, ct);
        if (hd.TrangThai is TrangThaiHopDong.Nhap or TrangThaiHopDong.ChoDuyet)
            throw new LoiNghiepVuException(MaLoiHopDong.HopDongChuaDuyet, "Hợp đồng chưa được duyệt – chưa in trình ký được.");
        if (hd.TrangThai != TrangThaiHopDong.ChoKy)
            throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai,
                "Hợp đồng đã ký – chỉ tải lại được bản in đã lưu.");
        return hd;
    }

    private async Task<MauVanBanPhienBan> PhienBanHienTaiAsync(int mauId, CancellationToken ct) =>
        await db.MauVanBanPhienBan.AsNoTracking()
            .Where(p => p.MauVanBanId == mauId).OrderByDescending(p => p.PhienBan).FirstOrDefaultAsync(ct)
        ?? throw new LoiNghiepVuException(MaLoiHopDong.MauKhongDocDuoc, "Mẫu chưa có tệp.");

    private static IReadOnlyList<string> TruongThieu(MauVanBanPhienBan pb, DuLieuTron tron) =>
        [.. PhanTichMauVanBan.TruongBatBuoc(LoaiVanBan.HopDong, DanhSachTruongMau.Doc(pb.DanhSachTruong))
            .Where(ma => !tron.Truong.TryGetValue(ma, out var v) || string.IsNullOrWhiteSpace(v))];

    private async Task<string> SinhMaAsync(CancellationToken ct)
    {
        while (true)
        {
            var ma = RandomNumberGenerator.GetString(BangChuMa, 8);
            if (!await db.LichSuInVanBan.AnyAsync(x => x.MaTraCuu == ma, ct)) return ma;
        }
    }
}

/// <summary>Đọc DTO mẫu theo danh sách Id (dùng chung với trang in, không kiểm quyền quản lý mẫu).</summary>
internal sealed class MauVanBanServiceDoc(IAppDbContext db)
{
    public async Task<IReadOnlyList<MauVanBanDto>> TheoIdAsync(IReadOnlyCollection<int> dsId, CancellationToken ct) =>
        await db.MauVanBan.AsNoTracking().Where(m => dsId.Contains(m.Id))
            .Select(x => new MauVanBanDto(x.Id, x.Ten, x.LoaiVanBan, x.LoaiHopDong, x.LaMacDinh, x.DangHoatDong,
                x.PhienBanHienTai, x.GhiChu, db.LichSuInVanBan.Count(l => l.MauVanBanPhienBan.MauVanBanId == x.Id),
                x.NgayTao, Convert.ToBase64String(x.RowVersion)))
            .ToListAsync(ct);
}
