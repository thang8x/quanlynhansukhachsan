using System.Globalization;
using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Common.Xuat;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.KyPhep;

/// <summary>Kỳ phép năm (module-4/02 §8a, BR-KP-01..09): xem trước, chốt năm, chốt tồn, mở lại, sửa hạn tồn.</summary>
public interface IKyPhepNamService
{
    Task<IReadOnlyList<KyPhepNamDto>> DanhSachAsync(CancellationToken ct = default);
    /// <summary>Kỳ lương đang mở – nơi nhận quy đổi khi chốt tồn (sai lệch S4B: 04 chưa có query kỳ lương).</summary>
    Task<IReadOnlyList<KyLuongTomTatDto>> DanhSachKyLuongMoAsync(CancellationToken ct = default);
    Task<XemTruocChotKyPhepDto> XemTruocAsync(BoLocChotKyPhep loc, CancellationToken ct = default);
    Task<TepXuatDto> XuatXemTruocAsync(int nam, BuocChotKyPhep buoc, CancellationToken ct = default);
    Task<KyPhepNamDto> ChotNamAsync(int nam, string rowVersion, CancellationToken ct = default);
    Task<KyPhepNamDto> ChotTonAsync(int nam, string rowVersion, int kyLuongId, CancellationToken ct = default);
    Task<KyPhepNamDto> MoLaiAsync(int nam, string rowVersion, string? lyDo, CancellationToken ct = default);
    Task<KyPhepNamDto> CapNhatHanTonAsync(int nam, string rowVersion, DateOnly hanTon, CancellationToken ct = default);
}

