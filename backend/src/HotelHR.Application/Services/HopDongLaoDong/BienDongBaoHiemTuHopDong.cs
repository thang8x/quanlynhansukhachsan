using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong.LuongApDung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>
/// Sinh biến động BHXH (<c>ChoKeKhai</c>) từ sự kiện HĐ – FR-BH-01…03, FR-PL-07, 02 §10 v0.11,
/// analyze/bien-dong-bhxh-tu-hop-dong. Gọi <b>trong</b> giao dịch của thao tác nguồn, trước khi lưu; không tự lưu.
/// Bỏ qua nếu đã có dòng (khác <c>DaHuy</c>) cùng nguồn + phương án (chạy lại an toàn).
/// </summary>
public sealed class BienDongBaoHiemTuHopDong(IAppDbContext db, IThamSoService thamSo, ILuongApDungService luong)
{
    private static readonly PhuongAnBaoHiem[] DangDong =
        [PhuongAnBaoHiem.TangMoi, PhuongAnBaoHiem.TangLai, PhuongAnBaoHiem.DieuChinhMucDong, PhuongAnBaoHiem.DieuChinhChucDanh];

    private static readonly PhuongAnBaoHiem[] XacDinhTrangThai = [.. DangDong, PhuongAnBaoHiem.Giam];

    /// <summary>Kích hoạt HĐ (E1–E4, E10). <paramref name="truoc"/>: HĐ hiệu lực vừa kết thúc (nếu có).</summary>
    public async Task KhiKichHoatHopDongAsync(HopDong moi, HopDong? truoc, CancellationToken ct)
    {
        var thuocDien = await ThuocDienAsync(moi, ct);
        var dangDong = await DangDongAsync(moi.NhanVienId, ct);
        var tuThang = DauThang(moi.NgayHieuLuc);
        var nguon = new Nguon(moi.Id, null, null);

        if (thuocDien && !dangDong)
        {
            var tungGiam = await db.BienDongBaoHiem.AnyAsync(b => b.NhanVienId == moi.NhanVienId
                && b.PhuongAn == PhuongAnBaoHiem.Giam && b.TrangThai != TrangThaiBienDongBH.DaHuy, ct);
            await ThemAsync(moi.NhanVienId, tungGiam ? PhuongAnBaoHiem.TangLai : PhuongAnBaoHiem.TangMoi, tuThang, nguon,
                null, moi.LuongDongBaoHiem, null, moi.SoHopDong, ct);
            return;
        }
        if (!dangDong) return;
        if (!thuocDien)
        {
            // Ngoại lệ duy nhất ngoài QĐ thôi việc (Q-3E-06b): HĐ kế tiếp không thuộc diện.
            var cu = await LuongBhTruocAsync(moi.NhanVienId, moi.NgayHieuLuc, truoc, ct);
            await ThemAsync(moi.NhanVienId, PhuongAnBaoHiem.Giam, tuThang, nguon, cu, null, null, moi.SoHopDong, ct);
            return;
        }

        var hdTruoc = truoc ?? await HopDongTruocAsync(moi, ct);
        if (hdTruoc is null) return; // NV đóng từ trước khi có M3, không có mốc so sánh.
        var luongCu = await LuongBhTruocAsync(moi.NhanVienId, moi.NgayHieuLuc, hdTruoc, ct);
        if (luongCu != moi.LuongDongBaoHiem)
            await ThemAsync(moi.NhanVienId, PhuongAnBaoHiem.DieuChinhMucDong, tuThang, nguon,
                luongCu, moi.LuongDongBaoHiem, null, moi.SoHopDong, ct);
        if (hdTruoc.ChucDanhId != moi.ChucDanhId)
            await ThemAsync(moi.NhanVienId, PhuongAnBaoHiem.DieuChinhChucDanh, tuThang, nguon,
                null, null, await TenChucDanhAsync(moi.ChucDanhId, ct), moi.SoHopDong, ct);
    }

