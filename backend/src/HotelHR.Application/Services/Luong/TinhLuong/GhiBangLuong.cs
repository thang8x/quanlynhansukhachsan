using System.Text.Encodings.Web;
using System.Text.Json;
using HotelHR.Application.Common;
using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.Luong.TinhLuong;

public interface IGhiBangLuong
{
    /// <summary>Xóa cứng chi tiết Nháp cũ rồi gắn đồ thị mới vào <paramref name="bang"/> (chưa SaveChanges).</summary>
    Task GhiAsync(BangLuong bang, KetQuaKy ketQua, DuLieuKy duLieu, CancellationToken ct);
}

/// <summary>
/// Ghi kết quả (M6-AN-07 §6.2): G1 <c>ExecuteDelete</c> xóa cứng chi tiết bảng Nháp (cascade khoản – KT-01, không qua interceptor);
/// G2 đồ thị chi tiết + khoản, lưu một lần ở service; G3 không audit từng dòng (<c>IKhongGhiAuditDong</c>); G4 snapshot chung ở bảng.
/// </summary>
public sealed class GhiBangLuong(IAppDbContext db) : IGhiBangLuong
{
    internal static readonly JsonSerializerOptions Json = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public async Task GhiAsync(BangLuong bang, KetQuaKy ketQua, DuLieuKy duLieu, CancellationToken ct)
    {
        if (bang.Id > 0)
            await db.BangLuongChiTiet.IgnoreQueryFilters().Where(x => x.BangLuongId == bang.Id).ExecuteDeleteAsync(ct);

        foreach (var d in ketQua.Dong)
        {
            var nv = d.NhanVien;
            bang.ChiTiet.Add(new BangLuongChiTiet
            {
                NhanVienId = nv.Id, HopDongId = nv.HopDong!.Id, BoPhanId = d.BoPhanId, ChucDanhId = d.ChucDanhId,
                NhomLaoDong = d.NhomLaoDong, HinhThucTraLuong = d.HinhThucTraLuong,
                LuongCoBan = d.LuongCoBan, LuongHieuQua = d.LuongHieuQua, HeSoHieuQua = nv.HeSoHieuQua,
                LuongDongBaoHiem = d.LuongDongBaoHiem, NgayCongChuan = d.CongChuan, CongChuan = d.CongChuan,
                CongHuongLuong = d.CongHuongLuong, CongThucTe = d.CongThucTe,
                DonGiaNgay = Math.Round(d.DonGiaNgay, 2, MidpointRounding.AwayFromZero),
                DonGiaGio = Math.Round(d.DonGiaGio, 2, MidpointRounding.AwayFromZero),
                SoNguoiPhuThuoc = nv.SoNguoiPhuThuoc, NganHang = Cat(nv.NganHang, 100), SoTaiKhoan = Cat(nv.SoTaiKhoan, 30),
                TongThuNhap = d.TongThuNhap, ThuNhapChiuThue = d.ThuNhapChiuThue, ThuNhapMienThue = d.ThuNhapMienThue,
                ThuNhapTinhThue = d.ThuNhapTinhThue, KhauTruBaoHiem = d.KhauTruBaoHiem, ThueTNCN = d.ThueTNCN, DoanPhi = d.DoanPhi,
                ThucLinh = d.ThucLinh, TienSVCChiRieng = d.TienSVCChiRieng, ThucLinhLuong = d.ThucLinhLuong,
                TongLuongThoiGian = d.TongLuongThoiGian, TongOT = d.TongOT, TongPhuCap = d.TongPhuCap, TongSVC = d.TongSVC,
                TongThuongKhac = d.TongThuongKhac, TongKhauTruKhac = d.TongKhauTruKhac,
                CanhBao = d.CanhBao.Count == 0 ? null : CanhBaoJson(d.CanhBao),
                CoCanhBaoChan = d.CoCanhBaoChan,
                ThamSoSnapshot = JsonSerializer.Serialize(new SnapshotDong(d.DoanLuong, d.ThamSoRieng), Json),
                KhoanLuongDong = [.. d.Khoan.Select(k => new KhoanLuongDong
                {
                    KhoanLuongId = k.Khoan.Id, SoTien = k.SoTien, SoLuong = Lam2(k.SoLuong), DonGia = Lam2(k.DonGia),
                    HeSo = Lam2(k.HeSo), GhiChu = Cat(k.GhiChu, 500),
                })],
            });
        }
    }

    /// <summary>Snapshot chung của lần tính (KT-03) – tham số, biểu thuế, cảnh báo cấp bảng.</summary>
    public static string SnapshotBang(DuLieuKy d, KetQuaKy kq) => JsonSerializer.Serialize(new
    {
        thamSo = d.ThamSoGoc,
        bieuThue = d.BieuThue,
        canhBaoCapBang = DocCanhBao(kq.CanhBaoCapBang),
    }, Json);

    public static string CanhBaoJson(IEnumerable<CanhBaoTinh> ds) => JsonSerializer.Serialize(DocCanhBao(ds), Json);

    private static IEnumerable<CanhBaoLuu> DocCanhBao(IEnumerable<CanhBaoTinh> ds) =>
        ds.Select(c => new CanhBaoLuu(c.Ma, c.Muc == MucRangBuoc.Chan ? MucLuu.Chan : MucLuu.CanhBao, c.ThamSo));

    // Số lượng / đơn giá / hệ số: cột decimal(18,2) – làm tròn hiển thị (tính toán đã dùng giá trị đủ chính xác).
    private static decimal? Lam2(decimal? x) => x is decimal v ? Math.Round(v, 2, MidpointRounding.AwayFromZero) : null;

    private static string? Cat(string? s, int max) => s is null || s.Length <= max ? s : s[..max];
}

/// <summary>Định dạng lưu cảnh báo (03 §3.2): <c>[{ma, muc, thamSo}]</c>, <c>muc</c> = CHAN | CANH_BAO.</summary>
public sealed record CanhBaoLuu(string Ma, string Muc, IReadOnlyList<string> ThamSo);

public static class MucLuu
{
    public const string Chan = "CHAN";
    public const string CanhBao = "CANH_BAO";
}

/// <summary>Snapshot riêng của dòng: đoạn lương + tham số riêng (NPT, cư trú, cách tính thuế…).</summary>
public sealed record SnapshotDong(IReadOnlyList<DoanLuongKetQua> DoanLuong, IReadOnlyDictionary<string, string> ThamSo);
