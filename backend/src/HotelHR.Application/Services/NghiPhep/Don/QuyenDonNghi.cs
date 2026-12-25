using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.Don;

/// <summary>Thông tin tối thiểu của đơn để tính quyền thao tác.</summary>
public sealed record DonThongTin(int Id, int NhanVienId, int? NguoiLapId, TrangThaiDon TrangThai, DateOnly TuNgay,
    DateOnly DenNgay, decimal SoNgay);

/// <summary>Ngữ cảnh quyền nạp một lần cho một lô đơn (phạm vi duyệt, TBP, người duyệt cấp 1, kỳ chốt).</summary>
public sealed class BoiCanhQuyenDon
{
    public required int? NguoiDungId { get; init; }
    public required int? NhanVienCuaToi { get; init; }
    public required bool DuyetToanKs { get; init; }
    public required IReadOnlySet<int> TrongPhamViDuyet { get; init; }
    public required IReadOnlySet<int> TrongPhamViCap2 { get; init; }
    public required IReadOnlySet<int> LaTruongBoPhan { get; init; }
    public required IReadOnlyDictionary<int, int> NguoiDuyetCap1 { get; init; }
    public required IReadOnlyList<(DateOnly TuNgay, DateOnly DenNgay)> KhoangChot { get; init; }
    public required DateOnly HomNay { get; init; }

    public bool LaNguoiGui(DonThongTin d) => NhanVienCuaToi == d.NhanVienId;
    public bool LaNguoiLap(DonThongTin d) => d.NguoiLapId is int l && NhanVienCuaToi == l;
    public bool KyMo(DonThongTin d) => !KhoangChot.Any(k => k.TuNgay <= d.DenNgay && d.TuNgay <= k.DenNgay);
    public bool CoQuyenDuyetNv(DonThongTin d) => TrongPhamViDuyet.Contains(d.NhanVienId);

    /// <summary>Có quyền duyệt cấp hiện tại (chưa xét tự duyệt). Đơn của TBP chính bộ phận ⇒ chỉ HR (toàn KS).</summary>
    public bool CoQuyenCapHienTai(DonThongTin d) => d.TrangThai switch
    {
        TrangThaiDon.ChoDuyet => CoQuyenDuyetNv(d) && (!LaTruongBoPhan.Contains(d.NhanVienId) || DuyetToanKs),
        TrangThaiDon.ChoGMDuyet => TrongPhamViCap2.Contains(d.NhanVienId),
        _ => false,
    };

    /// <summary>Người xem là NV / người lập / người đã duyệt cấp 1 (BR không tự duyệt).</summary>
    public bool TuDuyet(DonThongTin d) => LaNguoiGui(d) || LaNguoiLap(d)
        || d.TrangThai == TrangThaiDon.ChoGMDuyet && NguoiDuyetCap1.TryGetValue(d.Id, out var c1) && c1 == NguoiDungId;

    public ThaoTacDonDto Tinh(DonThongTin d)
    {
        var cho = d.TrangThai is TrangThaiDon.ChoDuyet or TrangThaiDon.ChoGMDuyet;
        var cuaToi = LaNguoiGui(d) || LaNguoiLap(d);
        var kyMo = KyMo(d);
        var duyet = cho && CoQuyenCapHienTai(d) && !TuDuyet(d);
        var huy = kyMo && (cho ? cuaToi
            : d.TrangThai == TrangThaiDon.DaDuyet && (HomNay < d.TuNgay
                ? cuaToi || CoQuyenDuyetNv(d)
                : CoQuyenDuyetNv(d) && !LaNguoiGui(d)));
        var rutNgan = d.TrangThai == TrangThaiDon.DaDuyet && kyMo && CoQuyenDuyetNv(d) && !LaNguoiGui(d)
            && (d.DenNgay > d.TuNgay || d.SoNgay > 0.5m);
        var boSung = kyMo && d.TrangThai is not (TrangThaiDon.TuChoi or TrangThaiDon.DaHuy) && (cuaToi || CoQuyenDuyetNv(d));
        return new ThaoTacDonDto(duyet, duyet, huy, rutNgan, cho && cuaToi && kyMo, false, false, boSung);
    }
}

/// <summary>Nạp <see cref="BoiCanhQuyenDon"/> cho người dùng hiện tại (module-4/02 §4.3–4.4a).</summary>
public sealed class QuyenDonNghi(IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, TimeProvider time)
{
    public async Task<BoiCanhQuyenDon> TaiAsync(IReadOnlyCollection<DonThongTin> ds, CancellationToken ct)
    {
        var nvIds = ds.Select(d => d.NhanVienId).Distinct().ToList();
        var donIds = ds.Select(d => d.Id).ToList();
        var duyet = await TrongPhamViAsync(nvIds, DanhSachQuyen.DonDuyet, ct);
        var cap2 = await TrongPhamViAsync(nvIds, DanhSachQuyen.DonDuyetCap2, ct);
        var tbp = await db.NhanVien.AsNoTracking()
            .Where(n => nvIds.Contains(n.Id) && db.BoPhan.Any(b => b.Id == n.BoPhanId && b.TruongBoPhanId == n.Id))
            .Select(n => n.Id).ToListAsync(ct);
        var cap1 = await db.LichSuDuyet.AsNoTracking()
            .Where(l => donIds.Contains(l.DonTuId) && l.HanhDong == HanhDongDuyet.Duyet
                && l.TrangThaiSau == TrangThaiDon.ChoGMDuyet)
            .Select(l => new { l.DonTuId, l.Id, l.NguoiThucHienId }).ToListAsync(ct);
        var khoang = ds.Count == 0 ? []
            : await db.KhoangDaChotAsync(ds.Min(d => d.TuNgay), ds.Max(d => d.DenNgay), ct);
        return new BoiCanhQuyenDon
        {
            NguoiDungId = user.Id,
            NhanVienCuaToi = user.NhanVienId,
            DuyetToanKs = user.PhamVi(DanhSachQuyen.DonDuyet) == PhamViDuLieu.ToanKhachSan,
            TrongPhamViDuyet = duyet,
            TrongPhamViCap2 = cap2,
            LaTruongBoPhan = tbp.ToHashSet(),
            NguoiDuyetCap1 = cap1.GroupBy(x => x.DonTuId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Id).First().NguoiThucHienId),
            KhoangChot = khoang,
            HomNay = time.HomNay(),
        };
    }

    public async Task<IReadOnlyDictionary<int, ThaoTacDonDto>> TinhAsync(IReadOnlyCollection<DonThongTin> ds,
        CancellationToken ct)
    {
        var bc = await TaiAsync(ds, ct);
        return ds.ToDictionary(d => d.Id, bc.Tinh);
    }

    private async Task<IReadOnlySet<int>> TrongPhamViAsync(List<int> nvIds, string quyen, CancellationToken ct)
    {
        if (phamVi.PhamVi(quyen) is null || nvIds.Count == 0) return new HashSet<int>();
        var q = await phamVi.LocTheoPhamViAsync(db.NhanVien.AsNoTracking(), quyen, ct);
        return (await q.Where(n => nvIds.Contains(n.Id)).Select(n => n.Id).ToListAsync(ct)).ToHashSet();
    }
}
