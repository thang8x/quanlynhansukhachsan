import { expect, test, type Page } from '@playwright/test'
import { dangNhap } from './tien-ich'
import { dienNgay, homNay } from './tien-ich-don-tu'
import { MIME_XLSX, taoXlsx } from './xlsx-toi-thieu'

/**
 * E2E Module 6 – đợt 6A (module-6/07 E2E-M6-01..04; kịch bản: docs/tests/module-6/luong-6a/01-kich-ban-e2e.md).
 * Vai trò kt.demo. Dữ liệu: seed khoản / tham số lương, kỳ lương tháng này Mở, NV DEMO02 / DEMO03. DB E2E tạo lại mỗi lượt.
 */
const NV = 'Nguyễn Văn Nhà Hàng'
const TIEU_DE_FILE = ['MaNhanVien', 'MaKhoan', 'SoTien', 'GhiChu', 'KyGoc']

function kyNay(): string {
  const h = homNay()
  return `${String(h.getMonth() + 1).padStart(2, '0')}/${h.getFullYear()}`
}

async function moKyNay(page: Page): Promise<void> {
  await page.goto('/luong/bang-luong')
  await page.getByRole('row').filter({ hasText: kyNay() }).first().click()
  await expect(page.getByRole('heading', { level: 1, name: `Kỳ ${kyNay()}` })).toBeVisible()
  // Từ 6B tab mặc định là "Bảng lương" – biến động nằm ở tab riêng.
  await page.getByRole('tab', { name: 'Biến động' }).click()
}

test('E2E-M6-01: thêm, sửa khoản lương và dùng khi nhập biến động', async ({ page }) => {
  await dangNhap(page, 'kt.demo')
  await page.goto('/luong/cau-hinh')
  await page.getByRole('button', { name: 'Thêm khoản' }).click()
  const tao = page.getByRole('dialog', { name: 'Thêm khoản' })
  await tao.getByRole('textbox', { name: 'Mã khoản' }).fill('phu_cap_tet')
  await tao.getByRole('textbox', { name: 'Tên khoản' }).fill('Phụ cấp Tết')
  await tao.getByRole('button', { name: 'Lưu', exact: true }).click()
  await expect(page.getByText('Đã lưu khoản lương Phụ cấp Tết.')).toBeVisible()
  await expect(tao).toBeHidden()

  const dong = page.getByRole('row').filter({ hasText: 'PHU_CAP_TET' })
  await dong.getByRole('button', { name: 'Sửa' }).click()
  const sua = page.getByRole('dialog', { name: /Sửa khoản lương/ })
  await sua.getByRole('textbox', { name: 'Tên khoản' }).fill('Phụ cấp Tết âm lịch')
  await sua.getByRole('button', { name: 'Lưu', exact: true }).click()
  await expect(sua).toBeHidden()
  await expect(dong).toContainText('Phụ cấp Tết âm lịch')

  await moKyNay(page)
  await page.getByRole('button', { name: 'Thêm biến động' }).click()
  const form = page.getByRole('dialog', { name: 'Thêm biến động' })
  await form.getByRole('combobox', { name: 'Khoản', exact: true }).click()
  await expect(page.getByRole('option', { name: /Phụ cấp Tết âm lịch/ })).toBeVisible()
})

