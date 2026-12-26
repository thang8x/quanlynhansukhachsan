using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.SoDu;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.NghiPhep.Don;

/// <summary>
/// Luồng duyệt chung cho <c>DonTu</c> (module-4/02 §4.3–4.4, 04 §5). 4C xử lý đơn nghỉ; phiếu OT nối thêm ở 4D.
/// Mỗi thao tác một transaction; kiểm <c>rowVersion</c>, trạng thái, quyền theo cấp, kỳ chốt.
/// </summary>
public interface IDuyetDonService
{
    Task<KetQuaDonNghiDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default);
    Task<IReadOnlyList<KetQuaDuyetDonDto>> DuyetNhieuAsync(IReadOnlyList<DonCanDuyet> ds, string? yKien,
        CancellationToken ct = default);
    Task<KetQuaDonNghiDto> TuChoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);
    Task<KetQuaDonNghiDto> HuyAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default);
    Task<KetQuaDonNghiDto> RutNganAsync(int id, string rowVersion, DateOnly denNgayMoi, BuoiNghi buoiKetThucMoi,
        string? lyDo, CancellationToken ct = default);
}

public sealed class DuyetDonService(
    IAppDbContext db, ICurrentUser user, QuyenDonNghi quyen, ISoDuNghiService soDu, TinHieuBaoHiemDonNghi baoHiem,
    ILichLamViecNguon lich, TangCa.IDuyetPhieuOTService duyetPhieuOT, INgayCongThayDoi ngayCong, TimeProvider time)
    : IDuyetDonService
{
    private const int DoDaiYKien = 1000;

    public Task<KetQuaDonNghiDto> DuyetAsync(int id, string rowVersion, string? yKien, CancellationToken ct = default) =>
        ThucHienAsync(id, rowVersion, async (don, bc, canhBao, c) =>
        {
            var tt = DonNghiAnhXa.ThongTin(don);
            DamBaoQuyenCapHienTai(bc, tt);
            if (!bc.KyMo(tt)) throw KyChot();
            var truoc = don.TrangThai;
            if (truoc == TrangThaiDon.ChoDuyet && don.CanDuyetCap2) don.TrangThai = TrangThaiDon.ChoGMDuyet;
            else
            {
                if (await QuyAsync(don, c) is LoaiQuyNghi quy)
                    await soDu.TruAsync(don.NhanVienId, don.Id, quy, NgayTru(don, quy), time.HomNay(), c);
                don.TrangThai = TrangThaiDon.DaDuyet;
            }
            Ghi(don, HanhDongDuyet.Duyet, truoc, KiemTra.TuyChon(yKien, "ý kiến", DoDaiYKien));
            // module-5 Q-M5-29: đơn nghỉ được duyệt ⇒ giải trình chờ trong khoảng đơn tự hủy.
            if (don.TrangThai == TrangThaiDon.DaDuyet)
            {
                await ChamCong.GiaiTrinhService.TuHuyChoTrongKhoangAsync(db, don.NhanVienId, don.TuNgay, don.DenNgay,
                    user.Id ?? throw KhongDuQuyen(), time.GetUtcNow().UtcDateTime, c);
                var caNgay = await db.DonNghiPhepNgay.AsNoTracking().Where(x => x.DonTuId == don.Id && x.Buoi == BuoiNghi.CaNgay)
                    .Select(x => x.Ngay).ToListAsync(c);
                if (await ChamCong.MaCanhBaoNgayCong.CoNgayLogDuAsync(db, don.NhanVienId, caNgay, c))
                    canhBao.Add(ChamCong.MaCanhBaoNgayCong.NghiCoLogDu);
            }
            await db.LuuCoKiemTraAsync(c);
            if (don.TrangThai == TrangThaiDon.DaDuyet) await BaoHiemAsync(don, don.TuNgay, don.DenNgay, canhBao, c);
        }, ct, tinhLaiNgayCong: true);

    public async Task<IReadOnlyList<KetQuaDuyetDonDto>> DuyetNhieuAsync(IReadOnlyList<DonCanDuyet> ds, string? yKien,
        CancellationToken ct = default)
    {
        var ketQua = new List<KetQuaDuyetDonDto>(ds.Count);
        var ids = ds.Select(x => x.Id).ToList();
        var phieuOT = (await db.PhieuOT.AsNoTracking().Where(p => ids.Contains(p.Id)).Select(p => p.Id).ToListAsync(ct)).ToHashSet();
        foreach (var d in ds.DistinctBy(x => x.Id))
        {
            try
            {
                // Phiếu OT dùng luồng duyệt riêng (4D) – cùng lô duyệt với đơn nghỉ.
                if (phieuOT.Contains(d.Id)) await duyetPhieuOT.DuyetAsync(d.Id, d.RowVersion, yKien, ct);
                else await DuyetAsync(d.Id, d.RowVersion, yKien, ct);
                ketQua.Add(new KetQuaDuyetDonDto(d.Id, true, null));
            }
            catch (LoiNghiepVuException ex)
            {
                ketQua.Add(new KetQuaDuyetDonDto(d.Id, false, ex));
            }
        }
        return ketQua;
    }

    public Task<KetQuaDonNghiDto> TuChoiAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default) =>
        ThucHienAsync(id, rowVersion, async (don, bc, _, c) =>
        {
            DamBaoQuyenCapHienTai(bc, DonNghiAnhXa.ThongTin(don));
            var ly = LyDoBatBuoc(lyDo);
            await soDu.HoanTamGiuAsync(don.Id, time.HomNay(), c);
            var truoc = don.TrangThai;
            don.TrangThai = TrangThaiDon.TuChoi;
            Ghi(don, HanhDongDuyet.TuChoi, truoc, ly);
            await db.LuuCoKiemTraAsync(c);
        }, ct);

    public Task<KetQuaDonNghiDto> HuyAsync(int id, string rowVersion, string? lyDo, CancellationToken ct = default) =>
        ThucHienAsync(id, rowVersion, async (don, bc, canhBao, c) =>
        {
            var tt = DonNghiAnhXa.ThongTin(don);
            var cuaToi = bc.LaNguoiGui(tt) || bc.LaNguoiLap(tt);
            var homNay = time.HomNay();
            var ly = KiemTra.TuyChon(lyDo, "lý do", DoDaiYKien);
            var truoc = don.TrangThai;
            if (truoc is TrangThaiDon.ChoDuyet or TrangThaiDon.ChoGMDuyet)
            {
                if (!cuaToi) throw KhongDuQuyen();
                if (!bc.KyMo(tt)) throw KyChot();
                await soDu.HoanTamGiuAsync(don.Id, homNay, c);
            }
            else if (truoc == TrangThaiDon.DaDuyet)
            {
                if (homNay < don.TuNgay) { if (!cuaToi && !bc.CoQuyenDuyetNv(tt)) throw KhongDuQuyen(); }
                else
                {
                    if (bc.LaNguoiGui(tt))
                        throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTuHuyDonDaNghi, "Không tự hủy đơn đã bắt đầu nghỉ.");
                    if (!bc.CoQuyenDuyetNv(tt)) throw KhongDuQuyen();
                    ly = LyDoBatBuoc(lyDo);
                }
                if (!bc.KyMo(tt)) throw KyChot();
                if (await QuyAsync(don, c) is LoaiQuyNghi quy)
                    await soDu.HoanLaiAsync(don.Id, quy, DonNghiAnhXa.LuongTru(don, quy), homNay, c);
            }
            else throw SaiTrangThai();
            don.TrangThai = TrangThaiDon.DaHuy;
            Ghi(don, HanhDongDuyet.Huy, truoc, ly);
            await db.LuuCoKiemTraAsync(c);
            if (truoc == TrangThaiDon.DaDuyet) await BaoHiemAsync(don, don.TuNgay, don.DenNgay, canhBao, c);
        }, ct, tinhLaiNgayCong: true);

    public Task<KetQuaDonNghiDto> RutNganAsync(int id, string rowVersion, DateOnly denNgayMoi, BuoiNghi buoiKetThucMoi,
        string? lyDo, CancellationToken ct = default) =>
        ThucHienAsync(id, rowVersion, async (don, bc, canhBao, c) =>
        {
            var tt = DonNghiAnhXa.ThongTin(don);
            if (don.TrangThai != TrangThaiDon.DaDuyet) throw SaiTrangThai();
            if (!bc.CoQuyenDuyetNv(tt)) throw KhongDuQuyen();
            if (bc.LaNguoiGui(tt)) throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTuDuyetDon, "Không tự rút ngắn đơn của mình.");
            var ly = LyDoBatBuoc(lyDo);
            if (denNgayMoi < don.TuNgay || denNgayMoi > don.DenNgay)
                throw new LoiNghiepVuException(MaLoiNghiPhep.DuLieuKhongHopLe, "Ngày kết thúc mới không hợp lệ.");
            await db.DamBaoKyMoAsync(denNgayMoi, don.DenNgay, c);

            var loai = await db.LoaiNghiPhep.AsNoTracking().FirstAsync(x => x.Id == don.LoaiNghiPhepId, c);
            var moi = await NgayMoiAsync(don, loai, denNgayMoi, buoiKetThucMoi, c);
            var quy = loai.QuyTru;
            var cu = quy is LoaiQuyNghi q0 ? DonNghiAnhXa.LuongTru(don, q0) : don.SoNgay;
            var denCu = don.DenNgay;
            DonNghiAnhXa.GanNgay(db, don, moi);
            var conLai = quy is LoaiQuyNghi q1 ? DonNghiAnhXa.LuongTru(don, q1) : don.SoNgay;
            if (conLai >= cu)
                throw new LoiNghiepVuException(MaLoiNghiPhep.DuLieuKhongHopLe, "Thời gian mới không ngắn hơn đơn hiện tại.");
            if (quy is LoaiQuyNghi q2) await soDu.HoanLaiAsync(don.Id, q2, cu - conLai, time.HomNay(), c);
            var buoiMoi = loai.DonViToiThieu == DonViNghi.Gio ? BuoiNghi.CaNgay : buoiKetThucMoi;
            if (don.TuNgay == denNgayMoi)
            {
                var b = buoiMoi == BuoiNghi.CaNgay ? don.BuoiBatDau : buoiMoi;
                (don.BuoiBatDau, don.BuoiKetThuc) = (b, b);
            }
            else don.BuoiKetThuc = buoiMoi;
            don.DenNgay = denNgayMoi;
            Ghi(don, HanhDongDuyet.RutNgan, don.TrangThai, $"{DonNghiAnhXa.KhoangNgan(don.TuNgay, denCu)} → "
                + $"{DonNghiAnhXa.KhoangNgan(don.TuNgay, denNgayMoi)}: {ly}");
            await db.LuuCoKiemTraAsync(c);
            await BaoHiemAsync(don, don.TuNgay, denCu, canhBao, c);
        }, ct, tinhLaiNgayCong: true);

    /// <summary>
    /// Khung chung: nạp đơn + ngữ cảnh quyền, kiểm rowVersion, chạy thao tác, trả đơn mới + cảnh báo.
    /// <paramref name="tinhLaiNgayCong"/>: sau commit báo M5 tính lại ngày công trên khoảng đơn trước thao tác (module-5/02 §4.6).
    /// </summary>
    private async Task<KetQuaDonNghiDto> ThucHienAsync(int id, string rowVersion,
        Func<DonNghiPhep, BoiCanhQuyenDon, List<string>, CancellationToken, Task> thaoTac, CancellationToken ct,
        bool tinhLaiNgayCong = false)
    {
        (int Nv, DateOnly Tu, DateOnly Den) khoang = default;
        var kq = await db.TrongTransactionAsync(async c =>
        {
            var don = await db.DonNghiPhep.Include(x => x.Ngay).FirstOrDefaultAsync(x => x.Id == id, c)
                ?? throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTimThay, "Đơn không tồn tại.");
            db.KiemTra(don, rowVersion);
            khoang = (don.NhanVienId, don.TuNgay, don.DenNgay);
            await soDu.KhoaNhanVienAsync(don.NhanVienId, c);
            var bc = await quyen.TaiAsync([DonNghiAnhXa.ThongTin(don)], c);
            var canhBao = new List<string>();
            await thaoTac(don, bc, canhBao, c);
            var thaoTacMoi = (await quyen.TaiAsync([DonNghiAnhXa.ThongTin(don)], c)).Tinh(DonNghiAnhXa.ThongTin(don));
            return new KetQuaDonNghiDto(DonNghiAnhXa.SangDto(don, thaoTacMoi), canhBao);
        }, ct);
        if (tinhLaiNgayCong) await ngayCong.DanhDauAsync([khoang.Nv], khoang.Tu, khoang.Den, ct);
        return kq;
    }

    private static void DamBaoQuyenCapHienTai(BoiCanhQuyenDon bc, DonThongTin tt)
    {
        if (tt.TrangThai is not (TrangThaiDon.ChoDuyet or TrangThaiDon.ChoGMDuyet)) throw SaiTrangThai();
        if (bc.TuDuyet(tt))
            throw new LoiNghiepVuException(MaLoiNghiPhep.KhongTuDuyetDon, "Không được tự duyệt đơn này.");
        if (!bc.CoQuyenCapHienTai(tt)) throw KhongDuQuyen();
    }

    /// <summary>Ngày còn lại sau rút ngắn: nghỉ bù giữ giờ các ngày còn lại; loại khác tính lại buổi ngày cuối.</summary>
    private async Task<IReadOnlyList<NgayTrongDonDto>> NgayMoiAsync(DonNghiPhep don, LoaiNghiPhep loai, DateOnly den,
        BuoiNghi buoi, CancellationToken ct)
    {
        if (loai.DonViToiThieu == DonViNghi.Gio)
            return [.. don.Ngay.Where(x => x.Ngay <= den).OrderBy(x => x.Ngay)
                .Select(x => new NgayTrongDonDto(x.Ngay, LoaiNgayLich.LamViec, x.Buoi, x.SoNgay, x.SoGio, true))];
        var lichNv = (await lich.LayLichAsync([don.NhanVienId], don.TuNgay, den, ct)).GetValueOrDefault(don.NhanVienId) ?? [];
        var buoiDau = don.TuNgay == den ? (buoi == BuoiNghi.CaNgay ? don.BuoiBatDau : buoi) : don.BuoiBatDau;
        return TinhNgayNghi.Tinh(lichNv, loai.DonViToiThieu, loai.CachDemNgay, don.TuNgay, den, buoiDau,
            don.TuNgay == den ? buoiDau : buoi, null);
    }

    private async Task BaoHiemAsync(DonNghiPhep don, DateOnly tu, DateOnly den, List<string> canhBao, CancellationToken ct)
    {
        if (don.LoaiNghi is not (LoaiNghi.OmDau or LoaiNghi.ThaiSan or LoaiNghi.KhongLuong)) return;
        if (await baoHiem.CapNhatAsync(don.NhanVienId, don.Id, tu, den, ct))
        {
            canhBao.Add(MaLoiNghiPhep.CanhBaoBienDongBh);
            await db.SaveChangesAsync(ct);
        }
    }

    private async Task<LoaiQuyNghi?> QuyAsync(DonNghiPhep don, CancellationToken ct) =>
        await db.LoaiNghiPhep.AsNoTracking().Where(x => x.Id == don.LoaiNghiPhepId)
            .Select(x => x.QuyTru).FirstOrDefaultAsync(ct);

    private static IReadOnlyList<NgayTru> NgayTru(DonNghiPhep don, LoaiQuyNghi quy) =>
        [.. don.Ngay.Select(x => new NgayTru(x.Ngay, quy == LoaiQuyNghi.NghiBu ? x.SoGio ?? 0 : x.SoNgay))];

    private void Ghi(DonNghiPhep don, HanhDongDuyet hanhDong, TrangThaiDon truoc, string? ghiChu) =>
        DonNghiAnhXa.GhiLichSu(don, hanhDong, truoc,
            user.Id ?? throw KhongDuQuyen(), time.GetUtcNow().UtcDateTime, ghiChu);

    private static string LyDoBatBuoc(string? lyDo) => string.IsNullOrWhiteSpace(lyDo)
        ? throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Phải nhập lý do.")
        : KiemTra.BatBuoc(lyDo, "lý do", DoDaiYKien);

    private static LoiNghiepVuException SaiTrangThai() =>
        new(MaLoiNghiPhep.DonSaiTrangThai, "Trạng thái đơn không cho thao tác này.");
    private static LoiNghiepVuException KyChot() =>
        new(MaLoiNghiPhep.KyDonTuDaChot, "Ngày của đơn thuộc kỳ đơn từ đã chốt.");
    private static LoiNghiepVuException KhongDuQuyen() =>
        new(MaLoiNghiPhep.KhongDuQuyen, "Bạn không có quyền thao tác đơn này.");
}
