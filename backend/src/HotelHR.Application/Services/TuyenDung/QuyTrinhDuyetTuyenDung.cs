using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;
using A = HotelHR.Domain.Enums.HanhDongTuyenDung;
using P = HotelHR.Domain.Enums.TrangThaiPhieuNhuCau;

namespace HotelHR.Application.Services.TuyenDung;

/// <summary>
/// Ai được làm gì trên phiếu nhu cầu – cô lập luồng duyệt (PRD §11.2 #9, tạm áp dụng: mọi phiếu cần GM duyệt;
/// phiếu do người có quyền thẩm định lập thì bỏ qua thẩm định). Nếu HR chốt "phiếu thay thế chỉ cần HR duyệt",
/// chỉ sửa lớp này.
/// </summary>
public interface IQuyTrinhDuyetTuyenDung
{
    /// <summary><see cref="A.Gui"/> hoặc <see cref="A.GuiDuyet"/> (bỏ qua thẩm định).</summary>
    A HanhDongGui(LyDoTuyenDung lyDo);

    /// <param name="trongPhamViDeXuat">Bộ phận của phiếu nằm trong phạm vi <c>TUYEN_DUNG.DE_XUAT</c> của người dùng.</param>
    bool DuocThucHien(P trangThai, A hanhDong, bool trongPhamViDeXuat, int soDaTiepNhan);
}

public sealed class QuyTrinhDuyetTuyenDung(ICurrentUser user) : IQuyTrinhDuyetTuyenDung
{
    private bool QuanLy => user.CoQuyen(DanhSachQuyen.TuyenDungQuanLy);
    private bool Duyet => user.CoQuyen(DanhSachQuyen.TuyenDungDuyet);

    public A HanhDongGui(LyDoTuyenDung lyDo) => QuanLy ? A.GuiDuyet : A.Gui;

    public bool DuocThucHien(P trangThai, A hanhDong, bool trongPhamViDeXuat, int soDaTiepNhan) => (trangThai, hanhDong) switch
    {
        (P.Nhap, A.CapNhat or A.Gui or A.GuiDuyet or A.Huy) => trongPhamViDeXuat,
        (P.ChoThamDinh, A.Huy) => trongPhamViDeXuat,
        (P.ChoThamDinh, A.ThamDinhDat or A.TraLai or A.TuChoi) => QuanLy,
        (P.ChoDuyet, A.Duyet or A.TraLai or A.TuChoi) => Duyet,
        (P.DangTuyen, A.Huy) => QuanLy && soDaTiepNhan == 0,
        (P.DangTuyen or P.TamDung, A.TamDung or A.MoLai or A.Dong) => QuanLy,
        _ => false,
    };
}