    /// <summary>Kích hoạt phụ lục (E5, E6) – <paramref name="pl"/> phải nạp kèm <c>HopDong</c>.</summary>
    public async Task KhiKichHoatPhuLucAsync(PhuLucHopDong pl, CancellationToken ct)
    {
        var hd = pl.HopDong;
        if (!await ThuocDienAsync(hd, ct) || !await DangDongAsync(hd.NhanVienId, ct)) return;
        var tuThang = DauThang(pl.NgayHieuLuc);
        var nguon = new Nguon(null, pl.Id, null);
        var ghiChu = pl.SoPhuLuc;

        if (pl.LuongDongBaoHiemMoi is decimal moi)
        {
            var cu = await LuongBhTruocAsync(hd.NhanVienId, pl.NgayHieuLuc, hd, ct);
            if (cu != moi)
                await ThemAsync(hd.NhanVienId, PhuongAnBaoHiem.DieuChinhMucDong, tuThang, nguon, cu, moi, null, ghiChu, ct);
        }
        if (pl.ChucDanhMoiId is int cd)
            await ThemAsync(hd.NhanVienId, PhuongAnBaoHiem.DieuChinhChucDanh, tuThang, nguon,
                null, null, await TenChucDanhAsync(cd, ct), ghiChu, ct);
    }

    /// <summary>
    /// Áp dụng QĐ thôi việc (E7): NV đang đóng ⇒ <c>Giam</c> từ tháng sau ngày chấm dứt (HĐ hiệu lực) hoặc
    /// sau ngày hiệu lực QĐ (HĐ đã hết hạn – <paramref name="hdChamDut"/> null).
    /// </summary>
    public async Task KhiThoiViecAsync(int nhanVienId, QuyetDinhNhanSu qd, HopDong? hdChamDut, CancellationToken ct)
    {
        if (!await DangDongAsync(nhanVienId, ct)) return;
        var ngay = hdChamDut?.NgayChamDut ?? qd.NgayHieuLuc;
        // HĐ đã hết hạn trước QĐ ⇒ lương đóng cũ lấy tại ngày cuối HĐ gần nhất còn hiệu lực.
        var hdCuoi = hdChamDut ?? await db.HopDong.AsNoTracking()
            .Where(h => h.NhanVienId == nhanVienId
                && (h.TrangThai == TrangThaiHopDong.HetHan || h.TrangThai == TrangThaiHopDong.ChamDut))
            .OrderByDescending(h => h.NgayHieuLuc).ThenByDescending(h => h.Id).FirstOrDefaultAsync(ct);
        var ngayLuong = hdChamDut is null && hdCuoi?.NgayHetHan is { } het && het < ngay ? het : ngay;
        var cu = await LuongBhTruocAsync(nhanVienId, ngayLuong.AddDays(1), hdCuoi, ct);
        await ThemAsync(nhanVienId, PhuongAnBaoHiem.Giam, DauThang(ngay).AddMonths(1),
            new Nguon(hdChamDut?.Id, null, qd.Id), cu, null, null, $"QĐ {qd.SoQuyetDinh}", ct);
    }

    /// <summary>02 §10.1: XĐTH / KXĐTH luôn; thời vụ ≥ 1 tháng; thử việc theo <c>HD_THU_VIEC_DONG_BH</c>.</summary>
    public async Task<bool> ThuocDienAsync(HopDong hd, CancellationToken ct) => hd.Loai switch
    {
        LoaiHopDong.XacDinhThoiHan or LoaiHopDong.KhongXacDinhThoiHan => true,
        LoaiHopDong.ThoiVu => hd.NgayHetHan is not { } het || het >= hd.NgayHieuLuc.AddMonths(1).AddDays(-1),
        LoaiHopDong.ThuViec => bool.TryParse(
            await thamSo.LayGiaTriAsync(MaThamSo.HdThuViecDongBh, hd.NgayHieuLuc, ct), out var dong) && dong,
        _ => false,
    };

