using HotelHR.Application.Common;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using T = HotelHR.Application.Services.TuyenDung.TruongTiepNhan;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Điều kiện đủ trường để tiếp nhận (BR-24; module-2/01 §5.3) – dùng cho checklist FE và chặn ở service.</summary>
public sealed class KiemTraTiepNhan(IAppDbContext db)
{
    /// <param name="boPhanId">Bộ phận tiếp nhận (mặc định: theo đề nghị đã đồng ý).</param>
    public async Task<IReadOnlyList<string>> TruongConThieuAsync(int hoSoId, int? boPhanId, CancellationToken ct)
    {
        var h = await db.HoSoTuyenDung.AsNoTracking().Include(x => x.ChungChi).Include(x => x.Tep)
            .FirstAsync(x => x.Id == hoSoId, ct);
        var deNghi = await db.DeNghiTuyenDung.AsNoTracking()
            .Where(d => d.HoSoTuyenDungId == hoSoId && d.TrangThai == TrangThaiDeNghi.DongY)
            .OrderByDescending(d => d.LanDeNghi).FirstOrDefaultAsync(ct);

        var thieu = new List<string>();
        if (deNghi is null) thieu.Add(T.DeNghiDongY);
        if (h.GioiTinh is null) thieu.Add(T.GioiTinh);
        if (h.QuocTichId is null) thieu.Add(T.QuocTich);
        if (h.NoiSinhTinhThanhId is null && string.IsNullOrWhiteSpace(h.NoiSinhChiTiet)) thieu.Add(T.NoiSinh);
        if (string.IsNullOrWhiteSpace(h.DiaChiThuongTru)) thieu.Add(T.DiaChiThuongTru);

        var vietNam = h.QuocTichId is int qt && await db.DanhMuc.AnyAsync(d => d.Id == qt
            && d.LoaiDanhMuc.Ma == MaLoaiDanhMuc.QuocTich && d.Ma == ApDungTabNhanVien.MaQuocTichVietNam, ct);
        if (vietNam)
        {
            if (h.SoCCCD is null) thieu.Add(T.SoCccd);
            if (h.NgayCapCCCD is null) thieu.Add(T.NgayCapCccd);
            if (string.IsNullOrWhiteSpace(h.NoiCapCCCD)) thieu.Add(T.NoiCapCccd);
            if (h.DanTocId is null) thieu.Add(T.DanToc);
        }

        // Giấy khám SK / ATTP cho khối Bếp, F&B: hoãn – xem PRD "tính năng chưa phát triển" (quyết định 2026-12-21).
        return thieu;
    }
}