public sealed class KyPhepNamService(
    IAppDbContext db, KyPhepNamTinhToan tinh, ISoDuNghiService soDu, KhoTepXuat kho, ICurrentUser user,
    TimeProvider time) : IKyPhepNamService
{
    public async Task<IReadOnlyList<KyPhepNamDto>> DanhSachAsync(CancellationToken ct = default)
    {
        var ds = await db.KyPhepNam.AsNoTracking().Include(k => k.KyLuongQuyDoi).Include(k => k.NhanVien)
            .OrderByDescending(k => k.Nam).ToListAsync(ct);
        return [.. ds.Select(SangDto)];
    }

    public async Task<IReadOnlyList<KyLuongTomTatDto>> DanhSachKyLuongMoAsync(CancellationToken ct = default) =>
        await db.KyLuong.AsNoTracking().Where(k => k.TrangThai == TrangThaiKyLuong.Mo)
            .OrderBy(k => k.Nam).ThenBy(k => k.Thang)
            .Select(k => new KyLuongTomTatDto(k.Id, k.Nam, k.Thang, k.TuNgay, k.DenNgay, k.TrangThai))
            .ToListAsync(ct);

    public async Task<XemTruocChotKyPhepDto> XemTruocAsync(BoLocChotKyPhep loc, CancellationToken ct = default)
    {
        var ky = await LayKyAsync(loc.Nam, theoDoi: false, ct);
        IReadOnlyCollection<int>? ids = null;
        if (loc.BoPhanId is not null || !string.IsNullOrWhiteSpace(loc.TimKiem))
        {
            var q = db.NhanVien.AsNoTracking();
            if (loc.BoPhanId is int bp) q = q.Where(n => n.BoPhanId == bp);
            if (!string.IsNullOrWhiteSpace(loc.TimKiem))
            {
                var tk = loc.TimKiem.Trim();
                q = q.Where(n => n.HoTen.Contains(tk) || n.MaNhanVien.Contains(tk));
            }
            ids = await q.Select(n => n.Id).ToListAsync(ct);
        }
        var dong = (await tinh.TinhAsync(ky, ids, ct)).Where(d => loc.ChiGiaHanRieng != true || d.GiaHanRieng).ToList();
        return new XemTruocChotKyPhepDto(loc.Nam, loc.Buoc, KyPhepNamTinhToan.TongCong(dong), dong);
    }

    public async Task<TepXuatDto> XuatXemTruocAsync(int nam, BuocChotKyPhep buoc, CancellationToken ct = default)
    {
        var xt = await XemTruocAsync(new BoLocChotKyPhep(nam, buoc, null, null, null), ct);
        var ids = xt.Dong.Select(d => d.NhanVienId).ToList();
        var nv = await db.NhanVien.AsNoTracking().Where(n => ids.Contains(n.Id))
            .ToDictionaryAsync(n => n.Id, n => (n.MaNhanVien, n.HoTen), ct);
        static string S(decimal? v) => v?.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
        var bytes = XlsxDonGian.Tao($"KyPhep{nam}",
            ["Mã NV", "Họ tên", "Định mức", "Đã cấp", "Đã dùng", "Tồn chuyển", "Tồn đã dùng", "Tồn quy đổi tiền",
                "Giờ bù quy đổi", "Giờ bù đã dùng", "Giờ bù chuyển tiền", "Hạn riêng"],
            xt.Dong.Select(d => (IReadOnlyList<string?>)[nv[d.NhanVienId].MaNhanVien, nv[d.NhanVienId].HoTen,
                S(d.DinhMuc), S(d.DaCap), S(d.DaDung), S(d.TonChuyen), S(d.TonDaDung), S(d.TonQuyDoiTien),
                S(d.GioBuQuyDoi), S(d.GioBuDaDung), S(d.GioBuChuyenTien), d.HanRieng?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)]));
        var ten = buoc == BuocChotKyPhep.ChotNam ? "chot-nam" : "chot-ton";
        return kho.Luu(user.Id ?? 0, $"ky-phep-{nam}-{ten}.xlsx", XlsxDonGian.KieuNoiDung, bytes);
    }

    public Task<KyPhepNamDto> ChotNamAsync(int nam, string rowVersion, CancellationToken ct = default) =>
        db.TrongTransactionAsync(async c =>
        {
            var ky = await LayKyAsync(nam, theoDoi: true, c);
            db.KiemTra(ky, rowVersion);
            if (ky.TrangThai != TrangThaiKyPhep.Mo || time.HomNay() <= new DateOnly(nam, 12, 31))
                throw SaiTrangThai(nam);
            var kyThang12 = await db.KyLuong.AsNoTracking().FirstOrDefaultAsync(k => k.Nam == nam && k.Thang == 12, c);
            if (kyThang12 is null || kyThang12.TrangThai == TrangThaiKyLuong.Mo)
                throw new LoiNghiepVuException(MaLoiNghiPhep.KyDonTuThang12ChuaChot,
                    $"Kỳ đơn từ tháng 12/{nam} chưa chốt công.", [nam.ToString(CultureInfo.InvariantCulture)]);

            var dong = await tinh.TinhAsync(ky, null, c);
            var cu = ky.NhanVien.ToDictionary(x => x.NhanVienId);
            foreach (var d in dong)
            {
                if (!cu.TryGetValue(d.NhanVienId, out var anh))
                    ky.NhanVien.Add(anh = new KyPhepNamNhanVien { NhanVienId = d.NhanVienId });
                anh.DinhMuc = d.DinhMuc; anh.DaCap = d.DaCap; anh.DaDung = d.DaDung; anh.TonChuyen = d.TonChuyen;
                anh.TonDaDung = null; anh.TonQuyDoiTien = null;
                anh.GioBuQuyDoi = d.GioBuQuyDoi; anh.GioBuDaDung = d.GioBuDaDung; anh.GioBuChuyenTien = d.GioBuChuyenTien;
            }
            ky.TrangThai = TrangThaiKyPhep.DaChotNam;
            ky.ThoiDiemChotNam = time.GetUtcNow().UtcDateTime;
            ky.NguoiChotNamId = user.Id;
            await db.LuuCoKiemTraAsync(c);
            return SangDto(ky);
        }, ct);

    public Task<KyPhepNamDto> ChotTonAsync(int nam, string rowVersion, int kyLuongId, CancellationToken ct = default) =>
        db.TrongTransactionAsync(async c =>
        {
            var ky = await LayKyAsync(nam, theoDoi: true, c);
            db.KiemTra(ky, rowVersion);
            var homNay = time.HomNay();
            if (ky.TrangThai != TrangThaiKyPhep.DaChotNam || homNay <= ky.HanTon) throw SaiTrangThai(nam);
            var kyLuong = await db.KyLuong.FirstOrDefaultAsync(k => k.Id == kyLuongId, c);
            if (kyLuong is null || kyLuong.TrangThai != TrangThaiKyLuong.Mo)
                throw new LoiNghiepVuException(MaLoiNghiPhep.KyDonTuDaChot, "Kỳ lương nhận quy đổi không ở trạng thái mở.");

            var dong = await tinh.TinhAsync(ky, null, c);
            var anhChup = ky.NhanVien.ToDictionary(x => x.NhanVienId);
            foreach (var d in dong.Where(x => !x.GiaHanRieng))
            {
                await soDu.KhoaNhanVienAsync(d.NhanVienId, c);
                var con = (await soDu.KhaDungPhepAsync(d.NhanVienId, ct: c)).GetValueOrDefault(nam);
                if (con > 0)
                    await soDu.GhiNeuChuaCoAsync(new SoDuNghi
                    {
                        NhanVienId = d.NhanVienId, LoaiQuy = LoaiQuyNghi.PhepNam,
                        LoaiButToan = LoaiButToanNghi.QuyDoiTienPhepTon, SoLuong = -con, NamPhep = nam,
                        NgayHieuLuc = homNay, MaNguon = $"QDT:{nam}",
                        GhiChu = $"Quy đổi tiền phép tồn {nam} – kỳ lương {kyLuong.Thang:D2}/{kyLuong.Nam}",
                    }, c);
                if (!anhChup.TryGetValue(d.NhanVienId, out var anh))
                    ky.NhanVien.Add(anh = new KyPhepNamNhanVien
                    {
                        NhanVienId = d.NhanVienId, DinhMuc = d.DinhMuc, DaCap = d.DaCap, DaDung = d.DaDung,
                        TonChuyen = d.TonChuyen,
                    });
                anh.TonDaDung = d.TonDaDung;
                anh.TonQuyDoiTien = Math.Max(0, con);
            }
            ky.TrangThai = TrangThaiKyPhep.DaChotTon;
            ky.KyLuongQuyDoiId = kyLuong.Id;
            ky.KyLuongQuyDoi = kyLuong;
            ky.ThoiDiemChotTon = time.GetUtcNow().UtcDateTime;
            ky.NguoiChotTonId = user.Id;
            await db.LuuCoKiemTraAsync(c);
            return SangDto(ky);
        }, ct);

    public Task<KyPhepNamDto> MoLaiAsync(int nam, string rowVersion, string? lyDo, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(lyDo))
            throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Lý do mở lại là bắt buộc.");
        var lyDoChuan = KiemTra.BatBuoc(lyDo, "Lý do", 500);
        return db.TrongTransactionAsync(async c =>
        {
            var ky = await LayKyAsync(nam, theoDoi: true, c);
            db.KiemTra(ky, rowVersion);
            var truoc = ky.TrangThai;
            if (truoc == TrangThaiKyPhep.DaChotTon)
            {
                if (ky.KyLuongQuyDoi?.TrangThai == TrangThaiKyLuong.DaKhoa)
                    throw new LoiNghiepVuException(MaLoiNghiPhep.KyLuongQuyDoiDaKhoa, "Kỳ lương nhận quy đổi đã khóa.");
                await DaoQuyDoiAsync(nam, lyDoChuan, c);
                foreach (var anh in ky.NhanVien) { anh.TonDaDung = null; anh.TonQuyDoiTien = null; }
                ky.TrangThai = TrangThaiKyPhep.DaChotNam;
                ky.KyLuongQuyDoiId = null;
                ky.KyLuongQuyDoi = null;
                ky.ThoiDiemChotTon = null;
                ky.NguoiChotTonId = null;
            }
            else if (truoc == TrangThaiKyPhep.DaChotNam)
            {
                ky.TrangThai = TrangThaiKyPhep.Mo;
                ky.ThoiDiemChotNam = null;
                ky.NguoiChotNamId = null;
            }
            else throw SaiTrangThai(nam);
            ky.GhiChu = lyDoChuan;
            db.AuditLog.Add(new AuditLog
            {
                ThoiDiem = time.GetUtcNow().UtcDateTime, NguoiThucHien = user.TenDangNhap, TenBang = nameof(KyPhepNam),
                KhoaChinh = ky.Id.ToString(CultureInfo.InvariantCulture), HanhDong = HanhDongAudit.Sua,
                GiaTriMoi = JsonSerializer.Serialize(new
                {
                    HanhDong = "MoLaiKyPhep", Nam = nam, Truoc = truoc.ToString(), Sau = ky.TrangThai.ToString(), LyDo = lyDoChuan,
                }),
            });
            await db.LuuCoKiemTraAsync(c);
            return SangDto(ky);
        }, ct);
    }

    public Task<KyPhepNamDto> CapNhatHanTonAsync(int nam, string rowVersion, DateOnly hanTon,
        CancellationToken ct = default) =>
        db.TrongTransactionAsync(async c =>
        {
            var ky = await LayKyAsync(nam, theoDoi: true, c);
            db.KiemTra(ky, rowVersion);
            if (ky.TrangThai == TrangThaiKyPhep.DaChotTon) throw SaiTrangThai(nam);
            if (hanTon <= new DateOnly(nam, 12, 31))
                throw new LoiNghiepVuException(KiemTra.MaLoi, $"Hạn tồn phải sau 31/12/{nam}.");
            var cu = ky.HanTon;
            var dsBt = await db.SoDuNghi.Where(x => x.LoaiQuy == LoaiQuyNghi.PhepNam && x.NamPhep == nam && x.NgayHetHan == cu)
                .ToListAsync(c);
            foreach (var bt in dsBt) bt.NgayHetHan = hanTon;
            ky.HanTon = hanTon;
            await db.LuuCoKiemTraAsync(c);
            return SangDto(ky);
        }, ct);

    /// <summary>Đảo bút toán <c>QDT:{N}</c> bằng <c>DieuChinh</c> (+); nhả khóa nguồn để lần chốt tồn sau ghi lại được.</summary>
    private async Task DaoQuyDoiAsync(int nam, string lyDo, CancellationToken ct)
    {
        var ma = $"QDT:{nam}";
        var ds = await db.SoDuNghi.Where(x => x.LoaiButToan == LoaiButToanNghi.QuyDoiTienPhepTon && x.MaNguon == ma)
            .ToListAsync(ct);
        var homNay = time.HomNay();
        foreach (var qdt in ds)
        {
            await soDu.KhoaNhanVienAsync(qdt.NhanVienId, ct);
            qdt.MaNguon = $"{ma}:HUY{qdt.Id}";
            db.SoDuNghi.Add(new SoDuNghi
            {
                NhanVienId = qdt.NhanVienId, LoaiQuy = LoaiQuyNghi.PhepNam, LoaiButToan = LoaiButToanNghi.DieuChinh,
                SoLuong = -qdt.SoLuong, NamPhep = nam, NgayHieuLuc = homNay, ButToanGocId = qdt.Id,
                GhiChu = $"Mở lại chốt tồn {nam}: {lyDo}",
            });
        }
    }

    private async Task<KyPhepNam> LayKyAsync(int nam, bool theoDoi, CancellationToken ct)
    {
        var q = db.KyPhepNam.Include(k => k.KyLuongQuyDoi).Include(k => k.NhanVien).AsQueryable();
        if (!theoDoi) q = q.AsNoTracking();
        return await q.FirstOrDefaultAsync(k => k.Nam == nam, ct)
            ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, $"Chưa có kỳ phép năm {nam}.");
    }

    private static LoiNghiepVuException SaiTrangThai(int nam) => new(MaLoiNghiPhep.KyPhepSaiTrangThai,
        $"Kỳ phép năm {nam} không ở trạng thái cho thao tác này hoặc chưa tới ngày.",
        [nam.ToString(CultureInfo.InvariantCulture)]);

    private static KyPhepNamDto SangDto(KyPhepNam k) => new(
        k.Id, k.Nam, k.TrangThai, k.HanTon, k.ThoiDiemChotNam, k.NguoiChotNamId, k.ThoiDiemChotTon, k.NguoiChotTonId,
        k.KyLuongQuyDoi is { } kl ? new KyLuongTomTatDto(kl.Id, kl.Nam, kl.Thang, kl.TuNgay, kl.DenNgay, kl.TrangThai) : null,
        k.GhiChu, k.NhanVien.Count, k.NhanVien.Sum(x => x.TonChuyen), k.NhanVien.Sum(x => x.TonQuyDoiTien ?? 0),
        k.RowVersion);
}
