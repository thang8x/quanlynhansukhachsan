namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>Mã cảnh báo engine (module-6/02 §4.5) – FE ánh xạ sang E9030–E9032 / W9030–W9036.</summary>
public static class MaCanhBaoLuong
{
    public const string ThieuBangCong = "THIEU_BANG_CONG";
    public const string ThucLinhAm = "THUC_LINH_AM";
    public const string QuySvcChuaPhanBo = "QUY_SVC_CHUA_PHAN_BO";
    public const string OtChuaPhieu = "OT_CHUA_PHIEU";
    public const string GioOtLechBangCong = "GIO_OT_LECH_BANG_CONG";
    public const string LuongBhDuoiToiThieuVung = "LUONG_BH_DUOI_TOI_THIEU_VUNG";
    public const string ThieuTaiKhoan = "THIEU_TAI_KHOAN";
    public const string NhieuHopDongTrongKy = "NHIEU_HOP_DONG_TRONG_KY";
    public const string PhuCapTinhBhNgoaiHd = "PHU_CAP_TINH_BH_NGOAI_HD";
    public const string SvcBuTruKhauTru = "SVC_BU_TRU_KHAU_TRU";

    private static readonly Dictionary<string, string> MaThongBao = new()
    {
        [ThieuBangCong] = "E9030", [ThucLinhAm] = "E9031", [QuySvcChuaPhanBo] = "E9032",
        [OtChuaPhieu] = "W9030", [GioOtLechBangCong] = "W9031", [LuongBhDuoiToiThieuVung] = "W9032",
        [ThieuTaiKhoan] = "W9033", [NhieuHopDongTrongKy] = "W9034", [PhuCapTinhBhNgoaiHd] = "W9035",
        [SvcBuTruKhauTru] = "W9036",
    };

    public static string TraMaThongBao(string ma) => MaThongBao.GetValueOrDefault(ma, "W9000");
}

/// <summary>Quy tắc làm tròn duy nhất (BR-L-18, KT-05): đến đồng, half away from zero, một lần ở số tiền từng khoản.</summary>
public static class LamTron
{
    public static decimal Tien(decimal x) => Math.Round(x, 0, MidpointRounding.AwayFromZero);
}

/// <summary>Thuế TNCN tháng (BR-L-15, 02 §4.4) – hàm thuần.</summary>
public static class TinhThueTNCN
{
    /// <summary>Lũy tiến từng phần: Σ max(0, min(TNTT, Đến ?? ∞) − Từ) × thuế suất / 100. Chưa làm tròn.</summary>
    public static decimal LuyTien(decimal thuNhapTinhThue, IReadOnlyList<BacThueTinh> bieu)
    {
        if (thuNhapTinhThue <= 0) return 0;
        decimal thue = 0;
        foreach (var b in bieu.OrderBy(b => b.Bac))
        {
            var tren = b.Den is decimal den ? Math.Min(thuNhapTinhThue, den) : thuNhapTinhThue;
            if (tren > b.Tu) thue += (tren - b.Tu) * b.ThueSuat / 100m;
        }
        return thue;
    }

    /// <summary>HĐ dưới 3 tháng: thời vụ, hoặc có ngày kết thúc mà thời hạn &lt; 3 tháng (giả định ghi ở 06 §7).</summary>
    public static bool HopDongDuoi3Thang(HopDongTinh hd) =>
        hd.Loai == Domain.Enums.LoaiHopDong.ThoiVu
        || hd.Loai != Domain.Enums.LoaiHopDong.KhongXacDinhThoiHan && hd.NgayKetThuc is DateOnly kt
            && kt < hd.NgayHieuLuc.AddMonths(3).AddDays(-1);
}

/// <summary>Phân bổ quỹ SVC tất định (02 §4.3, BR-L-10): Σ phân bổ = quỹ.</summary>
public static class PhanBoSVC
{
    /// <returns>Số tiền theo NhanVienId; rỗng khi quỹ ≤ 0 hoặc tổng điểm = 0.</returns>
    public static Dictionary<int, decimal> Chia(decimal quy, IReadOnlyList<(int NhanVienId, decimal Diem)> diem)
    {
        var huong = diem.Where(d => d.Diem > 0).ToList();
        var tongDiem = huong.Sum(d => d.Diem);
        if (quy <= 0 || tongDiem <= 0) return [];

        var ketQua = huong.ToDictionary(d => d.NhanVienId, d => LamTron.Tien(quy * d.Diem / tongDiem));
        var du = quy - ketQua.Values.Sum();
        if (du != 0)
        {
            var nhan = huong.OrderByDescending(d => d.Diem).ThenBy(d => d.NhanVienId).First().NhanVienId;
            ketQua[nhan] += du;
        }
        return ketQua;
    }
}
