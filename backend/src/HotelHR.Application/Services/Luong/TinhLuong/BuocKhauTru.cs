using System.Globalization;
using HotelHR.Domain.Enums;
using static HotelHR.Application.Services.Luong.TinhLuong.MaKhoanHeThong;

namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>Pha 3 – bước 14–21 + 20a (module-6/02 §4.2): BH, TNCT, TNTT, thuế, đoàn phí, thực lĩnh, cảnh báo. Hàm thuần.</summary>
internal static class BuocKhauTru
{
    public static void Tinh(DuLieuKy d, DongLuongTinh dong)
    {
        var ts = d.ThamSo;
        var nv = dong.NhanVien;
        var coHdTrongKy = nv.SoHopDongTrongKy > 0;
        var thuNhap = dong.Khoan.Where(k => k.Khoan.Loai == LoaiKhoanLuong.ThuNhap).ToList();

        // Bước 14 – tổng thu nhập.
        dong.TongThuNhap = thuNhap.Sum(k => k.SoTien);

        // Bước 15 – BH NLĐ (BR-L-12): lương đóng BH đoạn cuối, trần theo quỹ, tạm dừng khi nghỉ dài.
        var ldbh = dong.LuongDongBaoHiem;
        var tamDung = nv.Cong is { } c && c.CongKhongLuong + c.CongOmDauThaiSan >= ts.NguongTamDungBhNgay;
        if (coHdTrongKy && !tamDung && ldbh > 0)
        {
            var tranXh = ts.BhTranHeSo * ts.LuongCoSo;
            var tranTn = ts.LuongToiThieuVung is decimal ttv ? ts.BhTranHeSo * ttv : ldbh;
            var coSoXh = Math.Min(ldbh, tranXh);
            var coSoTn = Math.Min(ldbh, tranTn);
            var bh = coSoXh * (ts.TyLeBhxh + ts.TyLeBhyt) / 100m + coSoTn * ts.TyLeBhtn / 100m;
            var ghiChu = string.Create(CultureInfo.InvariantCulture,
                $"BHXH {coSoXh * ts.TyLeBhxh / 100m:0}; BHYT {coSoXh * ts.TyLeBhyt / 100m:0}; BHTN {coSoTn * ts.TyLeBhtn / 100m:0}");
            dong.Them(new(d.Khoan(BhNld), LamTron.Tien(bh), coSoXh, null, ts.TyLeBhxh + ts.TyLeBhyt + ts.TyLeBhtn, ghiChu));
        }
        if (tamDung) dong.ThamSoRieng["bhTamDung"] = "true";
        dong.KhauTruBaoHiem = dong.Tong(BhNld);
        if (coHdTrongKy && ts.LuongToiThieuVung is decimal muc && dong.HinhThucTraLuong == HinhThucTraLuong.TheoThang && ldbh < muc)
            dong.CanhBao.Add(CanhBaoTinh.CanhBao(MaCanhBaoLuong.LuongBhDuoiToiThieuVung, nv.Id, Tien(ldbh), Tien(muc)));

        // Bước 16 – TNCT = Σ khoản chịu thuế − phần miễn (BR-L-13).
        var chiuThue = thuNhap.Where(k => k.Khoan.ChiuThue).Sum(k => k.SoTien);
        dong.ThuNhapMienThue = Math.Min(chiuThue, LamTron.Tien(dong.MienThueChuaLamTron));
        dong.ThuNhapChiuThue = Math.Max(0, chiuThue - dong.ThuNhapMienThue);

        // Bước 17 – TNTT (BR-L-14).
        dong.ThuNhapTinhThue = Math.Max(0, dong.ThuNhapChiuThue - dong.KhauTruBaoHiem - ts.GiamTruBanThan - ts.GiamTruNpt * nv.SoNguoiPhuThuoc);
        dong.ThamSoRieng["soNguoiPhuThuoc"] = nv.SoNguoiPhuThuoc.ToString(CultureInfo.InvariantCulture);
        dong.ThamSoRieng["cuTru"] = nv.CuTru.ToString();

        // Bước 18 – thuế (BR-L-15).
        BuocThue(d, dong);

        // Bước 19 – đoàn phí (BR-L-16).
        if (ts.DoanPhiBat && nv.LaDoanVien && coHdTrongKy && ldbh > 0)
            dong.Them(new(d.Khoan(DoanPhi), LamTron.Tien(Math.Min(ldbh * ts.DoanPhiTyLe / 100m, ts.DoanPhiTran)), ldbh, null, ts.DoanPhiTyLe));
        dong.DoanPhi = dong.Tong(DoanPhi);

        // Bước 20 – thực lĩnh (BR-L-17); 20a – tách SVC chi riêng (BR-L-23).
        var khauTru = dong.Khoan.Where(k => k.Khoan.Loai == LoaiKhoanLuong.KhauTru).ToList();
        dong.ThucLinh = dong.TongThuNhap - khauTru.Sum(k => k.SoTien);
        dong.TongKhauTruKhac = khauTru.Where(k => k.Khoan.Ma is not (BhNld or ThueTncn or DoanPhi)).Sum(k => k.SoTien);
        if (dong.ThucLinh < 0)
            dong.CanhBao.Add(CanhBaoTinh.Chan(MaCanhBaoLuong.ThucLinhAm, nv.Id, Tien(dong.ThucLinh)));

        dong.TongSVC = dong.Tong(Svc);
        if (ts.HinhThucChiSVC == HinhThucChiSVC.ChiRieng)
        {
            dong.TienSVCChiRieng = Math.Min(dong.TongSVC, Math.Max(0, dong.ThucLinh));
            if (dong.TienSVCChiRieng < dong.TongSVC)
                dong.CanhBao.Add(CanhBaoTinh.CanhBao(MaCanhBaoLuong.SvcBuTruKhauTru, nv.Id, Tien(dong.TienSVCChiRieng), Tien(dong.TongSVC)));
        }

        // Tổng nhóm (KT-08).
        dong.TongLuongThoiGian = dong.Tong(LuongTg) + dong.Tong(LuongHq);
        dong.TongOT = thuNhap.Where(k => LaOT(k.Khoan.Ma)).Sum(k => k.SoTien);
        dong.TongPhuCap = thuNhap.Where(k => LaPhuCap(k.Khoan.Ma)).Sum(k => k.SoTien);
        dong.TongThuongKhac = dong.TongThuNhap - dong.TongLuongThoiGian - dong.TongOT - dong.TongPhuCap - dong.TongSVC;

        // Bước 21 – cảnh báo thông tin.
        if (string.IsNullOrWhiteSpace(nv.SoTaiKhoan) || string.IsNullOrWhiteSpace(nv.NganHang))
            dong.CanhBao.Add(CanhBaoTinh.CanhBao(MaCanhBaoLuong.ThieuTaiKhoan, nv.Id));
        if (nv.SoHopDongTrongKy > 1)
            dong.CanhBao.Add(CanhBaoTinh.CanhBao(MaCanhBaoLuong.NhieuHopDongTrongKy, nv.Id, nv.SoHopDongTrongKy.ToString(CultureInfo.InvariantCulture)));
    }

