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

const MAU_LOCAL_DATE = /^(\d{4})-(\d{2})-(\d{2})$/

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
