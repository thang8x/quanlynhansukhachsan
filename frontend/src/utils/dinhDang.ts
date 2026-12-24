/**
 * Định dạng hiển thị theo chuẩn Việt Nam.
 * - Tiền: `1.234.567 ₫` (scalar `Decimal` → number)
 * - Ngày: `dd/MM/yyyy` (scalar `LocalDate` = `yyyy-MM-dd`, `DateTime` = ISO-8601 UTC)
 */

const KHONG_CO_GIA_TRI = '—'

const dinhDangTienVnd = new Intl.NumberFormat('vi-VN', {
  style: 'currency',
  currency: 'VND',
  maximumFractionDigits: 0,
})

const dinhDangSoVn = new Intl.NumberFormat('vi-VN', { maximumFractionDigits: 2 })

type GiaTriSo = number | null | undefined
type GiaTriNgay = string | Date | null | undefined

export function dinhDangTien(giaTri: GiaTriSo): string {
  return giaTri == null || Number.isNaN(giaTri) ? KHONG_CO_GIA_TRI : dinhDangTienVnd.format(giaTri)
}

export function dinhDangSo(giaTri: GiaTriSo): string {
  return giaTri == null || Number.isNaN(giaTri) ? KHONG_CO_GIA_TRI : dinhDangSoVn.format(giaTri)
}

/** Tỷ lệ dạng thập phân (0.125) → `12,5%`. */
export function dinhDangPhanTram(giaTri: GiaTriSo): string {
  return giaTri == null || Number.isNaN(giaTri) ? KHONG_CO_GIA_TRI : `${dinhDangSoVn.format(giaTri * 100)}%`
}

/* ---------- Ô nhập số (WinNumberBox) ---------- */

/** Ký hiệu phân cách của một ngôn ngữ giao diện. */
export interface KyHieuSo {
  nhom: string
  thapPhan: string
}

const THE_NGON_NGU: Readonly<Record<string, string>> = { vi: 'vi-VN', en: 'en-US', fr: 'fr-FR' }
const boNhoKyHieu = new Map<string, KyHieuSo>()

/** Dấu nhóm nghìn / thập phân theo ngôn ngữ (vi `.` `,` · en `,` `.` · fr khoảng trắng hẹp `,`). */
export function kyHieuSo(ngonNgu: string): KyHieuSo {
  const daCo = boNhoKyHieu.get(ngonNgu)
  if (daCo) return daCo
  const phan = new Intl.NumberFormat(THE_NGON_NGU[ngonNgu] ?? ngonNgu).formatToParts(1234567.5)
  const kq = {
    nhom: phan.find((p) => p.type === 'group')?.value ?? '.',
    thapPhan: phan.find((p) => p.type === 'decimal')?.value ?? ',',
  }
  boNhoKyHieu.set(ngonNgu, kq)
  return kq
}

/** Giới hạn phần nguyên để không vượt độ chính xác của `number` (2^53 ≈ 9·10^15). */
const SO_CHU_SO_NGUYEN_TOI_DA = 15

/**
 * Chuỗi người dùng gõ (đã/không nhóm nghìn) → chuỗi số chuẩn (`"1500000"`, `"0.85"`, `"12."` khi đang gõ dở).
 * Bỏ mọi ký tự không phải chữ số; chỉ giữ dấu thập phân đầu tiên và tối đa `soLe` chữ số lẻ.
 */
export function docChuoiSoNhap(chuoi: string, kyHieu: KyHieuSo, tuyChon: { soLe: number; choAm: boolean }): string {
  const am = tuyChon.choAm && chuoi.trimStart().startsWith('-')
  let nguyen = ''
  let le = ''
  let coDauThapPhan = false
  for (const c of chuoi) {
    if (c >= '0' && c <= '9') {
      if (coDauThapPhan) le += c
      else nguyen += c
    } else if (c === kyHieu.thapPhan && tuyChon.soLe > 0 && !coDauThapPhan) {
      coDauThapPhan = true
    }
  }
  nguyen = nguyen.replace(/^0+(?=\d)/, '').slice(0, SO_CHU_SO_NGUYEN_TOI_DA)
  if (coDauThapPhan && nguyen === '') nguyen = '0'
  const so = nguyen + (coDauThapPhan ? `.${le.slice(0, tuyChon.soLe)}` : '')
  return am ? `-${so}` : so
}