/// <summary>Ánh xạ hồ sơ tuyển dụng → NV (02 §8.4). Chỉ ghi đè trường hồ sơ có giá trị (tái tuyển giữ dữ liệu cũ còn lại).</summary>
internal static class AnhXaHoSoNhanVien
{
    public static void ChepCaNhan(HoSoTuyenDung h, NhanVien nv)
    {
        nv.HoTen = h.HoTen;
        nv.TenKhongDau = h.TenKhongDau;
        nv.GioiTinh = h.GioiTinh ?? nv.GioiTinh;
        nv.NgaySinh = h.NgaySinh;
        nv.QuocTichId = h.QuocTichId ?? nv.QuocTichId;
        nv.DanTocId = h.DanTocId ?? nv.DanTocId;
        nv.TonGiaoId = h.TonGiaoId ?? nv.TonGiaoId;
        nv.TrinhDoHocVanId = h.TrinhDoHocVanId ?? nv.TrinhDoHocVanId;
        nv.TinhTrangHonNhan = h.TinhTrangHonNhan ?? nv.TinhTrangHonNhan;
        nv.NoiSinhTinhThanhId = h.NoiSinhTinhThanhId ?? nv.NoiSinhTinhThanhId;
        nv.NoiSinhChiTiet = h.NoiSinhChiTiet ?? nv.NoiSinhChiTiet;
        nv.QueQuanTinhThanhId = h.QueQuanTinhThanhId ?? nv.QueQuanTinhThanhId;
        nv.QueQuan = h.QueQuanChiTiet ?? nv.QueQuan;
        nv.SoCCCD = h.SoCCCD ?? nv.SoCCCD;
        nv.NgayCapCCCD = h.NgayCapCCCD ?? nv.NgayCapCCCD;
        nv.NoiCapCCCD = h.NoiCapCCCD ?? nv.NoiCapCCCD;
        nv.MaSoThue = h.MaSoThue ?? nv.MaSoThue;
        nv.MaSoBHXH = h.MaSoBHXH ?? nv.MaSoBHXH;
        nv.SoDienThoai = h.SoDienThoai ?? nv.SoDienThoai;
        nv.Email = h.Email ?? nv.Email;
        nv.DiaChiThuongTru = h.DiaChiThuongTru ?? nv.DiaChiThuongTru;
        nv.DiaChiTamTru = h.DiaChiTamTru ?? h.DiaChiLienHe ?? nv.DiaChiTamTru; // liên hệ dùng khi tạm trú trống
        nv.LienHeKhanCapTen = h.LienHeKhanCapTen ?? nv.LienHeKhanCapTen;
        nv.LienHeKhanCapSdt = h.LienHeKhanCapSdt ?? nv.LienHeKhanCapSdt;
        nv.NganHangId = h.NganHangId ?? nv.NganHangId;
        nv.ChiNhanhNganHang = h.ChiNhanhNganHang ?? nv.ChiNhanhNganHang;
        nv.SoTaiKhoan = h.SoTaiKhoan ?? nv.SoTaiKhoan;
        nv.ChuTaiKhoan = h.ChuTaiKhoan ?? nv.ChuTaiKhoan;
        nv.AnhDaiDien = h.AnhDaiDien ?? nv.AnhDaiDien;
    }

    public static void ChepCongViec(TiepNhanUngVienLenh l, int soNgayThuViec, NhanVien nv)
    {
        nv.BoPhanId = l.BoPhanId;
        nv.ChucDanhId = l.ChucDanhId;
        nv.CapBacId = l.CapBacId;
        nv.QuanLyTrucTiepId = l.QuanLyTrucTiepId;
        nv.NgayVaoLam = l.NgayVaoLam;
        nv.LoaiHinhLamViec = l.LoaiHinhLamViec;
        nv.NhomLaoDong = l.NhomLaoDong;
        nv.TrangThai = soNgayThuViec > 0 ? TrangThaiNhanVien.ThuViec : TrangThaiNhanVien.ChinhThuc;
        nv.NgayNghiViec = null;
        nv.LyDoNghiViecId = null;
        nv.GhiChuNghiViec = null;
    }

    public static SnapshotTaiTuyen Chup(NhanVien nv) => new(
        nv.TrangThai, nv.NgayVaoLam, nv.NgayNghiViec, nv.LyDoNghiViecId, nv.GhiChuNghiViec, nv.BoPhanId, nv.ChucDanhId,
        nv.CapBacId, nv.NhomLaoDong, nv.LoaiHinhLamViec, nv.QuanLyTrucTiepId, nv.HoSoTuyenDungId);

    public static void KhoiPhuc(SnapshotTaiTuyen s, NhanVien nv)
    {
        nv.TrangThai = s.TrangThai;
        nv.NgayVaoLam = s.NgayVaoLam;
        nv.NgayNghiViec = s.NgayNghiViec;
        nv.LyDoNghiViecId = s.LyDoNghiViecId;
        nv.GhiChuNghiViec = s.GhiChuNghiViec;
        nv.BoPhanId = s.BoPhanId;
        nv.ChucDanhId = s.ChucDanhId;
        nv.CapBacId = s.CapBacId;
        nv.NhomLaoDong = s.NhomLaoDong;
        nv.LoaiHinhLamViec = s.LoaiHinhLamViec;
        nv.QuanLyTrucTiepId = s.QuanLyTrucTiepId;
        nv.HoSoTuyenDungId = s.HoSoTuyenDungId;
    }
}
