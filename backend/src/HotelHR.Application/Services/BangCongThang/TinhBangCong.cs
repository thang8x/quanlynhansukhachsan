using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.BangCongThang;

/// <summary>Ngày công đã tính của một ngày (đọc từ <c>NgayCong</c>).</summary>
public sealed record NgayCongNguon(
    DateOnly Ngay, decimal SoCong, TrangThaiNgayCong TrangThai, int PhutDiMuon, int PhutVeSom, decimal GioLamThucTe,
    decimal GioDem, decimal GioOTPhatSinh, decimal GioOTCongNhan, string? MaCanhBao);

/// <summary>Một ngày nghỉ của đơn đã duyệt (<c>DonNghiPhepNgay</c>).</summary>
public sealed record NghiNguon(DateOnly Ngay, LoaiNghi Nhom, decimal SoNgay, decimal? SoGio);

/// <summary>Một phân đoạn phiếu OT đã xác nhận giờ (<c>PhieuOTPhanDoan</c>).</summary>
public sealed record OTNguon(LoaiOT LoaiNgay, bool LaDem, decimal SoGio);

/// <summary>Dữ liệu nguồn của một NV trong kỳ.</summary>
public sealed record DuLieuBangCongNv(
    int NhanVienId, int? BoPhanId, NhomLaoDong Nhom, DateOnly VaoLam, DateOnly? NghiViec,
    IReadOnlyList<NgayCongNguon> NgayCong, IReadOnlyDictionary<DateOnly, bool> Lich,
    IReadOnlyList<NghiNguon> Nghi, IReadOnlyList<OTNguon> OT);

/// <summary>
/// Tính một dòng bảng công tháng (module-5/02 §7.1) – hàm thuần để test khớp tính tay (TC-BC-01…03).
/// <c>Lich</c>: ngày → có phải ca nghỉ. Ngày lễ loại khỏi công / giờ thực tế (tính vào <c>CongNghiLe</c>).
/// </summary>
public static class TinhBangCong
{
    /// <summary>Ngưỡng ĐS-08 / cảnh báo "vượt công chuẩn": thực tế + nghỉ + lễ &gt; chuẩn + 2.</summary>
    public const decimal NguongVuotCongChuan = 2m;
    private const decimal GioMotNgay = 8m;
    private const string MaLamLeChuaPhieu = "W8040";

    public static BangCongNhanVien Tinh(DuLieuBangCongNv v, DateOnly kyTu, DateOnly kyDen, DateOnly homNay,
        IReadOnlySet<DateOnly> ngayLe)
    {
        var khoang = CongChuan.KhoangLamViec(kyTu, kyDen, v.VaoLam, v.NghiViec);
        var chuan = khoang is { } k ? CongChuan.Tinh(v.Nhom, k.Tu, k.Den) : 0m;
        var nc = v.NgayCong.Where(x => khoang is { } kk && x.Ngay >= kk.Tu && x.Ngay <= kk.Den).ToList();
        var thuong = nc.Where(x => !ngayLe.Contains(x.Ngay)).ToList();

        decimal Nghi(params LoaiNghi[] nhom) => NghiTheoNhom(v.Nghi, nhom);
        decimal OT(LoaiOT loai) => v.OT.Where(x => x.LoaiNgay == loai).Sum(x => x.SoGio);

        var le = 0m;
        if (khoang is { } kl)
            foreach (var d in ngayLe.Where(d => d >= kl.Tu && d <= kl.Den))
                if (v.Nhom == NhomLaoDong.BO ? CongChuan.LaNgayLamViecQuyUoc(NhomLaoDong.BO, d)
                    : v.Lich.TryGetValue(d, out var caNghi) ? !caNghi : d.DayOfWeek != DayOfWeek.Sunday)
                    le++;

        var so = new SoLieuBangCong(
            CongChuan: chuan,
            CongThucTe: thuong.Sum(x => x.SoCong),
            CongPhepNam: Nghi(LoaiNghi.PhepNam),
            CongNghiBu: Nghi(LoaiNghi.NghiBu),
            CongNghiLe: le,
            CongViecRiengCoLuong: Nghi(LoaiNghi.ViecRiengCoLuong),
            CongKhongLuong: Nghi(LoaiNghi.KhongLuong),
            CongOmDauThaiSan: Nghi(LoaiNghi.OmDau, LoaiNghi.ThaiSan),
            CongVangKhongPhep: nc.Count(x => x.TrangThai == TrangThaiNgayCong.VangKhongPhep),
            TongPhutDiMuon: thuong.Sum(x => x.PhutDiMuon),
            TongPhutVeSom: thuong.Sum(x => x.PhutVeSom),
            GioLamThucTe: thuong.Sum(x => x.GioLamThucTe),
            GioDem: thuong.Sum(x => x.GioDem),
            GioOT150: OT(LoaiOT.NgayThuong),
            GioOT200: OT(LoaiOT.NgayNghiTuan),
            GioOT300: OT(LoaiOT.NgayLe),
            GioOTDem: v.OT.Where(x => x.LaDem).Sum(x => x.SoGio),
            GioOTPhatSinhChuaPhieu: nc.Sum(x => Math.Max(0, x.GioOTPhatSinh - x.GioOTCongNhan)),
            SoNgayThieuCham: nc.Count(x => x.TrangThai == TrangThaiNgayCong.ThieuCham));
        return new BangCongNhanVien(v.NhanVienId, v.BoPhanId, v.Nhom, so, CanhBao(v, khoang, nc, so, homNay));
    }

