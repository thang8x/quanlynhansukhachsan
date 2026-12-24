using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.PhuLuc;

/// <summary>Lập / sửa / xóa phụ lục nháp (FR-PL-01…06 – analyze/phu-luc-hop-dong API-PL-002…004).</summary>
public interface IPhuLucService
{
    Task<KetQuaLuuPhuLucDto> TaoAsync(int hopDongId, PhuLucLenh lenh, CancellationToken ct = default);
    Task<KetQuaLuuPhuLucDto> CapNhatAsync(int id, string rowVersion, PhuLucLenh lenh, CancellationToken ct = default);
    Task<bool> XoaAsync(int id, string rowVersion, CancellationToken ct = default);
}

public sealed class PhuLucService(
    IAppDbContext db, IPhamViDuLieuService phamVi, KiemTraPhuLuc kiemTra, SinhPhuLuc sinh, LichSuHopDong lichSu,
    IPhuLucTruyVanService truyVan) : IPhuLucService
{
    public async Task<KetQuaLuuPhuLucDto> TaoAsync(int hopDongId, PhuLucLenh lenh, CancellationToken ct = default)
    {
        var hd = await db.HopDong.FirstOrDefaultAsync(h => h.Id == hopDongId, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Hợp đồng không tồn tại.");
        await phamVi.DamBaoTrongPhamViAsync(hd.NhanVienId, DanhSachQuyen.HopDongQuanLy, ct);
        var (canhBao, chuan) = await kiemTra.KiemTraAsync(hd, null, lenh with { ChucDanhMoiId = null }, ct);
        var pl = await sinh.ThemAsync(hd, chuan, TrangThaiHopDong.Nhap, NguonTaoHopDong.ThuCong, null, ct);
        return new KetQuaLuuPhuLucDto(await truyVan.ChiTietAsync(pl.Id, ct), canhBao);
    }

    public async Task<KetQuaLuuPhuLucDto> CapNhatAsync(
        int id, string rowVersion, PhuLucLenh lenh, CancellationToken ct = default)
    {
        var pl = await TaiNhapAsync(id, rowVersion, ct);
        var (canhBao, chuan) = await kiemTra.KiemTraAsync(pl.HopDong, pl.Id, lenh with { ChucDanhMoiId = null }, ct);
        pl.NgayKy = chuan.NgayKy;
        pl.NgayHieuLuc = chuan.NgayHieuLuc;
        pl.LuongCoBanMoi = chuan.LuongCoBanMoi;
        pl.LuongHieuQuaMoi = chuan.LuongHieuQuaMoi;
        pl.LuongDongBaoHiemMoi = chuan.LuongDongBaoHiemMoi;
        pl.NoiDung = chuan.NoiDung;
        db.PhuLucPhuCapDeXuat.RemoveRange(pl.PhuCapDeXuat);
        foreach (var p in chuan.PhuCap) pl.PhuCapDeXuat.Add(SinhPhuLuc.DeXuat(p));
        lichSu.PhuLuc(pl, HanhDongHopDong.CapNhat, pl.TrangThai);
        await LuuAsync(ct);
        return new KetQuaLuuPhuLucDto(await truyVan.ChiTietAsync(pl.Id, ct), canhBao);
    }

    public async Task<bool> XoaAsync(int id, string rowVersion, CancellationToken ct = default)
    {
        var pl = await TaiNhapAsync(id, rowVersion, ct);
        db.PhuLucPhuCapDeXuat.RemoveRange(pl.PhuCapDeXuat);
        db.PhuLucHopDong.Remove(pl); // xóa mềm (BaseEntity); số thứ tự không tái dùng
        await db.LuuCoKiemTraAsync(ct);
        return true;
    }

    private async Task<PhuLucHopDong> TaiNhapAsync(int id, string rowVersion, CancellationToken ct)
    {
        var pl = await db.PhuLucHopDong.Include(p => p.HopDong).Include(p => p.PhuCapDeXuat)
            .FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Phụ lục không tồn tại.");
        await phamVi.DamBaoTrongPhamViAsync(pl.HopDong.NhanVienId, DanhSachQuyen.HopDongQuanLy, ct);
        db.KiemTra(pl, rowVersion);
        if (!MayTrangThaiHopDong.DuocSua(pl.TrangThai) || pl.NguonTao == NguonTaoHopDong.QuyetDinh)
            throw new LoiNghiepVuException(MaLoiHopDong.HopDongKhongTheSua, "Chỉ sửa / xóa phụ lục nháp lập tay.");
        return pl;
    }

    private async Task LuuAsync(CancellationToken ct)
    {
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw new LoiNghiepVuException(MaLoiHopDong.PhuLucTrungNgayHieuLuc, "Hợp đồng đã có phụ lục khác cùng ngày hiệu lực.");
        }
    }
}

