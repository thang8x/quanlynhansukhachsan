import { expect, type Locator, type Page } from '@playwright/test'

/**
 * Tiện ích E2E Module 4 (T4F.1). Ngày tính tương đối từ hôm nay (giờ máy chạy = Asia/Ho_Chi_Minh như API E2E),
 * tránh tuần có ngày lễ của dữ liệu mẫu (backend `NgayLeMau`). Nhãn theo i18n `vi`.
 */

/** Ngày lễ âm lịch dữ liệu mẫu 2026–2028 (khớp `NgayLeMau.cs`); lễ dương lịch tính theo năm. */
const LE_AM_LICH = [
  '2026-02-16', '2026-02-17', '2026-02-18', '2026-02-19', '2026-02-20', '2026-04-26', '2026-04-27', '2026-09-01',
  '2027-02-05', '2027-02-06', '2027-02-07', '2027-02-08', '2027-02-09', '2027-04-16', '2027-09-03',
  '2028-01-25', '2028-01-26', '2028-01-27', '2028-01-28', '2028-01-29', '2028-04-04', '2028-09-01',
]

export function iso(d: Date): string {
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
}
/** Định dạng hiển thị / nhập của WinDatePicker. */
export function vn(d: Date): string {
  return `${String(d.getDate()).padStart(2, '0')}/${String(d.getMonth() + 1).padStart(2, '0')}/${d.getFullYear()}`
}
export function homNay(): Date {
  const d = new Date()
  return new Date(d.getFullYear(), d.getMonth(), d.getDate())
}
export function themNgay(d: Date, n: number): Date {
  return new Date(d.getFullYear(), d.getMonth(), d.getDate() + n)
}
export function laNgayLe(d: Date): boolean {
  const s = iso(d)
  const md = s.slice(5)
  return ['01-01', '04-30', '05-01', '09-02'].includes(md) || LE_AM_LICH.includes(s)
}

function thuHai(d: Date): Date {
  return themNgay(d, (8 - d.getDay()) % 7) // Chủ nhật = 0 ⇒ +1; thứ Hai ⇒ +0
}
function tuanCoLe(thu2: Date): boolean {
  return Array.from({ length: 7 }, (_, i) => themNgay(thu2, i)).some(laNgayLe)
}

/**
 * Thứ Hai của tuần thứ `k` (0, 1, 2…) trong chuỗi tuần không có ngày lễ, bắt đầu từ max(hôm nay + 14, 1/4 năm nay).
 * Đơn trong 1/4 – 31/12 trừ quỹ năm nay; nếu tràn sang tháng 1–3 năm sau thì trừ phép tồn năm nay ⇒ luôn xem số dư năm nay.
 */
export function thuHaiTuan(k: number): Date {
  const hn = homNay()
  const nen = new Date(Math.max(themNgay(hn, 14).getTime(), new Date(hn.getFullYear(), 3, 1).getTime()))
  let d = thuHai(nen)
  let dem = -1
  for (;;) {
    if (!tuanCoLe(d) && ++dem === k) return d
    d = themNgay(d, 7)
  }
}

/** Ngày đầu tiên ≥ `tu` là thứ Hai–thứ Bảy và không phải ngày lễ. */
export function ngayLamViecTu(tu: Date): Date {
  let d = tu
  while (d.getDay() === 0 || laNgayLe(d)) d = themNgay(d, 1)
  return d
}

export async function chonCombo(page: Page | Locator, nhan: string, luaChon: string | RegExp): Promise<void> {
  const o = page.getByRole('combobox', { name: nhan })
  await o.click()
  await page.getByRole('option', { name: luaChon }).first().click()
}
export async function dienNgay(page: Page | Locator, nhan: string, d: Date): Promise<void> {
  const o = page.getByRole('textbox', { name: nhan, exact: true })
  await o.fill(vn(d))
  await o.blur()
}
export async function chonGio(page: Page | Locator, nhan: string, gio: string): Promise<void> {
  const o = page.getByRole('combobox', { name: nhan })
  await o.click()
  await o.fill(gio)
  await page.getByRole('option', { name: gio, exact: true }).click()
}

/** Bấm nút cuối trang form; form chỉ hỏi xác nhận (cùng nhãn) khi có cảnh báo, không có thì gửi thẳng và rời trang. */
export async function guiForm(page: Page, nhan: string): Promise<void> {
  const ds = page.getByRole('dialog')
  const truoc = await ds.count()
  const url = page.url()
  await page.getByRole('button', { name: nhan, exact: true }).first().click()
  await expect.poll(async () => (await ds.count()) > truoc || page.url() !== url).toBe(true)
  if ((await ds.count()) > truoc) await xacNhanHop(page, nhan, truoc)
}

