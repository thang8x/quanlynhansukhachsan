using HotelHR.Application.Services.CaLich;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>Cảnh báo engine (module-6/02 §4.5). <see cref="NhanVienId"/> null = cấp bảng.</summary>
public sealed record CanhBaoTinh(string Ma, MucRangBuoc Muc, int? NhanVienId, IReadOnlyList<string> ThamSo)
{
    public static CanhBaoTinh Chan(string ma, int? nv, params string[] ts) => new(ma, MucRangBuoc.Chan, nv, ts);
    public static CanhBaoTinh CanhBao(string ma, int? nv, params string[] ts) => new(ma, MucRangBuoc.CanhBao, nv, ts);
}

/// <summary>Một khoản đã làm tròn của dòng lương (<c>KhoanLuongDong</c>).</summary>
public sealed record KhoanTinh(KhoanDinhNghia Khoan, decimal SoTien, decimal? SoLuong = null, decimal? DonGia = null,
    decimal? HeSo = null, string? GhiChu = null);

public sealed record DoanLuongKetQua(DateOnly TuNgay, DateOnly DenNgay, decimal LuongCoBan, decimal LuongHieuQua, decimal CongHuongLuong);

/// <summary>Kết quả một NV – các tổng là cộng các khoản đã làm tròn (BR-L-18).</summary>
public sealed class DongLuongTinh
{
    public required NhanVienTinh NhanVien { get; init; }
    public List<KhoanTinh> Khoan { get; } = [];
    public List<CanhBaoTinh> CanhBao { get; } = [];
    public List<DoanLuongKetQua> DoanLuong { get; } = [];

    public NhomLaoDong NhomLaoDong { get; set; }
    public int BoPhanId { get; set; }
    public int ChucDanhId { get; set; }
    public HinhThucTraLuong HinhThucTraLuong { get; set; }
    public decimal LuongCoBan { get; set; }
    public decimal LuongHieuQua { get; set; }
    public decimal LuongDongBaoHiem { get; set; }
    public decimal CongChuan { get; set; }
    public decimal CongHuongLuong { get; set; }
    public decimal CongThucTe { get; set; }
    public decimal DonGiaNgay { get; set; }
    public decimal DonGiaGio { get; set; }

    /// <summary>Điểm SVC (pha 1) – dùng cho phân bổ toàn kỳ.</summary>
    public decimal DiemSVC { get; set; }
    /// <summary>Phần miễn thuế tích lũy ở pha 1 (chênh OT, ăn ca, phụ cấp trong mức) – chưa làm tròn.</summary>
    public decimal MienThueChuaLamTron { get; set; }

    public decimal TongThuNhap { get; set; }
    public decimal ThuNhapChiuThue { get; set; }
    public decimal ThuNhapMienThue { get; set; }
    public decimal ThuNhapTinhThue { get; set; }
    public decimal KhauTruBaoHiem { get; set; }
    public decimal ThueTNCN { get; set; }
    public decimal DoanPhi { get; set; }
    public decimal ThucLinh { get; set; }
    public decimal TienSVCChiRieng { get; set; }
    public decimal ThucLinhLuong => ThucLinh - TienSVCChiRieng;

    public decimal TongLuongThoiGian { get; set; }
    public decimal TongOT { get; set; }
    public decimal TongPhuCap { get; set; }
    public decimal TongSVC { get; set; }
    public decimal TongThuongKhac { get; set; }
    public decimal TongKhauTruKhac { get; set; }

    /// <summary>Snapshot riêng của dòng (KT-03): NPT, cư trú, ghi chú BH…</summary>
    public Dictionary<string, string> ThamSoRieng { get; } = [];

    public bool CoCanhBaoChan => CanhBao.Any(c => c.Muc == MucRangBuoc.Chan);

    /// <summary>Thêm khoản (bỏ qua khoản 0 đồng – 02 §4.2 ghi chú).</summary>
    public void Them(KhoanTinh k)
    {
        if (k.SoTien != 0) Khoan.Add(k);
    }

    public decimal Tong(string ma) => Khoan.Where(k => k.Khoan.Ma == ma).Sum(k => k.SoTien);
}

public sealed record KetQuaKy(IReadOnlyList<DongLuongTinh> Dong, IReadOnlyList<CanhBaoTinh> CanhBaoCapBang)
{
    public int SoCanhBaoChan => CanhBaoCapBang.Count(c => c.Muc == MucRangBuoc.Chan) + Dong.Sum(d => d.CanhBao.Count(c => c.Muc == MucRangBuoc.Chan));
    public int SoCanhBao => CanhBaoCapBang.Count(c => c.Muc == MucRangBuoc.CanhBao) + Dong.Sum(d => d.CanhBao.Count(c => c.Muc == MucRangBuoc.CanhBao));
}
