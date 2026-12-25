using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.CapPhep;
using HotelHR.Application.Services.NghiPhep.NghiBu;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.SoDu;

/// <summary>Đọc số dư / sổ bút toán (module-4/04 §2, FR-SD-01..02) – lọc theo phạm vi <c>DON.XEM</c>.</summary>
public interface ISoDuNghiTruyVanService
{
    Task<SoDuNghiDto> CuaToiAsync(int? nam, CancellationToken ct = default);
    Task<SoDuNghiDto> CuaNhanVienAsync(int nhanVienId, int? nam, CancellationToken ct = default);
    /// <summary>Tính trong bộ nhớ cho NV trong phạm vi (quy mô KS vài trăm NV) rồi phân trang.</summary>
    Task<IReadOnlyList<SoDuNghiDto>> DanhSachAsync(BoLocSoDuNghi loc, CancellationToken ct = default);
    Task<IQueryable<ButToanNghiDto>> SoButToanAsync(int nhanVienId, LoaiQuyNghi? loaiQuy, int? namPhep,
        CancellationToken ct = default);
    /// <summary>Tính số dư cho danh sách NV (dùng chung với Dashboard / kỳ phép năm).</summary>
    Task<IReadOnlyDictionary<int, SoDuNghiDto>> TinhAsync(IReadOnlyCollection<int> nhanVienIds, int nam,
        CancellationToken ct = default);
}

