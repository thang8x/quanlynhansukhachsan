import { expect, test } from '@playwright/test'
import { dangNhap } from './tien-ich'

/**
 * E2E-37: trưởng bộ phận F&B (tbp.demo ↔ DEMO07) chỉ thấy HĐ trong bộ phận, lương bị ẩn, không có nút lập HĐ;
 * nhân viên (nv.demo ↔ DEMO01) xem "Hợp đồng của tôi" – chỉ HĐ của mình, không thấy nháp.
 * Tiền điều kiện: dữ liệu mẫu, tài khoản demo đã gắn NV. Không đổi dữ liệu.
 */
test('E2E-37: TBP chỉ thấy bộ phận mình, ẩn lương, không lập HĐ', async ({ page }) => {
  await dangNhap(page, 'tbp.demo')
  await page.goto('/nhan-su/hop-dong')
  const bang = page.getByRole('table')
  await expect(bang.getByRole('row', { name: /DEMO07-HD1/ })).toBeVisible()
  await expect(bang.getByRole('row', { name: /DEMO02-HD1/ })).toBeVisible() // Nhà hàng thuộc F&B
  await expect(bang.getByRole('row', { name: /DEMO03-HD/ })).toHaveCount(0) // Bếp – bộ phận khác
  await expect(bang.getByRole('row', { name: /DEMO10-HD1/ })).toHaveCount(0)
  // HĐ của chính TBP (DEMO07) vẫn thấy lương (BR-44); HĐ người khác trong bộ phận bị ẩn lương
  await expect(bang.getByRole('row', { name: /DEMO07-HD1/ })).toContainText('₫')
  await expect(bang.getByRole('row', { name: /DEMO02-HD1/ })).not.toContainText('₫')
  await expect(page.getByRole('button', { name: 'Lập hợp đồng' })).toHaveCount(0)
})

test('E2E-37: nhân viên xem hợp đồng của tôi', async ({ page }) => {
  await dangNhap(page, 'nv.demo')
  await page.goto('/ca-nhan/hop-dong')
  await expect(page.getByText('DEMO01-HD1').first()).toBeVisible()
  await expect(page.getByText(/DEMO0[2-9]-HD|DEMO10-HD/)).toHaveCount(0)
})
