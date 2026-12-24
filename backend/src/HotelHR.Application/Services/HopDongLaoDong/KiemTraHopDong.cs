using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.HopDongLaoDong;

/// <summary>HĐ khác của cùng NV (không gồm HĐ đang sửa, không gồm bản ghi xóa mềm) – dữ liệu cho kiểm tra BR.</summary>
public sealed record HopDongDaCo(
    int Id, LoaiHopDong Loai, TrangThaiHopDong TrangThai, DateOnly NgayHieuLuc, DateOnly? NgayHetHan, int ChucDanhId,
    int? HopDongTruocId);

/// <summary>Dữ liệu ngoài input cần cho kiểm tra: tham số, mức tối thiểu vùng, chuỗi HĐ của NV.</summary>
/// <param name="TyLeLuongThuViec">% – tham số <c>HD_TY_LE_LUONG_THU_VIEC</c>.</param>
/// <param name="TongPhuCapTinhBaoHiem">Tổng phụ cấp trong input thuộc loại tính BH (cảnh báo W6002).</param>
public sealed record BoiCanhKiemTraHopDong(
    TrinhDoYeuCau TrinhDoChucDanh, int TyLeLuongThuViec, int XdthThoiHanToiDaThang, int XdthSoLanToiDa,
    decimal? MucThangToiThieuVung, decimal? MucGioToiThieuVung, IReadOnlyList<HopDongDaCo> HopDongKhac,
    decimal TongPhuCapTinhBaoHiem);

/// <summary>
/// Quy tắc lập HĐ nháp R3–R10, W1 (analyze/lap-hop-dong-nhap §5, 01 §4 BR-31…36, BR-45). Lớp thuần – không truy cập CSDL.
/// Kiểm theo thứ tự, lỗi đầu tiên dừng; trả danh sách mã cảnh báo không chặn.
/// </summary>
public static class KiemTraHopDong
{
    /// <summary>HĐ được tính khi kiểm chồng thời gian (FR-HD-04).</summary>
    private static readonly TrangThaiHopDong[] TrangThaiChiemThoiGian = [TrangThaiHopDong.HieuLuc, TrangThaiHopDong.DaKy];

    /// <summary>HĐ trước hợp lệ cho tái ký / thay thế (R10).</summary>
    private static readonly TrangThaiHopDong[] TrangThaiTaiKyDuoc = [TrangThaiHopDong.HieuLuc, TrangThaiHopDong.HetHan];

    /// <summary>HĐ đã ký kết – dùng nối chuỗi XĐTH khi không khai báo HĐ trước.</summary>
    private static readonly TrangThaiHopDong[] TrangThaiDaKyKet =
        [TrangThaiHopDong.HieuLuc, TrangThaiHopDong.HetHan, TrangThaiHopDong.ChamDut, TrangThaiHopDong.DaKy];

    public static IReadOnlyList<string> KiemTraTatCa(ThongTinHopDongLenh x, BoiCanhKiemTraHopDong bc)
    {
        KiemTraNgay(x);
        KiemTraThoiHan(x, bc);
        KiemTraThuViec(x, bc);
        KiemTraLuong(x, bc);
        KiemTraHopDongTruoc(x, bc);
        KiemTraSoLanXdth(x, bc);
        KiemTraChongThoiGian(x, bc);

        var canhBao = new List<string>();
        if (x.LuongDongBaoHiem > x.LuongCoBan + bc.TongPhuCapTinhBaoHiem) // W1 – lương hiệu quả không cộng (L2)
            canhBao.Add(MaCanhBaoHopDong.LuongDongBhVuotLuongCoBan);
        return canhBao;
    }

