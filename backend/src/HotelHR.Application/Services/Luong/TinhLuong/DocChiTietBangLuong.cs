using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>TL-03: một dòng lương + khoản + công + snapshot. 3 truy vấn cố định.</summary>
internal sealed class DocChiTietBangLuong(IAppDbContext db)
{
    public async Task<ChiTietBangLuongDto?> DocAsync(int id, Func<CancellationToken, Task<IReadOnlySet<int>?>> boPhanDuocXem,
        CancellationToken ct)
    {
        var x = await db.BangLuongChiTiet.AsNoTracking().Where(c => c.Id == id).Select(c => new
        {
            Dong = new DongBangLuongDto(c.Id, c.NhanVienId, c.NhanVien.MaNhanVien, c.NhanVien.HoTen, c.BoPhanId, c.BoPhan.Ten,
                c.NhomLaoDong, c.CongChuan, c.CongHuongLuong, c.TongLuongThoiGian, c.TongOT, c.TongPhuCap, c.TongSVC,
                c.TongThuongKhac, c.TongThuNhap, c.KhauTruBaoHiem, c.ThueTNCN, c.DoanPhi, c.TongKhauTruKhac, c.ThucLinh,
                c.TienSVCChiRieng, c.ThucLinhLuong, c.CoCanhBaoChan, 0),
            c.BangLuong.KyLuongId, SnapshotBang = c.BangLuong.ThamSoSnapshot, HopDongSo = c.HopDong.SoHopDong,
            c.HinhThucTraLuong, c.LuongCoBan, c.LuongHieuQua, c.HeSoHieuQua, c.LuongDongBaoHiem, c.DonGiaNgay, c.DonGiaGio,
            c.SoNguoiPhuThuoc, c.ThuNhapChiuThue, c.ThuNhapMienThue, c.ThuNhapTinhThue, c.CanhBao, c.ThamSoSnapshot,
        }).FirstOrDefaultAsync(ct);
        if (x is null) return null;
        if (await boPhanDuocXem(ct) is { } dsBp && !dsBp.Contains(x.Dong.BoPhanId)) return null;

        var khoan = await db.KhoanLuongDong.AsNoTracking().Where(k => k.BangLuongChiTietId == id)
            .OrderBy(k => k.KhoanLuong.ThuTuHienThi).ThenBy(k => k.KhoanLuong.Ma)
            .Select(k => new DongKhoanLuongDto(k.KhoanLuong.Ma, k.KhoanLuong.Ten, k.KhoanLuong.Loai, k.SoLuong, k.DonGia, k.HeSo,
                k.SoTien, k.GhiChu))
            .ToListAsync(ct);
        var nvId = x.Dong.NhanVienId;
        var cong = await db.BangCong.AsNoTracking().Where(b => b.KyLuongId == x.KyLuongId && b.NhanVienId == nvId)
            .Select(b => new CongTomTatDto(b.CongThucTe, b.CongPhepNam, b.CongNghiBu, b.CongNghiLe, b.CongViecRiengCoLuong,
                b.CongKhongLuong, b.CongOmDauThaiSan, b.GioDem, b.GioOT150, b.GioOT200, b.GioOT300, b.GioOTDem))
            .FirstOrDefaultAsync(ct) ?? new CongTomTatDto(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

        var canhBao = DocSnapshotBangLuong.CanhBao(x.CanhBao, nvId);
        return new ChiTietBangLuongDto(x.Dong.Id, x.Dong with { SoCanhBao = canhBao.Count }, x.HopDongSo, x.HinhThucTraLuong,
            x.LuongCoBan, x.LuongHieuQua, x.HeSoHieuQua, x.LuongDongBaoHiem, x.DonGiaNgay, x.DonGiaGio, x.SoNguoiPhuThuoc,
            x.ThuNhapChiuThue, x.ThuNhapMienThue, x.ThuNhapTinhThue, khoan, DocSnapshotBangLuong.DoanLuong(x.ThamSoSnapshot),
            cong, canhBao, DocSnapshotBangLuong.ThamSo(x.SnapshotBang, x.ThamSoSnapshot));
    }
}

/// <summary>Đọc lại JSON do <see cref="GhiBangLuong"/> ghi (03 §3.1–3.2). JSON hỏng ⇒ coi như rỗng, không làm hỏng màn hình.</summary>
internal static class DocSnapshotBangLuong
{
    public static IReadOnlyList<CanhBaoLuongDto> CanhBaoCapBang(string? snapshotBang) =>
        Doc<IReadOnlyList<CanhBaoLuongDto>>(snapshotBang, [], goc => goc.TryGetProperty("canhBaoCapBang", out var p)
            ? ChuyenCanhBao(p.Deserialize<List<CanhBaoLuu>>(GhiBangLuong.Json), null) : []);

    public static IReadOnlyList<CanhBaoLuongDto> CanhBao(string? json, int? nhanVienId) =>
        Doc(json, [], goc => ChuyenCanhBao(goc.Deserialize<List<CanhBaoLuu>>(GhiBangLuong.Json), nhanVienId));

    public static int DemCanhBao(string? json) =>
        Doc(json, 0, goc => goc.ValueKind == JsonValueKind.Array ? goc.GetArrayLength() : 0);

    public static IReadOnlyList<DoanLuongDto> DoanLuong(string? snapshotDong) =>
        Doc<IReadOnlyList<DoanLuongDto>>(snapshotDong, [], goc => goc.TryGetProperty("doanLuong", out var p)
            ? p.Deserialize<List<DoanLuongDto>>(GhiBangLuong.Json) ?? [] : []);

    /// <summary>Tham số chung kỳ + tham số riêng dòng (riêng ghi đè), sắp theo mã.</summary>
    public static IReadOnlyList<CapGiaTriDto> ThamSo(string? snapshotBang, string? snapshotDong)
    {
        var kq = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var json in new[] { snapshotBang, snapshotDong })
            foreach (var (ma, giaTri) in Doc(json, new Dictionary<string, string>(), goc => goc.TryGetProperty("thamSo", out var p)
                         ? p.Deserialize<Dictionary<string, string>>() ?? [] : []))
                kq[ma] = giaTri;
        return [.. kq.Select(x => new CapGiaTriDto(x.Key, x.Value))];
    }

    private static IReadOnlyList<CanhBaoLuongDto> ChuyenCanhBao(List<CanhBaoLuu>? ds, int? nhanVienId) =>
        ds is null ? [] : [.. ds.Select(c => new CanhBaoLuongDto(c.Ma, c.Muc == MucLuu.Chan ? MucRangBuoc.Chan : MucRangBuoc.CanhBao,
            MaCanhBaoLuong.TraMaThongBao(c.Ma), nhanVienId, c.ThamSo ?? []))];

    private static T Doc<T>(string? json, T macDinh, Func<JsonElement, T> doc)
    {
        if (string.IsNullOrWhiteSpace(json)) return macDinh;
        try
        {
            using var d = JsonDocument.Parse(json);
            return doc(d.RootElement);
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or KeyNotFoundException)
        {
            return macDinh;
        }
    }
}
