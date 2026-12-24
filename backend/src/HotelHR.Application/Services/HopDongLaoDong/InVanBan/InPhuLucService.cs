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

public sealed record InTrinhKyPhuLucLenh(int PhuLucId, int MauVanBanId, int NguoiKyDaiDienId, DinhDangIn DinhDang);

/// <summary>
/// In trình ký phụ lục (API-PL-006) – cùng quy tắc HĐ 3C: chỉ khi chờ ký, mẫu loại phụ lục, chân trang
/// "số phụ lục · Lần in n · Mã …", lưu tệp + ảnh chụp dữ liệu; lần in đánh số theo phụ lục.
/// </summary>
public interface IInPhuLucService
{
    Task<ThongTinInDto> ThongTinInAsync(int phuLucId, int? mauVanBanId, int? nguoiKyDaiDienId, CancellationToken ct = default);
    Task<KetQuaInVanBanDto> InTrinhKyAsync(InTrinhKyPhuLucLenh lenh, CancellationToken ct = default);
    Task<ILookup<int, LichSuInVanBanDto>> LichSuInTheoPhuLucAsync(IReadOnlyCollection<int> dsPhuLucId, CancellationToken ct = default);
}

public sealed class InPhuLucService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, INguoiKyDaiDienService nguoiKy,
    DuLieuTronPhuLuc duLieu, ITronVanBan tron, IBoChuyenPdf pdf, ILuuTruTep luuTru, KhoTepXuat kho,
    LichSuHopDong lichSu, TimeProvider time) : IInPhuLucService
{
    private const string BangChuMa = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const string KieuDocx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<ThongTinInDto> ThongTinInAsync(
        int phuLucId, int? mauVanBanId, int? nguoiKyDaiDienId, CancellationToken ct = default)
    {
        var pl = await PhuLucChoKyAsync(phuLucId, false, ct);
        var dsId = await db.MauVanBan.AsNoTracking().Where(m => m.DangHoatDong && m.LoaiVanBan == LoaiVanBan.PhuLuc)
            .Select(m => m.Id).ToListAsync(ct);
        var mau = (await new MauVanBanServiceDoc(db).TheoIdAsync(dsId, ct))
            .OrderByDescending(m => m.LaMacDinh).ThenBy(m => m.Ten).ToList();
        var mauId = mauVanBanId is int chon && mau.Any(m => m.Id == chon) ? chon : mau.FirstOrDefault()?.Id;
        var dsKy = await nguoiKy.DanhSachAsync(pl.NgayKy, ct);
        var kyId = nguoiKyDaiDienId is int k && dsKy.Any(x => x.Id == k) ? k
            : dsKy.FirstOrDefault(x => x.LaMacDinh)?.Id ?? dsKy.FirstOrDefault()?.Id;

        IReadOnlyList<string> thieu = [];
        if (mauId is int mId && kyId is int nkId)
            thieu = TruongThieu(await PhienBanHienTaiAsync(mId, ct),
                await duLieu.DungAsync(pl.Id, nkId, new ThongTinLanIn(time.HomNay(), null, null), ct));
        return new ThongTinInDto(pl.HopDongId, mau, mauId, kyId, thieu, pdf.CoCauHinh,
            mau.Count == 0 ? [MaCanhBaoHopDong.ChuaCoMau] : []);
    }

    public async Task<KetQuaInVanBanDto> InTrinhKyAsync(InTrinhKyPhuLucLenh lenh, CancellationToken ct = default)
    {
        var pl = await PhuLucChoKyAsync(lenh.PhuLucId, true, ct);
        var mau = await db.MauVanBan.AsNoTracking().FirstOrDefaultAsync(m => m.Id == lenh.MauVanBanId, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Mẫu văn bản không tồn tại.");
        if (!mau.DangHoatDong || mau.LoaiVanBan != LoaiVanBan.PhuLuc)
            throw new LoiNghiepVuException(MaLoiHopDong.MauKhongPhuHopLoai, "Mẫu không dùng được cho phụ lục.");
        await nguoiKy.KiemTraConHieuLucAsync(lenh.NguoiKyDaiDienId, pl.NgayKy, ct);

        var pb = await PhienBanHienTaiAsync(mau.Id, ct);
        var lanIn = (await db.LichSuInVanBan.Where(x => x.PhuLucHopDongId == pl.Id).MaxAsync(x => (int?)x.LanIn, ct) ?? 0) + 1;
        var ma = await SinhMaAsync(ct);
        var tronLieu = await duLieu.DungAsync(pl.Id, lenh.NguoiKyDaiDienId, new ThongTinLanIn(time.HomNay(), lanIn, ma), ct);
        var thieu = TruongThieu(pb, tronLieu);
        if (thieu.Count > 0) throw new LoiNghiepVuException(MaLoiHopDong.ThieuDuLieuIn, "Thiếu dữ liệu bắt buộc để in.", thieu);

        await using var tepMau = await luuTru.MoDocAsync(pb.DuongDan, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.MauKhongDocDuoc, "Không đọc được tệp mẫu.");
        using var bo = new MemoryStream();
        await tepMau.CopyToAsync(bo, ct);
        var noiDung = tron.Tron(bo.ToArray(), tronLieu, $"{pl.SoPhuLuc} · Lần in {lanIn} · Mã {ma}");
        var canhBao = new List<string>();
        var dinhDang = DinhDangIn.Docx;
        if (lenh.DinhDang == DinhDangIn.Pdf)
        {
            if (await pdf.ChuyenAsync(noiDung, ct) is { } banPdf) (noiDung, dinhDang) = (banPdf, DinhDangIn.Pdf);
            else canhBao.Add(MaCanhBaoHopDong.KhongChuyenDuocPdf);
        }

        var ten = ChuoiTiengViet.BoDau(pl.HopDong.NhanVien.HoTen).Replace(" ", "", StringComparison.Ordinal);
        var tenFile = $"{pl.SoPhuLuc.Replace('/', '_')}_{ten}_lan{lanIn}.{(dinhDang == DinhDangIn.Pdf ? "pdf" : "docx")}";
        var duongDan = await luuTru.LuuAsync(InVanBanService.MaLoaiTep, tenFile, new MemoryStream(noiDung), ct);
        var ls = new LichSuInVanBan
        {
            PhuLucHopDongId = pl.Id, MauVanBanPhienBanId = pb.Id, NguoiKyDaiDienId = lenh.NguoiKyDaiDienId, LanIn = lanIn,
            MaTraCuu = ma, DinhDang = dinhDang, TenFile = tenFile, DuongDan = duongDan, KichThuoc = noiDung.LongLength,
            BamSha256 = PhanTichMauVanBan.Bam(noiDung), ConHieuLuc = true,
            DuLieuTron = JsonSerializer.Serialize(new { truong = tronLieu.Truong, vongLap = tronLieu.VongLap }, Json),
        };
        try
        {
            db.LichSuInVanBan.Add(ls);
            lichSu.PhuLuc(pl, HanhDongHopDong.InTrinhKy, pl.TrangThai, $"Lần in {lanIn} – mã {ma}");
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            await luuTru.XoaAsync(duongDan, CancellationToken.None);
            throw new LoiNghiepVuException(DongThoi.MaLoi, "Phụ lục vừa được in bởi người khác. Vui lòng thử lại.");
        }
        catch
        {
            await luuTru.XoaAsync(duongDan, CancellationToken.None);
            throw;
        }
        var tai = kho.Luu(user.Id ?? 0, tenFile, dinhDang == DinhDangIn.Pdf ? "application/pdf" : KieuDocx, noiDung);
        var dto = (await LichSuInTheoPhuLucAsync([pl.Id], ct))[pl.Id].First(x => x.Id == ls.Id);
        return new KetQuaInVanBanDto(dto, tai.DuongDanTai, tenFile, canhBao);
    }

    public async Task<ILookup<int, LichSuInVanBanDto>> LichSuInTheoPhuLucAsync(
        IReadOnlyCollection<int> dsPhuLucId, CancellationToken ct = default) =>
        (await db.LichSuInVanBan.AsNoTracking()
            .Where(l => l.PhuLucHopDongId != null && dsPhuLucId.Contains(l.PhuLucHopDongId.Value))
            .OrderByDescending(l => l.LanIn)
            .Select(l => new
            {
                PhuLucId = l.PhuLucHopDongId!.Value,
                Dto = new LichSuInVanBanDto(l.Id, null, l.LanIn, l.MaTraCuu, l.DinhDang, l.TenFile, l.KichThuoc,
                    l.ConHieuLuc, l.PhuLucHopDong!.LichSuInDaKyId == l.Id, l.MauVanBanPhienBan.MauVanBan.Ten,
                    l.MauVanBanPhienBan.PhienBan, l.NguoiKyDaiDien.HoTen, l.NguoiKyDaiDien.ChucVu, l.NgayTao, l.NguoiTao,
                    "/tep/" + InVanBanService.MaLoaiTep + "/" + l.Id),
            })
            .ToListAsync(ct))
        .ToLookup(x => x.PhuLucId, x => x.Dto);

    private async Task<PhuLucHopDong> PhuLucChoKyAsync(int id, bool theoDoi, CancellationToken ct)
    {
        var q = db.PhuLucHopDong.Include(p => p.HopDong).ThenInclude(h => h.NhanVien).AsQueryable();
        var pl = await (theoDoi ? q : q.AsNoTracking()).FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Phụ lục không tồn tại.");
        await phamVi.DamBaoTrongPhamViAsync(pl.HopDong.NhanVienId, DanhSachQuyen.HopDongQuanLy, ct);
        if (pl.TrangThai is TrangThaiHopDong.Nhap or TrangThaiHopDong.ChoDuyet)
            throw new LoiNghiepVuException(MaLoiHopDong.HopDongChuaDuyet, "Phụ lục chưa được duyệt – chưa in trình ký được.");
        if (pl.TrangThai != TrangThaiHopDong.ChoKy)
            throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai,
                "Phụ lục đã ký – chỉ tải lại được bản in đã lưu.");
        return pl;
    }

    private async Task<MauVanBanPhienBan> PhienBanHienTaiAsync(int mauId, CancellationToken ct) =>
        await db.MauVanBanPhienBan.AsNoTracking()
            .Where(p => p.MauVanBanId == mauId).OrderByDescending(p => p.PhienBan).FirstOrDefaultAsync(ct)
        ?? throw new LoiNghiepVuException(MaLoiHopDong.MauKhongDocDuoc, "Mẫu chưa có tệp.");

    private static IReadOnlyList<string> TruongThieu(MauVanBanPhienBan pb, DuLieuTron tron) =>
        [.. PhanTichMauVanBan.TruongBatBuoc(LoaiVanBan.PhuLuc, DanhSachTruongMau.Doc(pb.DanhSachTruong))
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
