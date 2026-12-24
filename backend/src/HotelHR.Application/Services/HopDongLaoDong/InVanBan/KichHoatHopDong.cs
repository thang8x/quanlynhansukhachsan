using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HopDongLaoDong.InVanBan;

/// <summary>
/// Kích hoạt HĐ đã ký (FR-HD-11, 12; 02 §6 – phần 3C, chưa sinh biến động BHXH). Kiểm toàn bộ điều kiện trước khi ghi,
/// rồi một transaction: HĐ hiệu lực cũ → chấm dứt / hết hạn, HĐ này → hiệu lực, hồ sơ NV + lịch sử công tác.
/// </summary>
public sealed class KichHoatHopDong(
    IAppDbContext db, LichSuHopDong lichSu, BienDongBaoHiemTuHopDong baoHiem, TimeProvider time)
{
    /// <summary>
    /// Mọi thứ nạp <b>bên trong</b> transaction: <c>TrongTransactionAsync</c> xóa change tracker trước mỗi lần chạy
    /// (chạy lại sau lỗi tạm thời) ⇒ entity nạp ngoài bị tách rồi gắn lại sai trạng thái.
    /// </summary>
    /// <param name="rowVersion">Khóa lạc quan cho thao tác thủ công; null = người gọi vừa lưu, hoặc job.</param>
    public async Task ThucHienAsync(int hopDongId, string? rowVersion, CancellationToken ct)
    {
        try
        {
            await db.TrongTransactionAsync(async c =>
            {
                var hd = await db.HopDong.FirstAsync(h => h.Id == hopDongId, c);
                if (rowVersion is not null) db.KiemTra(hd, rowVersion);
                var (nv, cu, hanhDongCu) = await KiemTraAsync(hd, c);

                // Unique "một HĐ hiệu lực / NV" ⇒ phải lưu HĐ cũ trước khi đổi HĐ này sang hiệu lực.
                if (cu is not null && hanhDongCu is { } hdCu)
                {
                    KetThucHopDongCu(cu, hdCu, hd);
                    await db.SaveChangesAsync(c);
                }
                var truoc = hd.TrangThai;
                hd.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, HanhDongHopDong.KichHoat);
                lichSu.HopDong(hd, HanhDongHopDong.KichHoat, truoc);
                CapNhatNhanVien(nv, hd);
                await baoHiem.KhiKichHoatHopDongAsync(hd, cu, c); // 3E – FR-BH-01, 02
                await db.LuuCoKiemTraAsync(c);
                return 0;
            }, ct);
        }
        catch (DbUpdateException ex) when (db.LaLoiTrungKhoa(ex))
        {
            throw new LoiNghiepVuException(MaLoiHopDong.HopDongHieuLucDaTonTai, "Nhân viên vừa có hợp đồng hiệu lực khác.");
        }
    }

    private async Task<(NhanVien Nv, HopDong? Cu, HanhDongHopDong? HanhDongCu)> KiemTraAsync(HopDong hd, CancellationToken ct)
    {
        if (hd.TrangThai != TrangThaiHopDong.DaKy)
            throw new LoiNghiepVuException(MayTrangThaiExtensions.MaLoiChuyenTrangThai,
                "Thao tác không thực hiện được ở trạng thái hiện tại.");
        if (hd.NgayHieuLuc > time.HomNay())
            throw new LoiNghiepVuException(MaLoiHopDong.ChuaDenNgayHieuLuc, "Hợp đồng chưa đến ngày hiệu lực.");

        var nv = await db.NhanVien.FirstAsync(n => n.Id == hd.NhanVienId, ct);
        if (nv.TrangThai == TrangThaiNhanVien.DaNghiViec)
            throw new LoiNghiepVuException(MaLoiHopDong.NhanVienDaNghiViec, "Nhân viên đã nghỉ việc.");

        var cu = await db.HopDong.FirstOrDefaultAsync(h => h.NhanVienId == hd.NhanVienId && h.Id != hd.Id
            && h.TrangThai == TrangThaiHopDong.HieuLuc, ct);
        HanhDongHopDong? hanhDongCu = cu switch
        {
            null => null,
            // Tái ký nối tiếp: HĐ cũ đã hết hạn trước ngày HĐ mới ⇒ hết hạn tự nhiên, không phải chấm dứt.
            { NgayHetHan: { } het } when het < hd.NgayHieuLuc => HanhDongHopDong.HetHan,
            _ when hd.HopDongTruocId == cu.Id => HanhDongHopDong.ChamDut,
            _ => throw new LoiNghiepVuException(MaLoiHopDong.HopDongHieuLucDaTonTai,
                "Nhân viên đang có hợp đồng hiệu lực khác – xử lý hợp đồng đó trước."),
        };
        return (nv, cu, hanhDongCu);
    }

    private void KetThucHopDongCu(HopDong cu, HanhDongHopDong hanhDong, HopDong moi)
    {
        var truoc = cu.TrangThai;
        cu.TrangThai = MayTrangThaiHopDong.May.Chuyen(truoc, hanhDong);
        if (hanhDong == HanhDongHopDong.ChamDut)
        {
            var ngay = moi.NgayHieuLuc.AddDays(-1);
            cu.NgayChamDut = ngay < cu.NgayHieuLuc ? cu.NgayHieuLuc : ngay;
            cu.LyDoChamDutLoai = cu.Loai == LoaiHopDong.ThuViec && moi.Loai != LoaiHopDong.ThuViec
                ? LyDoChamDutHopDong.ChuyenChinhThuc
                : LyDoChamDutHopDong.ThayThe;
            cu.LyDoChamDut = $"Thay bằng hợp đồng {moi.SoHopDong}";
        }
        lichSu.HopDong(cu, hanhDong, truoc, $"Theo hợp đồng {moi.SoHopDong}");
    }

    /// <summary>Q-3C-08 / Q-KY-05: khác bộ phận / chức danh / nhóm ⇒ cập nhật + 1 dòng lịch sử công tác; thử việc ⇒ chính thức.</summary>
    private void CapNhatNhanVien(NhanVien nv, HopDong hd)
    {
        if (nv.BoPhanId != hd.BoPhanId || nv.ChucDanhId != hd.ChucDanhId || nv.NhomLaoDong != hd.NhomLaoDong)
        {
            db.LichSuCongTac.Add(new LichSuCongTac
            {
                NhanVienId = nv.Id, NgayHieuLuc = hd.NgayHieuLuc,
                LoaiThayDoi = nv.BoPhanId != hd.BoPhanId ? LoaiThayDoiCongTac.DieuChuyen
                    : nv.ChucDanhId != hd.ChucDanhId ? LoaiThayDoiCongTac.ThayDoiChucDanh
                    : LoaiThayDoiCongTac.ThayDoiNhomLaoDong,
                BoPhanCuId = nv.BoPhanId, ChucDanhCuId = nv.ChucDanhId, CapBacCuId = nv.CapBacId, NhomLaoDongCu = nv.NhomLaoDong,
                BoPhanMoiId = hd.BoPhanId, ChucDanhMoiId = hd.ChucDanhId, CapBacMoiId = nv.CapBacId, NhomLaoDongMoi = hd.NhomLaoDong,
                GhiChu = $"Theo hợp đồng {hd.SoHopDong}",
            });
            nv.BoPhanId = hd.BoPhanId;
            nv.ChucDanhId = hd.ChucDanhId;
            nv.NhomLaoDong = hd.NhomLaoDong;
        }
        if (nv.TrangThai == TrangThaiNhanVien.ThuViec && hd.Loai != LoaiHopDong.ThuViec)
            nv.TrangThai = TrangThaiNhanVien.ChinhThuc;
    }
}
