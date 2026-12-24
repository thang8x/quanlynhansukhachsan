import { expect, test } from '@playwright/test'
import { dangNhap } from './tien-ich'

/**
 * E2E-38: giao diện tiếng Anh / tiếng Pháp trên Dashboard (khối cảnh báo 3E), danh sách và trang in HĐ.
 * Ngôn ngữ lưu ở localStorage `hotelhr.ngonNgu`. Không đổi dữ liệu.
 */
const KY_VONG = {
  en: { canhBao: /Expiry alerts/, danhSach: /Employment contracts within your scope/, xuat: 'Export to Excel', in: 'Print contract for signature' },
  fr: { canhBao: /Alertes d'échéance/, danhSach: /Contrats de travail de votre périmètre/, xuat: 'Exporter vers Excel', in: null },
} as const

for (const [ma, kv] of Object.entries(KY_VONG)) {
  test(`E2E-38: giao diện ${ma}`, async ({ page }) => {
    await page.addInitScript((ngonNgu) => localStorage.setItem('hotelhr.ngonNgu', ngonNgu), ma)
    await dangNhap(page, 'hr.demo')
    await expect(page.getByRole('heading', { name: kv.canhBao })).toBeVisible()

    await page.goto('/nhan-su/hop-dong')
    await expect(page.getByText(kv.danhSach)).toBeVisible()
    await expect(page.getByRole('button', { name: kv.xuat })).toBeVisible()

    await page.getByRole('row', { name: /DEMO10-HD1/ }).click()
    await expect(page.getByRole('dialog', { name: 'DEMO10-HD1' })).toBeVisible()
  })
}
