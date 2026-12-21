using HotChocolate.Authorization;
using HotelHR.Application.Services.TuyenDung;
using HotelHR.Domain.Common;
using HotelHR.Domain.Enums;

namespace HotelHR.Api.GraphQL.Mutations;

/// <summary>Hồ sơ ứng viên, tệp, phỏng vấn (02 §8.2). Quy tắc & máy trạng thái ở service.</summary>
[MutationType]
public static class HoSoTuyenDungMutations
{
    /// <summary>Chỉ vào phiếu đang tuyển; bắt buộc đồng ý xử lý dữ liệu (BR-21); CCCD của NV đang làm bị chặn (BR-22).</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HoSoTuyenDungDto> TaoHoSoTuyenDungAsync(
        int phieuNhuCauTuyenDungId, int nguonUngTuyenId, int? nguoiGioiThieuId, DateOnly ngayNop, decimal? luongMongMuon,
        DateOnly? ngayCoTheDiLam, bool dongYXuLyDuLieu, string hoTen, GioiTinh? gioiTinh, DateOnly ngaySinh,
        int? noiSinhTinhThanhId, string? noiSinhChiTiet, int? queQuanTinhThanhId, string? queQuanChiTiet, int? quocTichId,
        string soDienThoai, string? email, string? diaChiLienHe, int? trinhDoHocVanId, string? chuyenNganh,
        string? kinhNghiem, string? ngoaiNgu, string? soCCCD, IReadOnlyList<ChungChiUngVienLenh>? chungChi,
        IHoSoTuyenDungService s, CancellationToken ct)
        => s.TaoAsync(new TaoHoSoTuyenDungLenh(phieuNhuCauTuyenDungId, new ThongTinUngVienLenh(nguonUngTuyenId,
            nguoiGioiThieuId, ngayNop, luongMongMuon, ngayCoTheDiLam, dongYXuLyDuLieu, hoTen, gioiTinh, ngaySinh,
            noiSinhTinhThanhId, noiSinhChiTiet, queQuanTinhThanhId, queQuanChiTiet, quocTichId, soDienThoai, email,
            diaChiLienHe, trinhDoHocVanId, chuyenNganh, kinhNghiem, ngoaiNgu, soCCCD, chungChi)), ct);

    /// <summary>chungChi null ⇒ giữ nguyên; danh sách ⇒ thay cả tập. Hồ sơ đã tiếp nhận ⇒ HO_SO_DA_KHOA (BR-27).</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HoSoTuyenDungDto> CapNhatHoSoTuyenDungAsync(
        int id, string rowVersion, int nguonUngTuyenId, int? nguoiGioiThieuId, DateOnly ngayNop, decimal? luongMongMuon,
        DateOnly? ngayCoTheDiLam, bool dongYXuLyDuLieu, string hoTen, GioiTinh? gioiTinh, DateOnly ngaySinh,
        int? noiSinhTinhThanhId, string? noiSinhChiTiet, int? queQuanTinhThanhId, string? queQuanChiTiet, int? quocTichId,
        string soDienThoai, string? email, string? diaChiLienHe, int? trinhDoHocVanId, string? chuyenNganh,
        string? kinhNghiem, string? ngoaiNgu, string? soCCCD, IReadOnlyList<ChungChiUngVienLenh>? chungChi,
        IHoSoTuyenDungService s, CancellationToken ct)
        => s.CapNhatAsync(new CapNhatHoSoTuyenDungLenh(id, rowVersion, new ThongTinUngVienLenh(nguonUngTuyenId,
            nguoiGioiThieuId, ngayNop, luongMongMuon, ngayCoTheDiLam, dongYXuLyDuLieu, hoTen, gioiTinh, ngaySinh,
            noiSinhTinhThanhId, noiSinhChiTiet, queQuanTinhThanhId, queQuanChiTiet, quocTichId, soDienThoai, email,
            diaChiLienHe, trinhDoHocVanId, chuyenNganh, kinhNghiem, ngoaiNgu, soCCCD, chungChi)), ct);

    /// <summary>Kéo thẻ kanban; KHONG_TUYEN bắt buộc lyDoKhongTuyenId.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HoSoTuyenDungDto> ChuyenTrangThaiHoSoTuyenDungAsync(
        int id, TrangThaiHoSoTuyenDung trangThaiMoi, int? lyDoKhongTuyenId, string? ghiChu, string rowVersion,
        IHoSoTuyenDungService s, CancellationToken ct)
        => s.ChuyenTrangThaiAsync(new ChuyenTrangThaiHoSoTuyenDungLenh(id, trangThaiMoi, lyDoKhongTuyenId, ghiChu, rowVersion), ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HoSoTuyenDungDto> SaoChepHoSoTuyenDungAsync(
        int id, int phieuNhuCauDichId, IHoSoTuyenDungService s, CancellationToken ct)
        => s.SaoChepAsync(new SaoChepHoSoTuyenDungLenh(id, phieuNhuCauDichId), ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static async Task<HoSoTuyenDungTepDto> TaiLenTepHoSoTuyenDungAsync(
        int hoSoTuyenDungId, LoaiTaiLieu loai, IFile tep, ITepHoSoTuyenDungService s, CancellationToken ct)
    {
        await using var noiDung = tep.OpenReadStream();
        return await s.TaiLenAsync(hoSoTuyenDungId, loai, tep.Name, tep.Length ?? noiDung.Length, tep.ContentType, noiDung, ct);
    }

    /// <summary>Xóa mềm – trả Id.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<int> XoaTepHoSoTuyenDungAsync(int id, ITepHoSoTuyenDungService s, CancellationToken ct)
        => s.XoaAsync(id, ct);

    /// <summary>thoiGian UTC. Hồ sơ mới / sàng lọc tự chuyển sang phỏng vấn.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhongVanDto> DatLichPhongVanAsync(
        int hoSoTuyenDungId, int vong, DateTime thoiGian, HinhThucPhongVan hinhThuc, string? diaDiem, int nguoiPhongVanId,
        IPhongVanService s, CancellationToken ct)
        => s.DatLichAsync(new DatLichPhongVanLenh(hoSoTuyenDungId, vong, thoiGian, hinhThuc, diaDiem, nguoiPhongVanId), ct);

    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhongVanDto> HuyLichPhongVanAsync(int id, string? lyDo, IPhongVanService s, CancellationToken ct)
        => s.HuyLichAsync(id, lyDo, ct);

    /// <summary>Chỉ người phỏng vấn được phân công (KHONG_PHAI_NGUOI_PHONG_VAN).</summary>
    [Authorize]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<PhongVanDto> GhiKetQuaPhongVanAsync(
        int phongVanId, KetQuaPhongVan ketQua, IReadOnlyList<DiemTieuChiLenh> danhGia, string? nhanXet,
        IPhongVanService s, CancellationToken ct)
        => s.GhiKetQuaAsync(new GhiKetQuaPhongVanLenh(phongVanId, ketQua, danhGia, nhanXet), ct);

    /// <summary>Bổ sung thông tin nhận việc (sau khi ứng viên đồng ý đề nghị) – dùng cho tiếp nhận.</summary>
    [Authorize(Policy = DanhSachQuyen.TuyenDungQuanLy)]
    [Error<LoiNghiepVu>]
    [UseMutationConvention(PayloadFieldName = "ketQua")]
    public static Task<HoSoTuyenDungDto> CapNhatThongTinNhanViecAsync(
        int id, string rowVersion, string? soCCCD, DateOnly? ngayCapCCCD, string? noiCapCCCD, int? danTocId,
        int? tonGiaoId, TinhTrangHonNhan? tinhTrangHonNhan, string? diaChiThuongTru, string? diaChiTamTru,
        string? maSoThue, string? maSoBHXH, int? nganHangId, string? chiNhanhNganHang, string? soTaiKhoan,
        string? chuTaiKhoan, string? lienHeKhanCapTen, string? lienHeKhanCapSdt, IHoSoTuyenDungService s,
        CancellationToken ct)
        => s.CapNhatThongTinNhanViecAsync(new CapNhatThongTinNhanViecLenh(id, rowVersion, new ThongTinNhanViecLenh(
            soCCCD, ngayCapCCCD, noiCapCCCD, danTocId, tonGiaoId, tinhTrangHonNhan, diaChiThuongTru, diaChiTamTru,
            maSoThue, maSoBHXH, nganHangId, chiNhanhNganHang, soTaiKhoan, chuTaiKhoan, lienHeKhanCapTen,
            lienHeKhanCapSdt)), ct);
}
