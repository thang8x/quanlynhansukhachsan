using HotelHR.Application.Common;
using HotelHR.Application.Services.HopDongLaoDong.PhuLuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>
/// HĐ nháp sinh khi tiếp nhận ứng viên và hủy theo hủy tiếp nhận (NK-05, Q-3D-11/12 – analyze/tich-hop API-TH-006, 007).
/// Chạy trong transaction của M2, chưa lưu. Không kiểm BR chặn khi sinh – HR sửa nháp, BR kiểm khi trình duyệt.
/// </summary>
public sealed class HopDongTuTuyenDung(
    IAppDbContext db, IThamSoService thamSo, ILuongToiThieuVungService toiThieuVung, IMaTuSinhService maTuSinh,
    LichSuHopDong lichSu, HuyPhuLucHopDong huyPhuLuc, TimeProvider time)
{
    public const int SoThangChinhThucMacDinh = 12;

    /// <summary>
    /// Có ngày thử việc ⇒ HĐ thử việc (lương = chính thức × tỷ lệ đề nghị, tỷ lệ kẹp [tham số, 100]); không ⇒ XĐTH 12 tháng.
    /// </summary>
    public async Task<HopDong> SinhNhapAsync(
        NhanVien nv, HoSoTuyenDung h, DeNghiTuyenDung dn, int boPhanId, int chucDanhId, NhomLaoDong nhom,
        DateOnly ngayVaoLam, CancellationToken ct)
    {
        var dv = await db.ThongTinDonVi.AsNoTracking().FirstOrDefaultAsync(ct);
        var muc = await toiThieuVung.LayLuongToiThieuVungAsync(ngayVaoLam, ct);
        var chinhThuc = dn.LuongChinhThuc;
        var hd = new HopDong
        {
            SoHopDong = "", NhanVien = nv, NguonTao = NguonTaoHopDong.TuyenDung, HoSoTuyenDungId = h.Id,
            TrangThai = TrangThaiHopDong.Nhap, NgayKy = ngayVaoLam, NgayHieuLuc = ngayVaoLam, ChucDanhId = chucDanhId,
            BoPhanId = boPhanId, NhomLaoDong = nhom, HinhThucTraLuong = HinhThucTraLuong.TheoThang,
            LuongHieuQua = 0, LuongDongBaoHiem = Math.Max(chinhThuc, muc?.MucThang ?? 0),
            DiaDiemLamViec = dv?.DiaDiemLamViecMacDinh,
            ThoiGioLamViec = nhom == NhomLaoDong.BO ? dv?.ThoiGioLamViecBo : dv?.ThoiGioLamViecXoayCa,
            GhiChu = $"Sinh từ hồ sơ tuyển dụng {h.MaHoSo}",
        };
        if (dn.SoNgayThuViec > 0)
        {
            var toiThieu = await thamSo.LaySoNguyenAsync(MaThamSo.HdTyLeLuongThuViec, ngayVaoLam, ct);
            var tyLe = chinhThuc > 0 ? Math.Round(dn.LuongThuViec / chinhThuc * 100, 2, MidpointRounding.AwayFromZero) : 100;
            tyLe = Math.Clamp(tyLe, toiThieu, 100);
            hd.Loai = LoaiHopDong.ThuViec;
            hd.NgayHetHan = ngayVaoLam.AddDays(dn.SoNgayThuViec - 1);
            hd.LuongCoBanChinhThuc = chinhThuc;
            hd.LuongHieuQuaChinhThuc = 0;
            hd.LuongChinhThucDuKien = chinhThuc;
            hd.TyLeLuongThuViec = tyLe;
            hd.LuongCoBan = ThongTinHopDongLenh.TheoTyLe(chinhThuc, tyLe);
        }
        else
        {
            hd.Loai = LoaiHopDong.XacDinhThoiHan;
            hd.NgayHetHan = ngayVaoLam.AddMonths(SoThangChinhThucMacDinh).AddDays(-1);
            hd.LuongCoBan = chinhThuc;
        }
        var (tienTo, soChuSo) = MauSoHopDong.Tach(
            await thamSo.LayGiaTriAsync(MaThamSo.HdDinhDangSo, ct: ct) ?? "HD-{yyyy}-{00000}", time.HomNay().Year);
        hd.SoHopDong = await maTuSinh.SinhMaTiepTheoAsync(
            db.HopDong.IgnoreQueryFilters().Select(x => x.SoHopDong), tienTo, soChuSo, ct);
        db.HopDong.Add(hd);
        lichSu.HopDong(hd, HanhDongHopDong.CapNhat, null, $"Sinh từ tiếp nhận hồ sơ {h.MaHoSo}");
        return hd;
    }

    /// <summary>Hủy tiếp nhận: HĐ sinh từ hồ sơ đã ký trở đi ⇒ E6018; HĐ nháp…chờ ký → đã hủy (bản in vô hiệu).</summary>
    public async Task HuyTheoHoSoAsync(int hoSoTuyenDungId, string lyDo, CancellationToken ct)
    {
        var ds = await db.HopDong.Where(x => x.HoSoTuyenDungId == hoSoTuyenDungId && x.TrangThai != TrangThaiHopDong.DaHuy)
            .ToListAsync(ct);
        if (ds.Any(x => x.TrangThai is not (TrangThaiHopDong.Nhap or TrangThaiHopDong.ChoDuyet or TrangThaiHopDong.ChoKy)))
            throw new LoiNghiepVuException(MaLoiHopDong.DaCoHopDongKy,
                "Hợp đồng sinh từ hồ sơ này đã ký – không hủy tiếp nhận được.");
        foreach (var hd in ds)
        {
            var truoc = hd.TrangThai;
            hd.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, HanhDongHopDong.Huy);
            hd.LyDoHuy = $"Hủy tiếp nhận: {lyDo}";
            if (hd.LyDoHuy.Length > 1000) hd.LyDoHuy = hd.LyDoHuy[..1000];
            lichSu.HopDong(hd, HanhDongHopDong.Huy, truoc, hd.LyDoHuy);
            foreach (var ls in await db.LichSuInVanBan.Where(l => l.HopDongId == hd.Id && l.ConHieuLuc).ToListAsync(ct))
                ls.ConHieuLuc = false;
            await huyPhuLuc.TheoHopDongAsync(hd.Id, hd.LyDoHuy, ct);
        }
    }
}
