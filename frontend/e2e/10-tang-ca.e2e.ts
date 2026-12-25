import { expect, type Page, test } from '@playwright/test'
import { dangNhap } from './tien-ich'
import {
  chonCombo, chonGio, dienNgay, duyetTatCaCua, guiDonNghi, homNay, laNgayLe, ngayLamViecTu, themNgay, moHop, vn, xacNhanHop,
} from './tien-ich-don-tu'

/**
 * E2E-44, E2E-45 – phiếu tăng ca (module-4/07 §4). Lệch kịch bản gốc: phiếu chỉ xác nhận giờ được sau khi đã làm, nên
 * thay "31/12 22:00–06:00" bằng "hôm qua 22:00 → hôm nay 06:00" với hôm nay là ngày lễ (HR thêm ở Cấu hình nếu chưa có).
 * Người lập (TBP) không tự duyệt ⇒ HR duyệt cấp 1 và xác nhận giờ. Dọn dẹp: DB E2E tạo lại mỗi lượt chạy.
 */
const HOM_NAY = homNay()
const HOM_QUA = themNgay(HOM_NAY, -1)

async function lapPhieu(page: Page, dsNv: string[], ngay: Date, tu: string, den: string, nghiBu = false): Promise<void> {
  await page.goto('/don-tu/tang-ca/tao')
  for (const nv of dsNv) await chonCombo(page, 'Nhân viên', new RegExp(nv))
  await dienNgay(page, 'Ngày OT', ngay)
  await chonGio(page, 'Từ giờ', tu)
  await chonGio(page, 'Đến giờ', den)
  if (nghiBu) await page.getByRole('radio', { name: 'Nghỉ bù' }).check()
}

async function xacNhanGioTatCa(page: Page, hoTen: string): Promise<void> {
  await page.goto('/don-tu/tang-ca')
  const dong = page.getByRole('row').filter({ hasText: new RegExp(hoTen) }).filter({ hasText: 'Chờ xác nhận giờ' })
  await dong.first().click()
  const n = await moHop(page, () => page.getByRole('dialog').getByRole('button', { name: 'Xác nhận giờ', exact: true }).click())
  await xacNhanHop(page, 'Xác nhận giờ', n)
}

test('E2E-44: phiếu OT qua đêm sang ngày lễ cho 2 NV – 390%, duyệt, xác nhận, báo cáo', async ({ page }) => {
  await dangNhap(page, 'hr.demo')
  if (!laNgayLe(HOM_NAY)) {
    await page.goto('/don-tu/cau-hinh/ngay-le/tao')
    await dienNgay(page, 'Ngày', HOM_NAY)
    await page.getByRole('textbox', { name: 'Tên ngày lễ' }).fill('Lễ kiểm thử E2E')
    await page.getByRole('button', { name: 'Lưu', exact: true }).first().click()
    await expect(page).not.toHaveURL(/\/tao/)
  }

  await dangNhap(page, 'tbp.demo')
  await lapPhieu(page, ['Hoàng Văn Bar', 'Lê Văn Trưởng Ca'], HOM_QUA, '22:00', '06:00')
  await expect(page.getByText(/390%/).first()).toBeVisible()
  await page.getByRole('button', { name: 'Lập phiếu', exact: true }).first().click()
  await expect(page).toHaveURL(/\/don-tu\/tang-ca$/)

  await dangNhap(page, 'hr.demo')
  await duyetTatCaCua(page, 'Hoàng Văn Bar', 'tang-ca')
  await duyetTatCaCua(page, 'Lê Văn Trưởng Ca', 'tang-ca')
  await xacNhanGioTatCa(page, 'Hoàng Văn Bar')
  await page.getByRole('dialog').getByRole('button', { name: 'Mở chi tiết' }).click()
  await expect(page.getByText(/6h × 390%/).first()).toBeVisible()
  await xacNhanGioTatCa(page, 'Lê Văn Trưởng Ca')

  await page.goto('/don-tu/bao-cao-ot')
  const dong = page.getByRole('row').filter({ hasText: /Hoàng Văn Bar/ })
  await expect(dong).toBeVisible()
  await expect(dong.getByRole('cell').nth(3)).toHaveText('6') // cột "Ngày lễ"
})

test('E2E-45: phiếu nghỉ bù ⇒ xác nhận ⇒ NV nghỉ bù 2 giờ, quỹ còn 2 giờ, thấy nguồn và hạn', async ({ page }) => {
  await dangNhap(page, 'tbp.demo')
  await lapPhieu(page, ['Nguyễn Văn Nhà Hàng'], HOM_QUA, '18:00', '22:00', true)
  await page.getByRole('button', { name: 'Lập phiếu', exact: true }).first().click()
  await expect(page).toHaveURL(/\/don-tu\/tang-ca\/\d+$/)
  const urlPhieu = page.url()

  await dangNhap(page, 'hr.demo')
  await duyetTatCaCua(page, 'Nguyễn Văn Nhà Hàng', 'tang-ca')
  await page.goto(urlPhieu)
  await expect(page.getByText('Sẽ cộng 4 giờ nghỉ bù khi xác nhận giờ.')).toBeVisible()
  await dangNhap(page, 'tbp.demo')
  await xacNhanGioTatCa(page, 'Nguyễn Văn Nhà Hàng')

  await dangNhap(page, 'nvfb.demo')
  const ngay = ngayLamViecTu(themNgay(HOM_NAY, 7))
  await guiDonNghi(page, 'Nghỉ bù', ngay, ngay, { soGio: '2' })
  await dangNhap(page, 'tbp.demo')
  await duyetTatCaCua(page, 'Nguyễn Văn Nhà Hàng')

  await dangNhap(page, 'nvfb.demo')
  await page.goto('/ca-nhan/don?tab=so-du')
  await expect(page.getByRole('region', { name: 'Nghỉ bù' }).getByRole('paragraph').first()).toHaveText(/^2\s*giờ/)
  const nguon = page.getByRole('table', { name: 'Nguồn giờ nghỉ bù' }).getByRole('row').filter({ hasText: /Phiếu tăng ca #\d+/ })
  await expect(nguon).toContainText(vn(HOM_QUA))
  await expect(nguon.getByRole('cell').last()).toHaveText('2')
})
