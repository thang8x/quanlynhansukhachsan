using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Services.TaiKhoan;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using A = HotelHR.Domain.Enums.HanhDongTuyenDung;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>
/// Hủy tiếp nhận – một transaction (FR-TD-13, BR-25; module-2/02 §8.5): QĐ tiếp nhận chưa áp dụng. Tái tuyển ⇒ khôi phục NV cũ
/// từ snapshot; NV mới ⇒ xóa mềm NV + chứng chỉ + tài liệu (khóa & gỡ tài khoản nếu đã tạo). QĐ hủy, hồ sơ về nhận việc,
/// phiếu −1 (hoàn thành ⇒ đang tuyển).
/// </summary>
public interface IHuyTiepNhanService
{
    Task<HoSoTuyenDungDto> HuyAsync(HuyTiepNhanUngVienLenh lenh, CancellationToken ct = default);
}

public sealed class HuyTiepNhanService(
    IAppDbContext db, IThuHoiTaiKhoanNhanVien taiKhoan, LichSuTuyenDung lichSu,
    HopDongLaoDong.HopDongTuTuyenDung hopDong) : IHuyTiepNhanService
{
    public async Task<HoSoTuyenDungDto> HuyAsync(HuyTiepNhanUngVienLenh lenh, CancellationToken ct = default)
    {
        var lyDo = LichSuTuyenDung.BatBuocYKien(lenh.LyDo);
        var (hoSoId, taiKhoanId) = await db.TrongTransactionAsync(c => ThucHienAsync(lenh, lyDo, c), ct);
        if (taiKhoanId is int id) taiKhoan.XoaCachePhien(id); // sau commit (NK-03)
        return await db.HoSoTuyenDung.AsNoTracking().Where(h => h.Id == hoSoId).Select(HoSoTuyenDungDto.ChieuTu).FirstAsync(ct);
    }

    private async Task<(int, int?)> ThucHienAsync(HuyTiepNhanUngVienLenh l, string lyDo, CancellationToken ct)
    {
        var h = await db.HoSoTuyenDung.FirstOrDefaultAsync(x => x.Id == l.HoSoTuyenDungId, ct)
            ?? throw new LoiNghiepVuException(MaLoiTuyenDung.HoSoKhongTonTai, "Hồ sơ tuyển dụng không tồn tại.");
        db.KiemTra(h, l.RowVersion);
        var truoc = h.TrangThai;
        var moi = MayTrangThaiHoSoTuyenDung.NghiepVu.Chuyen(truoc, A.HuyTiepNhan);
        var qd = await db.QuyetDinhNhanSu.FirstAsync(q => q.Id == h.QuyetDinhTiepNhanId, ct);
        if (qd.TrangThai == TrangThaiQuyetDinh.DaApDung)
            throw new LoiNghiepVuException(MaLoiTuyenDung.KhongTheHuyTiepNhan,
                "Không thể hủy tiếp nhận – quyết định đã áp dụng, hãy lập quyết định thôi việc.");
        await hopDong.HuyTheoHoSoAsync(h.Id, lyDo, ct); // 3D – E6018 khi HĐ đã ký
        // TODO(M4/M5): chặn khi NV đã có lịch / công, lương (BR-25, NK-05).

        var nv = await db.NhanVien.FirstAsync(n => n.Id == h.NhanVienId, ct);
        var lsTaiTuyen = await db.LichSuCongTac.FirstOrDefaultAsync(
            x => x.QuyetDinhId == qd.Id && x.LoaiThayDoi == LoaiThayDoiCongTac.TaiTuyen, ct);
        int? taiKhoanId = null;
        if (lsTaiTuyen is not null)
        {
            var snapshot = JsonSerializer.Deserialize<SnapshotTaiTuyen>(lsTaiTuyen.GhiChu!)!;
            AnhXaHoSoNhanVien.KhoiPhuc(snapshot, nv);
            db.LichSuCongTac.Remove(lsTaiTuyen);
            await XoaPhatSinhTuAsync(nv.Id, qd.NgayTao, ct);
        }
        else
        {
            taiKhoanId = await taiKhoan.VoHieuVaGoLienKetAsync(nv.Id, ct);
            foreach (var c in await db.ChungChi.Where(x => x.NhanVienId == nv.Id).ToListAsync(ct)) db.ChungChi.Remove(c);
            foreach (var t in await db.TaiLieu.Where(x => x.NhanVienId == nv.Id).ToListAsync(ct)) db.TaiLieu.Remove(t);
            nv.HoSoTuyenDungId = null;
            nv.DaXoa = true; // xóa mềm trực tiếp: Remove() làm EF cắt quan hệ bắt buộc với QĐ tiếp nhận đang theo dõi
        }

        qd.TrangThai = TrangThaiQuyetDinh.DaHuy;
        qd.LyDoHuy = $"Hủy tiếp nhận: {lyDo}";
        h.NhanVienId = null;
        h.QuyetDinhTiepNhanId = null;
        h.NgayKetThuc = null;
        h.TrangThai = moi;
        lichSu.HoSo(h, A.HuyTiepNhan, truoc, lyDo);

        var phieu = await db.PhieuNhuCauTuyenDung.AsNoTracking().FirstAsync(p => p.Id == h.PhieuNhuCauTuyenDungId, ct);
        await db.PhieuNhuCauTuyenDung.Where(p => p.Id == phieu.Id && p.SoDaTiepNhan > 0)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.SoDaTiepNhan, p => p.SoDaTiepNhan - 1)
                .SetProperty(p => p.TrangThai, p => p.TrangThai == TrangThaiPhieuNhuCau.HoanThanh
                    ? TrangThaiPhieuNhuCau.DangTuyen : p.TrangThai), ct);
        var phieuSau = phieu.TrangThai == TrangThaiPhieuNhuCau.HoanThanh ? TrangThaiPhieuNhuCau.DangTuyen : phieu.TrangThai;
        lichSu.PhieuTheoId(phieu.Id, A.HuyTiepNhan, phieu.TrangThai, phieuSau, $"Hủy tiếp nhận {h.MaHoSo}: {lyDo}");

        await db.LuuCoKiemTraAsync(ct);
        return (h.Id, taiKhoanId);
    }

    /// <summary>Tái tuyển: gỡ chứng chỉ / tài liệu phát sinh từ lần tiếp nhận này trở đi (tạo cùng hoặc sau QĐ tiếp nhận).</summary>
    private async Task XoaPhatSinhTuAsync(int nhanVienId, DateTime moc, CancellationToken ct)
    {
        foreach (var c in await db.ChungChi.Where(x => x.NhanVienId == nhanVienId && x.NgayTao >= moc).ToListAsync(ct))
            db.ChungChi.Remove(c);
        foreach (var t in await db.TaiLieu.Where(x => x.NhanVienId == nhanVienId && x.NgayTao >= moc).ToListAsync(ct))
            db.TaiLieu.Remove(t);
    }
}
