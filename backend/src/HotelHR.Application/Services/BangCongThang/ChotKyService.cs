using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Services.ChamCong;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Application.Services.NghiPhep.ChotKy;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.BangCongThang;

/// <summary>
/// Chốt kỳ hợp nhất (module-5/02 §7.3–7.4): một đường xử lý cho <c>chotBangCong</c> và <c>chotKyDonTu</c> (M4),
/// <c>moKhoaBangCong</c> và <c>moKhoaKyDonTu</c>. Kỳ = <c>KyLuong</c> tháng; khóa ứng dụng theo kỳ như M4.
/// </summary>
public interface IChotKyService
{
    /// <returns>Cảnh báo đã được xác nhận (W8052, W8055, W7004).</returns>
    Task<IReadOnlyList<string>> ChotAsync(int nam, int thang, string? lyDo, bool xacNhanCanhBao, CancellationToken ct = default);
    Task MoKhoaAsync(int nam, int thang, string? lyDo, CancellationToken ct = default);
}

public sealed class ChotKyService(
    IAppDbContext db, ICurrentUser user, NapBangCong nap, DoiSoatBangCong doiSoat, BangCongService bangCong,
    KyLuongBangCong kyLuong, INgayCongService ngayCong, IThamSoService thamSo, TimeProvider time) : IChotKyService
{
    private const int DoDaiLyDo = 500;
    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    private static readonly TrangThaiDon[] DangCho = [TrangThaiDon.ChoDuyet, TrangThaiDon.TBPDaDuyet, TrangThaiDon.ChoGMDuyet];

    public Task<IReadOnlyList<string>> ChotAsync(int nam, int thang, string? lyDo, bool xacNhanCanhBao,
        CancellationToken ct = default) =>
        db.TrongTransactionAsync<IReadOnlyList<string>>(async c =>
        {
            KyDonTuService.Khoang(nam, thang);
            await db.KhoaUngDungAsync($"KyDonTu:{nam}-{thang}", c);
            var ky = await kyLuong.LayHoacTaoAsync(nam, thang, c);
            if (ky.TrangThai != TrangThaiKyLuong.Mo)
                throw new LoiNghiepVuException(MaLoiNghiPhep.DonSaiTrangThai, "Kỳ đã chốt hoặc đã khóa.");
            // 2 – việc dở M4 (giữ mã E7021 và chiTiet của M4).
            var viecDo = await KyDonTuService.DemViecDoAsync(db, ky.TuNgay, ky.DenNgay, c);
            if (viecDo.ChoDuyet > 0 || viecDo.ChuaXacNhan > 0)
                throw new LoiNghiepVuException(MaLoiNghiPhep.KyDonTuConViecDo, "Kỳ còn đơn / phiếu chưa xử lý xong.",
                    [So(viecDo.ChoDuyet), So(viecDo.ChuaXacNhan)]);
            // 3 – đổi ca / giải trình chờ.
            var (doiCa, giaiTrinh) = await DemDonCaChamCongChoAsync(db, ky.TuNgay, ky.DenNgay, c);
            if (doiCa + giaiTrinh > 0)
                throw new LoiNghiepVuException(MaLoiBangCong.ConDonCaChamCongCho, "Còn đơn đổi ca / giải trình chờ xử lý.",
                    [So(doiCa), So(giaiTrinh)]);

            // ĐS-01 tự tính lại ngày công thiếu, rồi tổng hợp NV chưa có / cũ hơn lần tính ngày công cuối.
            var thieu = await doiSoat.ThieuNgayCongAsync(ky, null, c);
            if (thieu.Count > 0)
                await ngayCong.TinhLaiAsync([.. thieu.Select(x => x.NhanVienId).Distinct()], thieu.Min(x => x.Ngay),
                    thieu.Max(x => x.Ngay), c);
            await TongHopCuAsync(ky, c);

            // 4 – bộ phận chưa xác nhận.
            var lyDoChuan = string.IsNullOrWhiteSpace(lyDo) ? null : KiemTra.BatBuoc(lyDo, "lý do", DoDaiLyDo);
            var chuaXn = await BoPhanChuaXacNhanAsync(ky, c);
            if (chuaXn > 0)
            {
                if (ky.HanXacNhanCong is not DateOnly han || time.HomNay() <= han)
                    throw new LoiNghiepVuException(MaLoiBangCong.BoPhanChuaXacNhan, "Còn bộ phận chưa xác nhận bảng công.", [So(chuaXn)]);
                if (lyDoChuan is null)
                    throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Quá hạn xác nhận – phải nhập lý do chốt.");
            }

            // 5, 6 – đối soát và cảnh báo.
            var tinh = await nap.TinhAsync(ky.TuNgay, ky.DenNgay, null, null, c);
            var ds = await doiSoat.KiemAsync(ky, null, tinh, c);
            var chan = ds.Where(x => x.Chan).GroupBy(x => x.Ma).OrderBy(g => g.Key).Select(g => $"{g.Key}:{g.Count()}").ToList();
            if (chan.Count > 0)
                throw new LoiNghiepVuException(MaLoiBangCong.DoiSoatLech, "Đối soát bảng công còn lệch.", chan);
            var canhBao = new List<string>();
            if (ds.Count > 0) canhBao.Add(MaLoiBangCong.CanhBaoChung);
            if (await ConHanPhieuOTAsync(thamSo, ky.DenNgay, time.HomNay(), c)) canhBao.Add(MaLoiBangCong.CanhBaoHanPhieuOT);
            if (viecDo.ThieuGiayTo > 0) canhBao.Add(MaLoiNghiPhep.CanhBaoThieuGiayTo);
            if (canhBao.Count > 0 && !xacNhanCanhBao)
                throw new LoiNghiepVuException(MaLoiBangCong.BangCongConCanhBao, "Bảng công còn cảnh báo – xác nhận để chốt.", canhBao);

            // Chốt: tổng hợp lại toàn KS, khóa bảng công / lịch, đổi trạng thái kỳ, nhật ký.
            foreach (var b in await bangCong.GhiAsync(ky, tinh, null, c)) b.TrangThai = TrangThaiBangCong.DaChot;
            await db.LichLamViec.Where(l => l.Ngay >= ky.TuNgay && l.Ngay <= ky.DenNgay && l.TrangThai == TrangThaiLich.DaCongBo)
                .ForEachAsync(l => l.TrangThai = TrangThaiLich.DaKhoa, c);
            ky.TrangThai = TrangThaiKyLuong.DaChotCong;
            ky.ThoiDiemChotCong = time.GetUtcNow().UtcDateTime;
            GhiAudit(ky, "ChotBangCong", lyDoChuan, canhBao);
            await db.LuuCoKiemTraAsync(c);
            return canhBao;
        }, ct);

    public Task MoKhoaAsync(int nam, int thang, string? lyDo, CancellationToken ct = default) =>
        db.TrongTransactionAsync(async c =>
        {
            KyDonTuService.Khoang(nam, thang);
            if (string.IsNullOrWhiteSpace(lyDo))
                throw new LoiNghiepVuException(MaLoiNghiPhep.LyDoBatBuoc, "Phải nhập lý do mở khóa.");
            var ly = KiemTra.BatBuoc(lyDo, "lý do", DoDaiLyDo);
            await db.KhoaUngDungAsync($"KyDonTu:{nam}-{thang}", c);
            var ky = await db.KyLuong.FirstOrDefaultAsync(k => k.Nam == nam && k.Thang == thang, c);
            if (ky is not { TrangThai: TrangThaiKyLuong.DaChotCong })
                throw new LoiNghiepVuException(MaLoiNghiPhep.DonSaiTrangThai, "Chỉ mở khóa được kỳ đã chốt, chưa khóa lương.");
            ky.TrangThai = TrangThaiKyLuong.Mo;
            ky.ThoiDiemChotCong = null;
            await db.BangCong.Where(b => b.KyLuongId == ky.Id).ForEachAsync(b => b.TrangThai = TrangThaiBangCong.Nhap, c);
            foreach (var x in await db.XacNhanBangCongBoPhan.Where(x => x.KyLuongId == ky.Id).ToListAsync(c))
                db.XacNhanBangCongBoPhan.Remove(x);
            await db.LichLamViec.Where(l => l.Ngay >= ky.TuNgay && l.Ngay <= ky.DenNgay && l.TrangThai == TrangThaiLich.DaKhoa)
                .ForEachAsync(l => l.TrangThai = TrangThaiLich.DaCongBo, c);
            GhiAudit(ky, "MoKhoaBangCong", ly, []);
            await db.LuuCoKiemTraAsync(c);
            return 0;
        }, ct);

    /// <summary>Điều kiện 3 (02 §7.3): đơn đổi ca (theo ngày ca) và giải trình (theo ngày công) đang chờ trong kỳ.</summary>
    public static async Task<(int DoiCa, int GiaiTrinh)> DemDonCaChamCongChoAsync(IAppDbContext db, DateOnly tu, DateOnly den,
        CancellationToken ct)
    {
        var doiCa = await db.DonDoiCa.AsNoTracking()
            .CountAsync(d => DangCho.Contains(d.TrangThai) && d.LichLamViec.Ngay >= tu && d.LichLamViec.Ngay <= den, ct);
        var giaiTrinh = await db.DonGiaiTrinhChamCong.AsNoTracking()
            .CountAsync(d => DangCho.Contains(d.TrangThai) && d.NgayCong.Ngay >= tu && d.NgayCong.Ngay <= den, ct);
        return (doiCa, giaiTrinh);
    }

    /// <summary>W8055: hôm nay còn trong hạn lập phiếu OT bổ sung cho ngày cuối kỳ (<c>OT_PHIEU_SAU_SO_NGAY</c>, M4).</summary>
    public static async Task<bool> ConHanPhieuOTAsync(IThamSoService thamSo, DateOnly denKy, DateOnly homNay, CancellationToken ct) =>
        homNay <= denKy.AddDays(await thamSo.LaySoNguyenAsync(MaThamSo.OtPhieuSauSoNgay, denKy, ct));

    /// <summary>Tổng hợp NV chưa có dòng bảng công hoặc dòng cũ hơn lần tính ngày công cuối (không đụng dòng đã cập nhật).</summary>
    private async Task TongHopCuAsync(KyLuong ky, CancellationToken ct)
    {
        var tinh = await nap.TinhAsync(ky.TuNgay, ky.DenNgay, null, null, ct);
        var luu = await db.BangCong.AsNoTracking().Where(b => b.KyLuongId == ky.Id)
            .Select(b => new { b.NhanVienId, b.ThoiDiemTongHop }).ToDictionaryAsync(b => b.NhanVienId, b => b.ThoiDiemTongHop, ct);
        var tinhCuoi = await db.NgayCong.AsNoTracking().Where(n => n.Ngay >= ky.TuNgay && n.Ngay <= ky.DenNgay)
            .GroupBy(n => n.NhanVienId).Select(g => new { g.Key, Max = g.Max(n => n.ThoiDiemTinh) })
            .ToDictionaryAsync(x => x.Key, x => x.Max, ct);
        var cu = tinh.Where(x => !luu.TryGetValue(x.NhanVienId, out var t) || t is null
            || (tinhCuoi.TryGetValue(x.NhanVienId, out var m) && m > t)).ToList();
        if (cu.Count == 0) return;
        // Tập bộ phận rỗng ⇒ GhiAsync chỉ chạm dòng của các NV trong 'cu', không xóa dòng khác.
        await bangCong.GhiAsync(ky, cu, new HashSet<int>(), ct);
        await db.SaveChangesAsync(ct);
    }

    private async Task<int> BoPhanChuaXacNhanAsync(KyLuong ky, CancellationToken ct)
    {
        var bp = await db.BangCong.AsNoTracking().Where(b => b.KyLuongId == ky.Id && b.BoPhanId != null)
            .Select(b => b.BoPhanId!.Value).Distinct().ToListAsync(ct);
        var xn = await db.XacNhanBangCongBoPhan.AsNoTracking().Where(x => x.KyLuongId == ky.Id).Select(x => x.BoPhanId)
            .ToListAsync(ct);
        return bp.Except(xn).Count();
    }

    private static string So(int n) => n.ToString(CultureInfo.InvariantCulture);

    private void GhiAudit(KyLuong ky, string hanhDong, string? lyDo, IReadOnlyList<string> canhBao) => db.AuditLog.Add(new AuditLog
    {
        ThoiDiem = time.GetUtcNow().UtcDateTime, NguoiThucHien = user.TenDangNhap, TenBang = nameof(KyLuong),
        KhoaChinh = ky.Id.ToString(CultureInfo.InvariantCulture), HanhDong = HanhDongAudit.Sua,
        GiaTriMoi = JsonSerializer.Serialize(new { HanhDong = hanhDong, ky.Nam, ky.Thang, LyDo = lyDo, CanhBao = canhBao }, JsonOptions),
    });
}