    /// <summary>
    /// Số HĐ XĐTH liên tiếp kết thúc tại <paramref name="batDau"/> (02 §3): đi ngược theo <c>HopDongTruocId</c>;
    /// thời vụ không tính nhưng không cắt chuỗi; loại khác hoặc khoảng nghỉ &gt; 0 ngày ⇒ dừng.
    /// </summary>
    public static int DemXdthLienTiep(HopDongDaCo? batDau, IReadOnlyList<HopDongDaCo> tatCa)
    {
        var theoId = tatCa.ToDictionary(h => h.Id);
        var dem = 0;
        var daDuyet = new HashSet<int>();
        for (var h = batDau; h is not null && daDuyet.Add(h.Id);)
        {
            if (h.Loai == LoaiHopDong.XacDinhThoiHan) dem++;
            else if (h.Loai != LoaiHopDong.ThoiVu) break;

            if (h.HopDongTruocId is not int idTruoc || !theoId.TryGetValue(idTruoc, out var truoc)) break;
            if (truoc.NgayHetHan is not DateOnly hetHan || hetHan.AddDays(1) < h.NgayHieuLuc) break; // khoảng nghỉ
            h = truoc;
        }
        return dem;
    }

    /// <summary>HĐ đầu chuỗi cho HĐ mới: HĐ trước khai báo, hoặc HĐ đã ký kết kết thúc liền trước ngày hiệu lực.</summary>
    public static HopDongDaCo? HopDongLienTruoc(int? hopDongTruocId, DateOnly ngayHieuLuc, IReadOnlyList<HopDongDaCo> tatCa) =>
        hopDongTruocId is int id
            ? tatCa.FirstOrDefault(h => h.Id == id)
            : tatCa.Where(h => TrangThaiDaKyKet.Contains(h.TrangThai) && h.NgayHetHan?.AddDays(1) == ngayHieuLuc)
                .OrderByDescending(h => h.NgayHieuLuc).FirstOrDefault();

    /// <summary>Số ngày thử việc tính theo ngày lịch, gồm cả ngày hiệu lực và ngày hết hạn (Q1).</summary>
    public static int SoNgayLich(DateOnly tu, DateOnly den) => den.DayNumber - tu.DayNumber + 1;

    private static void KiemTraNgay(ThongTinHopDongLenh x)
    {
        if (x.NgayKy > x.NgayHieuLuc)
            throw new LoiNghiepVuException(MaLoiHopDong.KhoangNgay, "Ngày ký dự kiến không được sau ngày hiệu lực.");
        if (x.NgayHetHan is DateOnly het && het < x.NgayHieuLuc)
            throw new LoiNghiepVuException(MaLoiHopDong.KhoangNgay, "Ngày hết hạn phải sau hoặc bằng ngày hiệu lực.");
    }

    private static void KiemTraThoiHan(ThongTinHopDongLenh x, BoiCanhKiemTraHopDong bc)
    {
        if (x.Loai == LoaiHopDong.KhongXacDinhThoiHan)
        {
            if (x.NgayHetHan is not null)
                throw new LoiNghiepVuException(KiemTra.MaLoi, "Hợp đồng không xác định thời hạn không có ngày hết hạn.");
            return;
        }
        if (x.NgayHetHan is not DateOnly hetHan)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng nhập ngày hết hạn hợp đồng.");

        if (x.Loai == LoaiHopDong.ThuViec
            && SoNgayLich(x.NgayHieuLuc, hetHan) > ThoiHanThuViec.SoNgayToiDa(bc.TrinhDoChucDanh))
            throw new LoiNghiepVuException(MaLoiHopDong.ThuViecVuotThoiHan,
                $"Thời gian thử việc tối đa {ThoiHanThuViec.SoNgayToiDa(bc.TrinhDoChucDanh)} ngày với chức danh này.");

        if (x.Loai == LoaiHopDong.XacDinhThoiHan
            && hetHan > x.NgayHieuLuc.AddMonths(bc.XdthThoiHanToiDaThang).AddDays(-1))
            throw new LoiNghiepVuException(MaLoiHopDong.HopDongVuotThoiHanToiDa,
                $"Hợp đồng xác định thời hạn tối đa {bc.XdthThoiHanToiDaThang} tháng.");
    }