    private static void BuocThue(DuLieuKy d, DongLuongTinh dong)
    {
        var ts = d.ThamSo;
        var nv = dong.NhanVien;
        var khoan = d.Khoan(ThueTncn);
        if (nv.CuTru == TinhTrangCuTru.KhongCuTru)
        {
            dong.ThamSoRieng["cachTinhThue"] = "KHONG_CU_TRU";
            dong.Them(new(khoan, LamTron.Tien(dong.ThuNhapChiuThue * ts.ThueKhongCuTru / 100m), dong.ThuNhapChiuThue, null, ts.ThueKhongCuTru));
        }
        else if (nv.HopDong is { } hd && TinhThueTNCN.HopDongDuoi3Thang(hd))
        {
            dong.ThamSoRieng["cachTinhThue"] = nv.CamKet08 ? "CAM_KET_08" : "KHAU_TRU_10";
            if (!nv.CamKet08 && dong.ThuNhapChiuThue >= ts.NguongKhauTru10)
                dong.Them(new(khoan, LamTron.Tien(dong.ThuNhapChiuThue * ts.ThueKhauTru10 / 100m), dong.ThuNhapChiuThue, null, ts.ThueKhauTru10));
        }
        else
        {
            dong.ThamSoRieng["cachTinhThue"] = "LUY_TIEN";
            dong.Them(new(khoan, LamTron.Tien(TinhThueTNCN.LuyTien(dong.ThuNhapTinhThue, d.BieuThue)), dong.ThuNhapTinhThue));
        }
        dong.ThueTNCN = dong.Tong(ThueTncn);
    }

    private static string Tien(decimal x) => x.ToString("0", CultureInfo.InvariantCulture);
}
