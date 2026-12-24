import { expect, type Page } from '@playwright/test'

/** Mật khẩu tài khoản demo trong appsettings.E2E.json. */
export const MAT_KHAU_DEMO = 'Demo@12345'

/**
 * Đăng nhập qua giao diện (không dùng chung storageState: refresh token xoay vòng sau mỗi lần dùng).
 * Nhãn theo i18n `vi` (ngôn ngữ mặc định).
 */
export async function dangNhap(page: Page, tenDangNhap: string, matKhau = MAT_KHAU_DEMO): Promise<void> {
  // Đổi vai trò giữa chừng: xóa phiên cũ (refresh token trong storage) rồi tải lại trang đăng nhập.
  if (page.url().startsWith('http')) await page.evaluate(() => { localStorage.clear(); sessionStorage.clear() })
  await page.goto('/dang-nhap')
  await page.getByRole('textbox', { name: 'Tên đăng nhập' }).fill(tenDangNhap)
  await page.getByRole('textbox', { name: 'Mật khẩu', exact: true }).fill(matKhau)
  await page.getByRole('button', { name: 'Đăng nhập' }).click()
  await expect(page).not.toHaveURL(/\/dang-nhap/)
}

/**
 * Mở trang chi tiết HĐ từ danh sách qua drawer tóm tắt. Chờ drawer đóng hẳn (cũng là `dialog`, tiêu đề trùng số HĐ)
 * để các bước sau không bắt nhầm drawer đang trong hiệu ứng đóng.
 */
export async function moHopDong(page: Page, so: string): Promise<void> {
  await page.goto('/nhan-su/hop-dong')
  await page.getByRole('row', { name: new RegExp(so) }).click()
  const drawer = page.getByRole('dialog', { name: so })
  await drawer.getByRole('button', { name: 'Mở chi tiết' }).click()
  await expect(page.getByRole('heading', { name: so, level: 1 })).toBeVisible()
  await expect(drawer).toBeHidden()
}

/** Bấm nút hành động trên trang chi tiết rồi xác nhận trong hộp thoại cùng tên (Trình duyệt, Duyệt…). */
export async function thucHienCoXacNhan(page: Page, ten: string, dien?: { nhan: string; giaTri: string }): Promise<void> {
  await page.getByRole('main').getByRole('button', { name: ten, exact: true }).click()
  const hop = page.getByRole('dialog')
  await expect(hop).toBeVisible()
  if (dien) await hop.getByRole('textbox', { name: dien.nhan }).fill(dien.giaTri)
  await hop.getByRole('button', { name: ten, exact: true }).click()
  await expect(hop).toBeHidden()
}

/** Trạng thái HĐ trên trang chi tiết (badge cạnh số HĐ). */
export async function kiemTrangThai(page: Page, trangThai: string): Promise<void> {
  await expect(page.getByRole('main').getByText(trangThai, { exact: true }).first()).toBeVisible()
}
