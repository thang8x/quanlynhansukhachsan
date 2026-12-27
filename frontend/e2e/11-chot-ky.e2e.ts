import { expect, type Page, test } from '@playwright/test'
import { dangNhap } from './tien-ich'
import { chonCombo, dienNgay, duyetTatCaCua, guiDonNghi, homNay, ngayLamViecTu, themNgay } from './tien-ich-don-tu'

/**
 * E2E-46 chốt kỳ đơn từ (tháng trước – mặc định của màn) và E2E-48 ngôn ngữ (en / fr) trên form gửi đơn + thông báo E7005
 * của kỳ vừa chốt. Vai trò: nvfb.demo, tbp.demo, hr.demo. Dọn dẹp: DB E2E tạo lại mỗi lượt chạy.
 */
const hn = homNay()
const NGAY_1 = ngayLamViecTu(new Date(hn.getFullYear(), hn.getMonth() - 1, 2))
const NGAY_2 = ngayLamViecTu(themNgay(NGAY_1, 1))
const LY_DO_HOI_TO = 'Bổ sung đơn nghỉ đã nghỉ'

/** Chốt kỳ tháng trước (mặc định của màn) từ Bảng công: nhập lý do khi được yêu cầu, xác nhận lại khi có cảnh báo Q8002. */
async function chotQuaBangCong(page: Page): Promise<void> {
  await page.goto('/cham-cong/bang-cong')
  await page.getByRole('main').getByRole('button', { name: 'Chốt bảng công', exact: true }).click()
  const hop = page.getByRole('dialog', { name: /^Chốt bảng công kỳ/ })
  await expect(hop).toBeVisible()
  const lyDo = hop.getByRole('textbox', { name: /Lý do chốt/ })
  await expect(async () => {
    if (await lyDo.isVisible() && !(await lyDo.inputValue())) await lyDo.fill('E2E – chốt khi quá hạn xác nhận bộ phận')
    if (await hop.isVisible()) await hop.getByRole('button', { name: 'Chốt bảng công', exact: true }).click({ timeout: 2_000 })
    await expect(hop).toBeHidden({ timeout: 3_000 })
  }).toPass({ timeout: 30_000 })
}

async function dienDonHoiTo(page: Page, nhan: { loai: string; tu: string; den: string }, ngay: Date): Promise<void> {
  await page.goto('/ca-nhan/don/nghi-phep/tao')
  await chonCombo(page, nhan.loai, 'Nghỉ phép năm')
  await dienNgay(page, nhan.tu, ngay)
  await dienNgay(page, nhan.den, ngay)
}

test('E2E-46: chốt kỳ bị chặn khi còn đơn chờ, duyệt hết rồi chốt, đơn vào kỳ đã chốt bị từ chối', async ({ page }) => {
  await dangNhap(page, 'nvfb.demo')
  await guiDonNghi(page, 'Nghỉ phép năm', NGAY_1, NGAY_1, { lyDo: LY_DO_HOI_TO })

  await dangNhap(page, 'hr.demo')
  await page.goto('/don-tu/ky')
  const chot = page.getByRole('button', { name: 'Chốt kỳ', exact: true })
  await expect(page.getByRole('link', { name: /^1\s*Đơn \/ phiếu chờ duyệt/ })).toBeVisible()
  await expect(chot).toBeDisabled()

  await dangNhap(page, 'tbp.demo')
  await duyetTatCaCua(page, 'Nguyễn Văn Nhà Hàng')

  await dangNhap(page, 'hr.demo')
  await page.goto('/don-tu/ky')
  await expect(page.getByText('Không còn việc dở – có thể chốt kỳ.')).toBeVisible()
  // Từ 5D chốt kỳ hợp nhất với bảng công: quá hạn xác nhận bộ phận ⇒ chốt ở màn Bảng công kèm lý do (phương án b, TIEN_DO 2026-12-27).
  await chotQuaBangCong(page)
  await page.goto('/don-tu/ky')
  await expect(page.getByText('Đã chốt', { exact: true }).first()).toBeVisible()
  await expect(page.getByRole('table')).toContainText('Nguyễn Văn Nhà Hàng')

  await dangNhap(page, 'nvfb.demo')
  await dienDonHoiTo(page, { loai: 'Loại nghỉ', tu: 'Từ ngày', den: 'Đến ngày' }, NGAY_2)
  await expect(page.getByText('Có ngày thuộc kỳ đơn từ đã chốt – không thay đổi được.').first()).toBeVisible()
})

const NGON_NGU = {
  en: { tieuDe: 'Request leave', loai: 'Leave type', tu: 'From', den: 'To', loi: 'Some days belong to a closed request period – cannot be changed.' },
  fr: {
    tieuDe: 'Demander un congé', loai: 'Type de congé', tu: 'Du', den: 'Au',
    loi: 'Certains jours appartiennent à une période clôturée – modification impossible.',
  },
} as const

for (const [ma, kv] of Object.entries(NGON_NGU)) {
  test(`E2E-48: form gửi đơn và thông báo bằng ${ma}`, async ({ page }) => {
    await page.addInitScript((ngonNgu) => localStorage.setItem('hotelhr.ngonNgu', ngonNgu), ma)
    await dangNhap(page, 'nvfb.demo')
    await dienDonHoiTo(page, kv, NGAY_2)
    await expect(page.getByRole('heading', { name: kv.tieuDe })).toBeVisible()
    await expect(page.getByText(kv.loi).first()).toBeVisible()
    // Chỉ xét vùng form của view: tiêu đề layout (route.meta) và sidebar chưa i18n – tồn tại chung toàn ứng dụng.
    const form = page.getByRole('main')
    await expect(form.getByText(/^(Loại nghỉ|Từ ngày|Đến ngày|Xem trước|Lý do)\*?$/)).toHaveCount(0)
    await expect(form.getByRole('button', { name: 'Gửi đơn', exact: true })).toHaveCount(0)
  })
}
