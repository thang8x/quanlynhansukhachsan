using HotelHR.Application.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep;

// Hậu tố "Dto" được bỏ khi đặt tên type GraphQL (LoaiNghiPhepDto → LoaiNghiPhep).

/// <param name="DaSuDung">Đã có đơn dùng loại này – FE khóa các trường ảnh hưởng tính toán. Đơn nghỉ gắn loại từ đợt 4C.</param>
public sealed record LoaiNghiPhepDto(
    int Id, string Ma, string Ten, LoaiNghi Nhom, TraLuongNghi TraLuong, LoaiQuyNghi? QuyTru, DonViNghi DonViToiThieu,
    decimal? GioiHanNgay, CachDemNgayNghi CachDemNgay, bool CanGiayTo, decimal? NguongCap2Ngay, int ThuTu, bool DangSuDung,
    bool DaSuDung, string RowVersion)
{
    public static LoaiNghiPhepDto Tu(LoaiNghiPhep x, bool daSuDung = false) => new(
        x.Id, x.Ma, x.Ten, x.Nhom, x.TraLuong, x.QuyTru, x.DonViToiThieu, x.GioiHanNgay, x.CachDemNgay, x.CanGiayTo,
        x.NguongCap2Ngay, x.ThuTu, x.DangSuDung, daSuDung, DongThoi.MaHoa(x.RowVersion));
}

/// <summary>Trường chung của tạo / cập nhật loại nghỉ. <c>Ma</c>, <c>Nhom</c> chỉ dùng khi tạo (bất biến).</summary>
public sealed record ThongTinLoaiNghiLenh(
    string Ten, TraLuongNghi TraLuong, LoaiQuyNghi? QuyTru, DonViNghi DonViToiThieu, decimal? GioiHanNgay,
    CachDemNgayNghi CachDemNgay, bool CanGiayTo, decimal? NguongCap2Ngay, int ThuTu);

/// <param name="DaChot">Ngày thuộc kỳ đơn từ đã chốt / khóa – không sửa / xóa.</param>
/// <param name="GoiYNgayNghiBu">Lễ theo luật rơi vào T7 / CN ⇒ ngày làm việc kế tiếp chưa là ngày lễ (W7008).</param>
public sealed record NgayLeDto(int Id, DateOnly Ngay, string Ten, LoaiNgayLe Loai, bool DaChot, DateOnly? GoiYNgayNghiBu,
    string RowVersion);

/// <summary>Kết quả ghi ngày lễ kèm cảnh báo không chặn (mã W7xxx).</summary>
public sealed record KetQuaNgayLeDto(NgayLeDto NgayLe, IReadOnlyList<string> CanhBao);

/// <summary>Định mức phép năm cơ bản theo chức danh (tab Định mức).</summary>
public sealed record DinhMucPhepDto(int ChucDanhId, string Ma, string Ten, int BoPhanId, string TenBoPhan,
    int SoNgayPhepNamCoBan, bool DangHoatDong);

/// <summary>Định mức riêng của NV (null = theo chức danh).</summary>
public sealed record DinhMucPhepNhanVienDto(int NhanVienId, string MaNhanVien, string HoTen, int SoNgayTheoChucDanh,
    int? SoNgayPhepNamRieng);

/// <summary>Một ô của lưới lịch nghỉ tuần.</summary>
/// <param name="DaKhaiBao">true = theo khai báo; false = theo quy ước mặc định.</param>
public sealed record NgayNghiTuanONgay(DateOnly Ngay, LoaiNgayLich Loai, bool DaKhaiBao, bool DaChot);

/// <summary>Một hàng NV Xoay ca của lưới lịch nghỉ tuần.</summary>
public sealed record NgayNghiTuanNhanVienDto(int NhanVienId, string MaNhanVien, string HoTen, int BoPhanId,
    IReadOnlyList<NgayNghiTuanONgay> Ngay);

public sealed record KhaiBaoNgayNghiTuanMuc(DateOnly Ngay, bool LaNgayNghi);
