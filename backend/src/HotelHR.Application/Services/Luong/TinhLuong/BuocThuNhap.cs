using HotelHR.Domain.Enums;
using static HotelHR.Application.Services.Luong.TinhLuong.MaKhoanHeThong;

namespace HotelHR.Application.Services.Luong.TinhLuong;

/// <summary>Pha 1 – bước 1–10, 12–13 cho một NV (module-6/02 §4.2). Hàm thuần.</summary>
internal static class BuocThuNhap
{
    public static DongLuongTinh Tinh(DuLieuKy d, NhanVienTinh nv)
    {
        var ts = d.ThamSo;
        var hd = nv.HopDong!;
        var cong = nv.Cong;
        var doan = nv.DoanLuong.Count > 0
            ? nv.DoanLuong
            : [new DoanLuongTinh(d.Ky.TuNgay, d.Ky.DenNgay, hd.LuongCoBan, hd.LuongHieuQua, hd.LuongDongBaoHiem, hd.HinhThucTraLuong, hd.ChucDanhId)];
        var cuoi = doan[^1];

        // Bước 1 – công chuẩn (M5); thiếu bảng công ⇒ tính theo BR-L-02 chỉ để có đơn giá (thanh toán nghỉ).
        var nhom = cong?.NhomLaoDong ?? hd.NhomLaoDong;
        var cc = cong?.CongChuan is > 0 ? cong.CongChuan : CongChuanTheoLich(d.Ky, nhom);
        var chl = cong?.CongHuongLuong ?? 0;
        var heSoHq = nv.HeSoHieuQua;

        var dong = new DongLuongTinh
        {
            NhanVien = nv, NhomLaoDong = nhom, BoPhanId = cong?.BoPhanId ?? nv.BoPhanId, ChucDanhId = cuoi.ChucDanhId,
            HinhThucTraLuong = cuoi.HinhThucTraLuong, LuongCoBan = cuoi.LuongCoBan, LuongHieuQua = cuoi.LuongHieuQua,
            LuongDongBaoHiem = cuoi.LuongDongBaoHiem, CongChuan = cc, CongHuongLuong = chl, CongThucTe = cong?.CongThucTe ?? 0,
            DonGiaNgay = DonGiaNgay(cuoi, cc, ts), DonGiaGio = DonGiaGio(cuoi, cc, ts),
        };

        // Bước 2–5 – đoạn lương, lương thời gian, lương hiệu quả.
        var chlDoan = ChlTheoDoan(doan, nv, chl);
        decimal tienTg = 0, tienHq = 0;
        for (var i = 0; i < doan.Count; i++)
        {
            tienTg += cuoi.HinhThucTraLuong == HinhThucTraLuong.TheoGio ? 0 : DonGiaNgay(doan[i], cc, ts) * chlDoan[i];
            tienHq += cc > 0 ? doan[i].LuongHieuQua * heSoHq * chlDoan[i] / cc : 0;
            dong.DoanLuong.Add(new(doan[i].TuNgay, doan[i].DenNgay, doan[i].LuongCoBan, doan[i].LuongHieuQua, chlDoan[i]));
        }
        if (cuoi.HinhThucTraLuong == HinhThucTraLuong.TheoGio)
        {
            var gio = cong?.GioLamThucTe ?? 0;
            dong.Them(new(d.Khoan(LuongTg), LamTron.Tien(gio * dong.DonGiaGio), gio, dong.DonGiaGio));
        }
        else if (doan.Count == 1)
            dong.Them(new(d.Khoan(LuongTg), LamTron.Tien(tienTg), chl, dong.DonGiaNgay));
        else
            dong.Them(new(d.Khoan(LuongTg), LamTron.Tien(tienTg), chlDoan.Sum(), GhiChu: $"{doan.Count} đoạn lương"));
        dong.Them(new(d.Khoan(LuongHq), LamTron.Tien(tienHq), chl, HeSo: heSoHq * 100));

        BuocOT(d, nv, doan, cc, dong);

        // Bước 8 – phụ cấp đêm (BR-L-07).
        var gioDem = cong?.GioDem ?? 0;
        dong.Them(new(d.Khoan(PcDem), LamTron.Tien(gioDem * dong.DonGiaGio * ts.PhuTroiDem), gioDem, dong.DonGiaGio, ts.PhuTroiDem * 100));

        BuocPhuCap.Tinh(d, nv, dong, cong);

        // SVC – điểm (pha 1); tiền phân bổ ở pha 2 (02 §4.3).
        if (nhom == NhomLaoDong.XoayCa && nv.BoPhanHuongSVC && dong.CongThucTe > 0 && cc > 0)
            dong.DiemSVC = nv.HeSoDiemSVC * dong.CongThucTe / cc;

        // Bước 12 – thanh toán nghỉ (BR-L-11).
        var tt = nv.ThanhToan;
        dong.Them(new(d.Khoan(ThanhToanPhep), LamTron.Tien(tt.NgayPhepThanhToan * dong.DonGiaNgay), tt.NgayPhepThanhToan, dong.DonGiaNgay));
        var gioBu = tt.GioBuThanhToan + tt.GioBuHetHan;
        dong.Them(new(d.Khoan(ThanhToanNghiBu), LamTron.Tien(gioBu * dong.DonGiaGio), gioBu, dong.DonGiaGio));
        dong.Them(new(d.Khoan(QuyDoiPhepTon), LamTron.Tien(tt.NgayPhepTonQuyDoi * dong.DonGiaNgay), tt.NgayPhepTonQuyDoi, dong.DonGiaNgay));

        // Bước 13 – biến động: Σ theo khoản.
        foreach (var g in nv.BienDong.GroupBy(b => b.KhoanLuongId))
            if (d.KhoanTheoId(g.Key) is { } k)
                dong.Them(new(k, LamTron.Tien(g.Sum(b => b.SoTien))));

        return dong;
    }

