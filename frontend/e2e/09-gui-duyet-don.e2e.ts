import { expect, test } from '@playwright/test'
import { dangNhap } from './tien-ich'
import { duyetTatCaCua, guiDonNghi, moDonCuaToi, ngan, phepDaDung, themNgay, moHop, thuHaiTuan, xacNhanHop } from './tien-ich-don-tu'

/**
 * E2E-41..43 – gửi / duyệt / từ chối / hủy đơn nghỉ phép (module-4/07 §4).
 * Vai trò: nvfb.demo (DEMO02 – Nhà hàng, F&B), tbp.demo (TBP F&B), gm.demo. Dữ liệu: số dư đầu kỳ 12 ngày (seed 4F).
 * Ngày: tuần không có lễ, tính từ hôm nay (tien-ich-don-tu). Dọn dẹp: DB E2E tạo lại mỗi lượt chạy.
 */
const NV = 'Nguyễn Văn Nhà Hàng'

test('E2E-41: NV gửi phép 2 ngày, TBP duyệt ⇒ số dư giảm 2', async ({ page }) => {
  await dangNhap(page, 'nvfb.demo')
  const truoc = await phepDaDung(page)
  const tu = thuHaiTuan(0)
  await guiDonNghi(page, 'Nghỉ phép năm', tu, themNgay(tu, 1))

  await dangNhap(page, 'tbp.demo')
  await duyetTatCaCua(page, NV)

  await dangNhap(page, 'nvfb.demo')
  expect(await phepDaDung(page)).toBe(truoc + 2)
  await moDonCuaToi(page, tu)
  await expect(page.getByRole('row').filter({ hasText: ngan(tu) }).getByText('Đã duyệt')).toBeVisible()
})

test('E2E-42: đơn 6 ngày qua TBP rồi GM', async ({ page }) => {
  await dangNhap(page, 'nvfb.demo')
  const tu = thuHaiTuan(1)
  await guiDonNghi(page, 'Nghỉ phép năm', tu, themNgay(tu, 5)) // thứ Hai – thứ Bảy (xoay ca)

  await dangNhap(page, 'tbp.demo')
  await duyetTatCaCua(page, NV)

  await dangNhap(page, 'nvfb.demo')
  await moDonCuaToi(page, tu)
  const dong = page.getByRole('row').filter({ hasText: ngan(tu) })
  await expect(dong.getByText('Chờ GM duyệt')).toBeVisible()

  await dangNhap(page, 'gm.demo')
  await duyetTatCaCua(page, NV)

  await dangNhap(page, 'nvfb.demo')
  await moDonCuaToi(page, tu)
  await expect(dong.getByText('Đã duyệt')).toBeVisible()
})

test('E2E-43: TBP từ chối có lý do; gửi lại rồi NV tự hủy ⇒ số dư hoàn đủ', async ({ page }) => {
  await dangNhap(page, 'nvfb.demo')
  const truoc = await phepDaDung(page)
  const tu = thuHaiTuan(2)
  await guiDonNghi(page, 'Nghỉ phép năm', tu, tu)

  await dangNhap(page, 'tbp.demo')
  await page.goto('/don-tu/duyet')
  await page.getByRole('tabpanel').getByRole('row').filter({ hasText: new RegExp(NV) }).click()
  const n1 = await moHop(page, () => page.getByRole('dialog').getByRole('button', { name: 'Từ chối', exact: true }).click())
  const hop = page.getByRole('dialog').last()
  await hop.getByRole('textbox', { name: 'Lý do' }).fill('Bộ phận thiếu người ngày này')
  await xacNhanHop(page, 'Từ chối', n1)

  await dangNhap(page, 'nvfb.demo')
  await guiDonNghi(page, 'Nghỉ phép năm', tu, tu)
  await moDonCuaToi(page, tu)
  await page.getByRole('row').filter({ hasText: /Chờ duyệt/ }).filter({ hasText: ngan(tu) }).click()
  const n2 = await moHop(page, () => page.getByRole('dialog').getByRole('button', { name: 'Hủy đơn', exact: true }).click())
  await xacNhanHop(page, 'Hủy đơn', n2)

  expect(await phepDaDung(page)).toBe(truoc)
  const the = page.getByRole('region', { name: /^Phép năm / })
  await expect(the.getByText('Chờ duyệt 0')).toBeVisible()
})