/** Gửi đơn nghỉ của chính mình (form cá nhân). `soGio` cho loại tính theo giờ; `lyDo` bắt buộc khi hồi tố. */
export async function guiDonNghi(page: Page, loai: string, tu: Date, den: Date, opt: { soGio?: string; lyDo?: string } = {}): Promise<void> {
  await page.goto('/ca-nhan/don/nghi-phep/tao')
  await chonCombo(page, 'Loại nghỉ', loai)
  await dienNgay(page, 'Từ ngày', tu)
  await dienNgay(page, 'Đến ngày', den)
  if (opt.soGio) {
    const o = page.getByRole('textbox', { name: 'Số giờ' })
    await o.fill(opt.soGio)
    await o.blur()
  }
  if (opt.lyDo) await page.getByRole('textbox', { name: 'Lý do' }).fill(opt.lyDo)
  await expect(page.getByText(/^Tổng /)).toBeVisible()
  await guiForm(page, 'Gửi đơn')
  await expect(page).not.toHaveURL(/\/tao/)
}

/** Duyệt mọi đơn đang chờ của một NV ở hộp "Duyệt đơn" (tab nghỉ phép / tăng ca). */
export async function duyetTatCaCua(page: Page, hoTen: string, tab: 'nghi-phep' | 'tang-ca' = 'nghi-phep'): Promise<void> {
  await page.goto(`/don-tu/duyet?loai=${tab}`)
  const panel = page.getByRole('tabpanel')
  const o = panel.getByRole('checkbox', { name: `Chọn đơn của ${hoTen}` })
  await expect(o.first()).toBeVisible()
  for (const c of await o.all()) await c.check()
  const n = await moHop(page, () => panel.getByRole('button', { name: /^Duyệt đã chọn/ }).click())
  await xacNhanHop(page, 'Duyệt', n)
  await expect(panel.getByRole('checkbox', { name: `Chọn đơn của ${hoTen}` })).toHaveCount(0)
}

/** Số "Đã dùng" trên thẻ phép năm của "Đơn của tôi" (năm hiện tại). */
export async function phepDaDung(page: Page): Promise<number> {
  await page.goto('/ca-nhan/don')
  const the = page.getByRole('region', { name: `Phép năm ${homNay().getFullYear()}` })
  const s = (await the.getByText(/^Đã dùng /).textContent()) ?? ''
  return Number(s.replace('Đã dùng', '').trim().replace(/\./g, '').replace(',', '.'))
}

/** Ngày dạng "dd/mm" như cột "Từ – đến" của danh sách đơn / phiếu. */
export function ngan(d: Date): string {
  return vn(d).slice(0, 5)
}

/** Mở "Đơn của tôi" ở năm của ngày `d` (danh sách đơn lọc theo năm phép đang chọn). */
export async function moDonCuaToi(page: Page, d: Date, tab?: string): Promise<void> {
  await page.goto(tab ? `/ca-nhan/don?tab=${tab}` : '/ca-nhan/don')
  if (d.getFullYear() !== homNay().getFullYear()) await chonCombo(page, 'Năm phép', `Năm phép ${d.getFullYear()}`)
}

/**
 * Mở một hộp thoại bằng `mo()` và chờ số dialog tăng 1; trả số dialog trước khi mở để `xacNhanHop` biết lúc nào đã đóng.
 * Không dùng `dialog.last().toBeHidden()` vì sau khi đóng, `.last()` trỏ sang drawer bên dưới.
 */
export async function moHop(page: Page, mo: () => Promise<void>): Promise<number> {
  const ds = page.getByRole('dialog')
  const truoc = await ds.count()
  await mo()
  await expect(ds).toHaveCount(truoc + 1)
  return truoc
}

/** Bấm nút xác nhận ở hộp thoại trên cùng tới khi nó đóng (bấm lại nếu hộp bỏ qua lần bấm vì xem trước còn đang tính). */
export async function xacNhanHop(page: Page, nhan: string, conLai: number): Promise<void> {
  const ds = page.getByRole('dialog')
  await expect(async () => {
    if ((await ds.count()) > conLai) await ds.last().getByRole('button', { name: nhan, exact: true }).click({ timeout: 2_000 })
    await expect.poll(() => ds.count(), { timeout: 3_000 }).toBeLessThanOrEqual(conLai) // drawer có thể đóng theo
  }).toPass({ timeout: 20_000 })
}
