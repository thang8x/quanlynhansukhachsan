using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.CapPhep;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.KyPhep;

/// <summary>
/// Tính dòng chốt kỳ phép năm N từ sổ cái (module-4/02 §8a). Phần dùng tồn được nhận biết qua <c>NgayHetHan</c> của bút toán
/// tạm giữ / trừ / hoàn (phân bổ ghi hạn tồn cho phần lấy từ năm trước, null cho phần năm hiện tại).
/// </summary>
public sealed class KyPhepNamTinhToan(IAppDbContext db, IThamSoService thamSo)
{
    private static readonly LoaiButToanNghi[] Dung =
        [LoaiButToanNghi.Tru, LoaiButToanNghi.HoanLai, LoaiButToanNghi.TamGiu, LoaiButToanNghi.HoanTamGiu];

    private sealed record ButToan(int NhanVienId, LoaiQuyNghi Quy, LoaiButToanNghi Loai, decimal SoLuong, int? NamPhep,
        DateOnly NgayHieuLuc, DateOnly? NgayHetHan, int? ButToanGocId, string? MaNguon);

    /// <summary>Dòng cho mọi NV có phát sinh trong năm N (hoặc chỉ <paramref name="nhanVienIds"/>), sắp theo mã NV.</summary>
    public async Task<IReadOnlyList<DongChotKyPhepDto>> TinhAsync(KyPhepNam ky, IReadOnlyCollection<int>? nhanVienIds,
        CancellationToken ct)
    {
        var nam = ky.Nam;
        var dau = new DateOnly(nam, 1, 1);
        var cuoi = new DateOnly(nam, 12, 31);
        var q = db.SoDuNghi.AsNoTracking().Where(x =>
            (x.LoaiQuy == LoaiQuyNghi.PhepNam && x.NamPhep == nam)
            || (x.LoaiQuy == LoaiQuyNghi.NghiBu && x.NgayHieuLuc >= dau && x.NgayHieuLuc <= cuoi));
        if (nhanVienIds is not null) q = q.Where(x => nhanVienIds.Contains(x.NhanVienId));
        var ds = await q.Select(x => new ButToan(x.NhanVienId, x.LoaiQuy, x.LoaiButToan, x.SoLuong, x.NamPhep,
            x.NgayHieuLuc, x.NgayHetHan, x.ButToanGocId, x.MaNguon)).ToListAsync(ct);
        var ids = ds.Select(x => x.NhanVienId).Distinct().ToList();
        var nvs = await db.NhanVien.AsNoTracking().Where(n => ids.Contains(n.Id)).OrderBy(n => n.MaNhanVien)
            .Select(n => new { n.Id, n.NgayVaoLam, CoBan = n.SoNgayPhepNamRieng ?? n.ChucDanh.SoNgayPhepNamCoBan })
            .ToListAsync(ct);
        var chuKy = await thamSo.LaySoNguyenAsync(MaThamSo.PhepThamNienSoNam, ct: ct);
        var daChotTon = ky.TrangThai == TrangThaiKyPhep.DaChotTon;

        var ketQua = new List<DongChotKyPhepDto>(nvs.Count);
        foreach (var nv in nvs)
        {
            var phep = ds.Where(x => x.NhanVienId == nv.Id && x.Quy == LoaiQuyNghi.PhepNam).ToList();
            var bu = ds.Where(x => x.NhanVienId == nv.Id && x.Quy == LoaiQuyNghi.NghiBu).ToList();
            var laQdt = (ButToan x) => x.Loai == LoaiButToanNghi.QuyDoiTienPhepTon
                || x.Loai == LoaiButToanNghi.DieuChinh && x.ButToanGocId != null;
            var daCap = phep.Where(x => x.Loai is LoaiButToanNghi.CapPhep or LoaiButToanNghi.DieuChinh && !laQdt(x))
                .Sum(x => x.SoLuong);
            var dungNam = -phep.Where(x => Dung.Contains(x.Loai) && x.NgayHetHan == null).Sum(x => x.SoLuong);
            var dungTon = -phep.Where(x => Dung.Contains(x.Loai) && x.NgayHetHan != null).Sum(x => x.SoLuong);
            var tonChuyen = daCap - dungNam;
            var quyDoi = -phep.Where(laQdt).Sum(x => x.SoLuong);
            var conLai = phep.Sum(x => x.SoLuong);
            var hanRieng = phep.Where(x => x.Loai is LoaiButToanNghi.CapPhep or LoaiButToanNghi.DieuChinh && x.SoLuong > 0 && x.NgayHetHan > ky.HanTon).Max(x => x.NgayHetHan);
            ketQua.Add(new DongChotKyPhepDto(
                nv.Id, KeHoachCapPhep.DinhMucNam(nv.CoBan, nv.NgayVaoLam, nam, chuKy), daCap, dungNam, tonChuyen,
                TonDaDung: dungTon,
                TonQuyDoiTien: daChotTon ? quyDoi : hanRieng is null ? Math.Max(0, conLai) : 0,
                GioBuQuyDoi: bu.Where(x => x.Loai == LoaiButToanNghi.QuyDoiOT).Sum(x => x.SoLuong),
                GioBuDaDung: -bu.Where(x => x.Loai is LoaiButToanNghi.Tru or LoaiButToanNghi.HoanLai).Sum(x => x.SoLuong),
                GioBuChuyenTien: -bu.Where(x => x.Loai == LoaiButToanNghi.ChuyenTienHetHan).Sum(x => x.SoLuong),
                GiaHanRieng: hanRieng is not null, HanRieng: hanRieng));
        }
        return ketQua;
    }

    public static TongChotKyPhepDto TongCong(IReadOnlyList<DongChotKyPhepDto> ds) => new(
        ds.Count, ds.Sum(x => x.DaCap), ds.Sum(x => x.DaDung), ds.Sum(x => x.TonChuyen), ds.Sum(x => x.TonDaDung ?? 0),
        ds.Sum(x => x.TonQuyDoiTien ?? 0), ds.Sum(x => x.GioBuQuyDoi), ds.Sum(x => x.GioBuDaDung),
        ds.Sum(x => x.GioBuChuyenTien), ds.Count(x => x.GiaHanRieng));
}
