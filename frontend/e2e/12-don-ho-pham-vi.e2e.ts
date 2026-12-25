import { expect, test } from '@playwright/test'
import { dangNhap } from './tien-ich'
import { chonCombo, dienNgay, guiForm, themNgay, thuHaiTuan, ngan } from './tien-ich-don-tu'

/**
 * E2E-47: HR lập đơn hộ NV buồng phòng (DEMO04 – HK); TBP F&B không thấy đơn đó, HR thấy.
 * Vai trò: hr.demo, tbp.demo. Dọn dẹp: DB E2E tạo lại mỗi lượt chạy.
 */
const NV = 'Lê Thị Buồng Phòng'

test('E2E-47: đơn hộ và phạm vi bộ phận', async ({ page }) => {
  const tu = thuHaiTuan(3)
  await dangNhap(page, 'hr.demo')
  await page.goto('/don-tu/nghi-phep/tao')
  const nv = page.getByRole('combobox', { name: 'Nhân viên' })
  await nv.click()
  await nv.fill('Buồng Phòng')
  await page.getByRole('option', { name: new RegExp(NV) }).first().click()
  await chonCombo(page, 'Loại nghỉ', 'Nghỉ phép năm')
  await dienNgay(page, 'Từ ngày', tu)
  await dienNgay(page, 'Đến ngày', themNgay(tu, 1))
  await expect(page.getByText(/^Tổng /)).toBeVisible()
  await guiForm(page, 'Gửi đơn')
  await expect(page).toHaveURL(/\/don-tu\/nghi-phep\/\d+$/)
  await expect(page.getByText('Chờ duyệt').first()).toBeVisible()

  await page.goto('/don-tu/nghi-phep')
  await expect(page.getByRole('row').filter({ hasText: new RegExp(NV) }).filter({ hasText: ngan(tu) })).toBeVisible()

  await dangNhap(page, 'tbp.demo')
  await page.goto('/don-tu/nghi-phep')
  await expect(page.getByRole('table')).toBeVisible()
  await expect(page.getByRole('row').filter({ hasText: new RegExp(NV) })).toHaveCount(0)
})