    /// <summary>Bước 6–7 – OT trả tiền gom theo loại ngày / đêm; OT nghỉ bù trả phần chênh (BR-L-05/06).</summary>
    private static void BuocOT(DuLieuKy d, NhanVienTinh nv, IReadOnlyList<DoanLuongTinh> doan, decimal cc, DongLuongTinh dong)
    {
        var ts = d.ThamSo;
        var heSoHq = nv.HeSoHieuQua;
        var dsOt = nv.OT.Select(o =>
        {
            var dl = doan.FirstOrDefault(x => x.Chua(o.NgayLich)) ?? doan[^1];
            var dg = DonGiaOT(dl, heSoHq, cc, ts);
            return (OT: o, DonGia: dg);
        }).ToList();

        foreach (var nhomOt in dsOt.Where(x => x.OT.HinhThucBu == HinhThucBuOT.TraTien)
                     .GroupBy(x => x.OT.LaDem ? OtDem : x.OT.LoaiNgay switch
                     {
                         LoaiOT.NgayNghiTuan => Ot200, LoaiOT.NgayLe => Ot300, _ => Ot150,
                     }))
        {
            var gio = nhomOt.Sum(x => x.OT.SoGio);
            var tien = nhomOt.Sum(x => x.OT.SoGio * x.DonGia * x.OT.HeSo);
            dong.MienThueChuaLamTron += nhomOt.Sum(x => x.OT.SoGio * x.DonGia * Math.Max(0, x.OT.HeSo - 1));
            var heSo = nhomOt.Key == OtDem ? (decimal?)null : DuyNhat(nhomOt.Select(x => x.OT.HeSo * 100));
            dong.Them(new(d.Khoan(nhomOt.Key), LamTron.Tien(tien), gio, DuyNhat(nhomOt.Select(x => x.DonGia)), heSo));
        }

        var nghiBu = dsOt.Where(x => x.OT.HinhThucBu == HinhThucBuOT.NghiBu).ToList();
        if (nghiBu.Count > 0)
            dong.Them(new(d.Khoan(OtChenhNghiBu), LamTron.Tien(nghiBu.Sum(x => x.OT.SoGio * x.DonGia * Math.Max(0, x.OT.HeSo - 1))),
                nghiBu.Sum(x => x.OT.SoGio), DuyNhat(nghiBu.Select(x => x.DonGia))));

        if (nv.Cong is { } cong)
        {
            if (cong.GioOTPhatSinhChuaPhieu > 0)
                dong.CanhBao.Add(CanhBaoTinh.CanhBao(MaCanhBaoLuong.OtChuaPhieu, nv.Id, cong.GioOTPhatSinhChuaPhieu.ToString("0.##")));
            var tongPhieu = nv.OT.Sum(o => o.SoGio);
            if (Math.Abs(tongPhieu - cong.TongGioOT) > 0.01m)
                dong.CanhBao.Add(CanhBaoTinh.CanhBao(MaCanhBaoLuong.GioOtLechBangCong, nv.Id,
                    tongPhieu.ToString("0.##"), cong.TongGioOT.ToString("0.##")));
        }
    }

