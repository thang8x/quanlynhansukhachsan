using HotelHR.Application.Services.NghiPhep.Don;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.NghiPhep.TangCa;

/// <summary>Ánh xạ phiếu OT và quyền thao tác (module-4/02 §5.1, §5.4).</summary>
public static class PhieuOTAnhXa
{
    /// <param name="denNgay">Ngày lịch cuối của khoảng (giờ địa phương) – kỳ chốt xét cả hai ngày khi qua đêm.</param>
    public static DonThongTin ThongTin(PhieuOT p, DateOnly denNgay) =>
        new(p.Id, p.NhanVienId, p.NguoiLapId, p.TrangThai, p.NgayOT, denNgay < p.NgayOT ? p.NgayOT : denNgay, 0);

    public static PhieuOTDto SangDto(PhieuOT p, ThaoTacDonDto thaoTac) => new(
        p.Id, p.NhanVienId, p.NguoiLapId, p.TrangThai, p.NgayGui, p.LyDo, p.CanDuyetCap2, p.NgayOT, Utc(p.ThoiDiemBatDau),
        Utc(p.ThoiDiemKetThuc), UtcHoacNull(p.ThoiDiemBatDauThucTe), UtcHoacNull(p.ThoiDiemKetThucThucTe), p.SoGio, p.SoGioDem, p.GioCongNhan,
        p.DaXacNhanGio, p.LoaiOT, p.HinhThucBu, p.LaLamLeTrongCa, thaoTac, p.RowVersion);

    private static DateTime Utc(DateTime d) => DateTime.SpecifyKind(d, DateTimeKind.Utc);
    private static DateTime? UtcHoacNull(DateTime? d) => d is DateTime x ? Utc(x) : null;

    /// <summary>
    /// Duyệt / từ chối: như đơn nghỉ. Hủy: chờ duyệt ⇒ người gửi / người lập; đã duyệt chưa xác nhận ⇒ thêm TBP;
    /// đã xác nhận ⇒ chỉ HR (duyệt toàn KS). Xác nhận giờ: TBP / HR, ngày OT đã tới, không tự xác nhận.
    /// Đổi nghỉ bù (4E, FR-NB-01): phiếu trả tiền chưa xác nhận, còn hiệu lực, NV của phiếu hoặc người duyệt NV.
    /// </summary>
    public static ThaoTacDonDto Tinh(BoiCanhQuyenDon bc, DonThongTin tt, bool daXacNhanGio, bool laTraTien = false)
    {
        var cho = tt.TrangThai is TrangThaiDon.ChoDuyet or TrangThaiDon.ChoGMDuyet;
        var cuaToi = bc.LaNguoiGui(tt) || bc.LaNguoiLap(tt);
        var kyMo = bc.KyMo(tt);
        var duyet = cho && bc.CoQuyenCapHienTai(tt) && !bc.TuDuyet(tt);
        var daDuyet = tt.TrangThai == TrangThaiDon.DaDuyet;
        var huy = kyMo && (cho ? cuaToi
            : daDuyet && (daXacNhanGio ? bc.DuyetToanKs && !bc.LaNguoiGui(tt) : cuaToi || bc.CoQuyenDuyetNv(tt)));
        var xacNhan = daDuyet && !daXacNhanGio && kyMo && bc.CoQuyenDuyetNv(tt) && !bc.LaNguoiGui(tt)
            && tt.TuNgay <= bc.HomNay;
        var doiNghiBu = laTraTien && (cho || daDuyet) && !daXacNhanGio && kyMo && (bc.LaNguoiGui(tt) || bc.CoQuyenDuyetNv(tt));
        return new ThaoTacDonDto(duyet, duyet, huy, false, false, xacNhan, doiNghiBu, false);
    }
}
