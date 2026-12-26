using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Application.Services.NghiPhep;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.ChamCong;

/// <summary>Kết quả một lượt tính lại: số ngày công ghi, số dòng bỏ qua vì kỳ đã chốt.</summary>
public sealed record KetQuaTinhLaiDto(int SoNgayCong, int SoNgayBoQua);

/// <summary>Tính lại ngày công theo lô NV × khoảng ngày (module-5/02 §4.6).</summary>
public interface INgayCongService
{
    /// <summary><paramref name="nhanVienIds"/> null = mọi NV có lịch trong khoảng.</summary>
    Task<KetQuaTinhLaiDto> TinhLaiAsync(IReadOnlyCollection<int>? nhanVienIds, DateOnly tuNgay, DateOnly denNgay,
        CancellationToken ct = default);
}

public sealed class NgayCongService(IAppDbContext db, NapNgayCong nap, TimeProvider time) : INgayCongService
{
    public async Task<KetQuaTinhLaiDto> TinhLaiAsync(IReadOnlyCollection<int>? nhanVienIds, DateOnly tuNgay, DateOnly denNgay,
        CancellationToken ct = default)
    {
        var homNay = time.HomNay();
        if (denNgay > homNay) denNgay = homNay;
        if (tuNgay > denNgay || nhanVienIds is { Count: 0 }) return new KetQuaTinhLaiDto(0, 0);

        var d = await nap.NapAsync(nhanVienIds, tuNgay, denNgay, ct);
        var bayGio = time.GetLocalNow().DateTime;
        var nowUtc = time.GetUtcNow().UtcDateTime;
        int ghi = 0, boQua = 0;
        foreach (var dong in d.Lich)
        {
            if (d.KyDaChot.ThuocKhoang(dong.Ngay)) { boQua++; continue; }
            if (!d.Ca.TryGetValue(dong.CaId, out var ca)) continue;
            var khoang = GioCa.Tinh(ca, dong.Ngay);
            var (tu, den) = NapNgayCong.CuaSo(khoang);
            var log = d.Log[dong.NhanVienId].Where(l => l.ThoiDiem >= tu && l.ThoiDiem <= den).ToList();
            var ot = d.OT[dong.NhanVienId].Where(o => o.Tu < den && o.Den > tu).Sum(o => o.SoGio);
            var (dsMuon, dsSom) = d.DungSai[dong.CaId];
            var kq = TinhNgayCong.Tinh(new DauVaoNgayCong(dong.Ngay, ca, dsMuon, dsSom, [.. log.Select(l => l.ThoiDiem)],
                d.Nghi.GetValueOrDefault((dong.NhanVienId, dong.Ngay)), d.NgayLe.Contains((dong.NhanVienId, dong.Ngay)), ot, bayGio),
                d.ThamSo);
            d.HienCo.TryGetValue(dong.Id, out var cu);
            if (kq is null)
            {
                // Ca nghỉ không rơi vào ngày lễ ⇒ không có ngày công; "đang trong ca" ⇒ giữ nguyên.
                if (cu is not null && ca.LaCaNghi) db.NgayCong.Remove(cu);
                continue;
            }
            var nc = cu ?? new NgayCong { LichLamViecId = dong.Id, NhanVienId = dong.NhanVienId, Ngay = dong.Ngay };
            Ghi(nc, kq, log.Any(l => l.Nguon == NguonChamCong.NhapTay), nowUtc);
            if (cu is null) db.NgayCong.Add(nc);
            ghi++;
        }
        foreach (var mc in d.MoCoi.Where(m => !d.KyDaChot.ThuocKhoang(m.Ngay))) db.NgayCong.Remove(mc);
        await db.SaveChangesAsync(ct);
        return new KetQuaTinhLaiDto(ghi, boQua);
    }

    private void Ghi(NgayCong nc, KetQuaNgayCong kq, bool laNhapTay, DateTime nowUtc)
    {
        nc.GioVaoThucTe = kq.GioVao is { } v ? time.SangUtc(v) : null;
        nc.GioRaThucTe = kq.GioRa is { } r ? time.SangUtc(r) : null;
        nc.PhutDiMuon = kq.PhutDiMuon;
        nc.PhutVeSom = kq.PhutVeSom;
        nc.GioLamThucTe = kq.GioLamThucTe;
        nc.GioDem = kq.GioDem;
        nc.GioOTPhatSinh = kq.GioOTPhatSinh;
        nc.GioOTCongNhan = kq.GioOTCongNhan;
        nc.SoCong = kq.SoCong;
        nc.SoCongNghi = kq.SoCongNghi;
        nc.TrangThai = kq.TrangThai;
        nc.LaNhapTay = laNhapTay;
        nc.MaCanhBao = kq.CanhBao.Count == 0 ? null : string.Join(',', kq.CanhBao);
        nc.ThoiDiemTinh = nowUtc;
    }
}

/// <summary>Cài đặt hook M4 (04 §7): đơn nghỉ / phiếu OT / ngày lễ đổi ⇒ tính lại ngày công ngay (đồng bộ, sau commit).</summary>
public sealed class NgayCongThayDoi(INgayCongService ngayCong) : INgayCongThayDoi
{
    public async Task DanhDauAsync(IReadOnlyCollection<int> nhanVienIds, DateOnly tuNgay, DateOnly denNgay, CancellationToken ct) =>
        await ngayCong.TinhLaiAsync(nhanVienIds, tuNgay.AddDays(-1), denNgay.AddDays(1), ct);

    public async Task DanhDauTatCaAsync(DateOnly ngay, CancellationToken ct) =>
        await ngayCong.TinhLaiAsync(null, ngay, ngay, ct);
}