    /// <summary>CHL theo đoạn: 1 đoạn = CHL bảng công; nhiều đoạn = Σ (SoCong + SoCongNghi) theo ngày (bước 4).</summary>
    private static decimal[] ChlTheoDoan(IReadOnlyList<DoanLuongTinh> doan, NhanVienTinh nv, decimal chl)
    {
        if (doan.Count == 1 || nv.CongTheoNgay is null) return [.. doan.Select((_, i) => i == doan.Count - 1 ? chl : 0m)];
        return [.. doan.Select(x => nv.CongTheoNgay.Where(c => x.Chua(c.Key)).Sum(c => c.Value))];
    }

    public static decimal DonGiaNgay(DoanLuongTinh dl, decimal cc, ThamSoKy ts) =>
        dl.HinhThucTraLuong == HinhThucTraLuong.TheoGio ? dl.LuongCoBan * ts.GioChuanNgay : cc > 0 ? dl.LuongCoBan / cc : 0;

    public static decimal DonGiaGio(DoanLuongTinh dl, decimal cc, ThamSoKy ts) =>
        dl.HinhThucTraLuong == HinhThucTraLuong.TheoGio ? dl.LuongCoBan : DonGiaNgay(dl, cc, ts) / ts.GioChuanNgay;

    /// <summary>BR-L-05: (LCB + LHQ × hệ số tháng) / CC / giờ chuẩn; lương giờ: đơn giá giờ HĐ + phần hiệu quả quy giờ.</summary>
    public static decimal DonGiaOT(DoanLuongTinh dl, decimal heSoHq, decimal cc, ThamSoKy ts)
    {
        if (cc <= 0) return dl.HinhThucTraLuong == HinhThucTraLuong.TheoGio ? dl.LuongCoBan : 0;
        var hq = dl.LuongHieuQua * heSoHq / cc / ts.GioChuanNgay;
        return dl.HinhThucTraLuong == HinhThucTraLuong.TheoGio ? dl.LuongCoBan + hq : dl.LuongCoBan / cc / ts.GioChuanNgay + hq;
    }

    /// <summary>BR-L-02: BO = số ngày T2–T6; Xoay ca = số ngày − số Chủ nhật.</summary>
    public static decimal CongChuanTheoLich(KyTinh ky, NhomLaoDong nhom)
    {
        var dem = 0;
        for (var n = ky.TuNgay; n <= ky.DenNgay; n = n.AddDays(1))
            if (nhom == NhomLaoDong.BO ? n.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) : n.DayOfWeek != DayOfWeek.Sunday)
                dem++;
        return dem;
    }

    private static decimal? DuyNhat(IEnumerable<decimal> ds)
    {
        var khac = ds.Distinct().Take(2).ToList();
        return khac.Count == 1 ? khac[0] : null;
    }
}
