using HotelHR.Domain.Enums;
using P = HotelHR.Domain.Enums.TrangThaiPhieuNhuCau;
using H = HotelHR.Domain.Enums.TrangThaiHoSoTuyenDung;
using D = HotelHR.Domain.Enums.TrangThaiDeNghi;
using A = HotelHR.Domain.Enums.HanhDongTuyenDung;

namespace HotelHR.Domain.Common;

/// <summary>
/// Phiếu nhu cầu tuyển dụng (module-2/02 §8.1). Hai nhánh gửi tách thành hai hành động để bảng chuyển tất định:
/// <see cref="HanhDongTuyenDung.Gui"/> (TBP lập → chờ thẩm định), <see cref="HanhDongTuyenDung.GuiDuyet"/> (người có quyền
/// thẩm định lập → bỏ qua thẩm định). Điều kiện phụ (hủy khi chưa ai được tiếp nhận, tự hoàn thành khi đủ số) kiểm ở service.
/// </summary>
public static class MayTrangThaiPhieuNhuCau
{
    public static readonly MayTrangThai<P, A> May = new(
    [
        (P.Nhap, A.CapNhat, P.Nhap),
        (P.Nhap, A.Gui, P.ChoThamDinh),
        (P.Nhap, A.GuiDuyet, P.ChoDuyet),
        (P.Nhap, A.Huy, P.DaHuy),
        (P.ChoThamDinh, A.ThamDinhDat, P.ChoDuyet),
        (P.ChoThamDinh, A.TraLai, P.Nhap),
        (P.ChoThamDinh, A.TuChoi, P.TuChoi),
        (P.ChoThamDinh, A.Huy, P.DaHuy),
        (P.ChoDuyet, A.Duyet, P.DangTuyen),
        (P.ChoDuyet, A.TraLai, P.Nhap),
        (P.ChoDuyet, A.TuChoi, P.TuChoi),
        (P.DangTuyen, A.TamDung, P.TamDung),
        (P.DangTuyen, A.Dong, P.HoanThanh),
        (P.DangTuyen, A.Huy, P.DaHuy),
        (P.TamDung, A.MoLai, P.DangTuyen),
        (P.TamDung, A.Dong, P.HoanThanh),
    ]);
}

/// <summary>
/// Hồ sơ tuyển dụng (module-2/02 §8.2). <see cref="ChuyenTay"/>: HR kéo thẻ kanban (hành động = trạng thái đích);
/// <see cref="NghiepVu"/>: chuyển phát sinh từ nghiệp vụ khác (đặt lịch PV, tạo đề nghị, phản hồi, tiếp nhận).
/// </summary>
public static class MayTrangThaiHoSoTuyenDung
{
    public static readonly MayTrangThai<H, H> ChuyenTay = new(
    [
        (H.Moi, H.SangLoc, H.SangLoc),
        (H.SangLoc, H.PhongVan, H.PhongVan),
        (H.DeNghi, H.PhongVan, H.PhongVan), // đề nghị bị hủy, phỏng vấn thêm – service kiểm không còn đề nghị mở
        (H.Moi, H.KhongTuyen, H.KhongTuyen),
        (H.SangLoc, H.KhongTuyen, H.KhongTuyen),
        (H.PhongVan, H.KhongTuyen, H.KhongTuyen),
        (H.DeNghi, H.KhongTuyen, H.KhongTuyen),
        (H.NhanViec, H.KhongTuyen, H.KhongTuyen), // không đến nhận việc
    ]);

    public static readonly MayTrangThai<H, A> NghiepVu = new(
    [
        (H.Moi, A.DatLichPhongVan, H.PhongVan),
        (H.SangLoc, A.DatLichPhongVan, H.PhongVan),
        (H.PhongVan, A.DatLichPhongVan, H.PhongVan),
        (H.PhongVan, A.TaoDeNghi, H.DeNghi),
        (H.DeNghi, A.TaoDeNghi, H.DeNghi),       // đề nghị lần sau khi lần trước đã hủy
        (H.DeNghi, A.GhiNhanPhanHoi, H.NhanViec), // ứng viên đồng ý
        (H.DeNghi, A.TuChoi, H.KhongTuyen),       // ứng viên từ chối đề nghị
        (H.NhanViec, A.TiepNhan, H.DaTiepNhan),
        (H.DaTiepNhan, A.HuyTiepNhan, H.NhanViec),
        (H.KhongTuyen, A.AnDanh, H.KhongTuyen),
    ]);

    /// <summary>BR-27: hồ sơ đã tiếp nhận khóa sửa (dữ liệu nhân sự sửa trên hồ sơ NV).</summary>
    public static bool DuocSua(H trangThai, bool daAnDanh) => trangThai != H.DaTiepNhan && !daAnDanh;
}

/// <summary>
/// Đề nghị tuyển dụng (module-2/02 §8.3). Gửi: <see cref="HanhDongTuyenDung.Gui"/> khi không cần duyệt,
/// <see cref="HanhDongTuyenDung.GuiDuyet"/> khi <c>CanDuyet</c> (BR-23). Phản hồi: đồng ý = GhiNhanPhanHoi, từ chối = TuChoi.
/// </summary>
public static class MayTrangThaiDeNghi
{
    public static readonly MayTrangThai<D, A> May = new(
    [
        (D.Nhap, A.CapNhat, D.Nhap),
        (D.Nhap, A.Gui, D.DaGui),
        (D.Nhap, A.GuiDuyet, D.ChoDuyet),
        (D.Nhap, A.Huy, D.DaHuy),
        (D.ChoDuyet, A.Duyet, D.DaGui),
        (D.ChoDuyet, A.TraLai, D.Nhap),
        (D.ChoDuyet, A.Huy, D.DaHuy),
        (D.DaGui, A.GhiNhanPhanHoi, D.DongY),
        (D.DaGui, A.TuChoi, D.TuChoi),
        (D.DaGui, A.Huy, D.DaHuy),
    ]);

    /// <summary>Đề nghị chưa kết thúc – mỗi hồ sơ tối đa một (UX_DeNghiTuyenDung_MotDeNghiDangMo).</summary>
    public static bool DangMo(D trangThai) => trangThai is D.Nhap or D.ChoDuyet or D.DaGui;
}
