using HotelHR.Application.Common;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>Lập / sửa / xóa HĐ nháp (FR-HD-01…05, 13, 14 – analyze/lap-hop-dong-nhap API-HD-002…004).</summary>
public interface IHopDongService
{
    Task<KetQuaLuuHopDongDto> TaoAsync(int nhanVienId, ThongTinHopDongLenh lenh, CancellationToken ct = default);
    Task<KetQuaLuuHopDongDto> CapNhatAsync(int id, string rowVersion, ThongTinHopDongLenh lenh, CancellationToken ct = default);
    Task<bool> XoaAsync(int id, string rowVersion, CancellationToken ct = default);
}

public sealed class HopDongService(
    IAppDbContext db, IPhamViDuLieuService phamVi, ICurrentUser user, IThamSoService thamSo,
    KiemTraHopDongCsdl kiemTra, IMaTuSinhService maTuSinh, LichSuHopDong lichSu, TimeProvider time)
    : IHopDongService
{
    private const int DoDaiDiaDiem = 300;
    private const int DoDaiGhiChu = 1000;

    public async Task<KetQuaLuuHopDongDto> TaoAsync(int nhanVienId, ThongTinHopDongLenh lenh, CancellationToken ct = default)
    {
        await phamVi.DamBaoTrongPhamViAsync(nhanVienId, DanhSachQuyen.HopDongQuanLy, ct);
        (var canhBao, lenh) = await kiemTra.KiemTraAsync(nhanVienId, null, lenh, ct);

        var hd = new HopDong
        {
            SoHopDong = "",
            NhanVienId = nhanVienId,
            TrangThai = TrangThaiHopDong.Nhap,
            NguonTao = lenh.HopDongTruocId is null ? NguonTaoHopDong.ThuCong : NguonTaoHopDong.TaiKy, // V-LAP-06
        };
        Gan(hd, lenh);
        foreach (var pc in lenh.PhuCap)
            hd.PhuCap.Add(MoiPhuCap(pc, hd.NgayHieuLuc));
        db.HopDong.Add(hd);
        lichSu.HopDong(hd, HanhDongHopDong.CapNhat, truoc: null);

        var (tienTo, soChuSo) = MauSoHopDong.Tach(
            await thamSo.LayGiaTriAsync(MaThamSo.HdDinhDangSo, ct: ct) ?? "HD-{yyyy}-{00000}", time.HomNay().Year);
        // IgnoreQueryFilters: số của HĐ xóa mềm không được dùng lại.
        await maTuSinh.LuuVoiMaTuSinhAsync(async c => hd.SoHopDong = await maTuSinh.SinhMaTiepTheoAsync(
            db.HopDong.IgnoreQueryFilters().Select(h => h.SoHopDong), tienTo, soChuSo, c), ct);
        return KetQua(hd, canhBao);
    }

    public async Task<KetQuaLuuHopDongDto> CapNhatAsync(
        int id, string rowVersion, ThongTinHopDongLenh lenh, CancellationToken ct = default)
    {
        var hd = await TimNhapAsync(id, ct);
        db.KiemTra(hd, rowVersion);
        (var canhBao, lenh) = await kiemTra.KiemTraAsync(hd.NhanVienId, hd.Id, lenh, ct);

        Gan(hd, lenh);
        DongBoPhuCap(hd, lenh.PhuCap);
        lichSu.HopDong(hd, HanhDongHopDong.CapNhat, TrangThaiHopDong.Nhap);
        await db.LuuCoKiemTraAsync(ct);
        return KetQua(hd, canhBao);
    }

    public async Task<bool> XoaAsync(int id, string rowVersion, CancellationToken ct = default)
    {
        var hd = await TimNhapAsync(id, ct);
        db.KiemTra(hd, rowVersion);
        foreach (var pc in hd.PhuCap) db.HopDongPhuCap.Remove(pc); // xóa mềm (interceptor)
        db.HopDong.Remove(hd);
        await db.LuuCoKiemTraAsync(ct);
        return true;
    }

    /// <summary>HĐ trong phạm vi, ở trạng thái sửa / xóa được (BR-38) – kèm phụ cấp để cập nhật.</summary>
    private async Task<HopDong> TimNhapAsync(int id, CancellationToken ct)
    {
        var hd = await db.HopDong.Include(h => h.PhuCap).FirstOrDefaultAsync(h => h.Id == id, ct)
            ?? throw new LoiNghiepVuException(MaLoiHopDong.KhongTimThay, "Hợp đồng không tồn tại.");
        await phamVi.DamBaoTrongPhamViAsync(hd.NhanVienId, DanhSachQuyen.HopDongQuanLy, ct);
        if (!MayTrangThaiHopDong.DuocSua(hd.TrangThai))
            throw new LoiNghiepVuException(MaLoiHopDong.HopDongKhongTheSua, "Chỉ sửa / xóa được hợp đồng nháp.");
        return hd;
    }

    private static void Gan(HopDong hd, ThongTinHopDongLenh x)
    {
        hd.Loai = x.Loai;
        hd.HopDongTruocId = x.HopDongTruocId;
        hd.NgayKy = x.NgayKy;
        hd.NgayHieuLuc = x.NgayHieuLuc;
        hd.NgayHetHan = x.NgayHetHan;
        hd.ChucDanhId = x.ChucDanhId;
        hd.BoPhanId = x.BoPhanId;
        hd.NhomLaoDong = x.NhomLaoDong ?? NhomLaoDong.BO; // đã chuẩn hóa theo hồ sơ NV
        hd.HinhThucTraLuong = x.HinhThucTraLuong;
        hd.LuongCoBan = x.LuongCoBan;
        hd.LuongHieuQua = x.LuongHieuQua;
        hd.LuongDongBaoHiem = x.LuongDongBaoHiem;
        hd.LuongChinhThucDuKien = x.LuongChinhThucDuKien;
        hd.LuongCoBanChinhThuc = x.LuongCoBanChinhThuc;
        hd.LuongHieuQuaChinhThuc = x.LuongHieuQuaChinhThuc;
        hd.TyLeLuongThuViec = x.TyLeLuongThuViec;
        hd.DiaDiemLamViec = KiemTra.TuyChon(x.DiaDiemLamViec, "địa điểm làm việc", DoDaiDiaDiem);
        hd.ThoiGioLamViec = KiemTra.TuyChon(x.ThoiGioLamViec, "thời giờ làm việc", DoDaiDiaDiem);
        hd.GhiChu = KiemTra.TuyChon(x.GhiChu, "ghi chú", DoDaiGhiChu);
    }

    /// <summary>
    /// HĐ nháp chỉ có một mức / loại: cập nhật tại chỗ theo loại (tránh xung đột unique (HĐ, loại, ngày) khi xóa mềm
    /// rồi thêm lại), xóa mềm loại bị bỏ, thêm loại mới; ngày hiệu lực theo HĐ.
    /// </summary>
    private void DongBoPhuCap(HopDong hd, IReadOnlyList<PhuCapLenh> phuCap)
    {
        var moi = phuCap.ToDictionary(p => p.LoaiPhuCapId);
        foreach (var cu in hd.PhuCap.ToList())
        {
            if (moi.Remove(cu.LoaiPhuCapId, out var p))
            {
                cu.SoTien = p.SoTien;
                cu.TyLe = p.TyLe;
                cu.NgayHieuLuc = hd.NgayHieuLuc;
            }
            else
            {
                hd.PhuCap.Remove(cu);
                db.HopDongPhuCap.Remove(cu);
            }
        }
        foreach (var p in moi.Values)
            hd.PhuCap.Add(MoiPhuCap(p, hd.NgayHieuLuc));
    }

    private static HopDongPhuCap MoiPhuCap(PhuCapLenh p, DateOnly ngay) =>
        new() { LoaiPhuCapId = p.LoaiPhuCapId, SoTien = p.SoTien, TyLe = p.TyLe, NgayHieuLuc = ngay };

    /// <summary>Phụ cấp nạp qua DataLoader ở type <c>HopDong</c> (đọc sau khi lưu).</summary>
    private KetQuaLuuHopDongDto KetQua(HopDong hd, IReadOnlyList<string> canhBao)
    {
        var anLuong = !user.CoQuyen(DanhSachQuyen.HopDongXemLuong) && user.NhanVienId != hd.NhanVienId;
        return new KetQuaLuuHopDongDto(HopDongDto.Tu(hd, anLuong), canhBao);
    }
}