    private static List<(string, DateOnly?)> CanhBao(DuLieuBangCongNv v, (DateOnly Tu, DateOnly Den)? khoang,
        List<NgayCongNguon> nc, SoLieuBangCong so, DateOnly homNay)
    {
        var kq = new List<(string, DateOnly?)>();
        if (v.Nhom == NhomLaoDong.XoayCa && khoang is { } k)
        {
            var den = k.Den < homNay ? k.Den : homNay.AddDays(-1);
            for (var d = k.Tu; d <= den; d = d.AddDays(1))
                if (!v.Lich.ContainsKey(d)) kq.Add((CanhBaoBangCong.ThieuLich, d));
        }
        foreach (var x in nc.OrderBy(x => x.Ngay))
        {
            if (x.TrangThai == TrangThaiNgayCong.ThieuCham) kq.Add((CanhBaoBangCong.ThieuCham, x.Ngay));
            if (x.TrangThai == TrangThaiNgayCong.VangKhongPhep) kq.Add((CanhBaoBangCong.VangKhongPhep, x.Ngay));
            if (x.MaCanhBao?.Split(',').Contains(MaLamLeChuaPhieu) == true) kq.Add((CanhBaoBangCong.LamLeChuaPhieu, x.Ngay));
            if (x.GioOTPhatSinh > x.GioOTCongNhan) kq.Add((CanhBaoBangCong.OTChuaPhieu, x.Ngay));
        }
        if (VuotCongChuan(so)) kq.Add((CanhBaoBangCong.VuotCongChuan, null));
        return kq;
    }

    /// <summary>Số công nghỉ theo nhóm loại nghỉ; nghỉ bù theo giờ quy ngày (÷ 8, làm tròn 2 số).</summary>
    public static decimal NghiTheoNhom(IEnumerable<NghiNguon> ds, params LoaiNghi[] nhom)
    {
        var x = ds.Where(n => nhom.Contains(n.Nhom)).ToList();
        return x.Where(n => n.Nhom != LoaiNghi.NghiBu || n.SoGio is null).Sum(n => n.SoNgay)
            + Math.Round(x.Where(n => n.Nhom == LoaiNghi.NghiBu && n.SoGio is not null).Sum(n => n.SoGio!.Value) / GioMotNgay, 2);
    }

    /// <summary>Tổng 5 cột nghỉ của bảng công (ĐS-02).</summary>
    public static decimal TongCotNghi(IEnumerable<NghiNguon> ds) => NghiTheoNhom(ds, LoaiNghi.PhepNam, LoaiNghi.NghiBu,
        LoaiNghi.ViecRiengCoLuong, LoaiNghi.KhongLuong, LoaiNghi.OmDau, LoaiNghi.ThaiSan);

    public static bool VuotCongChuan(SoLieuBangCong s) =>
        s.CongThucTe + s.TongNghi + s.CongNghiLe > s.CongChuan + NguongVuotCongChuan;
}
