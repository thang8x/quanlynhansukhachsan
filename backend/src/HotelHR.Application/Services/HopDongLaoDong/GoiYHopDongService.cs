using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>Gợi ý loại / ngày / lương khi mở form lập hoặc tái ký HĐ (FR-HD-13, 14 – API-HD-001, 02 §3).</summary>
public interface IGoiYHopDongService
{
    Task<GoiYHopDongDto> LayAsync(int nhanVienId, int? hopDongTruocId, CancellationToken ct = default);
}

public sealed class GoiYHopDongService(
    IAppDbContext db, IPhamViDuLieuService phamVi, IThamSoService thamSo, ILuongToiThieuVungService toiThieuVung,
    LuongApDung.ILuongApDungService luongApDung, TimeProvider time) : IGoiYHopDongService
{
    private const int SoThangXdthGoiY = 12;

    public async Task<GoiYHopDongDto> LayAsync(int nhanVienId, int? hopDongTruocId, CancellationToken ct = default)
    {
        await phamVi.DamBaoTrongPhamViAsync(nhanVienId, DanhSachQuyen.HopDongQuanLy, ct);
        var nv = await db.NhanVien.AsNoTracking().Where(n => n.Id == nhanVienId)
            .Select(n => new { n.TrangThai, n.ChucDanhId, n.BoPhanId, n.ChucDanh.TrinhDoYeuCau, n.NhomLaoDong })
            .FirstOrDefaultAsync(ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Nhân viên không tồn tại.");
        if (nv.TrangThai == TrangThaiNhanVien.DaNghiViec)
            throw new LoiNghiepVuException(MaLoiHopDong.NhanVienDaNghiViec, "Nhân viên đã nghỉ việc.");

        var dsHopDong = await db.HopDong.AsNoTracking().Where(h => h.NhanVienId == nhanVienId)
            .Include(h => h.PhuCap).ToListAsync(ct);
        var daCo = dsHopDong
            .Select(h => new HopDongDaCo(h.Id, h.Loai, h.TrangThai, h.NgayHieuLuc, h.NgayHetHan, h.ChucDanhId, h.HopDongTruocId))
            .ToList();
        var hienHanh = dsHopDong.FirstOrDefault(h => h.TrangThai == TrangThaiHopDong.HieuLuc);

        HopDong? truoc = null;
        if (hopDongTruocId is int idTruoc)
        {
            truoc = dsHopDong.FirstOrDefault(h => h.Id == idTruoc)
                ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Hợp đồng trước không tồn tại.");
            MayTrangThaiHopDong.May.Chuyen(truoc.TrangThai, HanhDongHopDong.TaiKy); // chỉ HĐ hiệu lực / hết hạn
        }
        var goc = truoc ?? hienHanh; // HĐ làm gốc chuỗi XĐTH và lương gợi ý

        var ngayHieuLuc = goc?.NgayHetHan?.AddDays(1) ?? time.HomNay();
        var soNgayThuViec = ThoiHanThuViec.SoNgayToiDa(nv.TrinhDoYeuCau);
        var soLanToiDa = await thamSo.LaySoNguyenAsync(MaThamSo.HdXdthSoLanToiDa, ngayHieuLuc, ct);
        var dem = KiemTraHopDong.DemXdthLienTiep(goc is null ? null : daCo.First(h => h.Id == goc.Id), daCo);

        var biKhoa = new List<LoaiHopDong>();
        var lyDo = new List<string>();
        if (daCo.Any(h => h.Loai == LoaiHopDong.ThuViec && h.TrangThai != TrangThaiHopDong.DaHuy && h.ChucDanhId == nv.ChucDanhId))
            biKhoa.Add(LoaiHopDong.ThuViec); // BR-31
        if (dem >= soLanToiDa)
        {
            biKhoa.Add(LoaiHopDong.XacDinhThoiHan); // BR-33
            lyDo.Add(MaCanhBaoHopDong.DaDuSoLanXacDinhThoiHan);
        }
        var loai = GoiYLoai(nv.TrangThai, daCo, goc, biKhoa);

        var muc = await toiThieuVung.LayLuongToiThieuVungAsync(ngayHieuLuc, ct);
        var donVi = await db.ThongTinDonVi.AsNoTracking()
            .Select(d => new { d.ThoiGioLamViecBo, d.ThoiGioLamViecXoayCa }).FirstOrDefaultAsync(ct);
        var thoiGio = nv.NhomLaoDong == NhomLaoDong.XoayCa ? donVi?.ThoiGioLamViecXoayCa : donVi?.ThoiGioLamViecBo;
        // HĐ gốc thử việc: lương chính thức dự kiến mới là mức gợi ý cho HĐ chính thức (P2).
        var gocThuViec = goc is { Loai: LoaiHopDong.ThuViec, LuongCoBanChinhThuc: not null };
        // 3D (Q-3D): tái ký lấy lương đang áp dụng (HĐ + phụ lục) tại ngày cuối HĐ gốc.
        var apDung = goc is null || gocThuViec ? null
            : await luongApDung.TinhTheoNgayAsync(nhanVienId, MinNgay(goc.NgayHetHan, time.HomNay()), ct);
        if (apDung is not null && apDung.HopDongId != goc!.Id) apDung = null;
        return new GoiYHopDongDto(
            loai, biKhoa, lyDo, hienHanh?.Id, dem, ngayHieuLuc, NgayHetHanGoiY(loai, ngayHieuLuc, soNgayThuViec),
            soNgayThuViec, nv.ChucDanhId, nv.BoPhanId, muc?.MucThang ?? 0, muc?.MucGio ?? 0,
            gocThuViec ? goc!.LuongCoBanChinhThuc : apDung?.LuongCoBan ?? goc?.LuongCoBan,
            gocThuViec ? goc!.LuongHieuQuaChinhThuc ?? 0 : apDung?.LuongHieuQua ?? goc?.LuongHieuQua,
            apDung?.LuongDongBaoHiem ?? goc?.LuongDongBaoHiem,
            apDung is null ? PhuCapCua(goc) : [.. apDung.PhuCap.Select(p => new PhuCapGoiYDto(p.LoaiPhuCapId, p.SoTien, p.TyLe))],
            nv.NhomLaoDong, thoiGio, await thamSo.LaySoNguyenAsync(MaThamSo.HdTyLeLuongThuViec, ngayHieuLuc, ct),
            donVi?.ThoiGioLamViecBo, donVi?.ThoiGioLamViecXoayCa);
    }

    /// <summary>02 §3: NV thử việc chưa có HĐ ⇒ thử việc; sau thử việc / chưa đủ số lần ⇒ XĐTH; đủ số lần ⇒ KXĐTH.</summary>
    private static LoaiHopDong GoiYLoai(
        TrangThaiNhanVien trangThai, IReadOnlyList<HopDongDaCo> daCo, HopDong? goc, IReadOnlyList<LoaiHopDong> biKhoa)
    {
        var chuaCoHopDong = daCo.All(h => h.TrangThai == TrangThaiHopDong.DaHuy);
        if (chuaCoHopDong && trangThai == TrangThaiNhanVien.ThuViec && !biKhoa.Contains(LoaiHopDong.ThuViec))
            return LoaiHopDong.ThuViec;
        if (goc?.Loai == LoaiHopDong.KhongXacDinhThoiHan || biKhoa.Contains(LoaiHopDong.XacDinhThoiHan))
            return LoaiHopDong.KhongXacDinhThoiHan;
        return LoaiHopDong.XacDinhThoiHan;
    }

    /// <summary>01 §5.1: thử việc + số ngày tối đa − 1; XĐTH + 12 tháng − 1; KXĐTH không có.</summary>
    public static DateOnly? NgayHetHanGoiY(LoaiHopDong loai, DateOnly ngayHieuLuc, int soNgayThuViec) => loai switch
    {
        LoaiHopDong.ThuViec => ngayHieuLuc.AddDays(soNgayThuViec - 1),
        LoaiHopDong.XacDinhThoiHan => ngayHieuLuc.AddMonths(SoThangXdthGoiY).AddDays(-1),
        _ => null,
    };

    private static DateOnly MinNgay(DateOnly? a, DateOnly b) => a is { } x && x < b ? x : b;

    /// <summary>3B chưa có phụ lục: mỗi loại lấy mức mới nhất của HĐ gốc, bỏ mức 0 (3D đọc lương áp dụng).</summary>
    private static IReadOnlyList<PhuCapGoiYDto> PhuCapCua(HopDong? goc) =>
        goc is null
            ? []
            : [.. goc.PhuCap.GroupBy(p => p.LoaiPhuCapId)
                .Select(g => g.OrderByDescending(p => p.NgayHieuLuc).First())
                .Where(p => p.SoTien > 0 || p.TyLe > 0)
                .Select(p => new PhuCapGoiYDto(p.LoaiPhuCapId, p.SoTien, p.TyLe))];
}
