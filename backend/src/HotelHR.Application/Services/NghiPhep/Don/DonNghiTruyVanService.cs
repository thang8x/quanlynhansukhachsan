using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.Don;

/// <summary>Đọc đơn nghỉ (module-4/04 §2): danh sách, đơn của tôi, chi tiết, hàng chờ duyệt + nạp theo lô cho GraphQL.</summary>
public interface IDonNghiTruyVanService
{
    Task<IReadOnlyList<DonNghiPhepDto>> DanhSachAsync(BoLocDonNghi loc, CancellationToken ct = default);
    Task<IReadOnlyList<IDonTuChung>> CuaToiAsync(IReadOnlyList<LoaiDon>? loaiDon, IReadOnlyList<TrangThaiDon>? trangThai,
        int? nam, CancellationToken ct = default);
    /// <summary>null khi không tồn tại hoặc ngoài phạm vi (không lộ sự tồn tại).</summary>
    Task<DonNghiPhepDto?> ChiTietAsync(int id, CancellationToken ct = default);
    /// <summary>Đơn người xem duyệt được ở cấp hiện tại, cũ nhất trước.</summary>
    Task<IReadOnlyList<IDonTuChung>> ChoDuyetAsync(IReadOnlyList<LoaiDon>? loaiDon, int? boPhanId, CancellationToken ct = default);
    Task<ILookup<int, NgayTrongDonDto>> NgayTheoDonAsync(IReadOnlyList<int> donIds, CancellationToken ct = default);
    Task<ILookup<int, LichSuDuyetDto>> LichSuTheoDonAsync(IReadOnlyList<int> donIds, CancellationToken ct = default);
    Task<ILookup<int, ButToanNghiDto>> ButToanTheoDonAsync(IReadOnlyList<int> donIds, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, LoaiNghiPhepDto>> LoaiNghiTheoIdAsync(IReadOnlyList<int> ids, CancellationToken ct = default);
    /// <summary>Giấy tờ theo id đơn – đường dẫn tải qua nguồn tệp <c>giay-to-don</c> (kiểm DON.XEM theo đơn).</summary>
    Task<IReadOnlyDictionary<int, TaiLieuDto>> GiayToTheoDonAsync(IReadOnlyList<int> donIds, CancellationToken ct = default);
}

public sealed class DonNghiTruyVanService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, QuyenDonNghi quyen,
    TangCa.IPhieuOTTruyVanService phieuOT, CaLich.IDoiCaTruyVanService doiCa,
    ChamCong.IGiaiTrinhTruyVanService giaiTrinh) : IDonNghiTruyVanService
{
    private static readonly TrangThaiDon[] ChoDuyet = [TrangThaiDon.ChoDuyet, TrangThaiDon.ChoGMDuyet];

    public async Task<IReadOnlyList<DonNghiPhepDto>> DanhSachAsync(BoLocDonNghi loc, CancellationToken ct = default)
    {
        var nv = await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), DanhSachQuyen.DonXem, ct);
        if (loc.BoPhanId is int bp) nv = nv.Where(n => n.BoPhanId == bp);
        if (!string.IsNullOrWhiteSpace(loc.TimKiem))
        {
            var tk = loc.TimKiem.Trim();
            nv = nv.Where(n => n.HoTen.Contains(tk) || n.MaNhanVien.Contains(tk));
        }
        var nvIds = nv.Select(n => n.Id);
        var q = db.DonNghiPhep.AsNoTracking().Where(d => nvIds.Contains(d.NhanVienId));
        if (loc.NhanVienId is int id) q = q.Where(d => d.NhanVienId == id);
        if (loc.LoaiNghiPhepId is int loai) q = q.Where(d => d.LoaiNghiPhepId == loai);
        if (loc.TrangThai is { Count: > 0 } tt) q = q.Where(d => tt.Contains(d.TrangThai));
        if (loc.TuNgay is DateOnly tu) q = q.Where(d => d.DenNgay >= tu);
        if (loc.DenNgay is DateOnly den) q = q.Where(d => d.TuNgay <= den);
        return await SangDtoAsync(await q.OrderByDescending(d => d.NgayGui).ThenByDescending(d => d.Id).ToListAsync(ct), ct);
    }

    public async Task<IReadOnlyList<IDonTuChung>> CuaToiAsync(IReadOnlyList<LoaiDon>? loaiDon,
        IReadOnlyList<TrangThaiDon>? trangThai, int? nam, CancellationToken ct = default)
    {
        if (user.NhanVienId is not int me) return [];
        var ds = new List<IDonTuChung>();
        if (CoLoai(loaiDon, LoaiDon.NghiPhep))
        {
            var q = db.DonNghiPhep.AsNoTracking().Where(d => d.NhanVienId == me);
            if (trangThai is { Count: > 0 } tt) q = q.Where(d => tt.Contains(d.TrangThai));
            if (nam is int n) q = q.Where(d => d.TuNgay <= new DateOnly(n, 12, 31) && d.DenNgay >= new DateOnly(n, 1, 1));
            ds.AddRange(await SangDtoAsync(await q.ToListAsync(ct), ct));
        }
        if (CoLoai(loaiDon, LoaiDon.DangKyOT)) ds.AddRange(await phieuOT.CuaToiAsync(trangThai, nam, ct));
        if (CoLoai(loaiDon, LoaiDon.DoiCa)) ds.AddRange(await doiCa.CuaToiAsync(trangThai, nam, ct)); // M5 – 5B
        if (CoLoai(loaiDon, LoaiDon.GiaiTrinhChamCong)) ds.AddRange(await giaiTrinh.CuaToiAsync(trangThai, nam, ct)); // M5 – 5C
        return [.. ds.OrderByDescending(d => d.NgayGui).ThenByDescending(d => d.Id)];
    }

    public async Task<DonNghiPhepDto?> ChiTietAsync(int id, CancellationToken ct = default)
    {
        var don = await db.DonNghiPhep.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct);
        if (don is null) return null;
        var cuaToi = user.NhanVienId is int me && (me == don.NhanVienId || me == don.NguoiLapId);
        if (!cuaToi && !await phamVi.CoTrongPhamViAsync(don.NhanVienId, DanhSachQuyen.DonXem, ct)) return null;
        return (await SangDtoAsync([don], ct))[0];
    }

    public async Task<IReadOnlyList<IDonTuChung>> ChoDuyetAsync(IReadOnlyList<LoaiDon>? loaiDon, int? boPhanId,
        CancellationToken ct = default)
    {
        var ketQua = new List<IDonTuChung>();
        if (CoLoai(loaiDon, LoaiDon.NghiPhep)
            && await PhamViDuyetDon.NhanVienAsync(db, user, phamVi, boPhanId, ct) is { } nv)
        {
            var nvIds = nv.Select(n => n.Id);
            var ds = await db.DonNghiPhep.AsNoTracking()
                .Where(d => ChoDuyet.Contains(d.TrangThai) && nvIds.Contains(d.NhanVienId)).ToListAsync(ct);
            ketQua.AddRange((await SangDtoAsync(ds, ct)).Where(d => d.ThaoTac.Duyet));
        }
        if (CoLoai(loaiDon, LoaiDon.DangKyOT)) ketQua.AddRange(await phieuOT.ChoDuyetAsync(boPhanId, ct));
        if (CoLoai(loaiDon, LoaiDon.DoiCa)) ketQua.AddRange(await doiCa.ChoDuyetAsync(boPhanId, ct)); // M5 – 5B
        if (CoLoai(loaiDon, LoaiDon.GiaiTrinhChamCong)) ketQua.AddRange(await giaiTrinh.ChoDuyetAsync(boPhanId, ct)); // M5 – 5C
        return [.. ketQua.OrderBy(d => d.NgayGui).ThenBy(d => d.Id)];
    }

    public async Task<ILookup<int, NgayTrongDonDto>> NgayTheoDonAsync(IReadOnlyList<int> donIds, CancellationToken ct = default)
    {
        var ds = await db.DonNghiPhepNgay.AsNoTracking().Where(x => donIds.Contains(x.DonTuId))
            .OrderBy(x => x.Ngay).ToListAsync(ct);
        return ds.ToLookup(x => x.DonTuId,
            x => new NgayTrongDonDto(x.Ngay, LoaiNgayLich.LamViec, x.Buoi, x.SoNgay, x.SoGio, true));
    }

    public async Task<ILookup<int, LichSuDuyetDto>> LichSuTheoDonAsync(IReadOnlyList<int> donIds, CancellationToken ct = default)
    {
        var ds = await db.LichSuDuyet.AsNoTracking().Where(x => donIds.Contains(x.DonTuId))
            .OrderBy(x => x.ThoiDiem).ThenBy(x => x.Id)
            .Select(x => new LichSuDuyetDto(x.Id, x.DonTuId, x.HanhDong, x.TrangThaiTruoc, x.TrangThaiSau,
                x.NguoiThucHienId, x.ThoiDiem, x.GhiChu))
            .ToListAsync(ct);
        return ds.ToLookup(x => x.DonTuId);
    }

    public async Task<ILookup<int, ButToanNghiDto>> ButToanTheoDonAsync(IReadOnlyList<int> donIds, CancellationToken ct = default)
    {
        var ds = await db.SoDuNghi.AsNoTracking().Where(x => x.DonTuId != null && donIds.Contains(x.DonTuId.Value))
            .OrderBy(x => x.Id)
            .Select(x => new ButToanNghiDto(x.Id, x.LoaiQuy, x.LoaiButToan, x.SoLuong, x.NamPhep, x.NgayHieuLuc,
                x.NgayHetHan, x.DonTuId, x.ButToanGocId, x.GhiChu, x.NgayTao, x.NguoiTao))
            .ToListAsync(ct);
        return ds.ToLookup(x => x.DonTuId!.Value);
    }

    public async Task<IReadOnlyDictionary<int, LoaiNghiPhepDto>> LoaiNghiTheoIdAsync(IReadOnlyList<int> ids,
        CancellationToken ct = default) =>
        (await db.LoaiNghiPhep.AsNoTracking().Where(x => ids.Contains(x.Id)).ToListAsync(ct))
            .ToDictionary(x => x.Id, x => LoaiNghiPhepDto.Tu(x, daSuDung: true));

    public async Task<IReadOnlyDictionary<int, TaiLieuDto>> GiayToTheoDonAsync(IReadOnlyList<int> donIds,
        CancellationToken ct = default)
    {
        var ds = await db.DonTu.AsNoTracking().Where(d => donIds.Contains(d.Id) && d.TaiLieu != null)
            .Select(d => new { d.Id, TaiLieu = d.TaiLieu! }).ToListAsync(ct);
        return ds.ToDictionary(x => x.Id, x => TaiLieuDto.Tu(x.TaiLieu) with
        {
            DuongDanTai = DuongDanTep.Tep(NguonTepGiayToDon.MaLoai, x.Id),
        });
    }

    private static bool CoLoai(IReadOnlyList<LoaiDon>? loaiDon, LoaiDon loai) => loaiDon is not { Count: > 0 } || loaiDon.Contains(loai);

    private async Task<IReadOnlyList<DonNghiPhepDto>> SangDtoAsync(IReadOnlyList<DonNghiPhep> ds, CancellationToken ct)
    {
        var thaoTac = await quyen.TinhAsync([.. ds.Select(DonNghiAnhXa.ThongTin)], ct);
        return [.. ds.Select(d => DonNghiAnhXa.SangDto(d, thaoTac[d.Id]))];
    }
}
