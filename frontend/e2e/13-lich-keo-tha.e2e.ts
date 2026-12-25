import { expect, test } from '@playwright/test'
import { dangNhap } from './tien-ich'
import { guiDonNghi, iso, moHop, ngan, themNgay, thuHaiTuan, vn, xacNhanHop } from './tien-ich-don-tu'

/**
 * E2E-49: NV gửi đơn 2 ngày, dời sang tuần sau trên lịch Gantt bằng bàn phím (thay kéo chuột – cùng đường xử lý `useKeoThaDon`),
 * xác nhận ⇒ đơn ở tuần mới, tổng ngày không đổi; TBP thấy đơn ở tuần mới, không có nút đổi thời gian.
 * Vai trò: nvfb.demo, tbp.demo. Dọn dẹp: DB E2E tạo lại mỗi lượt chạy.
 */
function tuanLienTiep(): Date {
  for (let k = 4; ; k++) {
    const a = thuHaiTuan(k)
    if (iso(thuHaiTuan(k + 1)) === iso(themNgay(a, 7)) && themNgay(a, 8).getMonth() === a.getMonth()) return a
  }
}

test('E2E-49: dời đơn chờ duyệt sang tuần sau trên lịch nghỉ phép', async ({ page }) => {
  const tu = tuanLienTiep()
  const moi = themNgay(tu, 7)
  await dangNhap(page, 'nvfb.demo')
  await guiDonNghi(page, 'Nghỉ phép năm', tu, themNgay(tu, 1))

  await page.goto('/ca-nhan/don?tab=lich')
  const the = page.getByRole('button', { name: /^Nghỉ phép năm · 2 ngày · Chờ duyệt/ })
  for (let i = 0; i < 6 && !(await the.isVisible()); i++) {
    await page.getByRole('button', { name: 'Kỳ sau' }).click()
    await page.waitForTimeout(300)
  }
  await the.focus()
  for (let i = 0; i < 14; i++) await the.press('ArrowRight') // bước nửa ngày (đơn vị tối thiểu của phép năm)
  const n = await moHop(page, () => the.press('Enter'))

  const hop = page.getByRole('dialog').last()
  await expect(hop.getByRole('textbox', { name: 'Từ ngày' })).toHaveValue(vn(moi))
  await expect(hop.getByRole('textbox', { name: 'Đến ngày' })).toHaveValue(vn(themNgay(moi, 1)))
  await xacNhanHop(page, 'Đổi thời gian', n)
  await expect(page.getByRole('button', { name: /^Nghỉ phép năm · 2 ngày · Chờ duyệt/ })).toBeVisible()

  await dangNhap(page, 'tbp.demo')
  await page.goto('/don-tu/nghi-phep')
  const dong = page.getByRole('row').filter({ hasText: /Nguyễn Văn Nhà Hàng/ }).filter({ hasText: ngan(moi) })
  await expect(dong).toBeVisible()
  await dong.click()
  const drawer = page.getByRole('dialog')
  await expect(drawer.getByRole('button', { name: 'Duyệt', exact: true })).toBeVisible()
  await expect(drawer.getByRole('button', { name: 'Đổi thời gian' })).toHaveCount(0)
})
