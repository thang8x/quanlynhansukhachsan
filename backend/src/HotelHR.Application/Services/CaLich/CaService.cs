using System.Text.RegularExpressions;
using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Danh mục ca (FR-CA-01..03, module-5/04 §3). Không xóa – chỉ ngừng; mã bất biến.</summary>
public interface ICaService
{
    Task<IReadOnlyList<CaDto>> DanhSachAsync(int? boPhanId, bool baoGomNgung, CancellationToken ct = default);
    Task<CaDto?> ChiTietAsync(int id, CancellationToken ct = default);
    Task<KetQuaCaDto> TaoAsync(string ma, ThongTinCaLenh lenh, CancellationToken ct = default);
    Task<KetQuaCaDto> CapNhatAsync(int id, string rowVersion, ThongTinCaLenh lenh, CancellationToken ct = default);
    Task<KetQuaCaDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangHoatDong, CancellationToken ct = default);
}

public sealed partial class CaService(IAppDbContext db, PhamViCaLich phamVi, IThamSoService thamSo,
    ChamCong.INgayCongService ngayCong, TimeProvider time) : ICaService
{
    /// <summary>Sửa ca ⇒ tính lại ngày công các dòng lịch dùng ca trong khoảng này trước hôm nay (kỳ đã chốt tự bỏ qua).</summary>
    public const int SoNgayTinhLaiKhiSuaCa = 62;
    public const int DoDaiTen = 100;
    private const decimal CongToiDa = 3m;
    private const int PhutNghiToiDa = 240;
    private const int DungSaiToiDa = 120;

    [GeneratedRegex("^[A-Z0-9_]{1,10}$")]
    private static partial Regex MaHopLe();

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex MauHopLe();

    public async Task<IReadOnlyList<CaDto>> DanhSachAsync(int? boPhanId, bool baoGomNgung, CancellationToken ct = default)
    {
        var xem = await phamVi.BoPhanXemAsync(ct);
        var q = db.Ca.AsNoTracking().Include(x => x.DoanGio).Include(x => x.BoPhan).AsQueryable();
        if (!baoGomNgung) q = q.Where(x => x.DangHoatDong);
        if (boPhanId is int bp) q = q.Where(x => x.BoPhanId == null || x.BoPhanId == bp);
        if (xem is not null)
        {
            var ds = xem.ToList();
            q = q.Where(x => x.BoPhanId == null || ds.Contains(x.BoPhanId.Value));
        }
        var ca = await q.OrderBy(x => x.BoPhanId == null ? 0 : 1).ThenBy(x => x.Ma).ToListAsync(ct);
        return await SangDtoAsync(ca, ct);
    }

    public async Task<CaDto?> ChiTietAsync(int id, CancellationToken ct = default)
    {
        var x = await db.Ca.AsNoTracking().Include(c => c.DoanGio).Include(c => c.BoPhan).FirstOrDefaultAsync(c => c.Id == id, ct);
        if (x is null || !PhamViCaLich.XemDuoc(await phamVi.BoPhanXemAsync(ct), x.BoPhanId)) return null;
        return (await SangDtoAsync([x], ct))[0];
    }

    public async Task<KetQuaCaDto> TaoAsync(string ma, ThongTinCaLenh lenh, CancellationToken ct = default)
    {
        var maChuan = (ma ?? "").Trim().ToUpperInvariant();
        if (!MaHopLe().IsMatch(maChuan))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mã ca gồm 1–10 ký tự chữ in hoa, số hoặc gạch dưới.");
        await phamVi.DamBaoQuanLyAsync(lenh.BoPhanId, ct);
        if (await db.Ca.AnyAsync(x => x.Ma == maChuan, ct)) throw LoiTrungMa();

        var x = new Ca { Ma = maChuan, Ten = "" };
        await GanAsync(x, lenh, ct);
        db.Ca.Add(x);
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw LoiTrungMa();
        }
        return await KetQuaAsync(x.Id, false, ct);
    }

    public async Task<KetQuaCaDto> CapNhatAsync(int id, string rowVersion, ThongTinCaLenh lenh, CancellationToken ct = default)
    {
        var x = await TimAsync(id, ct);
        await phamVi.DamBaoQuanLyAsync(x.BoPhanId, ct);
        if (lenh.BoPhanId != x.BoPhanId) await phamVi.DamBaoQuanLyAsync(lenh.BoPhanId, ct);
        db.KiemTra(x, rowVersion);
        await GanAsync(x, lenh, ct);
        x.NgayCapNhat = DateTime.UtcNow; // chỉ đổi đoạn giờ thì gốc vẫn phải được kiểm RowVersion (interceptor ghi giá trị cuối)
        await db.LuuCoKiemTraAsync(ct);
        await TinhLaiNgayCongAsync(x.Id, ct);
        return await KetQuaAsync(x.Id, true, ct);
    }

    /// <summary>02 §4.6: sửa ca (đoạn giờ, dung sai…) ⇒ mọi dòng lịch kỳ mở dùng ca đó.</summary>
    private async Task TinhLaiNgayCongAsync(int caId, CancellationToken ct)
    {
        var homNay = time.HomNay();
        var tu = homNay.AddDays(-SoNgayTinhLaiKhiSuaCa);
        var dong = await db.LichLamViec.AsNoTracking()
            .Where(l => l.CaId == caId && l.Ngay >= tu && l.Ngay <= homNay && l.TrangThai != TrangThaiLich.Nhap)
            .Select(l => new { l.NhanVienId, l.Ngay }).ToListAsync(ct);
        if (dong.Count == 0) return;
        await ngayCong.TinhLaiAsync([.. dong.Select(d => d.NhanVienId).Distinct()], dong.Min(d => d.Ngay), homNay, ct);
    }

    public async Task<KetQuaCaDto> DoiTrangThaiAsync(int id, string rowVersion, bool dangHoatDong, CancellationToken ct = default)
    {
        var x = await TimAsync(id, ct);
        await phamVi.DamBaoQuanLyAsync(x.BoPhanId, ct);
        db.KiemTra(x, rowVersion);
        if (!dangHoatDong && x.DangHoatDong && await DangDungChoTuongLaiAsync(x, ct))
            throw new LoiNghiepVuException(MaLoiCaLich.CaDangSuDung,
                "Ca đang dùng trong mẫu xoay vòng, lịch từ hôm nay hoặc là ca hành chính – không ngừng được.");
        x.DangHoatDong = dangHoatDong;
        await db.LuuCoKiemTraAsync(ct);
        return await KetQuaAsync(x.Id, false, ct);
    }

    /// <summary>Kiểm tra theo CHECK của bảng và quy tắc đoạn giờ (BR-CA-02/03) để trả lỗi nghiệp vụ.</summary>
    private async Task GanAsync(Ca x, ThongTinCaLenh lenh, CancellationToken ct)
    {
        if (lenh.SoCongQuyDoi < 0 || lenh.SoCongQuyDoi > CongToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Số công quy đổi từ 0 đến {CongToiDa}.");
        if (lenh.PhutNghiGiuaCa is < 0 or > PhutNghiToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Phút nghỉ giữa ca từ 0 đến {PhutNghiToiDa}.");
        if (lenh.DungSaiDiMuonPhut is < 0 or > DungSaiToiDa || lenh.DungSaiVeSomPhut is < 0 or > DungSaiToiDa)
            throw new LoiNghiepVuException(KiemTra.MaLoi, $"Dung sai từ 0 đến {DungSaiToiDa} phút.");
        var mau = string.IsNullOrWhiteSpace(lenh.MauHienThi) ? null : lenh.MauHienThi.Trim();
        if (mau is not null && !MauHopLe().IsMatch(mau))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Màu hiển thị dạng #RRGGBB.");
        if (lenh.BoPhanId is int bp && !await db.BoPhan.AnyAsync(b => b.Id == bp, ct))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Bộ phận không tồn tại.");

        var doan = (lenh.DoanGio ?? []).Select((d, i) => new DoanGioCa(i + 1, d.GioBatDau, d.GioKetThuc)).ToList();
        var duLieu = new CaDuLieu(lenh.LaCaNghi, doan, lenh.PhutNghiGiuaCa, lenh.NghiGiuaCaTinhCong, lenh.SoCongQuyDoi);
        if (GioCa.KiemTra(duLieu) is { } loi) throw new LoiNghiepVuException(loi, ThongDiepDoan(loi));
        if (lenh.PhutNghiGiuaCa > 0 && !lenh.LaCaNghi && lenh.PhutNghiGiuaCa / 60m >= TongGio(duLieu))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Phút nghỉ giữa ca phải nhỏ hơn thời lượng ca.");
        // Cờ ca hành chính (D-M5-16) chỉ HR phạm vi toàn khách sạn được đổi.
        if (lenh.LaCaHanhChinh != x.LaCaHanhChinh) await phamVi.DamBaoQuanLyAsync(null, ct);
        if (lenh.LaCaNghi && lenh.LaCaHanhChinh)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Ca nghỉ không thể là ca hành chính.");

        x.Ten = KiemTra.BatBuoc(lenh.Ten, "tên ca", DoDaiTen);
        x.BoPhanId = lenh.BoPhanId;
        x.LaCaNghi = lenh.LaCaNghi;
        x.LaCaHanhChinh = lenh.LaCaHanhChinh;
        x.SoCongQuyDoi = lenh.SoCongQuyDoi;
        x.PhutNghiGiuaCa = lenh.PhutNghiGiuaCa;
        x.NghiGiuaCaTinhCong = lenh.NghiGiuaCaTinhCong;
        x.DungSaiDiMuonPhut = lenh.DungSaiDiMuonPhut;
        x.DungSaiVeSomPhut = lenh.DungSaiVeSomPhut;
        x.MauHienThi = mau;
        GanDoan(x, doan);
    }

    /// <summary>Cập nhật đoạn theo thứ tự tại chỗ; đoạn thừa xóa mềm (UQ CaId + ThuTu lọc chưa xóa).</summary>
    private void GanDoan(Ca x, IReadOnlyList<DoanGioCa> doan)
    {
        var cu = x.DoanGio.Where(d => !d.DaXoa).ToDictionary(d => d.ThuTu);
        foreach (var d in doan)
        {
            if (cu.Remove(d.ThuTu, out var c)) (c.GioBatDau, c.GioKetThuc) = (d.GioBatDau, d.GioKetThuc);
            else x.DoanGio.Add(new CaDoanGio { ThuTu = d.ThuTu, GioBatDau = d.GioBatDau, GioKetThuc = d.GioKetThuc });
        }
        foreach (var thua in cu.Values) db.CaDoanGio.Remove(thua);
    }

    private static decimal TongGio(CaDuLieu ca) => GioCa.GioChuan(ca with { NghiGiuaCaTinhCong = true });

    private static string ThongDiepDoan(string ma) => ma switch
    {
        MaLoiCaLich.CaVuot24Gio => "Từ đầu đoạn 1 đến cuối đoạn cuối không được quá 24 giờ.",
        MaLoiCaLich.CaNghiCoDoanGio => "Ca nghỉ không có đoạn giờ; ca làm phải có 1–2 đoạn giờ.",
        _ => "Đoạn giờ chồng nhau hoặc quá 2 đoạn.",
    };

    private async Task<bool> DangDungChoTuongLaiAsync(Ca x, CancellationToken ct)
    {
        var maHc = await thamSo.LayGiaTriAsync(MaThamSo.LichHcMaCa, ct: ct) ?? "HC";
        if (string.Equals(x.Ma, maHc, StringComparison.OrdinalIgnoreCase)) return true;
        var homNay = time.HomNay();
        return await db.MauXoayVongChiTiet.AnyAsync(c => c.CaId == x.Id && !c.MauXoayVong.DaXoa, ct)
            || await db.LichLamViec.AnyAsync(l => l.CaId == x.Id && l.Ngay >= homNay, ct);
    }

    private async Task<Ca> TimAsync(int id, CancellationToken ct) =>
        await db.Ca.Include(x => x.DoanGio).FirstOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new LoiNghiepVuException(PhamViCaLich.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");

    private async Task<KetQuaCaDto> KetQuaAsync(int id, bool laCapNhat, CancellationToken ct)
    {
        var x = await db.Ca.AsNoTracking().Include(c => c.DoanGio).Include(c => c.BoPhan).FirstAsync(c => c.Id == id, ct);
        var dto = (await SangDtoAsync([x], ct))[0];
        var canhBao = new List<string>();
        if (GioCa.LechCongQuyDoi(CaDto.DuLieu(x))) canhBao.Add(MaLoiCaLich.CanhBaoLechCongQuyDoi);
        if (laCapNhat && dto.DaSuDung) canhBao.Add(MaLoiCaLich.CanhBaoCaDangDung);
        return new KetQuaCaDto(dto, canhBao);
    }

    private async Task<IReadOnlyList<CaDto>> SangDtoAsync(IReadOnlyList<Ca> ds, CancellationToken ct)
    {
        var ids = ds.Select(x => x.Id).ToList();
        var daDung = (await db.MauXoayVongChiTiet.AsNoTracking().Where(c => ids.Contains(c.CaId)).Select(c => c.CaId)
                .Concat(db.LichLamViec.AsNoTracking().Where(l => ids.Contains(l.CaId)).Select(l => l.CaId))
                .Concat(db.DinhBien.AsNoTracking().Where(d => ids.Contains(d.CaId)).Select(d => d.CaId))
                .Distinct().ToListAsync(ct)).ToHashSet();
        var (demTu, demDen) = await phamVi.KhungDemAsync(ct);
        return [.. ds.Select(x => CaDto.Tu(x, x.BoPhan?.Ten, daDung.Contains(x.Id), demTu, demDen))];
    }

    private static LoiNghiepVuException LoiTrungMa() => new(MaLoiCaLich.CaDaTonTai, "Mã ca đã tồn tại.");
}
