import { expect, test } from '@playwright/test'
import { dangNhap, kiemTrangThai, moHopDong } from './tien-ich'

/**
 * E2E-33: HR in trình ký HĐ chờ ký (DEMO08, duyệt ở E2E-32) bằng mẫu chuẩn seed sẵn → tải .docx → xác nhận đã ký.
 * Ngày hiệu lực DEMO08 là tương lai ⇒ sau ký ở "Đã ký – chờ hiệu lực" (job kích hoạt khi tới ngày).
 * Tiền điều kiện: chạy sau 03-tra-lai-duyet (cùng lượt `npm run e2e`). Vai trò: hr.demo.
 */
test('E2E-33: in trình ký → tải .docx → xác nhận đã ký', async ({ page }) => {
  await dangNhap(page, 'hr.demo')
  await moHopDong(page, 'DEMO08-HD1')
  await kiemTrangThai(page, 'Chờ ký')

  await page.getByRole('main').getByRole('button', { name: 'In trình ký' }).click()
  await expect(page).toHaveURL(/\/in$/)
  await expect(page.getByRole('combobox', { name: 'Mẫu văn bản' })).toHaveValue(/HĐ thử việc \(mẫu chuẩn\)/)
  await expect(page.getByRole('combobox', { name: 'Người ký đại diện' })).toHaveValue(/Đặng Văn Tổng Quản Lý/)
  const nutIn = page.getByRole('main').getByRole('button', { name: 'In trình ký' })
  await expect(nutIn).toBeEnabled()
  const tai = page.waitForEvent('download')
  await nutIn.click()
  expect((await tai).suggestedFilename()).toMatch(/\.docx$/)

  await page.getByRole('button', { name: 'DEMO08-HD1' }).click()
  await page.getByRole('main').getByRole('button', { name: 'Xác nhận đã ký' }).click()
  const hop = page.getByRole('dialog')
  await expect(hop).toBeVisible()
  const nutKy = hop.getByRole('button', { name: /Xác nhận/ }).last()
  await nutKy.click() // bước 1: hiện câu hỏi xác nhận Q6004
  await expect(hop.getByText(/đã được hai bên ký ngày/)).toBeVisible()
  await nutKy.click() // bước 2: gửi
  await expect(hop).toBeHidden()
  await kiemTrangThai(page, 'Đã ký – chờ hiệu lực')
})
