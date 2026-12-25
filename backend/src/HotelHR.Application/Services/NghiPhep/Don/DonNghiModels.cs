using HotelHR.Application.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.Don;

/// <summary>Thời gian đơn (ngày + buổi; nghỉ bù thêm số giờ).</summary>
public sealed record ThoiGianDon(DateOnly TuNgay, DateOnly DenNgay, BuoiNghi BuoiBatDau, BuoiNghi BuoiKetThuc, decimal? SoGio);

/// <summary>Xem trước (module-4/04 <c>tinhSoNgayNghi</c>): <paramref name="DonTuId"/> ⇒ xem trước đổi thời gian của đơn đó.</summary>
public sealed record TinhSoNgayNghiLenh(int? DonTuId, int? NhanVienId, int LoaiNghiPhepId, ThoiGianDon ThoiGian);

/// <summary>Tệp tải lên kèm đơn.</summary>
public sealed record TepTaiLen(string TenFile, long KichThuoc, string? KieuNoiDung, Stream NoiDung);

/// <summary>Gửi đơn nghỉ: <paramref name="NhanVienId"/> null / chính mình = tự gửi; khác = đơn hộ (DON.TAO toàn KS).</summary>
public sealed record GuiDonNghiLenh(int? NhanVienId, int LoaiNghiPhepId, ThoiGianDon ThoiGian, string? LyDo, TepTaiLen? GiayTo);

/// <summary>Phần phân bổ quỹ của đơn (module-4/04 <c>PhanBoQuy</c>).</summary>
public sealed record PhanBoQuyDto(LoaiQuyNghi Quy, int? NamPhep, int? NguonId, DateOnly? HanDung, decimal SoLuong);

/// <summary>Kết quả xem trước; <see cref="Loi"/> = lỗi sẽ gặp nếu gửi (FE hiện trước, khóa nút gửi).</summary>
public sealed record XemTruocDonNghiDto(
    IReadOnlyList<NgayTrongDonDto> Ngay, decimal TongNgay, decimal? TongGio, IReadOnlyList<PhanBoQuyDto> PhanBo,
    decimal? SoDuSauDon, bool CanDuyetCap2, IReadOnlyList<string> CanhBao, IReadOnlyList<LoiNghiepVuException> Loi);

/// <summary>Thao tác người xem được làm trên đơn – BE quyết định, BE vẫn kiểm lại khi gọi (05 §1).</summary>
public sealed record ThaoTacDonDto(
    bool Duyet, bool TuChoi, bool Huy, bool RutNgan, bool DoiThoiGian, bool XacNhanGio, bool DoiNghiBu, bool BoSungGiayTo)
{
    public static readonly ThaoTacDonDto Khong = new(false, false, false, false, false, false, false, false);
}

/// <summary>Trường chung của mọi loại đơn (GraphQL interface <c>DonTuChung</c>).</summary>
public interface IDonTuChung
{
    int Id { get; }
    LoaiDon LoaiDon { get; }
    int NhanVienId { get; }
    int? NguoiLapId { get; }
    TrangThaiDon TrangThai { get; }
    DateTime NgayGui { get; }
    string? LyDo { get; }
    bool CanDuyetCap2 { get; }
    ThaoTacDonDto ThaoTac { get; }
    byte[] RowVersionGoc { get; }
}

/// <summary>Đơn nghỉ (module-4/04 <c>DonNghiPhep</c>). Ngày, lịch sử, bút toán nạp theo lô ở tầng GraphQL.</summary>
public sealed record DonNghiPhepDto(
    int Id, int NhanVienId, int? NguoiLapId, TrangThaiDon TrangThai, DateTime NgayGui, string? LyDo, bool CanDuyetCap2,
    int LoaiNghiPhepId, DateOnly TuNgay, DateOnly DenNgay, BuoiNghi BuoiBatDau, BuoiNghi BuoiKetThuc,
    decimal SoNgay, decimal? SoGio, int? TaiLieuId, ThaoTacDonDto ThaoTac, byte[] RowVersionGoc) : IDonTuChung
{
    public LoaiDon LoaiDon => LoaiDon.NghiPhep;
}

/// <summary>Một bước lịch sử duyệt.</summary>
public sealed record LichSuDuyetDto(
    int Id, int DonTuId, HanhDongDuyet HanhDong, TrangThaiDon? TrangThaiTruoc, TrangThaiDon TrangThaiSau,
    int NguoiThucHienId, DateTime ThoiDiem, string? GhiChu);

/// <summary>Kết quả gửi / đổi thời gian: đơn + cảnh báo (W7002, W7005, W7009).</summary>
public sealed record KetQuaDonNghiDto(DonNghiPhepDto Don, IReadOnlyList<string> CanhBao);

/// <summary>Kết quả từng đơn của duyệt hàng loạt.</summary>
public sealed record KetQuaDuyetDonDto(int Id, bool ThanhCong, LoiNghiepVuException? Loi);

/// <summary>Một đơn trong lô duyệt.</summary>
public sealed record DonCanDuyet(int Id, string RowVersion);

/// <summary>Bộ lọc danh sách đơn nghỉ (module-4/04 <c>danhSachDonNghi</c>).</summary>
public sealed record BoLocDonNghi(
    int? BoPhanId, int? NhanVienId, int? LoaiNghiPhepId, IReadOnlyList<TrangThaiDon>? TrangThai,
    DateOnly? TuNgay, DateOnly? DenNgay, string? TimKiem);
