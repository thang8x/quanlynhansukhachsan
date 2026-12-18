using HotelHR.Application.Common;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.ToChuc;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>
/// Kiểm tra + gán từng tab của hồ sơ NV vào entity (SRS §5.1, BR-02/03/06/08). Dùng chung cho tạo trực tiếp và cập nhật;
/// sau này dùng lại cho tiếp nhận ứng viên (2E). Quy tắc chéo tab chạy ở <see cref="KiemTraTongTheAsync"/>.
/// </summary>
public sealed class ApDungTabNhanVien(
    IAppDbContext db, IDanhMucService danhMuc, IChucDanhService chucDanh, TimeProvider time)
{
    /// <summary>Mã quốc tịch Việt Nam trong danh mục <c>QUOC_TICH</c> (seed).</summary>
    public const string MaQuocTichVietNam = "VN";

    public void DinhDanh(NhanVien nv, DinhDanhNhanVienLenh l)
    {
        nv.HoTen = DinhDangNhanVien.HoTen(l.HoTen);
        nv.TenKhongDau = ChuoiTiengViet.TaoKhoaTimKiem(nv.HoTen);
        nv.GioiTinh = l.GioiTinh;
        nv.NgaySinh = l.NgaySinh;
    }

    public async Task NhanThanAsync(NhanVien nv, NhanThanNhanVienLenh l, CancellationToken ct)
    {
        var quocTichId = l.QuocTichId ?? await QuocTichVietNamIdAsync(ct);
        await danhMuc.KiemTraThuocLoaiAsync(quocTichId, MaLoaiDanhMuc.QuocTich, nv.QuocTichId, ct);
        await danhMuc.KiemTraThuocLoaiAsync(l.DanTocId, MaLoaiDanhMuc.DanToc, nv.DanTocId, ct);
        await danhMuc.KiemTraThuocLoaiAsync(l.TonGiaoId, MaLoaiDanhMuc.TonGiao, nv.TonGiaoId, ct);
        await danhMuc.KiemTraThuocLoaiAsync(l.TrinhDoHocVanId, MaLoaiDanhMuc.TrinhDoHocVan, nv.TrinhDoHocVanId, ct);
        await KiemTraTinhThanhAsync(l.NoiSinhTinhThanhId, ct);
        await KiemTraTinhThanhAsync(l.QueQuanTinhThanhId, ct);

        nv.QuocTichId = quocTichId;
        nv.DanTocId = l.DanTocId;
        nv.TonGiaoId = l.TonGiaoId;
        nv.TrinhDoHocVanId = l.TrinhDoHocVanId;
        nv.TinhTrangHonNhan = l.TinhTrangHonNhan;
        nv.NoiSinhTinhThanhId = l.NoiSinhTinhThanhId;
        nv.NoiSinhChiTiet = KiemTra.TuyChon(l.NoiSinhChiTiet, "chi tiết nơi sinh", DinhDangNhanVien.DoDaiChiTiet);
        nv.QueQuanTinhThanhId = l.QueQuanTinhThanhId;
        nv.QueQuan = KiemTra.TuyChon(l.QueQuanChiTiet, "chi tiết quê quán", DinhDangNhanVien.DoDaiDiaChi);
    }

    public void GiayTo(NhanVien nv, GiayToNhanVienLenh l)
    {
        nv.SoCCCD = DinhDangNhanVien.Cccd(l.SoCCCD);
        nv.NgayCapCCCD = l.NgayCapCCCD;
        nv.NoiCapCCCD = KiemTra.TuyChon(l.NoiCapCCCD, "nơi cấp CCCD", DinhDangNhanVien.DoDaiChiTiet);
        nv.MaSoThue = DinhDangNhanVien.MaSoThue(l.MaSoThue);
        if (nv.NgayCapCCCD > time.HomNay())
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Ngày cấp CCCD không được sau hôm nay.");
    }

    public void BaoHiemThue(NhanVien nv, BaoHiemThueNhanVienLenh l)
    {
        nv.MaSoBHXH = DinhDangNhanVien.MaSoBhxh(l.MaSoBHXH);
        nv.NoiKCBMa = KiemTra.TuyChon(l.NoiKCBMa, "mã nơi KCB", DinhDangNhanVien.DoDaiNoiKcbMa);
        nv.NoiKCBTen = KiemTra.TuyChon(l.NoiKCBTen, "tên nơi KCB", DinhDangNhanVien.DoDaiChiTiet);
        nv.NgayThamGiaBHXH = l.NgayThamGiaBHXH;
        nv.TinhTrangCuTru = l.TinhTrangCuTru;
        nv.LaDoanVienCongDoan = l.LaDoanVienCongDoan;
    }

    public void LienHe(NhanVien nv, LienHeNhanVienLenh l)
    {
        nv.SoDienThoai = DinhDangNhanVien.SoDienThoai(l.SoDienThoai)
            ?? throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng nhập số điện thoại.");
        nv.Email = DinhDangNhanVien.Email(l.Email);
        nv.DiaChiThuongTru = KiemTra.TuyChon(l.DiaChiThuongTru, "địa chỉ thường trú", DinhDangNhanVien.DoDaiDiaChi);
        nv.DiaChiTamTru = KiemTra.TuyChon(l.DiaChiTamTru, "địa chỉ tạm trú", DinhDangNhanVien.DoDaiDiaChi);
        nv.LienHeKhanCapTen = KiemTra.TuyChon(l.LienHeKhanCapTen, "tên người liên hệ khẩn cấp", DinhDangNhanVien.DoDaiHoTen);
        nv.LienHeKhanCapSdt = DinhDangNhanVien.SoDienThoai(l.LienHeKhanCapSdt, "số điện thoại liên hệ khẩn cấp");
    }

    public async Task NganHangAsync(NhanVien nv, NganHangNhanVienLenh l, CancellationToken ct)
    {
        await danhMuc.KiemTraThuocLoaiAsync(l.NganHangId, MaLoaiDanhMuc.NganHang, nv.NganHangId, ct);
        nv.NganHangId = l.NganHangId;
        nv.ChiNhanhNganHang = KiemTra.TuyChon(l.ChiNhanhNganHang, "chi nhánh ngân hàng", DinhDangNhanVien.DoDaiChiTiet);
        nv.SoTaiKhoan = KiemTra.TuyChon(l.SoTaiKhoan, "số tài khoản", DinhDangNhanVien.DoDaiSoTaiKhoan);
        nv.ChuTaiKhoan = KiemTra.TuyChon(l.ChuTaiKhoan, "chủ tài khoản", DinhDangNhanVien.DoDaiChiTiet)
            ?? (nv.SoTaiKhoan is null ? null : DinhDangNhanVien.ChuTaiKhoanMacDinh(nv.HoTen));
        if (nv.SoTaiKhoan is not null && nv.NganHangId is null)
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng chọn ngân hàng của số tài khoản.");
    }

    /// <summary>Bộ phận đang hoạt động, chức danh thuộc bộ phận (BR-06), quản lý trực tiếp tồn tại, ngày vào làm.</summary>
    public async Task CongViecAsync(NhanVien nv, CongViecNhanVienLenh l, CancellationToken ct)
    {
        var boPhan = await db.BoPhan.AsNoTracking().FirstOrDefaultAsync(b => b.Id == l.BoPhanId, ct)
            ?? throw new LoiNghiepVuException("BO_PHAN_KHONG_TON_TAI", "Bộ phận không tồn tại.");
        if (!boPhan.DangHoatDong && boPhan.Id != nv.BoPhanId)
            throw new LoiNghiepVuException("BO_PHAN_DA_NGUNG", "Bộ phận đã ngừng hoạt động.");
        if (l.ChucDanhId != nv.ChucDanhId || l.BoPhanId != nv.BoPhanId)
        {
            if (!await db.ChucDanh.AnyAsync(c => c.Id == l.ChucDanhId && c.DangHoatDong, ct))
                throw new LoiNghiepVuException("CHUC_DANH_KHONG_TON_TAI", "Chức danh không tồn tại hoặc đã ngừng.");
            await chucDanh.KiemTraThuocBoPhanAsync(l.ChucDanhId, l.BoPhanId, ct);
        }
        if (l.CapBacId is int capBacId && !await db.CapBac.AnyAsync(c => c.Id == capBacId, ct))
            throw new LoiNghiepVuException("CAP_BAC_KHONG_TON_TAI", "Cấp bậc không tồn tại.");
        if (l.QuanLyTrucTiepId is int qlId && (qlId == nv.Id || !await db.NhanVien.AnyAsync(x => x.Id == qlId, ct)))
            throw new LoiNghiepVuException(KiemTra.MaLoi, "Quản lý trực tiếp không hợp lệ.");
        if (l.NgayVaoLam > time.HomNay().AddDays(DinhDangNhanVien.SoNgayVaoLamToiDaTuongLai))
            throw new LoiNghiepVuException(KiemTra.MaLoi,
                $"Ngày vào làm không được sau hôm nay quá {DinhDangNhanVien.SoNgayVaoLamToiDaTuongLai} ngày.");

        // Không truyền nhóm LĐ: NV mới / đổi bộ phận ⇒ mặc định của bộ phận; ngược lại giữ nguyên.
        var nhomMacDinh = nv.Id == 0 || l.BoPhanId != nv.BoPhanId ? boPhan.NhomLaoDongMacDinh : nv.NhomLaoDong;
        nv.BoPhanId = l.BoPhanId;
        nv.ChucDanhId = l.ChucDanhId;
        nv.CapBacId = l.CapBacId;
        nv.QuanLyTrucTiepId = l.QuanLyTrucTiepId;
        nv.NgayVaoLam = l.NgayVaoLam;
        nv.LoaiHinhLamViec = l.LoaiHinhLamViec;
        nv.NhomLaoDong = l.NhomLaoDong ?? nhomMacDinh;
    }

    /// <summary>
    /// Quy tắc chéo tab. Bắt buộc theo quốc tịch chỉ áp khi tab liên quan được gửi (hoặc khi tạo) để hồ sơ cũ thiếu
    /// dữ liệu vẫn sửa được tab khác. Tuổi (BR-03) và trùng (BR-02) luôn kiểm tra.
    /// </summary>
    public async Task KiemTraTongTheAsync(NhanVien nv, bool coNhanThan, bool coGiayTo, CancellationToken ct)
    {
        var laVietNam = nv.QuocTichId is int qt && qt == await QuocTichVietNamIdAsync(ct);
        if (coNhanThan)
        {
            if (laVietNam && nv.DanTocId is null)
                throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng chọn dân tộc.");
            if (laVietNam && nv.NoiSinhTinhThanhId is null)
                throw new LoiNghiepVuException("NOI_SINH_BAT_BUOC", "Chọn tỉnh/thành nơi sinh.");
            if (nv.NoiSinhTinhThanhId is null && nv.NoiSinhChiTiet is null)
                throw new LoiNghiepVuException("NOI_SINH_BAT_BUOC", "Nhập nơi sinh (quốc gia / thành phố) khi sinh ở nước ngoài.");
        }
        if (coGiayTo)
        {
            if (laVietNam && nv.SoCCCD is null)
                throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng nhập số CCCD.");
            if (nv.SoCCCD is not null && (nv.NgayCapCCCD is null || nv.NoiCapCCCD is null))
                throw new LoiNghiepVuException(KiemTra.MaLoi, "Vui lòng nhập ngày cấp và nơi cấp CCCD.");
        }
        if (DinhDangNhanVien.Tuoi(nv.NgaySinh, nv.NgayVaoLam) < DinhDangNhanVien.TuoiToiThieu)
            throw new LoiNghiepVuException("CHUA_DU_TUOI_LAO_DONG",
                $"Người lao động phải đủ {DinhDangNhanVien.TuoiToiThieu} tuổi.");
        await KiemTraTrungAsync(nv, ct);
    }

    /// <summary>BR-02: CCCD / MST / mã BHXH duy nhất trong NV chưa xóa.</summary>
    private async Task KiemTraTrungAsync(NhanVien nv, CancellationToken ct)
    {
        var khac = db.NhanVien.AsNoTracking().Where(x => x.Id != nv.Id);
        if (nv.SoCCCD is { } cccd && await khac.AnyAsync(x => x.SoCCCD == cccd, ct))
            throw new LoiNghiepVuException("CCCD_DA_TON_TAI", "Số CCCD đã thuộc nhân viên khác.");
        if (nv.MaSoThue is { } mst && await khac.AnyAsync(x => x.MaSoThue == mst, ct))
            throw new LoiNghiepVuException("MA_SO_THUE_DA_TON_TAI", "Mã số thuế đã thuộc nhân viên khác.");
        if (nv.MaSoBHXH is { } bhxh && await khac.AnyAsync(x => x.MaSoBHXH == bhxh, ct))
            throw new LoiNghiepVuException("MA_SO_BHXH_DA_TON_TAI", "Mã số BHXH đã thuộc nhân viên khác.");
    }

    private async Task KiemTraTinhThanhAsync(int? id, CancellationToken ct)
    {
        // Được chọn cả tên cũ đã sáp nhập (PRD §11.2 #12) – chỉ cần tồn tại.
        if (id is int x && !await db.TinhThanh.AnyAsync(t => t.Id == x, ct))
            throw new LoiNghiepVuException("TINH_THANH_KHONG_TON_TAI", "Tỉnh thành không tồn tại.");
    }

    private int? _quocTichVietNamId;

    private async Task<int?> QuocTichVietNamIdAsync(CancellationToken ct) =>
        _quocTichVietNamId ??= await db.DanhMuc.AsNoTracking()
            .Where(d => d.LoaiDanhMuc.Ma == MaLoaiDanhMuc.QuocTich && d.Ma == MaQuocTichVietNam)
            .Select(d => (int?)d.Id).FirstOrDefaultAsync(ct);
}
