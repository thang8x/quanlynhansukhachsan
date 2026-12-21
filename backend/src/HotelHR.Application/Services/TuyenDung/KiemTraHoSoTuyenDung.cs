using HotelHR.Application.Common;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.HoSoNhanVien;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using static HotelHR.Application.Services.HoSoNhanVien.DinhDangNhanVien;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Kiểm tra và gán hồ sơ ứng viên (FR-TD-05, BR-08, BR-21, BR-22; module-2/01 §5.3).</summary>
public sealed class KiemTraHoSoTuyenDung(IAppDbContext db, IDanhMucService danhMuc, IKiemTraTrungUngVien trung, TimeProvider time)
{
    private const int DoDaiNgan = 200;
    private const int DoDaiTrungBinh = 500;
    private const int DoDaiKinhNghiem = 2000;

    public async Task GanUngVienAsync(HoSoTuyenDung h, ThongTinUngVienLenh l, CancellationToken ct)
    {
        if (!l.DongYXuLyDuLieu)
            throw new LoiNghiepVuException(MaLoiTuyenDung.ChuaDongYXuLyDuLieu, "Cần ứng viên đồng ý xử lý dữ liệu cá nhân.");
        await danhMuc.KiemTraThuocLoaiAsync(l.NguonUngTuyenId, MaLoaiDanhMuc.NguonTuyenDung, NullNeuMoi(h, h.NguonUngTuyenId), ct);
        await danhMuc.KiemTraThuocLoaiAsync(l.QuocTichId, MaLoaiDanhMuc.QuocTich, h.QuocTichId, ct);
        await danhMuc.KiemTraThuocLoaiAsync(l.TrinhDoHocVanId, MaLoaiDanhMuc.TrinhDoHocVan, h.TrinhDoHocVanId, ct);
        await KiemTraTinhThanhAsync(l.NoiSinhTinhThanhId, ct);
        await KiemTraTinhThanhAsync(l.QueQuanTinhThanhId, ct);

        var gioiThieu = await db.DanhMuc.AnyAsync(d => d.Id == l.NguonUngTuyenId && d.Ma == MaDanhMucHeThong.GioiThieuNoiBo, ct);
        if (gioiThieu && (l.NguoiGioiThieuId is not int nvId || !await db.NhanVien.AnyAsync(n => n.Id == nvId, ct)))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng chọn nhân viên giới thiệu.");
        if (l.LuongMongMuon < 0)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Lương mong muốn không được âm.");
        var homNay = time.HomNay();
        if (l.NgayNop > homNay)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Ngày nộp không được sau hôm nay.");
        if (Tuoi(l.NgaySinh, homNay) < TuoiToiThieu)
            throw new LoiNghiepVuException("CHUA_DU_TUOI_LAO_DONG", $"Người lao động phải đủ {TuoiToiThieu} tuổi.");

        var sdt = SoDienThoai(l.SoDienThoai)
            ?? throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng nhập số điện thoại.");
        var email = Email(l.Email);
        var cccd = Cccd(l.SoCCCD);
        var kq = await trung.DamBaoKhongChanAsync(cccd, sdt, email, h.Id == 0 ? null : h.Id, ct);

        h.NguonUngTuyenId = l.NguonUngTuyenId;
        h.NguoiGioiThieuId = gioiThieu ? l.NguoiGioiThieuId : null;
        h.NgayNop = l.NgayNop;
        h.LuongMongMuon = l.LuongMongMuon;
        h.NgayCoTheDiLam = l.NgayCoTheDiLam;
        if (!h.DongYXuLyDuLieu) h.NgayDongY = time.GetUtcNow().UtcDateTime;
        h.DongYXuLyDuLieu = true;
        h.HoTen = HoTen(l.HoTen);
        h.TenKhongDau = ChuoiTiengViet.TaoKhoaTimKiem(h.HoTen);
        h.GioiTinh = l.GioiTinh;
        h.NgaySinh = l.NgaySinh;
        h.NoiSinhTinhThanhId = l.NoiSinhTinhThanhId;
        h.NoiSinhChiTiet = KiemTra.TuyChon(l.NoiSinhChiTiet, "nơi sinh chi tiết", DoDaiChiTiet);
        h.QueQuanTinhThanhId = l.QueQuanTinhThanhId;
        h.QueQuanChiTiet = KiemTra.TuyChon(l.QueQuanChiTiet, "quê quán chi tiết", DoDaiDiaChi);
        h.QuocTichId = l.QuocTichId;
        h.SoDienThoai = sdt;
        h.Email = email;
        h.DiaChiLienHe = KiemTra.TuyChon(l.DiaChiLienHe, "địa chỉ liên hệ", DoDaiDiaChi);
        h.TrinhDoHocVanId = l.TrinhDoHocVanId;
        h.ChuyenNganh = KiemTra.TuyChon(l.ChuyenNganh, "chuyên ngành", DoDaiNgan);
        h.KinhNghiem = KiemTra.TuyChon(l.KinhNghiem, "kinh nghiệm", DoDaiKinhNghiem);
        h.NgoaiNgu = KiemTra.TuyChon(l.NgoaiNgu, "ngoại ngữ", DoDaiTrungBinh);
        h.SoCCCD = cccd;
        h.NhanVienCuId = kq.NhanVienCuId;
        if (l.ChungChi is not null) GanChungChi(h, l.ChungChi);
    }