/// <summary>Thêm phụ lục mới (sinh số thứ tự + số phụ lục) – dùng chung cho phụ lục tay và phụ lục sinh từ QĐ.</summary>
public sealed class SinhPhuLuc(IAppDbContext db, IThamSoService thamSo, LichSuHopDong lichSu)
{
    public const string MauMacDinh = "{SoHD}/PL-{00}";

    /// <summary>Lưu ngay (một lần); trùng số thứ tự do lập đồng thời ⇒ <c>DU_LIEU_DA_THAY_DOI</c>.</summary>
    public async Task<PhuLucHopDong> ThemAsync(
        HopDong hd, PhuLucLenh lenh, TrangThaiHopDong trangThai, NguonTaoHopDong nguon, int? quyetDinhId,
        CancellationToken ct, bool luu = true)
    {
        var stt = (await db.PhuLucHopDong.IgnoreQueryFilters().Where(p => p.HopDongId == hd.Id)
            .MaxAsync(p => (int?)p.SoThuTu, ct) ?? 0) + 1;
        var mau = await thamSo.LayGiaTriAsync(MaThamSo.HdDinhDangSoPhuLuc, null, ct);
        var pl = new PhuLucHopDong
        {
            HopDong = hd, HopDongId = hd.Id, SoThuTu = stt, SoPhuLuc = SoPhuLuc(mau, hd.SoHopDong, stt),
            NgayKy = lenh.NgayKy, NgayHieuLuc = lenh.NgayHieuLuc, TrangThai = trangThai, NguonTao = nguon,
            QuyetDinhId = quyetDinhId, LuongCoBanMoi = lenh.LuongCoBanMoi, LuongHieuQuaMoi = lenh.LuongHieuQuaMoi,
            LuongDongBaoHiemMoi = lenh.LuongDongBaoHiemMoi, ChucDanhMoiId = lenh.ChucDanhMoiId, NoiDung = lenh.NoiDung,
        };
        foreach (var p in lenh.PhuCap) pl.PhuCapDeXuat.Add(DeXuat(p));
        db.PhuLucHopDong.Add(pl);
        lichSu.PhuLuc(pl, HanhDongHopDong.CapNhat, null,
            nguon == NguonTaoHopDong.QuyetDinh ? "Sinh từ quyết định nhân sự" : null);
        if (!luu) return pl;
        try
        {
            await db.LuuCoKiemTraAsync(ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw new LoiNghiepVuException(DongThoi.MaLoi, "Hợp đồng vừa có phụ lục mới. Vui lòng thử lại.");
        }
        return pl;
    }

    public static PhuLucPhuCapDeXuat DeXuat(PhuCapLenh p) =>
        new() { LoaiPhuCapId = p.LoaiPhuCapId, SoTienMoi = p.SoTien, TyLeMoi = p.TyLe };

    /// <summary><c>{SoHD}</c> = số HĐ; phần số <c>{00}</c> = số thứ tự đủ chữ số (FR-PL-02).</summary>
    public static string SoPhuLuc(string? mau, string soHopDong, int soThuTu)
    {
        var m = string.IsNullOrWhiteSpace(mau) ? MauMacDinh : mau;
        var (tienTo, soChuSo) = MauSoHopDong.Tach(m.Replace("{SoHD}", soHopDong, StringComparison.Ordinal), 0);
        return tienTo + soThuTu.ToString(new string('0', soChuSo), System.Globalization.CultureInfo.InvariantCulture);
    }
}
