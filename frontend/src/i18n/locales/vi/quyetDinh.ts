/** Màn hình quyết định nhân sự (đợt 2D – 05 §3.6). */
export default {
  tieuDe: 'Quyết định nhân sự',
  moTa: 'Lập – ký – áp dụng quyết định tiếp nhận, điều chuyển, bổ nhiệm, miễn nhiệm, khen thưởng, kỷ luật, thôi việc.',
  taoMoi: 'Quyết định',
  donVi: 'quyết định',
  timKiem: 'Số QĐ, tên hoặc mã nhân viên',
  locLoai: 'Loại quyết định',
  rong: 'Không có quyết định phù hợp bộ lọc',
  rongMoTa: 'Thử đổi bộ lọc hoặc lập quyết định mới.',
  loai: {
    TIEP_NHAN: 'Tiếp nhận', BO_NHIEM: 'Bổ nhiệm', MIEN_NHIEM: 'Miễn nhiệm', DIEU_CHUYEN: 'Điều chuyển',
    THAY_DOI_LUONG: 'Thay đổi lương', KHEN_THUONG: 'Khen thưởng', KY_LUAT: 'Kỷ luật', THOI_VIEC: 'Thôi việc',
  },
  trangThai: { NHAP: 'Nháp', DA_KY: 'Đã ký – chờ áp dụng', DA_AP_DUNG: 'Đã áp dụng', DA_HUY: 'Đã hủy' },
  cot: { so: 'Số QĐ', loai: 'Loại', nhanVien: 'Nhân viên', hieuLuc: 'Hiệu lực', trangThai: 'Trạng thái' },
  truong: {
    loai: 'Loại quyết định', nhanVien: 'Nhân viên', soQuyetDinh: 'Số quyết định', ngayHieuLuc: 'Ngày hiệu lực',
    ngayHetHieuLuc: 'Ngày hết hiệu lực', noiDung: 'Nội dung', boPhanMoi: 'Bộ phận mới', chucDanhMoi: 'Chức danh mới',
    capBacMoi: 'Cấp bậc mới', nhomLaoDongMoi: 'Nhóm lao động mới', chucVu: 'Chức vụ', boPhanChucVu: 'Bộ phận của chức vụ',
    laKiemNhiem: 'Kiêm nhiệm (không tính là chức vụ chính)', ngayNghiViec: 'Ngày nghỉ việc', lyDoNghiViec: 'Lý do nghỉ việc',
    soTien: 'Số tiền (VNĐ)', ghiChu: 'Ghi chú', ngayKy: 'Ngày ký', nguoiKy: 'Người ký', chucVuNguoiKy: 'Chức vụ người ký',
    lyDoHuy: 'Lý do hủy', chucVuDangGiu: 'Chức vụ đang giữ', banScan: 'Bản scan', giuNguyen: 'Giữ nguyên', theoBoPhan: 'Theo bộ phận mới',
  },
  goiY: {
    soQuyetDinh: 'Để trống được – nhập khi ký.',
    soTien: 'Chỉ lưu hồ sơ – đưa vào lương ở phân hệ Lương.',
    ngayNghiViec: 'Ngày làm việc cuối cùng được tính là ngày hiệu lực.',
  },
  hanhDong: {
    sua: 'Sửa', ky: 'Ký', apDung: 'Áp dụng', huy: 'Hủy quyết định', taiBanScan: 'Tải lên bản scan',
    xemBanScan: 'Xem bản scan', ganVaiTro: 'Gán vai trò', xemNhanVien: 'Xem hồ sơ', dieuChuyen: 'Điều chuyển', choNghiViec: 'Cho nghỉ việc',
  },
  chiTiet: {
    tieuDe: 'Quyết định {so}', nhap: 'Quyết định nháp', thongTin: 'Thông tin quyết định', thayDoi: 'Giá trị cũ → mới',
    cu: 'Hiện tại', moi: 'Theo quyết định', thongTinKy: 'Thông tin ký', thoiDiemApDung: 'Áp dụng lúc',
    nguoiLap: 'Người lập', khongTimThay: 'Không xem được quyết định này', quayLai: 'Danh sách quyết định', chuaCoBanScan: 'Chưa có bản scan', daHuy: 'Quyết định đã hủy', loiTai: 'Không tải được quyết định', goiYVaiTro: 'Gợi ý gán vai trò',
  },
  form: {
    tao: 'Lập quyết định', sua: 'Sửa quyết định nháp', dieuChuyen: 'Điều chuyển nhân viên', choNghiViec: 'Cho nghỉ việc',
    ky: 'Ký quyết định', huy: 'Hủy quyết định',
    moTaDieuChuyen: 'Tạo quyết định điều chuyển nháp. Hồ sơ nhân viên chỉ thay đổi khi quyết định được ký và áp dụng.',
    moTaNghiViec: 'Tạo quyết định thôi việc nháp. Khi áp dụng, tài khoản của nhân viên bị khóa và mọi chức vụ được đóng.',
  },
  nhiemKy: {
    tieuDe: 'Chức vụ', rong: 'Chưa giữ chức vụ nào', dangGiu: 'Đang giữ', daKetThuc: 'Đã kết thúc',
    kiemNhiem: 'Kiêm nhiệm', tuNgay: 'Từ {ngay}', khoang: '{tu} – {den}', boNhiem: 'Bổ nhiệm: {so}', mienNhiem: 'Miễn nhiệm: {so}',
    lapBoNhiem: 'Lập QĐ bổ nhiệm',
  },
  lichSu: { theoQuyetDinh: 'Theo QĐ {so}' },
}
