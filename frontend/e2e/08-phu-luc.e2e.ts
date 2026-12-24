import { expect, test } from '@playwright/test'
import { dangNhap, kiemTrangThai, moHopDong, thucHienCoXacNhan } from './tien-ich'

/**
 * E2E-35: HR lập phụ lục tăng lương cơ bản (DEMO04 – KXĐTH, đã có 2 phụ lục) hiệu lực hôm nay → trình duyệt
 * → GM duyệt → HR in trình ký (.docx, mẫu phụ lục chuẩn) → xác nhận đã ký ⇒ phụ lục hiệu lực ngay
 * → thẻ "Lương áp dụng 12 tháng gần nhất" của HĐ có đoạn mới với lương cơ bản 8.500.000 ₫.
 * Tiền điều kiện: dữ liệu mẫu (DEMO04 lương cơ bản 7.800.000). Vai trò: hr.demo, gm.demo.
 * Dọn dẹp: DB E2E tạo lại ở lần chạy sau.
 */
test('E2E-35: phụ lục tăng lương → duyệt → in → ký → dòng thời gian lương', async ({ page }) => {
  await dangNhap(page, 'hr.demo')
  await moHopDong(page, 'DEMO04-HD1')
  const urlHopDong = page.url()
  await page.getByRole('main').getByRole('button', { name: 'Lập phụ lục' }).click()
  await expect(page).toHaveURL(/\/phu-luc\/tao$/)

  const coBan = page.getByRole('textbox', { name: 'Lương cơ bản mới' })
  await coBan.fill('8500000')
  await coBan.blur()
  await page.getByRole('textbox', { name: 'Nội dung' }).fill('Điều chỉnh lương cơ bản theo đánh giá năm')
  await page.getByRole('button', { name: 'Lưu', exact: true }).click()
  await expect(page).toHaveURL(/\/nhan-su\/hop-dong\/phu-luc\/\d+$/)
  const urlPhuLuc = page.url()
  await kiemTrangThai(page, 'Nháp')
  await thucHienCoXacNhan(page, 'Trình duyệt')
  await kiemTrangThai(page, 'Chờ duyệt')

  await dangNhap(page, 'gm.demo')
  await page.goto(urlPhuLuc)
  await thucHienCoXacNhan(page, 'Duyệt')
  await kiemTrangThai(page, 'Chờ ký')

  await dangNhap(page, 'hr.demo')
  await page.goto(urlPhuLuc)
  await page.getByRole('main').getByRole('button', { name: 'In trình ký' }).click()
  await expect(page).toHaveURL(/\/in$/)
  const nutIn = page.getByRole('main').getByRole('button', { name: 'In trình ký' })
  await expect(nutIn).toBeEnabled()
  const tai = page.waitForEvent('download')
  await nutIn.click()
  expect((await tai).suggestedFilename()).toMatch(/\.docx$/)

  await page.goto(urlPhuLuc)
  await page.getByRole('main').getByRole('button', { name: 'Xác nhận đã ký' }).click()
  const hop = page.getByRole('dialog')
  const nutKy = hop.getByRole('button', { name: 'Xác nhận đã ký' })
  await nutKy.click() // bước 1: hiện câu hỏi xác nhận
  await nutKy.click() // bước 2: gửi
  await expect(hop).toBeHidden()
  await kiemTrangThai(page, 'Hiệu lực')

  await page.goto(urlHopDong)
  const dongThoiGian = page.getByRole('main').locator('section, div').filter({ hasText: 'Lương áp dụng 12 tháng gần nhất' }).last()
  await expect(dongThoiGian).toContainText('Lương cơ bản 8.500.000 ₫')
})
