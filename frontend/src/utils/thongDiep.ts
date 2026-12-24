/** Microcopy Module 0 (docs/module-0/01-phan-tich-ux.md §8) – đặt một chỗ để tái dùng. */
export const THONG_DIEP = {
  phienHetHan: 'Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại.',
  daDangXuat: 'Đã đăng xuất.',
  doiMatKhauThanhCong: 'Đã đổi mật khẩu. Các thiết bị khác đã được đăng xuất.',
  quenMatKhau: 'Quên mật khẩu? Liên hệ phòng Nhân sự.',
  capsLock: 'Caps Lock đang bật',
  ghiNhoGoiY: 'Chỉ chọn trên máy cá nhân',
  batBuocDoiMatKhau: 'Đây là lần đăng nhập đầu tiên hoặc mật khẩu vừa được đặt lại. Vui lòng đổi mật khẩu để tiếp tục.',
  nhapLaiKhongKhop: 'Mật khẩu nhập lại không khớp.',
  khongCoQuyenTieuDe: 'Bạn không có quyền truy cập trang này.',
  khongCoQuyenMoTa: 'Nếu cần quyền, hãy liên hệ quản trị hệ thống.',
  khoiLoi: 'Không tải được khối này',
} as const

/** Tên mốc triển khai – dùng cho mục "Sắp có". */
export const TEN_MOC: Readonly<Record<'M2' | 'M3' | 'M4' | 'M5' | 'M6' | 'M7', string>> = {
  M2: 'M2 – Hồ sơ nhân sự & tổ chức',
  M3: 'M3 – Hợp đồng lao động',
  M4: 'M4 – Nghỉ phép, nghỉ bù & tăng ca',
  M5: 'M5 – Ca, lịch & chấm công',
  M6: 'M6 – Lương & phúc lợi',
  M7: 'M7 – BHXH & thuế TNCN',
}
