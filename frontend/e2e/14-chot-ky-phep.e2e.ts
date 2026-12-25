import { expect, test } from '@playwright/test'
import { dangNhap } from './tien-ich'
import { chonCombo, homNay, moHop, xacNhanHop } from './tien-ich-don-tu'

/**
 * E2E-50 (v0.13): kỳ phép năm trước đã chốt năm (dữ liệu mẫu), hạn tồn 31/3 đã qua ⇒ HR chốt tồn, chọn kỳ lương mở,
 * tổng quy đổi khớp xem trước; NV mẫu không còn phép tồn. Trước 1/4 hạn tồn chưa qua ⇒ bỏ qua có lý do.
 * Vai trò: hr.demo, nvfb.demo. Dọn dẹp: DB E2E tạo lại mỗi lượt chạy (thay cho "mở lại kỳ").
 */
const hn = homNay()
const NAM_TRUOC = hn.getFullYear() - 1

test('E2E-50: chốt tồn phép năm trước', async ({ page }) => {
  test.skip(hn < new Date(hn.getFullYear(), 3, 1), 'Hạn tồn 31/3 chưa qua – chốt tồn chưa được phép.')
  await dangNhap(page, 'hr.demo')
  await page.goto('/don-tu/cau-hinh?tab=ky-phep')
  const dong = page.getByRole('row').filter({ hasText: String(NAM_TRUOC) })
  await expect(dong.getByText('Đã chốt năm')).toBeVisible()
  await dong.getByRole('button', { name: 'Chốt tồn' }).click()

  const tong = page.getByText(/^Quy đổi .+ ngày$/)
  await expect(tong).toBeVisible()
  const quyDoi = ((await tong.textContent()) ?? '').replace('Quy đổi', '').replace('ngày', '').trim()
  expect(Number(quyDoi.replace(',', '.'))).toBeGreaterThan(0)
  await chonCombo(page, 'Kỳ lương nhận quy đổi', /^Tháng /)
  const n = await moHop(page, () => page.getByRole('button', { name: 'Chốt', exact: true }).first().click())
  await xacNhanHop(page, 'Chốt', n)

  await expect(page).toHaveURL(/tab=ky-phep/)
  const sau = page.getByRole('row').filter({ hasText: String(NAM_TRUOC) })
  await expect(sau.getByText('Đã chốt tồn')).toBeVisible()
  await expect(sau).toContainText(quyDoi)

  await dangNhap(page, 'nvfb.demo')
  await page.goto('/ca-nhan/don')
  await expect(page.getByRole('region', { name: `Phép tồn ${NAM_TRUOC}` }).getByText('Không có phép tồn')).toBeVisible()
})
