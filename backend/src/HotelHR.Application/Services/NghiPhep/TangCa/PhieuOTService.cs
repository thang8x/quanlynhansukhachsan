using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.TangCa;

/// <summary>Xem trước / lập phiếu OT cho một hoặc nhiều NV (module-4/02 §5.4 bước 1, 04 §2 / §6).</summary>
public interface IPhieuOTService
{
    Task<IReadOnlyList<XemTruocPhieuOTDto>> XemTruocAsync(IReadOnlyList<int> nhanVienIds, KhoangOT khoang,
        bool laLamLeTrongCa, CancellationToken ct = default);
    Task<KetQuaTaoPhieuOTDto> TaoAsync(TaoPhieuOTLenh lenh, CancellationToken ct = default);
}

public sealed class PhieuOTService(
    IAppDbContext db, ICurrentUser user, IPhamViDuLieuService phamVi, ISoDuNghiService soDu, IThamSoService thamSo,
    TinhPhieuOT tinh, ChuyenDoiPhieuOT chuyenDoi, TimeProvider time) : IPhieuOTService
{
    private const int DoDaiLyDo = 1000;
    private const int ToiDaNhanVien = 50;
    private const decimal GioToiThieu = 0.5m;

    public async Task<IReadOnlyList<XemTruocPhieuOTDto>> XemTruocAsync(IReadOnlyList<int> nhanVienIds, KhoangOT khoang,
        bool laLamLeTrongCa, CancellationToken ct = default)
    {
        var ketQua = new List<XemTruocPhieuOTDto>();
        foreach (var id in DanhSachNv(nhanVienIds))
        {
            KetQuaTinhPhieu? kq = null;
            var loi = new List<LoiNghiepVuException>();
            try
            {
                kq = await KiemTraAsync(id, khoang, laLamLeTrongCa, null, kiemLyDo: false, ct);
            }
            catch (LoiNghiepVuException ex)
            {
                loi.Add(ex);
                if (ex is LoiTranException lt) kq = lt.KetQua;
            }
            ketQua.Add(new XemTruocPhieuOTDto(id, kq is null ? [] : [.. kq.Doan.Select(SangDto)],
                kq?.Tran.Tran ?? TranOTDto.Rong, kq?.Tran.CanDuyetCap2 ?? false, kq?.CanhBao ?? [], loi));
        }
        return ketQua;
    }

    public async Task<KetQuaTaoPhieuOTDto> TaoAsync(TaoPhieuOTLenh lenh, CancellationToken ct = default)
    {
        var ids = DanhSachNv(lenh.NhanVienIds);
        var lyDo = KiemTra.TuyChon(lenh.LyDo, "lý do", DoDaiLyDo);
        var nguoiDung = user.Id ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongDuQuyen, "Chưa đăng nhập.");
        return await db.TrongTransactionAsync(async c =>
        {
            foreach (var id in ids.Order()) await soDu.KhoaNhanVienAsync(id, c);
            var hopLe = new List<(int Id, KetQuaTinhPhieu Kq)>();
            var loi = new List<(int Id, LoiNghiepVuException Ex)>();
            foreach (var id in ids)
            {
                try { hopLe.Add((id, await KiemTraAsync(id, lenh.Khoang, lenh.LaLamLeTrongCa, lyDo, kiemLyDo: true, c))); }
                catch (LoiNghiepVuException ex) { loi.Add((id, ex)); }
            }
            if (loi.Count > 0)
            {
                // BR-OT-11: một NV lỗi ⇒ không lưu phiếu nào; chiTiet = mã NV lỗi.
                var ma = await db.NhanVien.AsNoTracking().Where(n => loi.Select(l => l.Id).Contains(n.Id))
                    .ToDictionaryAsync(n => n.Id, n => n.MaNhanVien, c);
                throw new LoiNghiepVuException(loi[0].Ex.Ma, loi[0].Ex.Message,
                    [.. loi.Select(l => ma.GetValueOrDefault(l.Id, l.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)))]);
            }

            var bayGio = time.GetUtcNow().UtcDateTime;
            var phieus = new List<PhieuOT>();
            foreach (var (id, kq) in hopLe)
            {
                var p = new PhieuOT
                {
                    NhanVienId = id, NguoiLapId = id == user.NhanVienId ? null : user.NhanVienId, NgayGui = bayGio,
                    LyDo = lyDo, NgayOT = lenh.Khoang.NgayOT, ThoiDiemBatDau = tinh.SangUtc(lenh.Khoang.Tu),
                    ThoiDiemKetThuc = tinh.SangUtc(lenh.Khoang.Den), HinhThucBu = lenh.HinhThucBu,
                    LaLamLeTrongCa = lenh.LaLamLeTrongCa, CanDuyetCap2 = kq.Tran.CanDuyetCap2,
                };
                tinh.GanPhanDoan(p, kq.Doan, false);
                DonNghiAnhXa.GhiLichSu(p, HanhDongDuyet.Gui, null, nguoiDung, bayGio, null);
                db.PhieuOT.Add(p);
                phieus.Add(p);
            }
            await db.SaveChangesAsync(c);
            foreach (var (p, (_, kq)) in phieus.Zip(hopLe))
                await tinh.TinhLaiPhieuDemAsync(p.NhanVienId, NgayBanNgay(kq.Doan), p.Id, c);
            await db.SaveChangesAsync(c);
            var canhBao = hopLe.SelectMany(x => x.Kq.CanhBao).Distinct().ToList();
            return new KetQuaTaoPhieuOTDto(await chuyenDoi.SangDtoAsync(phieus, c), canhBao);
        }, ct);
    }

    /// <summary>Kiểm một NV theo thứ tự 02 §5.4 bước 1 – lỗi đầu tiên ném ra; vượt trần ném kèm kết quả tính.</summary>
    /// <param name="kiemLyDo">false khi xem trước: phiếu quá hạn của HR chỉ cảnh báo W8056, chưa đòi lý do.</param>
    private async Task<KetQuaTinhPhieu> KiemTraAsync(int nhanVienId, KhoangOT khoang, bool laLamLeTrongCa, string? lyDo,
        bool kiemLyDo, CancellationToken ct)
    {
        await DamBaoDuocLapAsync(nhanVienId, ct);
        var nv = await db.NhanVien.AsNoTracking().FirstOrDefaultAsync(n => n.Id == nhanVienId, ct)
            ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Nhân viên không tồn tại.");
        if (nv.TrangThai == TrangThaiNhanVien.DaNghiViec)
            throw new LoiNghiepVuException(MaLoiNghiPhep.NhanVienDaNghiViec, "Nhân viên đã nghỉ việc.");
        if (khoang.GioBatDau.Second != 0 || khoang.GioKetThuc.Second != 0)
            throw new LoiNghiepVuException(MaLoiNghiPhep.DuLieuKhongHopLe, "Giờ OT tính theo phút.");
        var sauSoNgay = await thamSo.LaySoNguyenAsync(MaThamSo.OtPhieuSauSoNgay, ct: ct);
        // module-5 Q-M5-32: HR (DON.TAO toàn KS) được lập quá hạn khi kỳ mở – lý do bắt buộc, cảnh báo W8056.
        var quaHan = khoang.NgayOT < time.HomNay().AddDays(-sauSoNgay);
        if (quaHan && !user.CoQuyen(DanhSachQuyen.DonTao, PhamViDuLieu.ToanKhachSan))
            throw new LoiNghiepVuException(MaLoiNghiPhep.PhieuOTQuaHanLap, "Ngày OT quá hạn lập phiếu.");
        if (quaHan && kiemLyDo && string.IsNullOrWhiteSpace(lyDo))
            throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Phiếu OT quá hạn phải có lý do.");
        var (tu, den) = (khoang.Tu, khoang.Den);
        if (PhanDoanOT.SoGio(tu, den) < GioToiThieu || khoang.GioBatDau == khoang.GioKetThuc)
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhoangOTKhongHopLe, "Khoảng OT không hợp lệ.");
        await db.DamBaoKyMoAsync(DateOnly.FromDateTime(tu), DateOnly.FromDateTime(den.AddTicks(-1)), ct);
        await KiemTrungGioAsync(nhanVienId, tinh.SangUtc(tu), tinh.SangUtc(den), null, ct);

        var kq = await tinh.TinhAsync(nhanVienId, nv.NhomLaoDong, tu, den, laLamLeTrongCa, null, ct);
        if (laLamLeTrongCa && (nv.NhomLaoDong != NhomLaoDong.XoayCa || kq.Doan.Any(d => d.LoaiNgay != LoaiOT.NgayLe)))
            throw new LoiNghiepVuException(MaLoiNghiPhep.DuLieuKhongHopLe,
                "Làm lễ trong ca chỉ áp dụng NV Xoay ca, toàn bộ khoảng thuộc ngày lễ.");
        if (quaHan) kq = kq with { CanhBao = [.. kq.CanhBao, MaLoiNghiPhep.CanhBaoOTQuaHanHR] };
        if (kq.Tran.MaLoi is string ma) throw new LoiTranException(ma, kq);
        return kq;
    }

    /// <summary>E7016 – chồng giờ với phiếu khác còn hiệu lực của NV (theo khoảng đã duyệt).</summary>
    private async Task KiemTrungGioAsync(int nhanVienId, DateTime tuUtc, DateTime denUtc, int? boQua, CancellationToken ct)
    {
        if (await db.PhieuOT.AsNoTracking().AnyAsync(p => p.NhanVienId == nhanVienId && p.Id != boQua
                && TinhPhieuOT.ConHieuLuc.Contains(p.TrangThai) && p.ThoiDiemBatDau < denUtc && tuUtc < p.ThoiDiemKetThuc, ct))
            throw new LoiNghiepVuException(MaLoiNghiPhep.PhieuOTTrungGio, "Trùng giờ với phiếu OT khác.");
    }

    /// <summary>DON.TAO: phạm vi cá nhân ⇒ chỉ cho mình; bộ phận / toàn KS ⇒ NV trong phạm vi.</summary>
    private async Task DamBaoDuocLapAsync(int nhanVienId, CancellationToken ct)
    {
        if (nhanVienId == user.NhanVienId) return;
        if (phamVi.PhamVi(DanhSachQuyen.DonTao) is null or PhamViDuLieu.CaNhan)
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhongDuQuyen, "Bạn chỉ được đăng ký OT cho chính mình.");
        await phamVi.DamBaoTrongPhamViAsync(nhanVienId, DanhSachQuyen.DonTao, ct);
    }

    private static List<int> DanhSachNv(IReadOnlyList<int> ids)
    {
        var ds = ids.Distinct().ToList();
        if (ds.Count is 0 or > ToiDaNhanVien)
            throw new LoiNghiepVuException(MaLoiNghiPhep.DuLieuKhongHopLe, "Danh sách nhân viên không hợp lệ.");
        return ds;
    }

    internal static IReadOnlyCollection<DateOnly> NgayBanNgay(IEnumerable<DoanOT> doan) =>
        [.. doan.Where(d => !d.LaDem && d.LoaiNgay == LoaiOT.NgayThuong).Select(d => d.NgayLich).Distinct()];

    private PhanDoanOTDto SangDto(DoanOT d) =>
        new(tinh.SangUtc(d.TuLuc), tinh.SangUtc(d.DenLuc), d.NgayLich, d.LoaiNgay, d.LaDem, d.SoGio, d.HeSo);
}

/// <summary>Lỗi trần kèm kết quả tính để xem trước vẫn hiện phân đoạn / thanh trần.</summary>
internal sealed class LoiTranException(string ma, KetQuaTinhPhieu ketQua) : LoiNghiepVuException(ma, "Vượt trần OT.")
{
    public KetQuaTinhPhieu KetQua { get; } = ketQua;
}
