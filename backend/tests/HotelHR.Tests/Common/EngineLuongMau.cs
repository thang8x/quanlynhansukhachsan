using HotelHR.Application.Services.Luong.TinhLuong;
using HotelHR.Domain.Enums;

namespace HotelHR.Tests.Common;

/// <summary>
/// Dữ liệu mẫu cho test engine lương thuần (không DB). Kỳ 12/2026; tham số theo seed 03 §4, lương TTV vùng 4.960.000.
/// Mặc định NV: HĐ không thời hạn, lương tháng 10.400.000 (đơn giá ngày 400.000, giờ 50.000 với công chuẩn 26), đủ công.
/// </summary>
public static class EngineLuongMau
{
    public static readonly KyTinh Ky = new(1, 2026, 12, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31), 0);

    public static readonly ThamSoKy ThamSo = new(
        GioChuanNgay: 8, PhuTroiDem: 0.3m, LuongCoSo: 2_340_000, BhTranHeSo: 20,
        TyLeBhxh: 8, TyLeBhyt: 1.5m, TyLeBhtn: 1, NguongTamDungBhNgay: 14,
        GiamTruBanThan: 15_500_000, GiamTruNpt: 6_200_000, ThueKhongCuTru: 20, ThueKhauTru10: 10, NguongKhauTru10: 2_000_000,
        DoanPhiBat: true, DoanPhiTyLe: 1, DoanPhiTran: 234_000, HinhThucChiSVC: HinhThucChiSVC.GopKyLuong, LuongToiThieuVung: 4_960_000);

    public static readonly IReadOnlyList<BacThueTinh> BieuThue =
    [
        new(1, 0, 10_000_000, 5), new(2, 10_000_000, 30_000_000, 10), new(3, 30_000_000, 60_000_000, 20),
        new(4, 60_000_000, 100_000_000, 30), new(5, 100_000_000, null, 35),
    ];

    private const LoaiKhoanLuong TN = LoaiKhoanLuong.ThuNhap;
    private const LoaiKhoanLuong KT = LoaiKhoanLuong.KhauTru;

    public static readonly IReadOnlyDictionary<string, KhoanDinhNghia> Khoan = new (string Ma, LoaiKhoanLuong Loai, bool ChiuThue)[]
    {
        ("LUONG_TG", TN, true), ("LUONG_HQ", TN, true), ("OT_150", TN, true), ("OT_200", TN, true), ("OT_300", TN, true),
        ("OT_DEM", TN, true), ("OT_CHENH_NGHI_BU", TN, false), ("PC_DEM", TN, true), ("PC_AN_CA", TN, true),
        ("PC_XANG_XE", TN, true), ("PC_DIEN_THOAI", TN, true), ("PC_TRACH_NHIEM", TN, true), ("SVC", TN, true),
        ("THANH_TOAN_PHEP", TN, true), ("THANH_TOAN_NGHI_BU", TN, true), ("QUY_DOI_PHEP_TON", TN, true),
        ("THUONG", TN, true), ("TRUY_LINH", TN, true), ("HOAN_THUE", TN, false),
        ("BH_NLD", KT, false), ("THUE_TNCN", KT, false), ("DOAN_PHI", KT, false), ("TAM_UNG", KT, false),
        ("TRUY_THU", KT, false), ("TRUY_THU_THUE", KT, false), ("KHAU_TRU_KHAC", KT, false),
    }.Select((k, i) => new KhoanDinhNghia(i + 1, k.Ma, k.Ma, k.Loai, k.ChiuThue, false)).ToDictionary(k => k.Ma);

    public static int IdKhoan(string ma) => Khoan[ma].Id;

    public static CongKy Cong(decimal congChuan = 26, decimal congThucTe = 26, NhomLaoDong nhom = NhomLaoDong.BO) =>
        new(nhom, null, congChuan, congThucTe, 0, 0, 0, 0, 0, 0, congThucTe * 8, 0, 0, 0, 0, 0, 0);

    public static HopDongTinh HopDong(decimal luongCoBan = 10_400_000, decimal luongHieuQua = 0, decimal? luongBh = null,
        LoaiHopDong loai = LoaiHopDong.KhongXacDinhThoiHan, HinhThucTraLuong hinhThuc = HinhThucTraLuong.TheoThang,
        DateOnly? ngayHieuLuc = null, DateOnly? ngayKetThuc = null) =>
        new(1, "HD-01", loai, ngayHieuLuc ?? new DateOnly(2025, 1, 1), ngayKetThuc, 10, 20, NhomLaoDong.BO, hinhThuc,
            luongCoBan, luongHieuQua, luongBh ?? luongCoBan);

    /// <summary>NV mẫu – sửa bằng <c>with</c>. Đoạn lương phủ cả kỳ lấy từ HĐ.</summary>
    public static NhanVienTinh NhanVien(int id = 1, HopDongTinh? hopDong = null, CongKy? cong = null)
    {
        var hd = hopDong ?? HopDong();
        return new NhanVienTinh(id, $"NV{id:000}", $"Nhân viên {id}", TinhTrangCuTru.CuTru, false, "VCB", "0011001234567",
            10, false, 0, hd, 1, [Doan(hd, Ky.TuNgay, Ky.DenNgay)], cong ?? Cong(), null, [], [],
            ThanhToanNghiTinh.Khong, [], 1m, 0, false);
    }

    public static DoanLuongTinh Doan(HopDongTinh hd, DateOnly tu, DateOnly den) =>
        new(tu, den, hd.LuongCoBan, hd.LuongHieuQua, hd.LuongDongBaoHiem, hd.HinhThucTraLuong, hd.ChucDanhId);

    public static DuLieuKy DuLieu(params NhanVienTinh[] nv) => DuLieu(Ky, ThamSo, nv);

    public static DuLieuKy DuLieu(KyTinh ky, ThamSoKy thamSo, params NhanVienTinh[] nv) =>
        new(ky, thamSo, BieuThue, Khoan, nv, new Dictionary<string, string>());

    /// <summary>Tính một NV, trả dòng kết quả.</summary>
    public static DongLuongTinh Tinh(NhanVienTinh nv, ThamSoKy? thamSo = null, KyTinh? ky = null) =>
        EngineLuong.Tinh(DuLieu(ky ?? Ky, thamSo ?? ThamSo, nv)).Dong.Single();

    public static decimal Tien(this DongLuongTinh d, string ma) => d.Tong(ma);
    public static KhoanTinh KhoanCua(this DongLuongTinh d, string ma) => d.Khoan.Single(k => k.Khoan.Ma == ma);

    public static PhuCapTinh PhuCap(string ma, CachTinhPhuCap cach, decimal soTien, decimal? mucMienThue = null) =>
        new(1 + ma.Length, ma, ma, cach, DonViTinhPhuCap.SoTien, null, soTien, null, new DateOnly(2025, 1, 1), true, false, mucMienThue);

    public static DoanOTTinh OT(LoaiOT loai, decimal gio, decimal heSo, bool dem = false, HinhThucBuOT bu = HinhThucBuOT.TraTien) =>
        new(new DateOnly(2026, 12, 10), loai, dem, gio, heSo, bu);
}
