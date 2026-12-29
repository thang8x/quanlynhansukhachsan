using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong.TinhLuong;

public interface INapDuLieuLuong
{
    /// <summary>Nạp mọi đầu vào của kỳ bằng số truy vấn cố định (M6-AN-07 §4, không phụ thuộc số NV).</summary>
    Task<DuLieuKy> NapAsync(KyLuong ky, CancellationToken ct);
}

/// <summary>
/// Nạp dữ liệu tính lương: AsNoTracking + projection, chạy tuần tự trên một context (N1–N5).
/// Đặt ở Application (dùng <see cref="IAppDbContext"/>) thay vì Infrastructure như 04 §5 – ghi ở 06 §7.
/// </summary>
public sealed partial class NapDuLieuLuong(IAppDbContext db) : INapDuLieuLuong
{
    private static readonly TrangThaiHopDong[] TrangThaiTinh = [TrangThaiHopDong.HieuLuc, TrangThaiHopDong.HetHan, TrangThaiHopDong.ChamDut];

    public async Task<DuLieuKy> NapAsync(KyLuong kyLuong, CancellationToken ct)
    {
        var ky = new KyTinh(kyLuong.Id, kyLuong.Nam, kyLuong.Thang, kyLuong.TuNgay, kyLuong.DenNgay, kyLuong.QuyServiceCharge);
        var (tu, den, kyId) = (ky.TuNgay, ky.DenNgay, ky.KyLuongId);
        var cauHinh = await NapCauHinhAsync(den, ct);

        var cong = await db.BangCong.AsNoTracking().Where(b => b.KyLuongId == kyId)
            .Select(b => new
            {
                b.NhanVienId, Cong = new CongKy(b.NhomLaoDong, b.BoPhanId, b.CongChuan, b.CongThucTe, b.CongPhepNam, b.CongNghiBu,
                    b.CongNghiLe, b.CongViecRiengCoLuong, b.CongKhongLuong, b.CongOmDauThaiSan, b.GioLamThucTe, b.GioDem,
                    b.GioOT150, b.GioOT200, b.GioOT300, b.GioOTDem, b.GioOTPhatSinhChuaPhieu),
            })
            .ToDictionaryAsync(x => x.NhanVienId, x => x.Cong, ct);

        var bienDong = (await db.BienDongLuong.AsNoTracking().Where(b => b.KyLuongId == kyId)
                .Select(b => new { b.NhanVienId, b.KhoanLuongId, b.SoTien }).ToListAsync(ct))
            .ToLookup(b => b.NhanVienId, b => new BienDongTinh(b.KhoanLuongId, b.SoTien));
        var heSo = await db.HeSoHieuQuaThang.AsNoTracking().Where(h => h.KyLuongId == kyId)
            .ToDictionaryAsync(h => h.NhanVienId, h => h.HeSo, ct);
        var thanhToan = await NapThanhToanNghiAsync(kyId, tu, den, ct);

        // Tập NV: HĐ giao kỳ + NV đã nghỉ có biến động / thanh toán (02 §4.1).
        var them = bienDong.Select(g => g.Key).Concat(thanhToan.Keys).Distinct().ToList();
        var hopDong = (await db.HopDong.AsNoTracking()
                .Where(h => TrangThaiTinh.Contains(h.TrangThai) && h.NgayHieuLuc <= den
                    && ((h.NgayChamDut ?? h.NgayHetHan) == null || (h.NgayChamDut ?? h.NgayHetHan) >= tu || them.Contains(h.NhanVienId)))
                .Select(h => new
                {
                    h.NhanVienId,
                    Hd = new HopDongTinh(h.Id, h.SoHopDong, h.Loai, h.NgayHieuLuc, h.NgayChamDut ?? h.NgayHetHan, h.BoPhanId,
                        h.ChucDanhId, h.NhomLaoDong, h.HinhThucTraLuong, h.LuongCoBan, h.LuongHieuQua, h.LuongDongBaoHiem),
                })
                .ToListAsync(ct))
            .ToLookup(h => h.NhanVienId, h => h.Hd);
        var nvIds = hopDong.Select(g => g.Key).ToList();

        var nhanVien = await db.NhanVien.AsNoTracking().Where(n => nvIds.Contains(n.Id))
            .Select(n => new
            {
                n.Id, n.MaNhanVien, n.HoTen, n.TinhTrangCuTru, n.LaDoanVienCongDoan, NganHang = n.NganHang == null ? null : n.NganHang.Ten,
                n.SoTaiKhoan, n.BoPhanId, n.BoPhan.HuongServiceCharge, HeSoDiem = n.CapBac == null ? 0 : n.CapBac.HeSoDiemSVC,
            })
            .ToListAsync(ct);

        var hdIds = hopDong.SelectMany(g => g).Select(h => h.Id).ToList();
        var doan = (await db.LuongApDung.AsNoTracking()
                .Where(v => hdIds.Contains(v.HopDongId) && v.TuNgay <= den)
                .Select(v => new DoanGoc(v.NhanVienId, v.HopDongId, v.TuNgay, v.TuNgayKeTiep, v.NgayKetThucHopDong, v.LuongCoBan,
                    v.LuongHieuQua, v.LuongDongBaoHiem, v.HinhThucTraLuong, v.ChucDanhId))
                .ToListAsync(ct))
            .ToLookup(v => v.NhanVienId);

        var phuCap = (await db.HopDongPhuCap.AsNoTracking()
                .Where(p => hdIds.Contains(p.HopDongId) && (p.PhuLucHopDongId == null || p.PhuLucHopDong!.TrangThai == TrangThaiHopDong.HieuLuc))
                .Select(p => new
                {
                    p.HopDongId, Pc = new PhuCapTinh(p.LoaiPhuCapId, p.LoaiPhuCap.Ma, p.LoaiPhuCap.Ten, p.LoaiPhuCap.CachTinh,
                        p.LoaiPhuCap.DonViTinh, p.LoaiPhuCap.CoSoTinh, p.SoTien, p.TyLe, p.NgayHieuLuc, p.LoaiPhuCap.ChiuThue,
                        p.LoaiPhuCap.TinhBaoHiem, p.LoaiPhuCap.MucMienThue),
                })
                .ToListAsync(ct))
            .ToLookup(p => p.HopDongId, p => p.Pc);

        var ot = (await db.PhieuOTPhanDoan.AsNoTracking()
                .Where(p => p.NgayLich >= tu && p.NgayLich <= den && p.PhieuOT.TrangThai == TrangThaiDon.DaDuyet && p.PhieuOT.DaXacNhanGio)
                .Select(p => new { p.PhieuOT.NhanVienId, Ot = new DoanOTTinh(p.NgayLich, p.LoaiNgay, p.LaDem, p.SoGio, p.HeSo, p.PhieuOT.HinhThucBu) })
                .ToListAsync(ct))
            .ToLookup(p => p.NhanVienId, p => p.Ot);

        var doanCat = nvIds.ToDictionary(id => id, id => CatDoan(doan[id], hopDong[id], tu, den));
        var nhieuDoan = doanCat.Where(x => x.Value.Count > 1).Select(x => x.Key).ToList();
        var congNgay = nhieuDoan.Count == 0 ? [] : (await db.NgayCong.AsNoTracking()
                .Where(n => nhieuDoan.Contains(n.NhanVienId) && n.Ngay >= tu && n.Ngay <= den)
                .Select(n => new { n.NhanVienId, n.Ngay, Cong = n.SoCong + n.SoCongNghi }).ToListAsync(ct))
            .GroupBy(n => n.NhanVienId)
            .ToDictionary(g => g.Key, g => (IReadOnlyDictionary<DateOnly, decimal>)g.GroupBy(n => n.Ngay).ToDictionary(x => x.Key, x => x.Sum(n => n.Cong)));

        var npt = (await db.NguoiPhuThuoc.AsNoTracking()
                .Where(p => nvIds.Contains(p.NhanVienId) && p.GiamTruTuNgay <= den && (p.GiamTruDenNgay == null || p.GiamTruDenNgay >= tu)
                    && p.TrangThaiDangKy != TrangThaiDangKyNPT.NgungGiamTru)
                .GroupBy(p => p.NhanVienId).Select(g => new { g.Key, SoLuong = g.Count() }).ToListAsync(ct))
            .ToDictionary(x => x.Key, x => x.SoLuong);
        var camKet = (await db.HoSoThueNam.AsNoTracking().Where(h => h.Nam == ky.Nam && h.CamKet08 && nvIds.Contains(h.NhanVienId))
            .Select(h => h.NhanVienId).ToListAsync(ct)).ToHashSet();

        var ds = nhanVien.Select(n =>
        {
            var hds = hopDong[n.Id].ToList();
            var trongKy = hds.Where(h => h.NgayKetThuc is not DateOnly kt || kt >= tu).ToList();
            var hd = (trongKy.Count > 0 ? trongKy : hds).OrderBy(h => h.NgayHieuLuc).ThenBy(h => h.Id).Last();
            return new NhanVienTinh(n.Id, n.MaNhanVien, n.HoTen, n.TinhTrangCuTru, n.LaDoanVienCongDoan, n.NganHang, n.SoTaiKhoan,
                n.BoPhanId, n.HuongServiceCharge, n.HeSoDiem, hd, trongKy.Count, doanCat[n.Id],
                cong.GetValueOrDefault(n.Id), congNgay.GetValueOrDefault(n.Id), [.. phuCap[hd.Id]], [.. ot[n.Id]],
                thanhToan.GetValueOrDefault(n.Id) ?? ThanhToanNghiTinh.Khong, [.. bienDong[n.Id]],
                heSo.TryGetValue(n.Id, out var hs) ? hs : 1m, npt.GetValueOrDefault(n.Id), camKet.Contains(n.Id));
        }).ToList();

        return new DuLieuKy(ky, cauHinh.ThamSo, cauHinh.BieuThue, cauHinh.Khoan, ds, cauHinh.ThamSoGoc);
    }
}
