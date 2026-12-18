using HotelHR.Application.Common;
using HotelHR.Application.Services.DanhMucChung;
using HotelHR.Application.Services.PhanQuyen;
using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HotelHR.Application.Services.HoSoNhanVien;

/// <summary>Người phụ thuộc giảm trừ gia cảnh (FR-NV-06, 02 §3.4). Ghi cần <c>NHAN_VIEN.SUA</c> phạm vi ≥ bộ phận.</summary>
public interface INguoiPhuThuocService
{
    Task<NguoiPhuThuocDto> ThemAsync(ThemNguoiPhuThuocLenh lenh, CancellationToken ct = default);
    Task<NguoiPhuThuocDto> CapNhatAsync(CapNhatNguoiPhuThuocLenh lenh, CancellationToken ct = default);

    /// <summary>Đặt <c>GiamTruDenNgay</c> – cách duy nhất "bỏ" NPT đã đăng ký thuế.</summary>
    Task<NguoiPhuThuocDto> KetThucGiamTruAsync(int id, DateOnly denNgay, string rowVersion, CancellationToken ct = default);

    /// <summary>Xóa mềm – chỉ khi chưa đăng ký với cơ quan thuế (<c>NGUOI_PHU_THUOC_DA_DANG_KY</c>).</summary>
    Task<int> XoaAsync(int id, CancellationToken ct = default);
}

public sealed class NguoiPhuThuocService(
    IAppDbContext db, IPhamViDuLieuService phamVi, IDanhMucService danhMuc, ICurrentUser user)
    : INguoiPhuThuocService
{
    public async Task<NguoiPhuThuocDto> ThemAsync(ThemNguoiPhuThuocLenh lenh, CancellationToken ct = default)
    {
        await phamVi.DamBaoDuocSuaHoSoAsync(lenh.NhanVienId, ct);
        var npt = new NguoiPhuThuoc { NhanVienId = lenh.NhanVienId, HoTen = string.Empty };
        await GanAsync(npt, lenh.HoTen, lenh.QuanHeId, lenh.NgaySinh, lenh.MaSoThue, lenh.SoCCCD,
            lenh.GiamTruTuNgay, lenh.GiamTruDenNgay, ct);
        db.NguoiPhuThuoc.Add(npt);
        await db.SaveChangesAsync(ct);
        return NguoiPhuThuocDto.Tu(npt);
    }

    public async Task<NguoiPhuThuocDto> CapNhatAsync(CapNhatNguoiPhuThuocLenh lenh, CancellationToken ct = default)
    {
        var npt = await TimAsync(lenh.Id, ct);
        // D4: CCCD/MST người phụ thuộc bị che với phạm vi hẹp hơn toàn KS ⇒ không cho sửa (tránh ghi đè bằng chuỗi che).
        if (!user.CoQuyen(DanhSachQuyen.NhanVienXem, PhamViDuLieu.ToanKhachSan))
            throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen,
                "Bạn không được sửa thông tin người phụ thuộc của nhân viên này.");
        db.KiemTra(npt, lenh.RowVersion);
        await GanAsync(npt, lenh.HoTen, lenh.QuanHeId, lenh.NgaySinh, lenh.MaSoThue, lenh.SoCCCD,
            lenh.GiamTruTuNgay, lenh.GiamTruDenNgay, ct);
        await db.LuuCoKiemTraAsync(ct);
        return NguoiPhuThuocDto.Tu(npt);
    }

    public async Task<NguoiPhuThuocDto> KetThucGiamTruAsync(
        int id, DateOnly denNgay, string rowVersion, CancellationToken ct = default)
    {
        var npt = await TimAsync(id, ct);
        db.KiemTra(npt, rowVersion);
        KiemTraKhoangNgay(npt.GiamTruTuNgay, denNgay);
        npt.GiamTruDenNgay = denNgay;
        await db.LuuCoKiemTraAsync(ct);
        return NguoiPhuThuocDto.Tu(npt);
    }

    public async Task<int> XoaAsync(int id, CancellationToken ct = default)
    {
        var npt = await TimAsync(id, ct);
        if (npt.TrangThaiDangKy is TrangThaiDangKyNPT.DaGuiDangKy or TrangThaiDangKyNPT.DaCoMST)
            throw new LoiNghiepVuException("NGUOI_PHU_THUOC_DA_DANG_KY",
                "Người phụ thuộc đã đăng ký thuế – chỉ có thể kết thúc giảm trừ.");
        db.NguoiPhuThuoc.Remove(npt); // interceptor đổi thành xóa mềm
        await db.SaveChangesAsync(ct);
        return id;
    }

    private async Task GanAsync(
        NguoiPhuThuoc npt, string hoTen, int quanHeId, DateOnly? ngaySinh, string? maSoThue, string? soCccd,
        DateOnly tuNgay, DateOnly? denNgay, CancellationToken ct)
    {
        await danhMuc.KiemTraThuocLoaiAsync(quanHeId, MaLoaiDanhMuc.QuanHeGiaDinh, npt.Id == 0 ? null : npt.QuanHeId, ct);
        if (denNgay is DateOnly den) KiemTraKhoangNgay(tuNgay, den);

        npt.HoTen = DinhDangNhanVien.HoTen(hoTen);
        npt.QuanHeId = quanHeId;
        npt.NgaySinh = ngaySinh;
        npt.MaSoThue = DinhDangNhanVien.MaSoThue(maSoThue);
        npt.SoCCCD = DinhDangNhanVien.Cccd(soCccd);
        npt.GiamTruTuNgay = tuNgay;
        npt.GiamTruDenNgay = denNgay;
    }

    private static void KiemTraKhoangNgay(DateOnly tu, DateOnly den)
    {
        if (den < tu)
            throw new LoiNghiepVuException("KHOANG_NGAY_KHONG_HOP_LE", "Ngày kết thúc phải sau ngày bắt đầu.");
    }

    /// <summary>Tìm NPT và kiểm quyền sửa hồ sơ chủ; ngoài phạm vi / không tồn tại ⇒ <c>KHONG_DU_QUYEN</c>.</summary>
    private async Task<NguoiPhuThuoc> TimAsync(int id, CancellationToken ct)
    {
        var npt = await db.NguoiPhuThuoc.FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new LoiNghiepVuException(PhamViDuLieuService.MaLoiKhongDuQuyen, "Bạn không có quyền với dữ liệu này.");
        await phamVi.DamBaoDuocSuaHoSoAsync(npt.NhanVienId, ct);
        return npt;
    }
}
