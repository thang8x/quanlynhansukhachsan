using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.CaLich;

/// <summary>Ghi lịch làm việc (module-5/02 §3, 04 §4): sinh theo mẫu, phân tay theo lô, công bố. Lịch HC: <see cref="LichHanhChinhService"/>.</summary>
public interface ILichLamViecService
{
    Task<KetQuaSinhLichDto> XemTruocSinhAsync(SinhLichLenh lenh, CancellationToken ct = default);
    Task<KetQuaSinhLichDto> SinhTheoMauAsync(SinhLichLenh lenh, CancellationToken ct = default);
    Task<IReadOnlyList<KetQuaOLichDto>> PhanCaAsync(IReadOnlyList<OLichLenh> o, string? lyDo, CancellationToken ct = default);
    Task<KetQuaCongBoDto> CongBoAsync(int boPhanId, DateOnly tuNgay, DateOnly denNgay, bool xacNhanCanhBao,
        CancellationToken ct = default);
}

public sealed class LichLamViecService(IAppDbContext db, PhamViLich phamVi, NapRangBuocLich nap,
    ChamCong.INgayCongService ngayCong, TimeProvider time)
    : ILichLamViecService
{
    public const int SoOToiDa = 500;
    public const int DoDaiLyDo = 500;

    public Task<KetQuaSinhLichDto> XemTruocSinhAsync(SinhLichLenh lenh, CancellationToken ct = default) => SinhAsync(lenh, false, ct);

    public Task<KetQuaSinhLichDto> SinhTheoMauAsync(SinhLichLenh lenh, CancellationToken ct = default) => SinhAsync(lenh, true, ct);

    /// <summary>02 §3.2: duyệt kíp × NV × ngày, quyết định thêm / cập nhật / bỏ qua; không chặn vì ⛔ (chặn khi công bố).</summary>
    private async Task<KetQuaSinhLichDto> SinhAsync(SinhLichLenh lenh, bool ghi, CancellationToken ct)
    {
        await phamVi.DamBaoBoPhanAsync(lenh.BoPhanId, PhamViLich.QuanLy, ct);
        await phamVi.DamBaoKhoangAsync(lenh.TuNgay, lenh.DenNgay, ct);
        await db.DamBaoKyMoAsync(lenh.TuNgay, lenh.DenNgay, ct);

        var qKip = db.Kip.AsNoTracking().Include(k => k.MauXoayVong).ThenInclude(m => m.ChiTiet)
            .Where(k => k.BoPhanId == lenh.BoPhanId);
        if (lenh.KipIds is { Count: > 0 } chon) qKip = qKip.Where(k => chon.Contains(k.Id));
        var kips = (await qKip.ToListAsync(ct))
            .Select(k => new KipSinhLich(k.Id, k.NgayBatDauChuKy,
                [.. k.MauXoayVong.ChiTiet.Where(c => !c.DaXoa).OrderBy(c => c.NgayThu).Select(c => c.CaId)]))
            .Where(k => k.CaTheoNgay.Count > 0).ToList();
        var kipIds = kips.Select(k => k.KipId).ToList();
        var nv = await db.NhanVien.AsNoTracking()
            .Where(n => n.KipId != null && kipIds.Contains(n.KipId.Value) && n.BoPhanId == lenh.BoPhanId
                && n.TrangThai != TrangThaiNhanVien.DaNghiViec)
            .Select(n => new { n.Id, KipId = n.KipId!.Value, n.NgayVaoLam, n.NgayNghiViec }).ToListAsync(ct);
        var ids = nv.Select(n => n.Id).ToList();
        var hienCo = (ghi
                ? await db.LichLamViec.Where(l => ids.Contains(l.NhanVienId) && l.Ngay >= lenh.TuNgay && l.Ngay <= lenh.DenNgay).ToListAsync(ct)
                : await db.LichLamViec.AsNoTracking().Where(l => ids.Contains(l.NhanVienId) && l.Ngay >= lenh.TuNgay && l.Ngay <= lenh.DenNgay).ToListAsync(ct))
            .ToDictionary(l => (l.NhanVienId, l.Ngay));

        int them = 0, capNhat = 0, boQua = 0;
        var doi = new List<OLichDuKien>();
        foreach (var n in nv)
        {
            var kip = kips.First(k => k.KipId == n.KipId);
            if (SinhLich.KhoangLamViec(lenh.TuNgay, lenh.DenNgay, n.NgayVaoLam, n.NgayNghiViec) is not { } kh) continue;
            for (var ngay = kh.Tu; ngay <= kh.Den; ngay = ngay.AddDays(1))
            {
                var caId = SinhLich.CaCuaNgay(kip, ngay);
                var dong = hienCo.GetValueOrDefault((n.Id, ngay));
                var hd = SinhLich.QuyetDinh(dong is null ? null : new DongLichHienCo(dong.Id, dong.TrangThai, dong.Nguon, dong.CaId),
                    caId, lenh.GhiDeNhap);
                if (hd == HanhDongSinh.BoQua) { boQua++; continue; }
                doi.Add(new OLichDuKien(n.Id, ngay, caId));
                if (hd == HanhDongSinh.Them) them++; else capNhat++;
                if (!ghi) continue;
                if (dong is null)
                    db.LichLamViec.Add(new LichLamViec
                    {
                        NhanVienId = n.Id, Ngay = ngay, CaId = caId, TrangThai = TrangThaiLich.Nhap, Nguon = NguonLich.MauXoayVong, KipId = kip.KipId,
                    });
                else (dong.CaId, dong.Nguon, dong.KipId) = (caId, NguonLich.MauXoayVong, kip.KipId);
            }
        }
        var viPham = doi.Count == 0 ? [] : RangBuocLich.Kiem(await nap.NapAsync([lenh.BoPhanId], ids, lenh.TuNgay, lenh.DenNgay, ct), doi);
        if (ghi) await db.LuuCoKiemTraAsync(ct);
        return new KetQuaSinhLichDto(them, capNhat, boQua,
            viPham.Count(v => v.Muc == MucRangBuoc.Chan), viPham.Count(v => v.Muc == MucRangBuoc.CanhBao));
    }

    /// <summary>02 §3.4: kiểm từng ô; ô ⛔ không lưu, ô hợp lệ lưu kèm ⚠️ – không rollback cả lô.</summary>
    public async Task<IReadOnlyList<KetQuaOLichDto>> PhanCaAsync(IReadOnlyList<OLichLenh> o, string? lyDo,
        CancellationToken ct = default)
    {
        var ds = (o ?? []).GroupBy(x => (x.NhanVienId, x.Ngay)).Select(g => g.Last()).ToList();
        if (ds.Count == 0) return [];
        if (ds.Count > SoOToiDa) throw new LoiNghiepVuException(KiemTra.MaLoi, $"Tối đa {SoOToiDa} ô mỗi lần lưu.");
        var ly = KiemTra.TuyChon(lyDo, "lý do", DoDaiLyDo);
        var nvIds = ds.Select(x => x.NhanVienId).Distinct().ToList();
        var boPhan = await db.NhanVien.AsNoTracking().Where(n => nvIds.Contains(n.Id)).ToDictionaryAsync(n => n.Id, n => n.BoPhanId, ct);
        if (boPhan.Count != nvIds.Count)
            throw new LoiNghiepVuException(PhamViCaLich.KhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        foreach (var bp in boPhan.Values.Distinct()) await phamVi.DamBaoBoPhanAsync(bp, PhamViLich.QuanLy, ct);

        var tu = ds.Min(x => x.Ngay);
        var den = ds.Max(x => x.Ngay);
        var dong = (await db.LichLamViec.Where(l => nvIds.Contains(l.NhanVienId) && l.Ngay >= tu && l.Ngay <= den).ToListAsync(ct))
            .ToDictionary(l => (l.NhanVienId, l.Ngay));
        var duLieu = await nap.NapAsync([.. boPhan.Values.Distinct()], nvIds, tu, den, ct);
        var viPham = RangBuocLich.Kiem(duLieu, [.. ds.Select(x => new OLichDuKien(x.NhanVienId, x.Ngay, x.CaId))])
            .Where(v => v.NhanVienId is not null).ToLookup(v => (v.NhanVienId!.Value, v.Ngay!.Value));
        var homNay = time.HomNay();
        var toanKs = phamVi.LaToanKs(PhamViLich.QuanLy);

        var kq = new List<KetQuaOLichDto>(ds.Count);
        foreach (var x in ds)
        {
            var cu = dong.GetValueOrDefault((x.NhanVienId, x.Ngay));
            var vp = viPham[(x.NhanVienId, x.Ngay)].ToList();
            var loi = cu?.TrangThai == TrangThaiLich.DaKhoa ? "E7005"
                : cu?.TrangThai == TrangThaiLich.DaCongBo && x.Ngay < homNay ? (toanKs ? (ly is null ? "E7026" : null) : "E8011")
                : x.CaId is int caId && !duLieu.Ca.ContainsKey(caId) ? "E0012"
                : vp.FirstOrDefault(v => v.Muc == MucRangBuoc.Chan)?.MaThongBao;
            if (loi is null) Ghi(x, cu, ly);
            kq.Add(new KetQuaOLichDto(x.NhanVienId, x.Ngay, loi is null, loi, vp));
        }
        await db.LuuCoKiemTraAsync(ct);
        // 02 §4.6: sửa lịch ⇒ tính lại NV × ngày đổi (± 1 cho ca qua đêm).
        var daLuu = kq.Where(k => k.ThanhCong).ToList();
        if (daLuu.Count > 0)
            await ngayCong.TinhLaiAsync([.. daLuu.Select(k => k.NhanVienId).Distinct()],
                daLuu.Min(k => k.Ngay).AddDays(-1), daLuu.Max(k => k.Ngay).AddDays(1), ct);
        return kq;
    }

    private void Ghi(OLichLenh x, LichLamViec? cu, string? lyDo)
    {
        if (x.CaId is not int caId)
        {
            if (cu is not null) db.LichLamViec.Remove(cu);
            return;
        }
        if (cu is null)
        {
            db.LichLamViec.Add(new LichLamViec
            {
                NhanVienId = x.NhanVienId, Ngay = x.Ngay, CaId = caId, TrangThai = TrangThaiLich.Nhap, Nguon = NguonLich.PhanTay,
            });
            return;
        }
        if (cu.CaId == caId) return;
        (cu.CaId, cu.Nguon, cu.KipId) = (caId, NguonLich.PhanTay, null);
        if (cu.TrangThai != TrangThaiLich.DaCongBo) return;
        cu.DaThayDoiSauCongBo = true;
        if (lyDo is not null) cu.GhiChu = lyDo;
    }

    /// <summary>02 §3.6: còn ⛔ ⇒ E8012; có ⚠️ chưa xác nhận ⇒ LICH_CON_CANH_BAO (Q8001); đủ ⇒ Nhap → DaCongBo.</summary>
    public async Task<KetQuaCongBoDto> CongBoAsync(int boPhanId, DateOnly tuNgay, DateOnly denNgay, bool xacNhanCanhBao,
        CancellationToken ct = default)
    {
        await phamVi.DamBaoBoPhanAsync(boPhanId, PhamViLich.QuanLy, ct);
        await phamVi.DamBaoKhoangAsync(tuNgay, denNgay, ct);
        var nhap = await db.LichLamViec
            .Where(l => l.TrangThai == TrangThaiLich.Nhap && l.Ngay >= tuNgay && l.Ngay <= denNgay
                && (l.BoPhanLamViecId == boPhanId || (l.BoPhanLamViecId == null && l.NhanVien.BoPhanId == boPhanId)))
            .ToListAsync(ct);
        if (nhap.Count == 0) return new KetQuaCongBoDto(0, []);

        var duLieu = await nap.NapAsync([boPhanId], [.. nhap.Select(l => l.NhanVienId).Distinct()], tuNgay, denNgay, ct);
        var oNhap = nhap.Select(l => (l.NhanVienId, l.Ngay)).ToHashSet();
        var viPham = RangBuocLich.Kiem(duLieu, [], (tuNgay, denNgay))
            .Where(v => v.NhanVienId is null || oNhap.Contains((v.NhanVienId.Value, v.Ngay!.Value))).ToList();
        var chan = viPham.Where(v => v.Muc == MucRangBuoc.Chan).Select(v => (v.NhanVienId, v.Ngay)).Distinct().Count();
        if (chan > 0)
            throw new LoiNghiepVuException(MaLoiCaLich.LichConViPhamChan, "Lịch còn ô vi phạm chặn – sửa trước khi công bố.", [$"{chan}"]);
        var canhBao = viPham.Where(v => v.Muc == MucRangBuoc.CanhBao).Select(v => v.MaThongBao).Distinct().Order().ToList();
        if (canhBao.Count > 0 && !xacNhanCanhBao)
            throw new LoiNghiepVuException(MaLoiCaLich.LichConCanhBao, "Lịch còn cảnh báo – xác nhận để công bố.", canhBao);

        var bayGio = time.GetUtcNow().UtcDateTime;
        foreach (var l in nhap) (l.TrangThai, l.ThoiDiemCongBo) = (TrangThaiLich.DaCongBo, bayGio);
        await db.LuuCoKiemTraAsync(ct);
        await ngayCong.TinhLaiAsync([.. nhap.Select(l => l.NhanVienId).Distinct()], tuNgay.AddDays(-1), denNgay.AddDays(1), ct);
        return new KetQuaCongBoDto(nhap.Count, canhBao);
    }
}