const MAU_SO_CHUAN = /^(-?)(\d*)(?:\.(\d*))?$/

/** Chuỗi số chuẩn → chuỗi hiển thị có nhóm nghìn theo ngôn ngữ (`"1500000.5"` → `1.500.000,5` với vi). */
export function dinhDangChuoiSo(chuoi: string, kyHieu: KyHieuSo): string {
  const khop = MAU_SO_CHUAN.exec(chuoi)
  if (!chuoi || !khop) return chuoi
  const [, dau, nguyen = '', le] = khop
  const nhom = nguyen.replace(/\B(?=(\d{3})+(?!\d))/g, kyHieu.nhom)
  return dau + nhom + (le === undefined ? '' : kyHieu.thapPhan + le)
}

/** Làm tròn tránh sai số dấu phẩy động khi tăng/giảm theo bước (0.1 + 0.2). */
export function lamTronSo(so: number, soLe: number): number {
  return Number(so.toFixed(Math.max(0, soLe)))
}

const MAU_LOCAL_DATE =/^(\d{4})-(\d{2})-(\d{2})$/

/**
 * Chuyển giá trị ngày về `Date` theo giờ địa phương.
 * `LocalDate` (`yyyy-MM-dd`) được dựng thủ công để không bị lệch ngày do múi giờ.
 */
export function chuyenThanhNgay(giaTri: GiaTriNgay): Date | null {
  if (giaTri == null || giaTri === '') return null
  if (giaTri instanceof Date) return Number.isNaN(giaTri.getTime()) ? null : giaTri

  const khop = MAU_LOCAL_DATE.exec(giaTri)
  const ngay = khop
    ? new Date(Number(khop[1]), Number(khop[2]) - 1, Number(khop[3]))
    : new Date(giaTri)
  return Number.isNaN(ngay.getTime()) ? null : ngay
}

const hai = (so: number): string => String(so).padStart(2, '0')

/** `dd/MM/yyyy` */
export function dinhDangNgay(giaTri: GiaTriNgay): string {
  const ngay = chuyenThanhNgay(giaTri)
  if (!ngay) return KHONG_CO_GIA_TRI
  return `${hai(ngay.getDate())}/${hai(ngay.getMonth() + 1)}/${ngay.getFullYear()}`
}

/** `dd/MM/yyyy HH:mm` theo giờ máy người dùng. */
export function dinhDangNgayGio(giaTri: GiaTriNgay): string {
  const ngay = chuyenThanhNgay(giaTri)
  if (!ngay) return KHONG_CO_GIA_TRI
  return `${dinhDangNgay(ngay)} ${hai(ngay.getHours())}:${hai(ngay.getMinutes())}`
}

/** `Date` → `yyyy-MM-dd` để gửi lên scalar `LocalDate`. */
export function sangLocalDate(ngay: Date): string {
  return `${ngay.getFullYear()}-${hai(ngay.getMonth() + 1)}-${hai(ngay.getDate())}`
}

const MAU_NGAY_NHAP = /^(\d{1,2})[/.-](\d{1,2})[/.-](\d{4})$/

/**
 * Đọc ngày người dùng gõ (`d/M/yyyy`, cho phép `.` hoặc `-`) → `yyyy-MM-dd`.
 * Trả null khi sai định dạng hoặc ngày không tồn tại (VD 31/02/2026).
 */
export function docNgayNhap(chuoi: string): string | null {
  const khop = MAU_NGAY_NHAP.exec(chuoi.trim())
  if (!khop) return null
  const [ngay, thang, nam] = [Number(khop[1]), Number(khop[2]), Number(khop[3])]
  const d = new Date(nam, thang - 1, ngay)
  return d.getFullYear() === nam && d.getMonth() === thang - 1 && d.getDate() === ngay ? sangLocalDate(d) : null
}
