import { expect, test } from '@playwright/test'
import { MIME_DOCX, taoDocx } from './docx-toi-thieu'
import { dangNhap } from './tien-ich'

/**
 * E2E-34: HR tải mẫu mới có trường lạ ⇒ cảnh báo W6003 (mẫu vẫn lưu) → sao chép trường đúng từ bảng trường trộn
 * → tải phiên bản 2 đã sửa ⇒ hết trường lạ.
 * Tiền điều kiện: dữ liệu mẫu (mẫu chuẩn đã có). Vai trò: hr.demo (MAU_VAN_BAN.QUAN_LY).
 * Dữ liệu: tệp .docx sinh lúc chạy (`docx-toi-thieu.ts`), không đặt mặc định ⇒ không ảnh hưởng E2E in ký.
 * Dọn dẹp: DB E2E tạo lại ở lần chạy sau.
 */
const TEN_MAU = 'Mẫu E2E trường lạ'

test('E2E-34: tải mẫu có trường lạ → W6003 → sao chép trường → phiên bản 2', async ({ page, context }) => {
  await context.grantPermissions(['clipboard-read', 'clipboard-write'])
  await dangNhap(page, 'hr.demo')
  await page.goto('/nhan-su/hop-dong/cau-hinh?tab=mau-van-ban')
  await page.getByRole('button', { name: 'Tải mẫu mới' }).click()
  await expect(page).toHaveURL(/\/mau-van-ban\/tao$/)

  await page.getByRole('textbox', { name: 'Tên mẫu' }).fill(TEN_MAU)
  await page.locator('input[type="file"]').setInputFiles({
    name: 'mau-truong-la.docx', mimeType: MIME_DOCX,
    buffer: taoDocx(['Họ và tên: {{NLD.HoTen}}', 'Sở thích: {{NLD.SoThich}}']),
  })
  await page.getByRole('button', { name: 'Lưu', exact: true }).click()

  await expect(page.getByText('Mẫu có trường không nhận diện: NLD.SoThich', { exact: false })).toBeVisible()
  await expect(page.getByRole('heading', { name: TEN_MAU, level: 1 })).toBeVisible()
  await expect(page.getByText('Trường không nhận diện:', { exact: true })).toBeVisible()

  await page.getByRole('button', { name: 'Sao chép NLD.HoTen', exact: true }).click()
  await expect(page.getByText('Đã sao chép trường {{NLD.HoTen}}.')).toBeVisible()
  expect(await page.evaluate(() => navigator.clipboard.readText())).toBe('{{NLD.HoTen}}')

  await page.locator('input[type="file"]').setInputFiles({
    name: 'mau-truong-la-v2.docx', mimeType: MIME_DOCX,
    buffer: taoDocx(['Họ và tên: {{NLD.HoTen}}', 'Ngày sinh: {{NLD.NgaySinh}}']),
  })
  await page.getByRole('textbox', { name: 'Nội dung thay đổi' }).fill('Bỏ trường lạ NLD.SoThich')
  await page.getByRole('button', { name: 'Tải lên', exact: true }).click()

  await expect(page.getByText(`Đã tải lên mẫu ${TEN_MAU} phiên bản 2.`)).toBeVisible()
  await expect(page.getByText('v2', { exact: true })).toBeVisible()
  await expect(page.getByText('Trường không nhận diện:', { exact: true })).toHaveCount(0)
})