public sealed class SoDuNghiTruyVanService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, ISoDuNghiService soDu, IThamSoService thamSo,
    INghiBuService nghiBu, TimeProvider time) : ISoDuNghiTruyVanService
{
    public async Task<SoDuNghiDto> CuaToiAsync(int? nam, CancellationToken ct = default)
    {
        var nvId = user.NhanVienId
            ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Tài khoản chưa liên kết hồ sơ nhân viên.");
        return (await TinhAsync([nvId], nam ?? time.HomNay().Year, ct))[nvId];
    }

    public async Task<SoDuNghiDto> CuaNhanVienAsync(int nhanVienId, int? nam, CancellationToken ct = default)
    {
        await phamVi.DamBaoTrongPhamViAsync(nhanVienId, DanhSachQuyen.DonXem, ct);
        var kq = await TinhAsync([nhanVienId], nam ?? time.HomNay().Year, ct);
        return kq.TryGetValue(nhanVienId, out var dto)
            ? dto
            : throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Nhân viên không tồn tại.");
    }

    public async Task<IReadOnlyList<SoDuNghiDto>> DanhSachAsync(BoLocSoDuNghi loc, CancellationToken ct = default)
    {
        var q = await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), DanhSachQuyen.DonXem, ct);
        if (loc.BoPhanId is int bp) q = q.Where(n => n.BoPhanId == bp);
        if (!string.IsNullOrWhiteSpace(loc.TimKiem))
        {
            var tk = loc.TimKiem.Trim();
            q = q.Where(n => n.HoTen.Contains(tk) || n.MaNhanVien.Contains(tk));
        }
        var cuoiNam = new DateOnly(loc.Nam, 12, 31);
        var ids = await q.Where(n => n.NgayVaoLam <= cuoiNam
                && (n.TrangThai != TrangThaiNhanVien.DaNghiViec || n.NgayNghiViec >= new DateOnly(loc.Nam, 1, 1)))
            .OrderBy(n => n.MaNhanVien).Select(n => n.Id).ToListAsync(ct);
        var kq = await TinhAsync(ids, loc.Nam, ct);
        var homNay = time.HomNay();
        var nguong = homNay.AddDays(await thamSo.LaySoNguyenAsync(MaThamSo.NghiBuSapHetHanNgay, ct: ct));
        return [.. ids.Select(id => kq[id])
            .Where(x => loc.SapMatTon != true || x.TonNamTruoc > 0 && x.HanTon >= homNay && x.HanTon <= nguong)
            .Where(x => loc.NghiBuSapHetHan != true || x.NghiBuSapHetHan > 0)];
    }

    public async Task<IQueryable<ButToanNghiDto>> SoButToanAsync(int nhanVienId, LoaiQuyNghi? loaiQuy, int? namPhep,
        CancellationToken ct = default)
    {
        await phamVi.DamBaoTrongPhamViAsync(nhanVienId, DanhSachQuyen.DonXem, ct);
        var q = db.SoDuNghi.AsNoTracking().Where(x => x.NhanVienId == nhanVienId);
        if (loaiQuy is LoaiQuyNghi quy) q = q.Where(x => x.LoaiQuy == quy);
        if (namPhep is int nam) q = q.Where(x => x.NamPhep == nam);
        return q.OrderByDescending(x => x.NgayHieuLuc).ThenByDescending(x => x.Id)
            .Select(x => new ButToanNghiDto(x.Id, x.LoaiQuy, x.LoaiButToan, x.SoLuong, x.NamPhep, x.NgayHieuLuc,
                x.NgayHetHan, x.DonTuId, x.ButToanGocId, x.GhiChu, x.NgayTao, x.NguoiTao));
    }

    public async Task<IReadOnlyDictionary<int, SoDuNghiDto>> TinhAsync(IReadOnlyCollection<int> nhanVienIds, int nam,
        CancellationToken ct = default)
    {
        var ids = nhanVienIds.Distinct().ToList();
        if (ids.Count == 0) return new Dictionary<int, SoDuNghiDto>();
        var dsNv = await db.NhanVien.AsNoTracking().Where(n => ids.Contains(n.Id))
            .Select(n => new { n.Id, n.NgayVaoLam, CoBan = n.SoNgayPhepNamRieng ?? n.ChucDanh.SoNgayPhepNamCoBan })
            .ToListAsync(ct);
        var phep = await db.SoDuNghi.AsNoTracking()
            .Where(x => ids.Contains(x.NhanVienId) && x.LoaiQuy == LoaiQuyNghi.PhepNam
                && (x.NamPhep == nam || x.NamPhep == nam - 1))
            .Select(x => new { x.NhanVienId, x.NamPhep, x.LoaiButToan, x.SoLuong })
            .ToListAsync(ct);
        var chuKy = await thamSo.LaySoNguyenAsync(MaThamSo.PhepThamNienSoNam, ct: ct);
        var hanTon = await soDu.HanTonAsync(nam - 1, ct);
        var homNay = time.HomNay();
        var nguong = homNay.AddDays(await thamSo.LaySoNguyenAsync(MaThamSo.NghiBuSapHetHanNgay, ct: ct));
        var duKien = await nghiBu.DuKienAsync(ids, ct);

        var ketQua = new Dictionary<int, SoDuNghiDto>(dsNv.Count);
        foreach (var nv in dsNv)
        {
            var nay = phep.Where(x => x.NhanVienId == nv.Id && x.NamPhep == nam).ToList();
            decimal Tong(params LoaiButToanNghi[] loai) => nay.Where(x => loai.Contains(x.LoaiButToan)).Sum(x => x.SoLuong);
            var ton = phep.Where(x => x.NhanVienId == nv.Id && x.NamPhep == nam - 1).Sum(x => x.SoLuong);
            var nguon = (await soDu.NguonNghiBuAsync(nv.Id, ct: ct)).Where(n => n.HanDung >= homNay).ToList();
            ketQua[nv.Id] = new SoDuNghiDto(
                nv.Id, nam,
                DinhMuc: KeHoachCapPhep.DinhMucNam(nv.CoBan, nv.NgayVaoLam, nam, chuKy),
                DaCap: Tong(LoaiButToanNghi.CapPhep, LoaiButToanNghi.DieuChinh),
                DaDung: -Tong(LoaiButToanNghi.Tru, LoaiButToanNghi.HoanLai),
                ChoDuyet: -Tong(LoaiButToanNghi.TamGiu, LoaiButToanNghi.HoanTamGiu),
                ConLai: nay.Sum(x => x.SoLuong),
                TonNamTruoc: Math.Max(0, ton),
                HanTon: hanTon,
                NghiBuConLai: nguon.Sum(n => n.ConLai),
                NghiBuDuKien: duKien.GetValueOrDefault(nv.Id),
                NghiBuSapHetHan: nguon.Where(n => n.HanDung <= nguong).Sum(n => n.ConLai),
                NguonNghiBu: nguon);
        }
        return ketQua;
    }
}
