using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.DinhBienMua;

/// <summary>Định biên đề xuất (BR-DX-01..04, API-DB-06/07): xem <c>CA.QUAN_LY</c> phạm vi bộ phận; áp dụng chỉ HR (toàn KS – Q-M5-43).</summary>
public interface IDeXuatDinhBienService
{
    Task<KetQuaDeXuatDinhBienDto> DeXuatAsync(int boPhanId, int? muaKinhDoanhId, int? nam, CancellationToken ct = default);
    Task<IReadOnlyList<DinhBienDto>> ApDungAsync(int boPhanId, int? muaKinhDoanhId, IReadOnlyList<DongApDungLenh> dong,
        CancellationToken ct = default);
}

public sealed class DeXuatDinhBienService(IAppDbContext db, ICurrentUser user, PhamViCaLich phamVi, IThamSoService thamSo,
    IDinhBienService dinhBien, TimeProvider time) : IDeXuatDinhBienService
{
    public const int SoNgayLamMoiTuan = 6;
    private static readonly LoaiNgay[] CacLoai = [LoaiNgay.NgayThuong, LoaiNgay.CuoiTuan, LoaiNgay.NgayLe];

    public async Task<KetQuaDeXuatDinhBienDto> DeXuatAsync(int boPhanId, int? muaKinhDoanhId, int? nam, CancellationToken ct = default)
    {
        await phamVi.DamBaoQuanLyAsync(boPhanId, ct);
        var namTinh = nam ?? time.HomNay().Year;
        if (namTinh is < 2000 or > 2100) throw new LoiNghiepVuException(KiemTra.MaLoi, "Năm không hợp lệ.");
        if (muaKinhDoanhId is int m && !await db.MuaKinhDoanh.AnyAsync(x => x.Id == m, ct))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Mùa kinh doanh không tồn tại.");

        var tu = new DateOnly(namTinh, 1, 1);
        var den = new DateOnly(namTinh, 12, 31);
        var dinhMuc = await DinhMucNangSuatService.TaiAsync(db, boPhanId, den, ct)
            ?? throw ThieuDuLieu("Bộ phận chưa có định mức năng suất.");
        var mua = await db.MuaKinhDoanh.AsNoTracking().Where(x => x.DangHoatDong)
            .Select(x => new MuaTra(x.Id, x.TuNgay, x.DenNgay, x.UuTien, x.LapHangNam)).ToListAsync(ct);
        var keHoach = await db.KeHoachCongSuat.AsNoTracking().Where(k => !k.LaThucTe && k.Ngay >= tu && k.Ngay <= den).ToListAsync(ct);
        var ngayLe = (await db.NgayLe.AsNoTracking().Where(n => n.Ngay >= tu && n.Ngay <= den).Select(n => n.Ngay).ToListAsync(ct)).ToHashSet();

        var ngay = new List<DeXuatNgayDto>();
        foreach (var k in keHoach.Where(k => BangDinhBien.MuaCuaNgay(mua, k.Ngay)?.Id == muaKinhDoanhId).OrderBy(k => k.Ngay))
        {
            if (ChiSo(k, dinhMuc.ChiSoDan) is not int chiSo) continue;
            var loai = DinhBienService.LoaiCuaNgay(k.Ngay, ngayLe);
            ngay.AddRange(dinhMuc.Ca.Select(c => new DeXuatNgayDto(k.Ngay, loai, chiSo, c.Ca.Id,
                TinhDinhBienMua.DeXuatNgay(chiSo, c.TyLePhanBo, dinhMuc.NangSuatMoiNguoiCa, c.SanToiThieu))));
        }
        if (ngay.Count == 0) throw ThieuDuLieu("Chưa có kế hoạch công suất cho khoảng tính.");

        var p = await thamSo.LaySoNguyenAsync(MaThamSo.DinhBienPhanVi, ct: ct);
        var hienHanh = (await dinhBien.DanhSachAsync(boPhanId, muaKinhDoanhId, ct)).ToDictionary(d => (d.Ca.Id, d.LoaiNgay), d => d.SoNguoiToiThieu);
        var o = (from c in dinhMuc.Ca
                 from loai in CacLoai
                 let ds = ngay.Where(n => n.CaId == c.Ca.Id && n.LoaiNgay == loai).Select(n => n.SoNguoi).ToList()
                 select new ODeXuatDinhBienDto(c.Ca.Id, loai, hienHanh.TryGetValue((c.Ca.Id, loai), out var h) ? h : null,
                     ds.Count == 0 ? c.SanToiThieu : TinhDinhBienMua.PhanVi(ds, p), ds.Count)).ToList();

        var soNv = await db.NhanVien.CountAsync(n => n.BoPhanId == boPhanId && n.NhomLaoDong == NhomLaoDong.XoayCa
            && n.TrangThai != TrangThaiNhanVien.DaNghiViec, ct);
        var nguong = await thamSo.LaySoNguyenAsync(MaThamSo.DinhBienNguongThieuNs, ct: ct);
        var khaNang = TinhKhaNang(o, soNv);
        IReadOnlyList<string> canhBao = khaNang.TyLeThieu > nguong ? [MaLoiDinhBienMua.CanhBaoVuotKhaNang] : [];
        return new KetQuaDeXuatDinhBienDto(boPhanId, muaKinhDoanhId, namTinh, [.. dinhMuc.Ca.Select(c => c.Ca)], o, ngay, khaNang, canhBao);
    }

    public async Task<IReadOnlyList<DinhBienDto>> ApDungAsync(int boPhanId, int? muaKinhDoanhId, IReadOnlyList<DongApDungLenh> dong,
        CancellationToken ct = default)
    {
        await phamVi.DamBaoQuanLyAsync(null, ct);
        var ds = dong ?? [];
        if (ds.Count == 0 || ds.GroupBy(d => (d.CaId, d.LoaiNgay)).Any(g => g.Count() > 1))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Danh sách ô áp dụng rỗng hoặc trùng ca × loại ngày.");
        return await db.TrongTransactionAsync(async c =>
        {
            // Chỉ ghi đè các ô được chọn; ô khác của cùng mùa giữ nguyên (BR-DX-03).
            var gop = (await dinhBien.DanhSachAsync(boPhanId, muaKinhDoanhId, c))
                .ToDictionary(d => (d.Ca.Id, d.LoaiNgay), d => d.SoNguoiToiThieu);
            foreach (var d in ds) gop[(d.CaId, d.LoaiNgay)] = d.SoNguoi;
            var ketQua = await dinhBien.LuuAsync(boPhanId, [.. gop.Select(g => new DongDinhBienLenh(g.Key.Item1, g.Key.Item2, g.Value))],
                muaKinhDoanhId, c);
            db.LichSuApDungDinhBien.Add(new LichSuApDungDinhBien
            {
                BoPhanId = boPhanId, MuaKinhDoanhId = muaKinhDoanhId, NguoiApDungId = $"{user.Id}",
                ThoiDiem = time.GetUtcNow().UtcDateTime, NoiDungJson = JsonSerializer.Serialize(ds),
            });
            await db.LuuCoKiemTraAsync(c);
            return ketQua;
        }, ct);
    }

    /// <summary>BR-DX-04: cần / tuần = Σ ca (thường × 5 + cuối tuần × 2); có / tuần = NV xoay ca × 6.</summary>
    public static KhaNangNhanSuDto TinhKhaNang(IReadOnlyList<ODeXuatDinhBienDto> o, int soNhanVien)
    {
        decimal Lay(LoaiNgay l) => o.Where(x => x.LoaiNgay == l).Sum(x => x.DeXuat);
        var can = Lay(LoaiNgay.NgayThuong) * 5 + Lay(LoaiNgay.CuoiTuan) * 2;
        var co = (decimal)soNhanVien * SoNgayLamMoiTuan;
        var thieu = Math.Max(0, can - co);
        return new KhaNangNhanSuDto(can, co, thieu, can == 0 ? 0 : Math.Round(thieu * 100 / can, 2), soNhanVien);
    }

    public static int? ChiSo(KeHoachCongSuat k, ChiSoDan chiSo) => chiSo switch
    {
        ChiSoDan.PhongBan => k.SoPhongBan,
        ChiSoDan.PhongTra => k.SoPhongTra,
        ChiSoDan.Khach => k.SoKhach,
        ChiSoDan.SuatAn => k.SoSuatAn,
        _ => null,
    };

    private static LoiNghiepVuException ThieuDuLieu(string thongDiep) => new(MaLoiDinhBienMua.ThieuKeHoachCongSuat, thongDiep);
}
