import { expect, test, type Page } from '@playwright/test'
import { dangNhap } from './tien-ich'
import { homNay } from './tien-ich-don-tu'

/**
 * E2E Module 6 – đợt 6B (module-6/07 E2E-M6-05..07; kịch bản: docs/tests/module-6/luong-6b/01-kich-ban-e2e.md).
 * Vai trò kt.demo. Dữ liệu: `LuongMauSeeder` – kỳ hai tháng trước Đã chốt công + bảng công DEMO. Chạy nối tiếp trên cùng kỳ.
 */
const NV = 'Nguyễn Văn Nhà Hàng'

function kySeed(): { nhan: string; nam: number } {
  const h = homNay()
  const d = new Date(h.getFullYear(), h.getMonth() - 2, 1)
  return { nhan: `${String(d.getMonth() + 1).padStart(2, '0')}/${d.getFullYear()}`, nam: d.getFullYear() }
}

async function moKySeed(page: Page): Promise<void> {
  const ky = kySeed()
  await page.goto(`/luong/bang-luong?nam=${ky.nam}`)
  await page.getByRole('row').filter({ hasText: ky.nhan }).first().click()
  await expect(page.getByRole('heading', { level: 1, name: `Kỳ ${ky.nhan}` })).toBeVisible()
}

test.describe.serial('Đợt 6B – tính lương', () => {
  test('E2E-M6-05: tính lương kỳ đã chốt công', async ({ page }) => {
    await dangNhap(page, 'kt.demo')
    await moKySeed(page)
    await expect(page.getByText('Chưa có bảng lương')).toBeVisible()

    await page.getByRole('button', { name: 'Tính lương' }).click()
    await expect(page.getByText(/Đã tính lương cho \d+ nhân viên/)).toBeVisible({ timeout: 30_000 })
    await expect(page.getByText('Nháp', { exact: true }).first()).toBeVisible()
    await expect(page.getByText('Số nhân viên')).toBeVisible()
    await expect(page.getByRole('row').filter({ hasText: NV })).toBeVisible()
    await expect(page.getByRole('button', { name: 'Tính lại' })).toBeVisible()
  })

  test('E2E-M6-06: chi tiết dòng lương khớp lưới', async ({ page }) => {
    await dangNhap(page, 'kt.demo')
    await moKySeed(page)
    const dong = page.getByRole('row').filter({ hasText: NV })
    const thucLinhDong = (await dong.getByRole('cell').nth(12).innerText()).trim()
    await dong.click()

    const drawer = page.getByRole('dialog', { name: NV })
    await expect(drawer).toBeVisible()
    await expect(drawer.getByRole('heading', { name: 'Thu nhập' })).toBeVisible()
    await expect(drawer.getByRole('heading', { name: 'Khấu trừ' })).toBeVisible()
    await expect(drawer.getByRole('cell', { name: 'Lương thời gian' })).toBeVisible()
    await expect(drawer.getByText('Công thực tế').locator('..')).toContainText('26')
    await expect(drawer.getByText('Thực lĩnh', { exact: true }).locator('..')).toContainText(thucLinhDong)
  })

  test('E2E-M6-07: sửa biến động ⇒ cần tính lại ⇒ tính lại', async ({ page }) => {
    await dangNhap(page, 'kt.demo')
    await moKySeed(page)
    await page.getByRole('tab', { name: 'Biến động' }).click()
    await page.getByRole('button', { name: 'Thêm biến động' }).click()
    const form = page.getByRole('dialog', { name: 'Thêm biến động' })
    const nv = form.getByRole('combobox', { name: 'Nhân viên' })
    await nv.click()
    await nv.fill('DEMO02')
    await page.getByRole('option', { name: new RegExp(NV) }).first().click()
    await form.getByRole('combobox', { name: 'Khoản', exact: true }).click()
    await page.getByRole('option', { name: /^Thưởng/ }).first().click()
    await form.getByRole('textbox', { name: 'Số tiền' }).fill('1000000')
    await form.getByRole('button', { name: 'Lưu', exact: true }).click()
    await expect(page.getByText('Đã lưu biến động lương.')).toBeVisible()

    await expect(page.getByText('Cần tính lại', { exact: true })).toBeVisible()
    await expect(page.getByText('Đầu vào đã đổi sau lần tính gần nhất')).toBeVisible()

    await page.getByRole('button', { name: 'Tính lại' }).click()
    const hop = page.getByRole('dialog').filter({ hasText: 'Tính lại sẽ thay toàn bộ bảng lương Nháp' })
    await hop.getByRole('button', { name: 'Tính lại', exact: true }).click()
    await expect(page.getByText(/Đã tính lương cho \d+ nhân viên/)).toBeVisible({ timeout: 30_000 })
    await expect(page.getByText('Cần tính lại', { exact: true })).toBeHidden()
  })
})
