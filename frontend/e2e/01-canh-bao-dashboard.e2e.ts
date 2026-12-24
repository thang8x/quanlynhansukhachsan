import { expect, test } from '@playwright/test'
import { dangNhap } from './tien-ich'

/**
 * E2E-39 (3E): Dashboard cảnh báo → drawer tóm tắt → "Lập HĐ" → form tái ký có gợi ý; "Xem tất cả" → tab Sắp hết hạn.
 * E2E-36: drawer tóm tắt chỉ đọc; "Mở chi tiết" điều hướng trang chi tiết.
 * Tiền điều kiện: DB E2E mới + dữ liệu mẫu (DEMO01 thử việc còn 19 ngày, DEMO02 XĐTH còn 20 ngày). Vai trò: hr.demo.
 * Không đổi dữ liệu (không lưu) ⇒ không cần dọn.
 */
test.describe('Cảnh báo hết hạn trên Dashboard', () => {
  test.beforeEach(async ({ page }) => {
    await dangNhap(page, 'hr.demo')
  })

  test('E2E-39: cảnh báo → tóm tắt → lập HĐ chính thức từ thử việc', async ({ page }) => {
    const khoi = page.getByRole('heading', { name: /Cảnh báo hết hạn \(\d+\)/ })
    await expect(khoi).toBeVisible()
    const thuViec = page.getByRole('button', { name: /Phạm Thị Lễ Tân · Lễ tân Thử việc · DEMO01-HD1/ })
    await expect(thuViec).toBeVisible()
    await expect(page.getByText('còn 13 ngày')).toBeVisible()

    await thuViec.click()
    const drawer = page.getByRole('dialog', { name: 'DEMO01-HD1' })
    await expect(drawer).toBeVisible()
    await expect(drawer.getByText('Thử việc · Lễ tân')).toBeVisible()
    await drawer.getByRole('button', { name: 'Đóng' }).click()

    await page.getByRole('button', { name: 'Lập hợp đồng kế tiếp cho Phạm Thị Lễ Tân' }).click()
    await expect(page).toHaveURL(/\/nhan-su\/hop-dong\/tao\?nhanVienId=\d+&hopDongTruocId=\d+/)
    await expect(page.getByRole('heading', { name: 'Tái ký hợp đồng' })).toBeVisible()
    await expect(page.getByRole('status')).toContainText('DEMO01-HD1')
    await expect(page.getByRole('combobox', { name: 'Nhân viên' })).toHaveValue(/Phạm Thị Lễ Tân/)
    await expect(page.getByRole('combobox', { name: 'Loại hợp đồng' })).not.toHaveValue('Thử việc')
  })

  test('E2E-39: "Xem tất cả" mở tab Sắp hết hạn có ngưỡng 30/60/90 và Xuất Excel', async ({ page }) => {
    await page.getByRole('link', { name: 'Xem tất cả' }).click()
    await expect(page).toHaveURL(/\/nhan-su\/hop-dong\?tab=sap-het-han/)
    await expect(page.getByRole('tab', { name: /Sắp hết hạn/ })).toHaveAttribute('aria-selected', 'true')
    const bang = page.getByRole('table')
    await expect(bang.getByRole('row')).toHaveCount(5) // tiêu đề + 4 HĐ
    await expect(page.getByRole('combobox', { name: 'Ngưỡng cảnh báo' })).toHaveValue('Trong 30 ngày')

    const tai = page.waitForEvent('download')
    await page.getByRole('button', { name: 'Xuất Excel' }).click()
    expect((await tai).suggestedFilename()).toMatch(/^hop-dong-.*\.xlsx$/)
  })

  test('E2E-36: drawer chỉ đọc, "Mở chi tiết" điều hướng', async ({ page }) => {
    await page.goto('/nhan-su/hop-dong')
    await page.getByRole('row', { name: /DEMO10-HD1/ }).click()
    const drawer = page.getByRole('dialog', { name: 'DEMO10-HD1' })
    await expect(drawer).toBeVisible()
    await expect(drawer.getByRole('textbox')).toHaveCount(0)
    await drawer.getByRole('button', { name: 'Mở chi tiết' }).click()
    await expect(page).toHaveURL(/\/nhan-su\/hop-dong\/\d+$/)
    await expect(page.getByRole('heading', { name: /DEMO10-HD1/ }).first()).toBeVisible()
  })
})
