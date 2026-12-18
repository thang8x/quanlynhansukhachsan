using HotelHR.Application.Common;
using HotelHR.Application.Common.Tep;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.HoSoNhanVien;

// Hậu tố "Dto" được bỏ khi đặt tên type GraphQL (ChungChiDto → ChungChi) – xem module-2/04 §5.
// Type NhanVien của GraphQL bind trực tiếp entity (phân trang/lọc/sắp xếp trên IQueryable) – xem NhanVienType.

/// <summary>Tiêu chí lọc ngoài <c>where</c> của GraphQL: tìm không dấu + bộ phận (gồm con).</summary>
public sealed record TieuChiNhanVien(string? TimKiem, int? BoPhanId, bool GomBoPhanCon = true);

public sealed record NguoiPhuThuocDto(
    int Id, int NhanVienId, string HoTen, int QuanHeId, DateOnly? NgaySinh, string? MaSoThue, string? SoCCCD,
    DateOnly GiamTruTuNgay, DateOnly? GiamTruDenNgay, TrangThaiDangKyNPT TrangThaiDangKy, DateOnly? NgayDangKy,
    string RowVersion)
{
    public static NguoiPhuThuocDto Tu(NguoiPhuThuoc x) => new(
        x.Id, x.NhanVienId, x.HoTen, x.QuanHeId, x.NgaySinh, x.MaSoThue, x.SoCCCD, x.GiamTruTuNgay, x.GiamTruDenNgay,
        x.TrangThaiDangKy, x.NgayDangKy, DongThoi.MaHoa(x.RowVersion));
}

/// <param name="SoNgayConLai">Âm = đã hết hạn; null = không thời hạn. Tính theo ngày hiện tại của server.</param>
public sealed record ChungChiDto(
    int Id, int NhanVienId, LoaiChungChi Loai, string Ten, string? SoHieu, string? NoiCap, DateOnly NgayCap,
    DateOnly? NgayHetHan, int? SoNgayConLai, string RowVersion)
{
    public static ChungChiDto Tu(ChungChi x, DateOnly homNay) => new(
        x.Id, x.NhanVienId, x.Loai, x.Ten, x.SoHieu, x.NoiCap, x.NgayCap, x.NgayHetHan,
        x.NgayHetHan is DateOnly het ? het.DayNumber - homNay.DayNumber : null, DongThoi.MaHoa(x.RowVersion));
}

/// <param name="DuongDanTai">Đường dẫn tương đối tới endpoint tải có kiểm quyền (D5).</param>
public sealed record TaiLieuDto(
    int Id, int NhanVienId, LoaiTaiLieu Loai, string TenFile, long KichThuoc, string? KieuNoiDung, string? MoTa,
    string DuongDanTai, DateTime NgayTao, string? NguoiTao)
{
    public static TaiLieuDto Tu(TaiLieu x) => new(
        x.Id, x.NhanVienId, x.Loai, x.TenFile, x.KichThuoc, x.KieuNoiDung, x.MoTa,
        DuongDanTep.Tep(NguonTepTaiLieu.MaLoai, x.Id), x.NgayTao, x.NguoiTao);
}

/// <summary>Một dòng lịch sử công tác – tên bộ phận / chức danh / cấp bậc đã giải sẵn để hiển thị timeline.</summary>
public sealed record LichSuCongTacDto(
    int Id, LoaiThayDoiCongTac LoaiThayDoi, DateOnly NgayHieuLuc, int? QuyetDinhId, string? SoQuyetDinh,
    string? BoPhanCu, string? BoPhanMoi, string? ChucDanhCu, string? ChucDanhMoi, string? CapBacCu, string? CapBacMoi,
    NhomLaoDong? NhomLaoDongCu, NhomLaoDong? NhomLaoDongMoi, string? GhiChu);

public sealed record ChungChiCanhBaoDto(ChungChiDto ChungChi, NhanVienTomTatDto NhanVien, int SoNgayConLai, bool DaHetHan);