    /// <summary>Q-3E-03: biến động gần nhất (khác <c>DaHuy</c>) là tăng / điều chỉnh; chưa có ⇒ trạng thái BH hồ sơ.</summary>
    public async Task<bool> DangDongAsync(int nhanVienId, CancellationToken ct)
    {
        var trongPhien = db.BienDongBaoHiem.Local
            .Where(b => b.NhanVienId == nhanVienId && b.TrangThai != TrangThaiBienDongBH.DaHuy
                && XacDinhTrangThai.Contains(b.PhuongAn))
            .Select(b => (PhuongAnBaoHiem?)b.PhuongAn).LastOrDefault();
        var ganNhat = trongPhien ?? await db.BienDongBaoHiem.AsNoTracking()
                .Where(b => b.NhanVienId == nhanVienId && b.TrangThai != TrangThaiBienDongBH.DaHuy
                    && XacDinhTrangThai.Contains(b.PhuongAn))
                .OrderByDescending(b => b.TuThang).ThenByDescending(b => b.Id)
                .Select(b => (PhuongAnBaoHiem?)b.PhuongAn).FirstOrDefaultAsync(ct);
        if (ganNhat is { } pa) return DangDong.Contains(pa);
        return await db.NhanVien.AnyAsync(n => n.Id == nhanVienId && n.TrangThaiBaoHiem == TrangThaiBaoHiem.DangDong, ct);
    }

    private async Task<HopDong?> HopDongTruocAsync(HopDong moi, CancellationToken ct) =>
        await db.HopDong.AsNoTracking()
            .Where(h => h.NhanVienId == moi.NhanVienId && h.Id != moi.Id
                && (h.TrangThai == TrangThaiHopDong.HetHan || h.TrangThai == TrangThaiHopDong.ChamDut)
                && h.NgayHieuLuc <= moi.NgayHieuLuc)
            .OrderByDescending(h => h.NgayHieuLuc).ThenByDescending(h => h.Id).FirstOrDefaultAsync(ct);

    /// <summary>Lương BH áp dụng ngày liền trước <paramref name="ngay"/> (gồm phụ lục); không có ⇒ lương BH của HĐ.</summary>
    private async Task<decimal?> LuongBhTruocAsync(int nhanVienId, DateOnly ngay, HopDong? hd, CancellationToken ct) =>
        (await luong.TinhTheoNgayAsync(nhanVienId, ngay.AddDays(-1), ct))?.LuongDongBaoHiem ?? hd?.LuongDongBaoHiem;

    private Task<string?> TenChucDanhAsync(int id, CancellationToken ct) =>
        db.ChucDanh.AsNoTracking().Where(c => c.Id == id).Select(c => (string?)c.Ten).FirstOrDefaultAsync(ct);

    private static DateOnly DauThang(DateOnly d) => new(d.Year, d.Month, 1);

    private async Task ThemAsync(int nhanVienId, PhuongAnBaoHiem phuongAn, DateOnly tuThang, Nguon nguon,
        decimal? luongCu, decimal? luongMoi, string? chucDanhMoi, string? ghiChu, CancellationToken ct)
    {
        bool Trung(BienDongBaoHiem b) => b.PhuongAn == phuongAn && b.TrangThai != TrangThaiBienDongBH.DaHuy
            && b.HopDongId == nguon.HopDongId && b.PhuLucHopDongId == nguon.PhuLucId && b.QuyetDinhId == nguon.QuyetDinhId;
        if (db.BienDongBaoHiem.Local.Any(Trung)) return;
        if (await db.BienDongBaoHiem.AnyAsync(b => b.PhuongAn == phuongAn && b.TrangThai != TrangThaiBienDongBH.DaHuy
                && b.HopDongId == nguon.HopDongId && b.PhuLucHopDongId == nguon.PhuLucId
                && b.QuyetDinhId == nguon.QuyetDinhId, ct)) return;

        db.BienDongBaoHiem.Add(new BienDongBaoHiem
        {
            NhanVienId = nhanVienId, PhuongAn = phuongAn, TuThang = tuThang,
            LuongDongCu = luongCu, LuongDongMoi = luongMoi, ChucDanhMoi = chucDanhMoi,
            HopDongId = nguon.HopDongId, PhuLucHopDongId = nguon.PhuLucId, QuyetDinhId = nguon.QuyetDinhId,
            TrangThai = TrangThaiBienDongBH.ChoKeKhai,
            GhiChu = ghiChu is null ? null : $"Theo {ghiChu}",
        });
    }

    private sealed record Nguon(int? HopDongId, int? PhuLucId, int? QuyetDinhId);
}
