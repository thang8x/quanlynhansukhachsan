using HotelHR.Domain.Common;
using HotelHR.Domain.Entities;

namespace HotelHR.Infrastructure.Data.Seed;

/// <summary>Tham số hệ thống mặc định (module-2/03 §4.5). Id cố định – CHỈ THÊM VÀO CUỐI.</summary>
internal static class ThamSoMacDinh
{
    private static readonly DateOnly NgayHieuLuc = new(2026, 1, 1);

    private static readonly (string Ma, string GiaTri, string MoTa)[] DanhSach =
    [
        (MaThamSo.TepDuoiChoPhep, "pdf,jpg,jpeg,png,docx,xlsx", "Đuôi tệp đính kèm được phép (phân tách dấu phẩy)"),
        (MaThamSo.TepDungLuongMB, "10", "Dung lượng tối đa một tệp đính kèm (MB)"),
        (MaThamSo.AnhDaiDienDungLuongMB, "2", "Dung lượng tối đa ảnh đại diện (MB)"),
        (MaThamSo.ChungChiCanhBaoNgay, "30", "Số ngày trước hạn để cảnh báo chứng chỉ sắp hết hạn"),
        (MaThamSo.TuyenDungThoiHanLuuThang, "12", "Số tháng lưu hồ sơ không trúng tuyển trước khi ẩn danh"),
        // Hợp đồng (module-3/03 §4) – Id 6–12.
        (MaThamSo.HdCanhBaoHetHanNgay, "30", "Số ngày trước hạn để cảnh báo hợp đồng / thử việc sắp hết hạn"),
        (MaThamSo.HdXdthSoLanToiDa, "2", "Số hợp đồng xác định thời hạn liên tiếp tối đa"),
        (MaThamSo.HdXdthThoiHanToiDaThang, "36", "Thời hạn tối đa hợp đồng xác định thời hạn (tháng)"),
        (MaThamSo.HdTyLeLuongThuViec, "85", "Lương thử việc tối thiểu (% lương chính thức)"),
        (MaThamSo.HdThuViecDongBh, "false", "Hợp đồng thử việc riêng có đóng BHXH (true/false)"),
        (MaThamSo.HdDinhDangSo, "HD-{yyyy}-{00000}", "Mẫu số hợp đồng"),
        (MaThamSo.HdDinhDangSoPhuLuc, "{SoHD}/PL-{00}", "Mẫu số phụ lục hợp đồng"),
    ];

    public static IEnumerable<ThamSoHeThong> TatCa() => DanhSach.Select((t, i) => new ThamSoHeThong
    {
        Id = i + 1, Ma = t.Ma, GiaTri = t.GiaTri, MoTa = t.MoTa, NgayHieuLuc = NgayHieuLuc,
        NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    });
}
