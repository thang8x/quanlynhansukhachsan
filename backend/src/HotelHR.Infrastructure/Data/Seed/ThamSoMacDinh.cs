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
    ];

    public static IEnumerable<ThamSoHeThong> TatCa() => DanhSach.Select((t, i) => new ThamSoHeThong
    {
        Id = i + 1, Ma = t.Ma, GiaTri = t.GiaTri, MoTa = t.MoTa, NgayHieuLuc = NgayHieuLuc,
        NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
    });
}
