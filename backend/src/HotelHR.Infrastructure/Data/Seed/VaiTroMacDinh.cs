using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;
using HotelHR.Domain.Enums;
using HotelHR.Infrastructure.Identity;

namespace HotelHR.Infrastructure.Data.Seed;

/// <summary>Seed 6 vai trò hệ thống (Id cố định) và ma trận quyền mặc định khớp PRD §2.</summary>
internal static class VaiTroMacDinh
{
    public static readonly DateTime NgaySeed = new(2026, 12, 17, 0, 0, 0, DateTimeKind.Utc);

    public static IEnumerable<VaiTro> VaiTro() =>
    [
        Tao(1, VaiTroHeThong.Admin, "Quản trị hệ thống", "Quản trị người dùng, vai trò, cấu hình", NhomGiaoDien.QuanTri),
        Tao(2, VaiTroHeThong.HR, "Nhân sự", "Hồ sơ, hợp đồng, phép, chốt công toàn khách sạn", NhomGiaoDien.QuanTri),
        Tao(3, VaiTroHeThong.TruongBoPhan, "Trưởng bộ phận", "Xếp ca, duyệt đơn, xác nhận công trong bộ phận", NhomGiaoDien.QuanLy),
        Tao(4, VaiTroHeThong.KeToan, "Kế toán lương", "Tính, kiểm tra, khóa bảng lương", NhomGiaoDien.QuanLy),
        Tao(5, VaiTroHeThong.GM, "Tổng quản lý", "Báo cáo, phê duyệt cấp cao", NhomGiaoDien.QuanLy),
        Tao(6, VaiTroHeThong.NhanVien, "Nhân viên", "Self-service: lịch, công, phép, phiếu lương", NhomGiaoDien.NhanVien),
    ];

    private static VaiTro Tao(int id, string ma, string ten, string moTa, NhomGiaoDien nhom) => new()
    {
        Id = id, Name = ma, NormalizedName = ma.ToUpperInvariant(), ConcurrencyStamp = $"00000000-0000-0000-0000-00000000000{id}",
        TenHienThi = ten, MoTa = moTa, LaHeThong = true, ThuTu = id, NhomGiaoDien = nhom,
    };

