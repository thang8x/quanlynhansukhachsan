import { expect, test } from '@playwright/test'
import { dangNhap } from './tien-ich'
import { homNay, vn } from './tien-ich-don-tu'

/**
 * E2E Module 5 (T5E.1 – module-5/07 §4) trên dữ liệu mẫu D5E.1 (`CaLichMauSeeder`): ca S / C / D / G, mẫu LT8 + BEP-G,
 * kíp NH-A (Nhà hàng) / BAR-A / BEP-1, lịch tháng trước + tháng này đã công bố. DB HotelHR_E2E tạo lại mỗi lượt ⇒ không cần dọn dẹp.
 */
function thangSau(): { dau: Date; cuoi: Date; nhan: string } {
  const h = homNay()
  const dau = new Date(h.getFullYear(), h.getMonth() + 1, 1)
  const cuoi = new Date(h.getFullYear(), h.getMonth() + 2, 0)
  return { dau, cuoi, nhan: `${String(dau.getMonth() + 1).padStart(2, '0')}/${dau.getFullYear()}` }
}

test('E2E-51: danh mục ca & mẫu xoay vòng mẫu', async ({ page }) => {
  await dangNhap(page, 'hr.demo')
  await page.goto('/ca-lich/ca')
  const main = page.getByRole('main')
  for (const ten of ['Ca sáng', 'Ca chiều', 'Ca đêm', 'Ca gãy']) await expect(main.getByText(ten, { exact: true }).first()).toBeVisible()

  await main.getByRole('tab', { name: 'Mẫu xoay vòng' }).click()
  await expect(main.getByText('Lễ tân 3 ca 8 ngày').first()).toBeVisible()
  await expect(main.getByText('Bếp ca gãy').first()).toBeVisible()
})

test('E2E-52 / 5F (HR): phân ca tự động tháng sau → ghi nháp → công bố', async ({ page }) => {
  const ts = thangSau()
  // tbp.demo chỉ có phạm vi đúng bộ phận F&B (không gồm bộ phận con) ⇒ dùng hr.demo (toàn KS) cho bộ phận Nhà hàng.
  await dangNhap(page, 'hr.demo')
  await page.goto('/ca-lich/lich')
  await expect(page.getByRole('heading', { name: 'Lịch phân ca', level: 1 })).toBeVisible()
  await page.getByRole('combobox', { name: 'Bộ phận' }).click()
  await page.getByRole('option', { name: /Nhà hàng/ }).first().click()
  // Tháng này đã công bố theo mẫu (seed) ⇒ thấy NV kíp Nhà hàng, không còn ô nháp.
  await expect(page.getByText('Nguyễn Văn Nhà Hàng').first()).toBeVisible()
  await expect(page.getByText('0 ô nháp')).toBeVisible()

  await page.getByRole('button', { name: 'Phân ca tự động' }).click()
  const hop = page.getByRole('dialog', { name: 'Phân ca tự động' })
  await expect(hop).toBeVisible()
  await hop.getByRole('textbox', { name: 'Từ ngày' }).fill(vn(ts.dau))
  await hop.getByRole('textbox', { name: 'Đến ngày' }).fill(vn(ts.cuoi))
  await hop.getByRole('textbox', { name: 'Đến ngày' }).press('Tab')
  await hop.getByRole('button', { name: 'Tính đề xuất' }).click()
  await expect(hop.getByText('Lấp định biên')).toBeVisible()
  await expect(hop.getByText('Cân bằng giữa nhân viên')).toBeVisible()
  await hop.getByRole('button', { name: 'Ghi bản nháp' }).click()
  await expect(page.getByText(/Đã ghi bản nháp phân ca tự động \(\d+ ô\)/)).toBeVisible()
  await expect(hop).toBeHidden()

  await page.getByRole('button', { name: 'Tháng sau' }).click()
  await expect(page.getByText(ts.nhan, { exact: true })).toBeVisible()
  await expect(page.getByText(/^[1-9]\d* ô nháp$/)).toBeVisible()

  await page.getByRole('button', { name: 'Công bố', exact: true }).click()
  const congBo = page.getByRole('dialog', { name: 'Công bố lịch' })
  await expect(congBo).toBeVisible()
  // Định biên Nhà hàng chưa đủ người ⇒ lần bấm đầu trả Q8001 kèm cảnh báo; xác nhận đã xem rồi công bố lại.
  await congBo.getByRole('button', { name: 'Công bố', exact: true }).click()
  const daXem = congBo.getByRole('checkbox', { name: 'Tôi đã xem các cảnh báo trên' })
  await expect(daXem).toBeVisible()
  await daXem.check()
  await congBo.getByRole('button', { name: 'Công bố', exact: true }).click()
  await expect(congBo).toBeHidden()
  await expect(page.getByText('0 ô nháp')).toBeVisible()
})

const LICH_CUA_TOI = { en: 'My schedule', fr: 'Mon planning' } as const
for (const [ma, tieuDe] of Object.entries(LICH_CUA_TOI)) {
  test(`E2E-60: Lịch của tôi ${ma} trên màn 390 px`, async ({ page }) => {
    await page.setViewportSize({ width: 390, height: 844 })
    await page.addInitScript((ngonNgu) => localStorage.setItem('hotelhr.ngonNgu', ngonNgu), ma)
    await dangNhap(page, 'nvfb.demo')
    await page.goto('/ca-nhan/lich')
    await expect(page.getByRole('heading', { name: tieuDe, level: 1 })).toBeVisible()
    // Không còn nhãn tiếng Việt của trang lịch.
    await expect(page.getByText('Lịch của tôi')).toHaveCount(0)
    // tsconfig.node không có lib DOM ⇒ đọc kích thước qua globalThis.
    const tran = await page.evaluate(() => {
      const g = globalThis as unknown as { document: { documentElement: { scrollWidth: number; clientWidth: number } } }
      return g.document.documentElement.scrollWidth - g.document.documentElement.clientWidth
    })
    expect(tran).toBeLessThanOrEqual(1)
  })
}
