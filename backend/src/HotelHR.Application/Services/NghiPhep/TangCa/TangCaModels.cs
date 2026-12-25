using HotelHR.Application.Common;
using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.TangCa;

/// <summary>Khoảng OT nhập theo ngày + giờ địa phương; giờ kết thúc ≤ giờ bắt đầu ⇒ sang ngày hôm sau.</summary>
public sealed record KhoangOT(DateOnly NgayOT, TimeOnly GioBatDau, TimeOnly GioKetThuc)
{
    public DateTime Tu => NgayOT.ToDateTime(GioBatDau);
    public DateTime Den => GioKetThuc > GioBatDau ? NgayOT.ToDateTime(GioKetThuc) : NgayOT.AddDays(1).ToDateTime(GioKetThuc);
}

/// <summary>Lập phiếu (module-4/04 <c>taoPhieuOT</c>) – một phiếu cho mỗi NV.</summary>
public sealed record TaoPhieuOTLenh(
    IReadOnlyList<int> NhanVienIds, KhoangOT Khoang, HinhThucBuOT HinhThucBu, bool LaLamLeTrongCa, string? LyDo);

/// <summary>Một đoạn OT trả ra API – thời điểm UTC.</summary>
public sealed record PhanDoanOTDto(DateTime TuLuc, DateTime DenLuc, DateOnly NgayLich, LoaiOT LoaiNgay, bool LaDem,
    decimal SoGio, decimal HeSo);

/// <summary>Xem trước theo NV; <see cref="Loi"/> = lỗi sẽ gặp khi lập (FE tô đỏ NV, khóa nút).</summary>
public sealed record XemTruocPhieuOTDto(int NhanVienId, IReadOnlyList<PhanDoanOTDto> PhanDoan, TranOTDto Tran,
    bool CanDuyetCap2, IReadOnlyList<string> CanhBao, IReadOnlyList<LoiNghiepVuException> Loi);

/// <summary>Phiếu OT (module-4/04 <c>PhieuOT</c>). Phân đoạn, lịch sử nạp theo lô ở tầng GraphQL.</summary>
public sealed record PhieuOTDto(
    int Id, int NhanVienId, int? NguoiLapId, TrangThaiDon TrangThai, DateTime NgayGui, string? LyDo, bool CanDuyetCap2,
    DateOnly NgayOT, DateTime ThoiDiemBatDau, DateTime ThoiDiemKetThuc, DateTime? ThoiDiemBatDauThucTe,
    DateTime? ThoiDiemKetThucThucTe, decimal SoGio, decimal SoGioDem, decimal? GioCongNhan, bool DaXacNhanGio,
    LoaiOT LoaiOT, HinhThucBuOT HinhThucBu, bool LaLamLeTrongCa, ThaoTacDonDto ThaoTac, byte[] RowVersionGoc) : IDonTuChung
{
    public LoaiDon LoaiDon => LoaiDon.DangKyOT;
}

/// <summary>Kết quả thao tác một phiếu + cảnh báo (W7001, W7003).</summary>
public sealed record KetQuaPhieuOTDto(PhieuOTDto Phieu, IReadOnlyList<string> CanhBao);

/// <summary>Kết quả lập phiếu cho nhiều NV.</summary>
public sealed record KetQuaTaoPhieuOTDto(IReadOnlyList<PhieuOTDto> Phieu, IReadOnlyList<string> CanhBao);

/// <summary>Bộ lọc <c>danhSachPhieuOT</c>.</summary>
public sealed record BoLocPhieuOT(int? BoPhanId, int? NhanVienId, IReadOnlyList<TrangThaiDon>? TrangThai, bool? DaXacNhanGio,
    DateOnly? TuNgay, DateOnly? DenNgay, string? TimKiem);

/// <summary>Một dòng báo cáo giờ OT (module-4/04 <c>tongHopGioOT</c>) – chỉ phiếu đã duyệt.</summary>
public sealed record DongTongHopGioOTDto(
    int NhanVienId, decimal GioNgayThuong, decimal GioNghiTuan, decimal GioLe, decimal GioDem, decimal TongGio,
    decimal GioQuyDoi, decimal Tran, decimal TyLeTran, int SoPhieu);