    // Ma trận PRD §2: "<VaiTroId><PhamVi>" – T = toàn khách sạn, B = bộ phận, C = cá nhân.
    private static readonly (string Quyen, string CapCho)[] MaTran =
    [
        (DanhSachQuyen.DashboardXem, "1T 2T 3B 4T 5T 6C"),
        (DanhSachQuyen.ToChucXem, "1T 2T 3T 4T 5T"),
        (DanhSachQuyen.ToChucQuanLy, "1T 2T"),
        (DanhSachQuyen.NhanVienXem, "1T 2T 3B 4T 5T 6C"),
        (DanhSachQuyen.NhanVienTao, "2T"),
        (DanhSachQuyen.NhanVienSua, "2T 6C"),
        (DanhSachQuyen.NhanVienXoa, "2T"),
        (DanhSachQuyen.HopDongXem, "1T 2T 3B 4T 5T 6C"),
        (DanhSachQuyen.HopDongQuanLy, "2T"),
        (DanhSachQuyen.CaXem, "1T 2T 3B 4T 5T"),
        (DanhSachQuyen.CaQuanLy, "1T 2T 3B"),
        (DanhSachQuyen.LichXem, "1T 2T 3B 4T 5T 6C"),
        (DanhSachQuyen.LichQuanLy, "2T 3B"),
        (DanhSachQuyen.ChamCongXem, "1T 2T 3B 4T 5T 6C"),
        (DanhSachQuyen.ChamCongSua, "2T 3B"),
        (DanhSachQuyen.ChamCongImport, "2T"),
        (DanhSachQuyen.DonXem, "1T 2T 3B 4T 5T 6C"),
        (DanhSachQuyen.DonTao, "3B 6C"),
        (DanhSachQuyen.DonDuyet, "2T 3B"),
        (DanhSachQuyen.DonDuyetCap2, "2T 5T"),
        (DanhSachQuyen.BangCongXem, "2T 3B 4T 5T"),
        (DanhSachQuyen.BangCongXacNhan, "3B"),
        (DanhSachQuyen.BangCongChot, "2T"),
        (DanhSachQuyen.BangCongMoKhoa, "1T 2T"),
        (DanhSachQuyen.BangLuongXem, "2T 4T 5T"),
        (DanhSachQuyen.BangLuongTinh, "4T"),
        (DanhSachQuyen.BangLuongDuyet, "5T"),
        (DanhSachQuyen.BangLuongKhoa, "4T"),
        (DanhSachQuyen.PhieuLuongXem, "2T 4T 5T 6C"),
        (DanhSachQuyen.CauHinhXem, "1T 2T 4T 5T"),
        (DanhSachQuyen.CauHinhSuaHeThong, "1T"),
        (DanhSachQuyen.CauHinhSuaLuong, "1T 4T"),
        (DanhSachQuyen.DanhMucXem, "1T 2T 3T 4T 5T 6T"),
        (DanhSachQuyen.DanhMucQuanLy, "1T 2T"),
        (DanhSachQuyen.TaiKhoanXem, "1T 2T"),
        (DanhSachQuyen.TaiKhoanQuanLy, "1T 2T"),
        (DanhSachQuyen.VaiTroQuanLy, "1T"),
        // Bổ sung quyết định nhân sự, BHXH, thuế (PRD §2, §3.6, §7.5, §7.6) – chỉ nối cuối danh sách.
        (DanhSachQuyen.QuyetDinhXem, "1T 2T 3B 5T 6C"),
        (DanhSachQuyen.QuyetDinhQuanLy, "2T"),
        (DanhSachQuyen.QuyetDinhKy, "5T"),
        (DanhSachQuyen.BaoHiemXem, "2T 4T 5T 6C"),
        (DanhSachQuyen.BaoHiemQuanLy, "2T"),
        (DanhSachQuyen.ThueXem, "2T 4T 5T 6C"),
        (DanhSachQuyen.ThueQuanLy, "4T"),
        // Tuyển dụng (module-2/03 §4.3) – Id VaiTroQuyen 123–129.
        (DanhSachQuyen.TuyenDungXem, "2T 3B 5T"),
        (DanhSachQuyen.TuyenDungDeXuat, "2T 3B"),
        (DanhSachQuyen.TuyenDungQuanLy, "2T"),
        (DanhSachQuyen.TuyenDungDuyet, "5T"),
        // Hợp đồng (module-3/03 §6) – Id VaiTroQuyen 130–137.
        (DanhSachQuyen.HopDongDuyet, "5T"),
        (DanhSachQuyen.MauVanBanQuanLy, "1T 2T"),
        (DanhSachQuyen.HopDongXemLuong, "1T 2T 4T 5T 6C"),
        // Nghỉ phép & OT (module-4/03 §6) – Id VaiTroQuyen 138–140. DON.TAO cho HR (đơn hộ) nối thêm, không sửa dòng cũ.
        (DanhSachQuyen.PhepQuanLy, "1T 2T"),
        (DanhSachQuyen.DonTao, "2T"),
        // Tính lương (module-6/03 §7, Q-AN05-06) – TBP xem phiếu lương của chính mình. Chỉ nối cuối.
        (DanhSachQuyen.PhieuLuongXem, "3C"),
    ];

    public static IEnumerable<Quyen> Quyen() => DanhSachQuyen.TatCa.Select(q => new Quyen
    {
        Id = q.Id, Ma = q.Ma, Ten = q.Ten, PhanHe = q.PhanHe, CoPhamVi = q.CoPhamVi,
    });

    public static IEnumerable<VaiTroQuyen> VaiTroQuyen()
    {
        var quyenTheoMa = DanhSachQuyen.TatCa.ToDictionary(q => q.Ma);
        var id = 0;
        foreach (var (ma, capCho) in MaTran)
        {
            var quyen = quyenTheoMa[ma];
            foreach (var muc in capCho.Split(' '))
            {
                var phamVi = muc[1] switch
                {
                    'C' => PhamViDuLieu.CaNhan,
                    'B' => PhamViDuLieu.BoPhan,
                    _ => PhamViDuLieu.ToanKhachSan,
                };
                if (!quyen.CoPhamVi && phamVi != PhamViDuLieu.ToanKhachSan)
                    throw new InvalidOperationException($"Quyền {ma} không có phạm vi nhưng ma trận gán {muc}.");

                yield return new VaiTroQuyen
                {
                    Id = ++id, VaiTroId = muc[0] - '0', QuyenId = quyen.Id, PhamVi = phamVi,
                    NgayTao = NgaySeed, NguoiTao = "seed",
                };
            }
        }
    }
}
