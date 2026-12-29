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
        // Nghỉ phép & OT (module-4/03 §4) – Id 13–37.
        (MaThamSo.PhepThamNienSoNam, "5", "Số năm thâm niên để được cộng thêm 1 ngày phép năm"),
        (MaThamSo.PhepTonHan, "03-31", "Hạn dùng phép tồn năm trước (tháng-ngày của năm sau)"),
        (MaThamSo.PhepThangDuDieuKienTyLe, "0.5", "Tỷ lệ ngày làm + nghỉ hưởng lương tối thiểu để tháng được tính phép"),
        (MaThamSo.NghiBuHanThang, "3", "Hạn sử dụng giờ nghỉ bù (tháng)"),
        (MaThamSo.NghiBuHeSoQuyDoi, "1", "Số giờ nghỉ bù quy đổi cho mỗi giờ OT"),
        (MaThamSo.NghiBuLeTrungGio, "8", "Số giờ nghỉ bù khi ngày lễ trùng ngày nghỉ tuần (Xoay ca)"),
        (MaThamSo.NghiBuSapHetHanNgay, "30", "Số ngày trước hạn để cảnh báo nghỉ bù sắp hết hạn"),
        (MaThamSo.OtGioChuanNgay, "8", "Số giờ chuẩn một ngày làm việc của lịch quy ước"),
        (MaThamSo.OtTranThang, "40", "Trần giờ làm thêm một tháng"),
        (MaThamSo.OtTranNam, "200", "Trần giờ làm thêm một năm"),
        (MaThamSo.OtTranNgayTyLe, "0.5", "Trần giờ làm thêm một ngày (tỷ lệ giờ chuẩn)"),
        (MaThamSo.OtTranNgayGio, "12", "Tổng giờ làm tối đa một ngày (chuẩn + thêm)"),
        (MaThamSo.OtCanhBaoTyLe, "0.8", "Tỷ lệ trần để cảnh báo và chuyển duyệt cấp 2"),
        (MaThamSo.OtHeSoNgayThuong, "1.5", "Hệ số làm thêm ngày thường"),
        (MaThamSo.OtHeSoNghiTuan, "2", "Hệ số làm thêm ngày nghỉ tuần"),
        (MaThamSo.OtHeSoLe, "3", "Hệ số làm thêm ngày lễ, Tết"),
        (MaThamSo.OtPhuTroiDem, "0.3", "Phụ trội làm việc ban đêm"),
        (MaThamSo.OtPhuTroiDemOt, "0.2", "Phụ trội làm thêm ban đêm (× hệ số ngày)"),
        (MaThamSo.OtDemTu, "22:00", "Giờ bắt đầu khung đêm"),
        (MaThamSo.OtDemDen, "06:00", "Giờ kết thúc khung đêm"),
        (MaThamSo.OtPhieuSauSoNgay, "3", "Số ngày tối đa được lập phiếu OT sau sự kiện"),
        (MaThamSo.OtLeTrongCaTinhTran, "true", "Giờ làm ngày lễ trong ca có tính vào trần OT (true/false)"),
        (MaThamSo.DonNghiToiDaNgay, "180", "Độ dài tối đa một đơn nghỉ (ngày lịch)"),
        (MaThamSo.BhNguongTamDungNgay, "14", "Số ngày nghỉ không lương / ốm trong tháng để báo tạm dừng BHXH"),
        (MaThamSo.LichNghiCanhBaoTyLe, "0.3", "Lịch nghỉ phép: tỷ lệ NV bộ phận nghỉ cùng ngày để cảnh báo"),
        // Ca & chấm công (module-5/03 §4) – Id 38–51.
        (MaThamSo.CcVaoTruocPhut, "120", "Cửa sổ ghép log vào: số phút trước giờ bắt đầu ca"),
        (MaThamSo.CcVaoSauPhut, "240", "Cửa sổ ghép log vào: số phút sau giờ bắt đầu ca"),
        (MaThamSo.CcRaTruocPhut, "240", "Cửa sổ ghép log ra: số phút trước giờ kết thúc ca"),
        (MaThamSo.CcRaSauPhut, "360", "Cửa sổ ghép log ra: số phút sau giờ kết thúc ca"),
        (MaThamSo.CcTruToanBoKhiVuotDungSai, "true", "Muộn / sớm vượt dung sai tính toàn bộ số phút (true/false)"),
        (MaThamSo.CcOtPhatSinhToiThieuPhut, "15", "Ngưỡng phút OT phát sinh tối thiểu để hiển thị"),
        (MaThamSo.CcGiaiTrinhHanNgay, "3", "Hạn gửi giải trình chấm công (ngày)"),
        (MaThamSo.CcImportToiDaDong, "10000", "Số dòng tối đa một tệp import chấm công"),
        (MaThamSo.LichSinhToiDaNgay, "62", "Khoảng ngày tối đa khi sinh / xem lưới lịch"),
        (MaThamSo.LichNghiGiuaCaToiThieuGio, "12", "Số giờ nghỉ tối thiểu giữa hai ca liên tiếp"),
        (MaThamSo.LichNghiTuanToiThieuGio, "24", "Số giờ nghỉ liên tục tối thiểu trong tuần"),
        (MaThamSo.LichHcMaCa, "HC", "Mã ca hành chính dùng cho lịch nhóm BO"),
        (MaThamSo.LichHcNgaySinh, "20", "Ngày trong tháng job sinh lịch hành chính cho tháng sau"),
        (MaThamSo.BangCongHanXacNhanNgay, "2", "Ngày trong tháng sau làm hạn TBP xác nhận bảng công"),
        // Đợt 5F – định biên theo mùa / tự động, phân ca tự động (M5-AN-05 §6, M5-AN-06 §5) – Id 52–55.
        (MaThamSo.DinhBienPhanVi, "80", "Phân vị dùng khi đề xuất định biên mùa (%)"),
        (MaThamSo.DinhBienNguongThieuNs, "10", "Tỉ lệ thiếu khả năng nhân sự để cảnh báo (%)"),
        (MaThamSo.HieuChinhSoTuan, "8", "Số tuần gần nhất dùng hiệu chỉnh định mức năng suất"),
        (MaThamSo.PhanCaTuDongGioiHanGiay, "5", "Giới hạn thời gian chạy phân ca tự động (giây)"),
        // Lương, BH, thuế (module-6/03 §4) – Id 56–75. Giá trị pháp lý ⚖️ Kế toán xác nhận khi UAT.
        (MaThamSo.LuongCoSo, "2340000", "Mức lương cơ sở (trần BHXH, BHYT; trần đoàn phí)"),
        (MaThamSo.BhTranHeSo, "20", "Trần lương đóng BH = hệ số × lương cơ sở / lương tối thiểu vùng"),
        (MaThamSo.BhTyLeBhxhNld, "8", "Tỷ lệ BHXH người lao động (%)"),
        (MaThamSo.BhTyLeBhytNld, "1.5", "Tỷ lệ BHYT người lao động (%)"),
        (MaThamSo.BhTyLeBhtnNld, "1", "Tỷ lệ BHTN người lao động (%)"),
        (MaThamSo.BhTyLeBhxhDn, "17.5", "Tỷ lệ BHXH doanh nghiệp (%)"),
        (MaThamSo.BhTyLeBhytDn, "3", "Tỷ lệ BHYT doanh nghiệp (%)"),
        (MaThamSo.BhTyLeBhtnDn, "1", "Tỷ lệ BHTN doanh nghiệp (%)"),
        (MaThamSo.ThueGiamTruBanThan, "15500000", "Giảm trừ gia cảnh bản thân (đồng / tháng)"),
        (MaThamSo.ThueGiamTruNpt, "6200000", "Giảm trừ mỗi người phụ thuộc (đồng / tháng)"),
        (MaThamSo.ThueTyLeKhongCuTru, "20", "Thuế suất cá nhân không cư trú (%)"),
        (MaThamSo.ThueTyLeKhauTru10, "10", "Tỷ lệ khấu trừ HĐ dưới 3 tháng / thời vụ (%)"),
        (MaThamSo.ThueNguongKhauTru10, "2000000", "Ngưỡng thu nhập áp khấu trừ 10% (đồng / lần chi)"),
        (MaThamSo.DoanPhiBat, "true", "Khấu trừ đoàn phí công đoàn (true/false)"),
        (MaThamSo.DoanPhiTyLe, "1", "Tỷ lệ đoàn phí trên lương đóng BH (%)"),
        (MaThamSo.DoanPhiTran, "234000", "Mức đoàn phí tối đa (đồng / tháng)"),
        (MaThamSo.LuongTruDiMuon, "false", "Trừ lương theo phút đi muộn / về sớm (true/false)"),
        (MaThamSo.LuongImportToiDaDong, "5000", "Số dòng tối đa một tệp import biến động lương"),
        (MaThamSo.LuongBaoCaoToiDaKy, "12", "Số kỳ tối đa một báo cáo quỹ lương"),
        (MaThamSo.SvcHinhThucChiTra, "GOP_KY_LUONG", "Hình thức chi service charge: GOP_KY_LUONG / CHI_RIENG"),
    ];

    /// <summary>Giá trị mới theo mốc hiệu lực khác 01/01/2026 – Id nối tiếp sau <see cref="DanhSach"/>.</summary>
    private static readonly (string Ma, string GiaTri, string MoTa, DateOnly Ngay)[] MocSau =
    [
        // PRD §1.4: lương cơ sở 2.530.000 từ 01/07/2026 – Id 76–77.
        (MaThamSo.LuongCoSo, "2530000", "Mức lương cơ sở (trần BHXH, BHYT; trần đoàn phí)", new(2026, 7, 1)),
        (MaThamSo.DoanPhiTran, "253000", "Mức đoàn phí tối đa (đồng / tháng)", new(2026, 7, 1)),
    ];

    public static IEnumerable<ThamSoHeThong> TatCa() =>
        DanhSach.Select(t => (t.Ma, t.GiaTri, t.MoTa, Ngay: NgayHieuLuc)).Concat(MocSau)
            .Select((t, i) => new ThamSoHeThong
            {
                Id = i + 1, Ma = t.Ma, GiaTri = t.GiaTri, MoTa = t.MoTa, NgayHieuLuc = t.Ngay,
                NgayTao = VaiTroMacDinh.NgaySeed, NguoiTao = "seed",
            });
}
