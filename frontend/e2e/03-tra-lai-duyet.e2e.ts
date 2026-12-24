import { expect, test } from '@playwright/test'
import { dangNhap, kiemTrangThai, moHopDong, thucHienCoXacNhan } from './tien-ich'

/**
 * E2E-32: GM trả lại HĐ chờ duyệt của DEMO08 (có lý do) → HR sửa, trình lại → GM duyệt ⇒ "Chờ ký".
 * Tiền điều kiện: dữ liệu mẫu DEMO08-HD1 ở trạng thái Chờ duyệt. Vai trò: gm.demo, hr.demo.
 * Dọn dẹp: DB E2E tạo lại ở lần chạy sau.
 */
test('E2E-32: GM trả lại → HR sửa, trình lại → GM duyệt', async ({ page }) => {
  await dangNhap(page, 'gm.demo')
  await expect(page.getByRole('link', { name: 'DEMO08-HD1 – Đỗ Thị Chờ Duyệt' })).toBeVisible() // hàng chờ duyệt
  await moHopDong(page, 'DEMO08-HD1')
  await thucHienCoXacNhan(page, 'Trả lại', { nhan: 'Lý do trả lại', giaTri: 'Lương hiệu quả chưa đúng chính sách thử việc' })
  await kiemTrangThai(page, 'Nháp')
  await expect(page.getByText('Lương hiệu quả chưa đúng chính sách thử việc').first()).toBeVisible()

  await dangNhap(page, 'hr.demo')
  await moHopDong(page, 'DEMO08-HD1')
  await page.getByRole('button', { name: /^Sửa/ }).first().click()
  const hieuQua = page.getByRole('textbox', { name: 'Lương hiệu quả' })
  await hieuQua.fill('1000000')
  await hieuQua.blur()
  await page.getByRole('button', { name: 'Lưu', exact: true }).click()
  await expect(page).toHaveURL(/\/nhan-su\/hop-dong\/\d+$/)
  await thucHienCoXacNhan(page, 'Trình duyệt')
  await kiemTrangThai(page, 'Chờ duyệt')

  await dangNhap(page, 'gm.demo')
  await moHopDong(page, 'DEMO08-HD1')
  await thucHienCoXacNhan(page, 'Duyệt')
  await kiemTrangThai(page, 'Chờ ký')
})
