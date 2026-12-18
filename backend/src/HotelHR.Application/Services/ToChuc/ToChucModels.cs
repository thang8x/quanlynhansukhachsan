using HotelHR.Application.Common;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;

namespace HotelHR.Application.Services.ToChuc;

// Hậu tố "Dto" được bỏ khi đặt tên type GraphQL (BoPhanDto → BoPhan) – xem module-2/04 §4.

/// <param name="TruongBoPhanId">Nội bộ – GraphQL lộ ra <c>truongBoPhan: NhanVienTomTat</c>.</param>
/// <param name="SoNhanVienDangLam">NV trực thuộc chính bộ phận (không gồm con), trạng thái khác Đã nghỉ việc; FE cộng dồn theo cây.</param>
public sealed record BoPhanDto(
    int Id, string Ma, string Ten, int? BoPhanChaId, int? TruongBoPhanId, bool VanHanh24x7,
    NhomLaoDong NhomLaoDongMacDinh, bool HuongServiceCharge, bool DangHoatDong, int SoNhanVienDangLam, string RowVersion)
{
    public static BoPhanDto Tu(BoPhan x, int soNhanVienDangLam) => new(
        x.Id, x.Ma, x.Ten, x.BoPhanChaId, x.TruongBoPhanId, x.VanHanh24x7, x.NhomLaoDongMacDinh, x.HuongServiceCharge,
        x.DangHoatDong, soNhanVienDangLam, DongThoi.MaHoa(x.RowVersion));
}

public sealed record ChucDanhDto(
    int Id, string Ma, string Ten, int BoPhanId, TrinhDoYeuCau TrinhDoYeuCau, int SoNgayThuViecToiDa, bool DangHoatDong,
    string RowVersion)
{
    public static ChucDanhDto Tu(ChucDanh x) => new(
        x.Id, x.Ma, x.Ten, x.BoPhanId, x.TrinhDoYeuCau, ThoiHanThuViec.SoNgayToiDa(x.TrinhDoYeuCau), x.DangHoatDong,
        DongThoi.MaHoa(x.RowVersion));
}

/// <param name="DaCauHinhKhung">Khung khác 0–0 (BR-07). Người không được xem lương nhận 0 / false (D4).</param>
public sealed record CapBacDto(
    int Id, string Ma, string Ten, int Bac, decimal LuongToiThieu, decimal LuongToiDa, decimal HeSoDiemSVC,
    bool DaCauHinhKhung, string RowVersion);

/// <param name="MucPhuCapMacDinh">Che như khung lương (D4).</param>
public sealed record ChucVuDto(
    int Id, string Ma, string Ten, int CapQuanLy, decimal? MucPhuCapMacDinh, bool DangHoatDong, string RowVersion);

public sealed record TaoChucVuLenh(string Ma, string Ten, int CapQuanLy, decimal? MucPhuCapMacDinh);

public sealed record CapNhatChucVuLenh(
    int Id, string Ma, string Ten, int CapQuanLy, decimal? MucPhuCapMacDinh, string RowVersion);

public sealed record TaoBoPhanLenh(
    string Ma, string Ten, int? BoPhanChaId, bool VanHanh24x7, NhomLaoDong NhomLaoDongMacDinh, bool HuongServiceCharge);

public sealed record CapNhatBoPhanLenh(
    int Id, string Ma, string Ten, int? BoPhanChaId, bool VanHanh24x7, NhomLaoDong NhomLaoDongMacDinh,
    bool HuongServiceCharge, string RowVersion);

public sealed record TaoChucDanhLenh(string Ma, string Ten, int BoPhanId, TrinhDoYeuCau TrinhDoYeuCau);

public sealed record CapNhatChucDanhLenh(
    int Id, string Ma, string Ten, int BoPhanId, TrinhDoYeuCau TrinhDoYeuCau, string RowVersion);

public sealed record TaoCapBacLenh(
    string Ma, string Ten, int Bac, decimal LuongToiThieu, decimal LuongToiDa, decimal HeSoDiemSVC);

public sealed record CapNhatCapBacLenh(
    int Id, string Ma, string Ten, int Bac, decimal LuongToiThieu, decimal LuongToiDa, decimal HeSoDiemSVC,
    string RowVersion);
