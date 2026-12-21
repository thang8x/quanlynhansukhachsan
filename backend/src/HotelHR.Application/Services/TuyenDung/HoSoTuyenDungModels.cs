using System.Linq.Expressions;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>Nhóm ứng tuyển + cá nhân ban đầu (module-2/01 §5.3) – dùng chung cho lập / sửa hồ sơ.</summary>
public sealed record ThongTinUngVienLenh(
    int NguonUngTuyenId, int? NguoiGioiThieuId, DateOnly NgayNop, decimal? LuongMongMuon, DateOnly? NgayCoTheDiLam,
    bool DongYXuLyDuLieu, string HoTen, GioiTinh? GioiTinh, DateOnly NgaySinh, int? NoiSinhTinhThanhId,
    string? NoiSinhChiTiet, int? QueQuanTinhThanhId, string? QueQuanChiTiet, int? QuocTichId, string SoDienThoai,
    string? Email, string? DiaChiLienHe, int? TrinhDoHocVanId, string? ChuyenNganh, string? KinhNghiem,
    string? NgoaiNgu, string? SoCCCD, IReadOnlyList<ChungChiUngVienLenh>? ChungChi);

public sealed record ChungChiUngVienLenh(
    LoaiChungChi Loai, string Ten, string? SoHieu, string? NoiCap, DateOnly NgayCap, DateOnly? NgayHetHan);

public sealed record TaoHoSoTuyenDungLenh(int PhieuNhuCauTuyenDungId, ThongTinUngVienLenh ThongTin);

/// <summary><c>ChungChi</c> null ⇒ giữ nguyên; danh sách (kể cả rỗng) ⇒ thay cả tập.</summary>
public sealed record CapNhatHoSoTuyenDungLenh(int Id, string RowVersion, ThongTinUngVienLenh ThongTin);

/// <summary>Kéo thẻ kanban. <c>KhongTuyen</c> bắt buộc lý do danh mục LY_DO_KHONG_TUYEN (FR-TD-06).</summary>
public sealed record ChuyenTrangThaiHoSoTuyenDungLenh(
    int Id, TrangThaiHoSoTuyenDung TrangThaiMoi, int? LyDoKhongTuyenId, string? GhiChu, string RowVersion);

public sealed record SaoChepHoSoTuyenDungLenh(int Id, int PhieuNhuCauDichId);

/// <summary>Thông tin nhận việc – HR bổ sung sau khi ứng viên đồng ý đề nghị (02 §8.3).</summary>
public sealed record ThongTinNhanViecLenh(
    string? SoCCCD, DateOnly? NgayCapCCCD, string? NoiCapCCCD, int? DanTocId, int? TonGiaoId,
    TinhTrangHonNhan? TinhTrangHonNhan, string? DiaChiThuongTru, string? DiaChiTamTru, string? MaSoThue,
    string? MaSoBHXH, int? NganHangId, string? ChiNhanhNganHang, string? SoTaiKhoan, string? ChuTaiKhoan,
    string? LienHeKhanCapTen, string? LienHeKhanCapSdt);

public sealed record CapNhatThongTinNhanViecLenh(int Id, string RowVersion, ThongTinNhanViecLenh ThongTin);

public sealed record BoLocHoSoTuyenDung(
    int? PhieuNhuCauId, IReadOnlyList<TrangThaiHoSoTuyenDung>? TrangThai, string? TimKiem);

public sealed record HoSoTuyenDungTomTatDto(
    int Id, string MaHoSo, string HoTen, int PhieuNhuCauTuyenDungId, string SoPhieu, TrangThaiHoSoTuyenDung TrangThai,
    DateOnly NgayNop);

/// <param name="Chan">CCCD trùng NV đang làm (BR-22) – không lập / tiếp nhận được.</param>
/// <param name="LaTaiTuyen">CCCD trùng NV đã nghỉ – gợi ý tái tuyển (<paramref name="NhanVienCuId"/>).</param>
public sealed record KetQuaKiemTraTrungDto(
    bool Chan, string? MaLoiChan, IReadOnlyList<int> NhanVienTrungIds, IReadOnlyList<HoSoTuyenDungTomTatDto> HoSoTrung,
    bool LaTaiTuyen, int? NhanVienCuId);

public sealed record HoSoTuyenDungChungChiDto(
    int Id, LoaiChungChi Loai, string Ten, string? SoHieu, string? NoiCap, DateOnly NgayCap, DateOnly? NgayHetHan);

public sealed record HoSoTuyenDungTepDto(
    int Id, LoaiTaiLieu Loai, string TenFile, string? KieuNoiDung, long KichThuoc, DateTime NgayTao);

public sealed record ThongTinNhanViecDto(
    string? SoCCCD, DateOnly? NgayCapCCCD, string? NoiCapCCCD, int? DanTocId, int? TonGiaoId,
    TinhTrangHonNhan? TinhTrangHonNhan, string? DiaChiThuongTru, string? DiaChiTamTru, string? MaSoThue,
    string? MaSoBHXH, int? NganHangId, string? ChiNhanhNganHang, string? SoTaiKhoan, string? ChuTaiKhoan,
    string? LienHeKhanCapTen, string? LienHeKhanCapSdt);

