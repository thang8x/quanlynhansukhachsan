import type { NguonChamCong, TrangThaiNgayCong } from '@/graphql/generated/graphql'
import type { StatusVariant } from '@/types/ui'

/** Tiện ích thuần cho chấm công – đợt 5C (module-5/05 §3.7–3.9). */

/** Màu badge theo trạng thái ngày công (đỏ = cần xử lý, vàng = trễ / sớm, xanh = đủ, xanh dương = nghỉ có lý do). */
export const BIEN_THE_TRANG_THAI: Readonly<Record<TrangThaiNgayCong, StatusVariant>> = {
  DU_CONG: 'success',
  DI_MUON: 'warning',
  VE_SOM: 'warning',
  THIEU_CHAM: 'danger',
  VANG_KHONG_PHEP: 'danger',
  NGHI_PHEP: 'info',
  NGHI_BU: 'info',
  NGHI_LE: 'brass',
}

/** Thứ tự hiển thị thanh lọc trạng thái. */
export const THU_TU_TRANG_THAI: readonly TrangThaiNgayCong[] = [
  'THIEU_CHAM', 'VANG_KHONG_PHEP', 'DI_MUON', 'VE_SOM', 'DU_CONG', 'NGHI_PHEP', 'NGHI_BU', 'NGHI_LE',
]

export const NGUON_LOG: readonly NguonChamCong[] = ['IMPORT_EXCEL', 'MAY_CHAM_CONG', 'NHAP_TAY', 'GIAI_TRINH']

/**
 * Ghép ngày công + giờ `HH:mm` (giờ địa phương trình duyệt) thành ISO UTC. Giờ ra nhỏ hơn hoặc bằng giờ vào
 * (ca qua đêm) ⇒ sang ngày hôm sau khi `sangNgayKhiNhoHon` được truyền.
 */
export function sangUtc(ngay: string, gio: string, sangNgayKhiNhoHon?: string): string {
  const [y = 0, m = 1, d = 1] = ngay.split('-').map(Number)
  const [h = 0, mi = 0] = gio.split(':').map(Number)
  const sangHomSau = sangNgayKhiNhoHon !== undefined && sangNgayKhiNhoHon !== '' && gio <= sangNgayKhiNhoHon
  return new Date(y, m - 1, d + (sangHomSau ? 1 : 0), h, mi).toISOString()
}

/** Kiểm giờ vào / ra (client – backend vẫn kiểm): cần ít nhất một giờ (E8026). Lý do bắt buộc (E7026). */
export function kiemTraGioVaoRa(gioVao: string, gioRa: string, lyDo: string): string | null {
  if (!gioVao && !gioRa) return 'E8026'
  if (!lyDo.trim()) return 'E7026'
  return null
}

/** Giờ địa phương `HH:mm` của thời điểm ISO; khác ngày công ⇒ thêm hậu tố (VD "+1"). Null ⇒ "—". */
export function gioTheoNgayCong(iso: string | null | undefined, ngay: string, hauTo = '+1'): string {
  if (!iso) return '—'
  const d = new Date(iso)
  const gio = `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`
  const ngayLocal = `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
  return ngayLocal > ngay ? `${gio} ${hauTo}` : gio
}

/** Số phút ⇒ "1:05" (giờ:phút) cho cột đi muộn / về sớm; 0 ⇒ "". */
export function phutSangGio(phut: number): string {
  if (phut <= 0) return ''
  return `${Math.floor(phut / 60)}:${String(phut % 60).padStart(2, '0')}`
}

/** Ngày `yyyy-MM-dd` cộng `buoc` ngày (theo lịch, không lệch múi giờ). */
export function ngayKe(ngay: string, buoc: number): string {
  const [y = 0, m = 1, d = 1] = ngay.split('-').map(Number)
  const x = new Date(Date.UTC(y, m - 1, d + buoc))
  return x.toISOString().slice(0, 10)
}

/** Tháng `yyyy-MM` ⇒ { nam, thang }. */
export function tachThang(thang: string): { nam: number; thang: number } {
  const [nam = 0, t = 1] = thang.split('-').map(Number)
  return { nam, thang: t }
}
