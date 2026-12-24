import { expect, test } from '@playwright/test'
import { dangNhap, kiemTrangThai, thucHienCoXacNhan } from './tien-ich'

/**
 * E2E-31: HR tái ký XĐTH cho DEMO02 từ cảnh báo, nhập lương đóng BH dưới tối thiểu vùng ⇒ lỗi, sửa rồi lưu, trình duyệt.
 * Tiền điều kiện: dữ liệu mẫu DEMO02 (XĐTH lần 1 sắp hết hạn). Vai trò: hr.demo.
 * Dọn dẹp: DB E2E tạo lại ở lần chạy sau.
 */
test('E2E-31: lập HĐ tái ký, lỗi lương BH rồi sửa, trình duyệt', async ({ page }) => {
  await dangNhap(page, 'hr.demo')
  await page.getByRole('button', { name: 'Lập hợp đồng kế tiếp cho Nguyễn Văn Nhà Hàng' }).click()
  await expect(page.getByRole('heading', { name: 'Tái ký hợp đồng' })).toBeVisible()

  const luongBh = page.getByRole('textbox', { name: 'Lương đóng BH' })
  await luongBh.fill('3000000')
  await luongBh.blur()
  await page.getByRole('button', { name: 'Lưu', exact: true }).click()
  await expect(page).toHaveURL(/\/tao\?/)
  await expect(page.getByText(/thấp hơn lương tối thiểu vùng/).first()).toBeVisible() // E6007
  await expect(luongBh).toHaveAttribute('aria-invalid', 'true')

  await luongBh.fill('7500000')
  await luongBh.blur()
  await page.getByRole('button', { name: 'Lưu', exact: true }).click()
  await expect(page).toHaveURL(/\/nhan-su\/hop-dong\/\d+$/)
  await kiemTrangThai(page, 'Nháp')

  await thucHienCoXacNhan(page, 'Trình duyệt')
  await kiemTrangThai(page, 'Chờ duyệt')
})
