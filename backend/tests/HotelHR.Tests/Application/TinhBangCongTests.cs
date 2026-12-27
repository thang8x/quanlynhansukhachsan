using HotelHR.Application.Services.BangCongThang;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Application;

/// <summary>B5D.1 – công chuẩn và tổng hợp một dòng bảng công (module-5/02 §7.1, 07 TC-BC-01…03).</summary>
public class TinhBangCongTests
{
    private static readonly DateOnly Tu = new(2027, 1, 1), Den = new(2027, 1, 31);
    private static readonly DateOnly HomNay = new(2027, 2, 2);

    private static NgayCongNguon Nc(int ngay, decimal cong = 1, TrangThaiNgayCong tt = TrangThaiNgayCong.DuCong,
        decimal otPhatSinh = 0, string? canhBao = null) =>
        new(new DateOnly(2027, 1, ngay), cong, tt, 0, 0, cong * 8, 0, otPhatSinh, 0, canhBao);

    private static DuLieuBangCongNv Nv(NhomLaoDong nhom, DateOnly? vaoLam = null, IReadOnlyList<NgayCongNguon>? nc = null,
        IReadOnlyDictionary<DateOnly, bool>? lich = null, IReadOnlyList<NghiNguon>? nghi = null, IReadOnlyList<OTNguon>? ot = null) =>
        new(1, 10, nhom, vaoLam ?? new DateOnly(2024, 1, 1), null, nc ?? [], lich ?? Lich(), nghi ?? [], ot ?? []);

    /// <summary>Lịch đủ mọi ngày (ca làm) – để không sinh cảnh báo thiếu lịch.</summary>
    private static Dictionary<DateOnly, bool> Lich(params int[] caNghi) =>
        Enumerable.Range(1, 31).ToDictionary(d => new DateOnly(2027, 1, d), d => caNghi.Contains(d));

    private static BangCongNhanVien Tinh(DuLieuBangCongNv v, params DateOnly[] ngayLe) =>
        TinhBangCong.Tinh(v, Tu, Den, HomNay, ngayLe.ToHashSet());

    [Fact]
    public void TC_BC_01_cong_chuan_BO_xoay_ca_va_vao_giua_thang()
    {
        Assert.Equal(21m, CongChuan.Tinh(NhomLaoDong.BO, Tu, Den));
        Assert.Equal(26m, CongChuan.Tinh(NhomLaoDong.XoayCa, Tu, Den));
        var vao = Tinh(Nv(NhomLaoDong.XoayCa, new DateOnly(2027, 1, 15)));
        Assert.Equal(14m, vao.SoLieu.CongChuan); // 15–31: 17 ngày − 3 Chủ nhật
    }

    [Fact]
    public void TC_BC_02_cot_nghi_vang_va_OT()
    {
        var v = Nv(NhomLaoDong.BO,
            nc: [Nc(4), Nc(5, 0, TrangThaiNgayCong.VangKhongPhep)],
            nghi: [new(new(2027, 1, 6), LoaiNghi.PhepNam, 1, null), new(new(2027, 1, 7), LoaiNghi.PhepNam, 1, null),
                new(new(2027, 1, 8), LoaiNghi.NghiBu, 0.5m, 4)],
            ot: [new(LoaiOT.NgayThuong, false, 3), new(LoaiOT.NgayLe, true, 8)]);
        var s = Tinh(v, new DateOnly(2027, 1, 1)).SoLieu;
        Assert.Equal((2m, 0.5m, 1m, 1m), (s.CongPhepNam, s.CongNghiBu, s.CongNghiLe, s.CongVangKhongPhep));
        Assert.Equal((3m, 0m, 8m, 8m), (s.GioOT150, s.GioOT200, s.GioOT300, s.GioOTDem));
        Assert.Equal(1m, s.CongThucTe);
    }

    [Fact]
    public void TC_BC_03_xoay_ca_lam_ngay_le_tinh_cong_le_khong_tinh_thuc_te()
    {
        var le = new DateOnly(2027, 1, 1);
        var v = Nv(NhomLaoDong.XoayCa, nc: [Nc(1, canhBao: "W8040"), Nc(2)], ot: [new(LoaiOT.NgayLe, false, 8)]);
        var kq = Tinh(v, le);
        Assert.Equal((1m, 1m, 8m), (kq.SoLieu.CongNghiLe, kq.SoLieu.CongThucTe, kq.SoLieu.GioOT300));
        Assert.Contains(kq.CanhBao, c => c.Ma == CanhBaoBangCong.LamLeChuaPhieu && c.Ngay == le);
    }

    [Fact]
    public void Xoay_ca_le_trung_ca_nghi_khong_tinh_cong_le_va_canh_bao_thieu_lich()
    {
        var le = new DateOnly(2027, 1, 1);
        Assert.Equal(0m, Tinh(Nv(NhomLaoDong.XoayCa, lich: Lich(1)), le).SoLieu.CongNghiLe);
        var thieu = Tinh(Nv(NhomLaoDong.XoayCa, lich: new Dictionary<DateOnly, bool>()));
        Assert.Equal(31, thieu.CanhBao.Count(c => c.Ma == CanhBaoBangCong.ThieuLich));
        Assert.DoesNotContain(Tinh(Nv(NhomLaoDong.BO, lich: new Dictionary<DateOnly, bool>())).CanhBao,
            c => c.Ma == CanhBaoBangCong.ThieuLich);
    }

    [Fact]
    public void Canh_bao_thieu_cham_OT_chua_phieu_va_vuot_cong_chuan()
    {
        var kq = Tinh(Nv(NhomLaoDong.BO, nc: [Nc(4, 0.5m, TrangThaiNgayCong.ThieuCham, otPhatSinh: 1)]));
        Assert.Contains(kq.CanhBao, c => c.Ma == CanhBaoBangCong.ThieuCham);
        Assert.Contains(kq.CanhBao, c => c.Ma == CanhBaoBangCong.OTChuaPhieu);
        Assert.Equal((1, 1m), (kq.SoLieu.SoNgayThieuCham, kq.SoLieu.GioOTPhatSinhChuaPhieu));
        var nhieu = Tinh(Nv(NhomLaoDong.BO, nc: [.. Enumerable.Range(1, 24).Select(d => Nc(d))]));
        Assert.Contains(nhieu.CanhBao, c => c.Ma == CanhBaoBangCong.VuotCongChuan);
    }
}