public sealed record HoSoTuyenDungDto(
    int Id, string MaHoSo, int PhieuNhuCauTuyenDungId, int? HoSoGocId, DateOnly NgayNop, int NguonUngTuyenId,
    int? NguoiGioiThieuId, decimal? LuongMongMuon, DateOnly? NgayCoTheDiLam, bool DongYXuLyDuLieu, DateTime? NgayDongY,
    string HoTen, GioiTinh? GioiTinh, DateOnly NgaySinh, int? NoiSinhTinhThanhId, string? NoiSinhChiTiet,
    int? QueQuanTinhThanhId, string? QueQuanChiTiet, int? QuocTichId, string? SoDienThoai, string? Email,
    string? DiaChiLienHe, int? TrinhDoHocVanId, string? ChuyenNganh, string? KinhNghiem, string? NgoaiNgu,
    TrangThaiHoSoTuyenDung TrangThai, int? LyDoKhongTuyenId, string? GhiChuKetQua, DateOnly? NgayKetThuc,
    int? NhanVienId, int? NhanVienCuId, int? QuyetDinhTiepNhanId, bool DaAnDanh, ThongTinNhanViecDto NhanViec,
    int BoPhanPhieuId, DateTime NgayTao, byte[] RowVersionGoc)
{
    public static readonly Expression<Func<HoSoTuyenDung, HoSoTuyenDungDto>> ChieuTu = h => new HoSoTuyenDungDto(
        h.Id, h.MaHoSo, h.PhieuNhuCauTuyenDungId, h.HoSoGocId, h.NgayNop, h.NguonUngTuyenId, h.NguoiGioiThieuId,
        h.LuongMongMuon, h.NgayCoTheDiLam, h.DongYXuLyDuLieu, h.NgayDongY, h.HoTen, h.GioiTinh, h.NgaySinh,
        h.NoiSinhTinhThanhId, h.NoiSinhChiTiet, h.QueQuanTinhThanhId, h.QueQuanChiTiet, h.QuocTichId, h.SoDienThoai,
        h.Email, h.DiaChiLienHe, h.TrinhDoHocVanId, h.ChuyenNganh, h.KinhNghiem, h.NgoaiNgu, h.TrangThai,
        h.LyDoKhongTuyenId, h.GhiChuKetQua, h.NgayKetThuc, h.NhanVienId, h.NhanVienCuId, h.QuyetDinhTiepNhanId,
        h.DaAnDanh,
        new ThongTinNhanViecDto(h.SoCCCD, h.NgayCapCCCD, h.NoiCapCCCD, h.DanTocId, h.TonGiaoId, h.TinhTrangHonNhan,
            h.DiaChiThuongTru, h.DiaChiTamTru, h.MaSoThue, h.MaSoBHXH, h.NganHangId, h.ChiNhanhNganHang, h.SoTaiKhoan,
            h.ChuTaiKhoan, h.LienHeKhanCapTen, h.LienHeKhanCapSdt),
        h.PhieuNhuCauTuyenDung.BoPhanId, h.NgayTao, h.RowVersion);
}

public sealed record PhongVanDanhGiaDto(int TieuChiId, int Diem, string? GhiChu);

public sealed record PhongVanDto(
    int Id, int HoSoTuyenDungId, int Vong, DateTime ThoiGian, HinhThucPhongVan HinhThuc, string? DiaDiem,
    int NguoiPhongVanId, TrangThaiPhongVan TrangThai, KetQuaPhongVan? KetQua, decimal? DiemTrungBinh, string? NhanXet,
    IReadOnlyList<PhongVanDanhGiaDto> DanhGia, byte[] RowVersionGoc)
{
    public static PhongVanDto Tu(PhongVanUngVien p) => new(
        p.Id, p.HoSoTuyenDungId, p.Vong, p.ThoiGian, p.HinhThuc, p.DiaDiem, p.NguoiPhongVanId, p.TrangThai, p.KetQua,
        p.DiemTrungBinh, p.NhanXet,
        [.. p.DanhGia.OrderBy(d => d.TieuChiId).Select(d => new PhongVanDanhGiaDto(d.TieuChiId, d.Diem, d.GhiChu))],
        p.RowVersion);
}

public sealed record DatLichPhongVanLenh(
    int HoSoTuyenDungId, int Vong, DateTime ThoiGian, HinhThucPhongVan HinhThuc, string? DiaDiem, int NguoiPhongVanId);

public sealed record DiemTieuChiLenh(int TieuChiId, int Diem, string? GhiChu);

public sealed record GhiKetQuaPhongVanLenh(
    int PhongVanId, KetQuaPhongVan KetQua, IReadOnlyList<DiemTieuChiLenh> DanhGia, string? NhanXet);