    /// <summary>Thông tin nhận việc (HR) – kiểm tra định dạng giấy tờ, danh mục, trùng CCCD (BR-02 mức cảnh báo, BR-22).</summary>
    public async Task GanNhanViecAsync(HoSoTuyenDung h, ThongTinNhanViecLenh l, CancellationToken ct)
    {
        await danhMuc.KiemTraThuocLoaiAsync(l.DanTocId, MaLoaiDanhMuc.DanToc, h.DanTocId, ct);
        await danhMuc.KiemTraThuocLoaiAsync(l.TonGiaoId, MaLoaiDanhMuc.TonGiao, h.TonGiaoId, ct);
        await danhMuc.KiemTraThuocLoaiAsync(l.NganHangId, MaLoaiDanhMuc.NganHang, h.NganHangId, ct);
        var cccd = Cccd(l.SoCCCD);
        if (l.NgayCapCCCD > time.HomNay())
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Ngày cấp CCCD không được sau hôm nay.");
        var soTk = KiemTra.TuyChon(l.SoTaiKhoan, "số tài khoản", DoDaiSoTaiKhoan);
        if (soTk is not null && l.NganHangId is null)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng chọn ngân hàng.");
        var kq = await trung.DamBaoKhongChanAsync(cccd, null, null, h.Id, ct);

        h.SoCCCD = cccd;
        h.NgayCapCCCD = l.NgayCapCCCD;
        h.NoiCapCCCD = KiemTra.TuyChon(l.NoiCapCCCD, "nơi cấp CCCD", DoDaiChiTiet);
        h.DanTocId = l.DanTocId;
        h.TonGiaoId = l.TonGiaoId;
        h.TinhTrangHonNhan = l.TinhTrangHonNhan;
        h.DiaChiThuongTru = KiemTra.TuyChon(l.DiaChiThuongTru, "địa chỉ thường trú", DoDaiDiaChi);
        h.DiaChiTamTru = KiemTra.TuyChon(l.DiaChiTamTru, "địa chỉ tạm trú", DoDaiDiaChi);
        h.MaSoThue = MaSoThue(l.MaSoThue);
        h.MaSoBHXH = MaSoBhxh(l.MaSoBHXH);
        h.NganHangId = l.NganHangId;
        h.ChiNhanhNganHang = KiemTra.TuyChon(l.ChiNhanhNganHang, "chi nhánh ngân hàng", DoDaiChiTiet);
        h.SoTaiKhoan = soTk;
        h.ChuTaiKhoan = soTk is null ? null
            : KiemTra.TuyChon(l.ChuTaiKhoan, "chủ tài khoản", DoDaiChiTiet) ?? ChuTaiKhoanMacDinh(h.HoTen);
        h.LienHeKhanCapTen = KiemTra.TuyChon(l.LienHeKhanCapTen, "tên liên hệ khẩn cấp", DoDaiHoTen);
        h.LienHeKhanCapSdt = SoDienThoai(l.LienHeKhanCapSdt, "số điện thoại liên hệ khẩn cấp");
        h.NhanVienCuId = kq.NhanVienCuId;
    }

    private static void GanChungChi(HoSoTuyenDung h, IReadOnlyList<ChungChiUngVienLenh> ds)
    {
        foreach (var cu in h.ChungChi.ToList()) h.ChungChi.Remove(cu); // cascade – xóa mềm qua interceptor
        foreach (var c in ds)
        {
            if (c.NgayHetHan < c.NgayCap)
                throw new LoiNghiepVuException(MaLoiTuyenDung.KhoangNgay, "Ngày hết hạn chứng chỉ phải sau ngày cấp.");
            h.ChungChi.Add(new HoSoTuyenDungChungChi
            {
                Loai = c.Loai, Ten = KiemTra.BatBuoc(c.Ten, "tên chứng chỉ", DoDaiNgan),
                SoHieu = KiemTra.TuyChon(c.SoHieu, "số hiệu", 100), NoiCap = KiemTra.TuyChon(c.NoiCap, "nơi cấp", DoDaiNgan),
                NgayCap = c.NgayCap, NgayHetHan = c.NgayHetHan,
            });
        }
    }

    private async Task KiemTraTinhThanhAsync(int? id, CancellationToken ct)
    {
        // Nơi sinh / quê quán được chọn cả tên cũ trước sắp xếp 2025 (03 §7).
        if (id is int x && !await db.TinhThanh.AnyAsync(t => t.Id == x, ct))
            throw new LoiNghiepVuException("TINH_THANH_KHONG_TON_TAI", "Tỉnh thành không tồn tại.");
    }

    private static int? NullNeuMoi(HoSoTuyenDung h, int giaTri) => h.Id == 0 ? null : giaTri;
}