test('E2E-M6-02: thêm giá trị tham số hiệu lực tháng sau', async ({ page }) => {
  const h = homNay()
  const dauThangSau = new Date(h.getFullYear(), h.getMonth() + 1, 1)
  await dangNhap(page, 'kt.demo')
  await page.goto('/luong/cau-hinh?tab=tham-so')
  await page.getByRole('row').filter({ hasText: 'THUE_GIAM_TRU_NPT' }).click()
  const dr = page.getByRole('dialog', { name: 'Giảm trừ người phụ thuộc' })
  await dr.getByRole('textbox', { name: 'Giá trị mới' }).fill('6500000')
  await dienNgay(dr, 'Ngày hiệu lực', dauThangSau)
  await dr.getByRole('button', { name: 'Lưu', exact: true }).click()
  await expect(page.getByText('Đã lưu giá trị mới cho Giảm trừ người phụ thuộc.')).toBeVisible()
  await expect(dr).toBeHidden()

  await page.getByRole('row').filter({ hasText: 'THUE_GIAM_TRU_NPT' }).click()
  const lichSu = page.getByRole('dialog', { name: 'Giảm trừ người phụ thuộc' }).getByRole('listitem')
  await expect(lichSu.filter({ hasText: /6\.500\.000/ })).toContainText(
    `01/${String(dauThangSau.getMonth() + 1).padStart(2, '0')}/${dauThangSau.getFullYear()}`)
  expect(await lichSu.count()).toBeGreaterThanOrEqual(2)
})

test('E2E-M6-03: nhập tay biến động, tổng theo khoản, xóa', async ({ page }) => {
  await dangNhap(page, 'kt.demo')
  await moKyNay(page)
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
  await expect(form).toBeHidden()

  const dong = page.getByRole('row').filter({ hasText: NV })
  await expect(dong).toContainText('Thưởng')
  await expect(page.getByLabel('Tổng theo khoản')).toContainText(/Thưởng\s*1\.000\.000/)

  await dong.getByRole('button', { name: 'Xóa' }).click()
  // WinDialog chưa gắn aria-labelledby ⇒ chọn theo nội dung.
  const hop = page.getByRole('dialog').filter({ hasText: 'Xóa biến động Thưởng của' })
  await hop.getByRole('button', { name: 'Xóa', exact: true }).click()
  await expect(page.getByText('Đã xóa biến động lương.')).toBeVisible()
  await expect(page.getByText('Chưa có biến động')).toBeVisible()
})

test('E2E-M6-04: import có dòng lỗi ⇒ sửa tệp ⇒ ghi đủ dòng', async ({ page }) => {
  await dangNhap(page, 'kt.demo')
  await moKyNay(page)
  await page.getByRole('button', { name: 'Import Excel' }).click()
  const modal = page.getByRole('dialog', { name: 'Import biến động lương' })
  const tep = modal.locator('input[type="file"]')

  await tep.setInputFiles({ name: 'bien-dong-loi.xlsx', mimeType: MIME_XLSX, buffer: taoXlsx([
    TIEU_DE_FILE, ['DEMO02', 'THUONG', '500000', 'Thưởng E2E', ''], ['DEMO03', 'KHONG_CO', '200000', '', ''],
  ]) })
  await modal.getByRole('button', { name: 'Kiểm tra' }).click()
  await expect(modal.getByText('1/2 dòng hợp lệ')).toBeVisible()
  const loi = modal.getByRole('row').filter({ hasText: 'Mã khoản không tồn tại hoặc đã ngừng dùng.' })
  await expect(loi.getByRole('cell').first()).toHaveText('3')
  await expect(modal.getByText('Tệp còn dòng lỗi')).toBeVisible()
  await expect(modal.getByRole('button', { name: /^Ghi \d+ dòng$/ })).toBeDisabled()

  await tep.setInputFiles({ name: 'bien-dong-dung.xlsx', mimeType: MIME_XLSX, buffer: taoXlsx([
    TIEU_DE_FILE, ['DEMO02', 'THUONG', '500000', 'Thưởng E2E', ''], ['DEMO03', 'TAM_UNG', '200000', '', ''],
  ]) })
  await modal.getByRole('button', { name: 'Kiểm tra' }).click()
  await expect(modal.getByText('Tất cả dòng hợp lệ – bấm Ghi để lưu.')).toBeVisible()
  await modal.getByRole('button', { name: 'Ghi 2 dòng' }).click()
  await expect(page.getByText('Đã ghi 2 dòng biến động từ tệp.')).toBeVisible()
  await expect(modal).toBeHidden()
  await expect(page.getByRole('row').filter({ hasText: 'Import Excel' })).toHaveCount(2)
})
