using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>Ghi chấm công (module-5/02 §8, 04 §5): nhập tay, tính lại theo bộ phận × khoảng.</summary>
public interface IChamCongService
{
    Task<NgayCongDto> NhapThuCongAsync(NhapChamCongLenh lenh, CancellationToken ct = default);
    Task<KetQuaTinhLaiDto> TinhLaiAsync(TinhLaiNgayCongLenh lenh, CancellationToken ct = default);
}

public sealed class ChamCongService(IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, INgayCongService ngayCong,
    DungNgayCongDto dung) : IChamCongService
{
    public const int DoDaiLyDo = 500;
    public const int TinhLaiToiDaNgay = 31;

    public async Task<NgayCongDto> NhapThuCongAsync(NhapChamCongLenh lenh, CancellationToken ct = default)
    {
        if (!user.CoQuyen(DanhSachQuyen.ChamCongSua, PhamViDuLieu.BoPhan)) throw KhongDuQuyen();
        await phamVi.DamBaoTrongPhamViAsync(lenh.NhanVienId, DanhSachQuyen.ChamCongSua, ct);
        if (string.IsNullOrWhiteSpace(lenh.LyDo)) throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Phải nhập lý do.");
        var lyDo = KiemTra.BatBuoc(lenh.LyDo, "lý do", DoDaiLyDo);
        if (lenh.GioVao is null && lenh.GioRa is null)
            throw new LoiNghiepVuException(MaLoiChamCong.ThieuGioDeNghi, "Phải nhập giờ vào hoặc giờ ra.");
        if (lenh.GioVao is { } v && lenh.GioRa is { } r && r <= v)
            throw new LoiNghiepVuException(MaLoiChamCong.GioRaTruocGioVao, "Giờ ra phải sau giờ vào.");
        var lich = await db.LichLamViec.AsNoTracking().Include(l => l.Ca)
            .FirstOrDefaultAsync(l => l.NhanVienId == lenh.NhanVienId && l.Ngay == lenh.Ngay && l.TrangThai != TrangThaiLich.Nhap, ct);
        if (lich is null || lich.Ca.LaCaNghi)
            throw new LoiNghiepVuException(MaLoiChamCong.NgayKhongCoCa, "Ngày này nhân viên không có ca làm.");
        await db.DamBaoKyMoAsync(lenh.Ngay, lenh.Ngay, ct);

        await db.TrongTransactionAsync(async c =>
        {
            // Thay log nhập tay cũ cùng ngày (02 §8).
            var cu = await db.LogChamCong.Where(l => l.NhanVienId == lenh.NhanVienId && l.Nguon == NguonChamCong.NhapTay
                && l.NgayGhiNhan == lenh.Ngay).ToListAsync(c);
            db.LogChamCong.RemoveRange(cu);
            foreach (var t in new[] { lenh.GioVao, lenh.GioRa }.OfType<DateTime>())
                db.LogChamCong.Add(new LogChamCong
                {
                    NhanVienId = lenh.NhanVienId, ThoiDiem = DateTime.SpecifyKind(t, DateTimeKind.Utc).ToUniversalTime(),
                    Nguon = NguonChamCong.NhapTay, NgayGhiNhan = lenh.Ngay, LyDo = lyDo,
                });
            await db.LuuCoKiemTraAsync(c);
            return true;
        }, ct);

        await ngayCong.TinhLaiAsync([lenh.NhanVienId], lenh.Ngay.AddDays(-1), lenh.Ngay.AddDays(1), ct);
        var nc = await db.NgayCong.FirstOrDefaultAsync(n => n.LichLamViecId == lich.Id, ct)
            ?? throw new LoiNghiepVuException(MaLoiChamCong.NgayKhongCoCa, "Chưa tính được ngày công (ca chưa kết thúc).");
        nc.LaNhapTay = true;
        nc.LyDoDieuChinh = lyDo;
        await db.SaveChangesAsync(ct);
        return (await dung.DungAsync([nc], kemLog: true, ct))[0];
    }

    public async Task<KetQuaTinhLaiDto> TinhLaiAsync(TinhLaiNgayCongLenh lenh, CancellationToken ct = default)
    {
        if (!user.CoQuyen(DanhSachQuyen.ChamCongSua, PhamViDuLieu.BoPhan)) throw KhongDuQuyen();
        if (lenh.DenNgay < lenh.TuNgay) throw new LoiNghiepVuException(KiemTra.MaLoi, "Khoảng ngày không hợp lệ.");
        if (lenh.DenNgay.DayNumber - lenh.TuNgay.DayNumber + 1 > TinhLaiToiDaNgay)
            throw new LoiNghiepVuException(MaLoiCaLich.KhoangNgayQuaDai, $"Tối đa {TinhLaiToiDaNgay} ngày.", [$"{TinhLaiToiDaNgay}"]);
        var boPhan = await phamVi.LayBoPhanTrongPhamViAsync(DanhSachQuyen.ChamCongSua, ct);
        if (lenh.BoPhanId is null && boPhan is not null) throw KhongDuQuyen();
        if (lenh.BoPhanId is int bp && boPhan is not null && !boPhan.Contains(bp)) throw KhongDuQuyen();

        IReadOnlyCollection<int>? nvIds = null;
        if (lenh.BoPhanId is int b)
            nvIds = await db.NhanVien.AsNoTracking().Where(n => n.BoPhanId == b).Select(n => n.Id).ToListAsync(ct);
        return await ngayCong.TinhLaiAsync(nvIds, lenh.TuNgay, lenh.DenNgay, ct);
    }

    private static LoiNghiepVuException KhongDuQuyen() => new(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
}