    private static void KiemTraThuViec(ThongTinHopDongLenh x, BoiCanhKiemTraHopDong bc)
    {
        if (x.Loai != LoaiHopDong.ThuViec) return;
        if (bc.HopDongKhac.Any(h => h.Loai == LoaiHopDong.ThuViec && h.TrangThai != TrangThaiHopDong.DaHuy
                                    && h.ChucDanhId == x.ChucDanhId))
            throw new LoiNghiepVuException(MaLoiHopDong.DaThuViecChucDanh,
                "Nhân viên đã thử việc chức danh này – không lập hợp đồng thử việc lần hai.");

        if (x.LuongCoBanChinhThuc is not decimal cbChinhThuc || cbChinhThuc <= 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng nhập lương cơ bản chính thức dự kiến.");
        if (x.LuongHieuQuaChinhThuc is < 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Lương hiệu quả chính thức không được âm.");
        if (x.TyLeLuongThuViec is not decimal tyLe || tyLe > 100)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Tỷ lệ lương thử việc phải từ tham số tối thiểu đến 100%.");
        // BR-32 (BLLĐ 2019 Điều 26): tỷ lệ lương thử việc ≥ tham số HD_TY_LE_LUONG_THU_VIEC.
        if (tyLe < bc.TyLeLuongThuViec)
            throw new LoiNghiepVuException(MaLoiHopDong.LuongThuViecDuoiTyLe,
                $"Lương thử việc phải tối thiểu {bc.TyLeLuongThuViec}% lương chính thức dự kiến.");
    }

    private static void KiemTraLuong(ThongTinHopDongLenh x, BoiCanhKiemTraHopDong bc)
    {
        if (x.LuongCoBan <= 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Lương cơ bản phải lớn hơn 0.");
        if (x.LuongHieuQua < 0 || x.LuongDongBaoHiem < 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Lương hiệu quả và lương đóng BH không được âm.");

        var mucToiThieu = x.HinhThucTraLuong == HinhThucTraLuong.TheoGio ? bc.MucGioToiThieuVung : bc.MucThangToiThieuVung;
        if (mucToiThieu is not decimal muc)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Chưa cấu hình lương tối thiểu vùng tại ngày hiệu lực hợp đồng.");
        if (x.LuongDongBaoHiem < muc)
            throw new LoiNghiepVuException(MaLoiHopDong.LuongDongBhDuoiToiThieuVung,
                $"Lương đóng BH phải tối thiểu {muc:N0} (lương tối thiểu vùng tại ngày hiệu lực).");
    }

    private static void KiemTraHopDongTruoc(ThongTinHopDongLenh x, BoiCanhKiemTraHopDong bc)
    {
        if (x.HopDongTruocId is not int id) return;
        var truoc = bc.HopDongKhac.FirstOrDefault(h => h.Id == id);
        if (truoc is null || !TrangThaiTaiKyDuoc.Contains(truoc.TrangThai))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Hợp đồng trước không hợp lệ để tái ký / thay thế.");
    }

    private static void KiemTraSoLanXdth(ThongTinHopDongLenh x, BoiCanhKiemTraHopDong bc)
    {
        if (x.Loai != LoaiHopDong.XacDinhThoiHan) return;
        var dem = DemXdthLienTiep(HopDongLienTruoc(x.HopDongTruocId, x.NgayHieuLuc, bc.HopDongKhac), bc.HopDongKhac);
        if (dem >= bc.XdthSoLanToiDa)
            throw new LoiNghiepVuException(MaLoiHopDong.VuotSoLanXacDinhThoiHan,
                $"Nhân viên đã ký {dem} hợp đồng xác định thời hạn liên tiếp – lần này phải là hợp đồng không xác định thời hạn.");
    }

    private static void KiemTraChongThoiGian(ThongTinHopDongLenh x, BoiCanhKiemTraHopDong bc)
    {
        var den = x.NgayHetHan ?? DateOnly.MaxValue;
        var chong = bc.HopDongKhac.FirstOrDefault(h => TrangThaiChiemThoiGian.Contains(h.TrangThai)
            && h.NgayHieuLuc <= den && x.NgayHieuLuc <= (h.NgayHetHan ?? DateOnly.MaxValue)
            && h.Id != x.HopDongTruocId); // HĐ thay thế: HĐ trước chính là HĐ bị chồng (Q3)
        if (chong is not null)
            throw new LoiNghiepVuException(MaLoiHopDong.HopDongChongThoiGian,
                "Thời hạn hợp đồng giao với hợp đồng khác của nhân viên.");
    }
}
