namespace HotelHR.Application.Services.TaiKhoan;

/// <summary>Quản lý tài khoản (FR-TK-01…05, BR-17/18). Cài đặt ở Infrastructure (cần UserManager).</summary>
public interface ITaiKhoanService
{
    /// <summary>Truy vấn chưa phân trang, đã sắp theo tên đăng nhập.</summary>
    IQueryable<TaiKhoanDto> DanhSach(TieuChiTaiKhoan tieuChi);

    Task<TaiKhoanDto> ChiTietAsync(int id, CancellationToken ct = default);

    /// <summary>Vai trò theo lô tài khoản (DataLoader), sắp theo <c>VaiTro.ThuTu</c>.</summary>
    Task<ILookup<int, VaiTroTomTatDto>> VaiTroTheoTaiKhoanAsync(IReadOnlyCollection<int> dsId, CancellationToken ct = default);

    /// <exception cref="Common.LoiNghiepVuException">TEN_DANG_NHAP_DA_TON_TAI, NHAN_VIEN_DA_CO_TAI_KHOAN, NHAN_VIEN_DA_NGHI_VIEC.</exception>
    Task<KetQuaMatKhauTamDto> TaoAsync(TaoTaiKhoanLenh lenh, CancellationToken ct = default);

    Task<TaiKhoanDto> CapNhatAsync(CapNhatTaiKhoanLenh lenh, CancellationToken ct = default);

    /// <summary>Vô hiệu tài khoản, thu hồi mọi phiên (FR-TK-03).</summary>
    Task<TaiKhoanDto> KhoaAsync(int id, CancellationToken ct = default);

    /// <summary>Kích hoạt lại + xóa khóa tạm do đăng nhập sai.</summary>
    Task<TaiKhoanDto> MoKhoaAsync(int id, CancellationToken ct = default);

    /// <summary>Mật khẩu tạm mới, bật bắt buộc đổi, thu hồi phiên (FR-TK-04).</summary>
    Task<KetQuaMatKhauTamDto> DatLaiMatKhauAsync(int id, CancellationToken ct = default);

    /// <summary>Thay toàn bộ vai trò của tài khoản (FR-TK-05).</summary>
    Task<TaiKhoanDto> GanVaiTroAsync(int id, IReadOnlyList<int> vaiTroIds, CancellationToken ct = default);

    /// <summary>Nhật ký đăng nhập, mới nhất trước (FR-TK-08).</summary>
    IQueryable<NhatKyDangNhapDto> NhatKyDangNhap(TieuChiNhatKy tieuChi);
}

/// <summary>Vai trò & ma trận quyền (FR-TK-06/07, BR-18).</summary>
public interface IVaiTroService
{
    Task<IReadOnlyList<VaiTroChiTietDto>> DanhSachAsync(CancellationToken ct = default);
    Task<IReadOnlyList<QuyenDto>> DanhSachQuyenAsync(CancellationToken ct = default);
    Task<IReadOnlyList<QuyenCuaVaiTroDto>> MaTranAsync(int vaiTroId, CancellationToken ct = default);
    Task<VaiTroChiTietDto> TaoAsync(TaoVaiTroLenh lenh, CancellationToken ct = default);
    Task<VaiTroChiTietDto> CapNhatAsync(CapNhatVaiTroLenh lenh, CancellationToken ct = default);

    /// <exception cref="Common.LoiNghiepVuException">VAI_TRO_HE_THONG_KHONG_XOA_DUOC, VAI_TRO_DANG_DUOC_GAN.</exception>
    Task<int> XoaAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Lưu theo lô: <paramref name="quyen"/> là danh sách ĐẦY ĐỦ sau khi sửa; service tính diff, một audit.
    /// Hiệu lực ở lần làm mới token kế tiếp.
    /// </summary>
    /// <exception cref="Common.LoiNghiepVuException">PHAM_VI_KHONG_HOP_LE, KHONG_THE_GO_QUYEN_QUAN_TRI.</exception>
    Task<IReadOnlyList<QuyenCuaVaiTroDto>> CapNhatQuyenAsync(
        int vaiTroId, IReadOnlyList<QuyenVaiTroLenh> quyen, CancellationToken ct = default);
}

/// <summary>
/// Kiểm phiên của access token (NK-03): tài khoản còn hoạt động và dấu bảo mật khớp. Cache ngắn; khóa / đặt lại
/// mật khẩu gọi <see cref="XoaCache"/> để hiệu lực ngay trên instance hiện tại.
/// </summary>
public interface IKiemTraPhienService
{
    Task<bool> HopLeAsync(int nguoiDungId, string? dauBaoMat, CancellationToken ct = default);
    void XoaCache(int nguoiDungId);
}
