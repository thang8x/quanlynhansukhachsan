import type { PhanDoanOtFieldsFragment, TrangThaiDon } from '@/graphql/generated/graphql'
import type { StatusVariant } from '@/types/ui'
import { BIEN_THE_TRANG_THAI_DON } from '@/utils/donNghi'

/** Tiện ích thuần cho phiếu tăng ca (đợt 4D – module-4/05 §3.4–§3.5, §4). */

/** Ngưỡng cảnh báo trần (OT_CANH_BAO_TY_LE mặc định 80%). */
export const NGUONG_CANH_BAO_TRAN = 0.8

/** Tỷ lệ đã dùng so với trần (0 khi trần ≤ 0). */
export function tyLeTran(gio: number, tran: number): number {
  return tran > 0 ? gio / tran : 0
}

/** Màu thanh trần: < 80% trung tính, 80–100% cảnh báo, > 100% nguy hiểm (05 §3.4). */
export function bienTheTran(gio: number, tran: number): StatusVariant {
  const r = tyLeTran(gio, tran)
  if (r > 1) return 'danger'
  return r >= NGUONG_CANH_BAO_TRAN ? 'warning' : 'neutral'
}

/** Độ rộng thanh (%) – kẹp trong [0, 100]. */
export function phanTramThanh(gio: number, tran: number): number {
  return Math.max(0, Math.min(100, Math.round(tyLeTran(gio, tran) * 100)))
}

/** Hệ số 1.5 → 150 (%). */
export const heSoPhanTram = (heSo: number): number => Math.round(heSo * 100)

/** Giờ quy đổi một đoạn = giờ × hệ số (2 số lẻ). */
export const gioQuyDoiDoan = (d: Pick<PhanDoanOtFieldsFragment, 'soGio' | 'heSo'>): number =>
  Math.round(d.soGio * d.heSo * 100) / 100

export function tongPhanDoan(ds: readonly Pick<PhanDoanOtFieldsFragment, 'soGio' | 'heSo' | 'laDem'>[]): {
  soGio: number; soGioDem: number; gioQuyDoi: number
} {
  const cong = (f: (d: (typeof ds)[number]) => number) => Math.round(ds.reduce((s, d) => s + f(d), 0) * 100) / 100
  return { soGio: cong((d) => d.soGio), soGioDem: cong((d) => (d.laDem ? d.soGio : 0)), gioQuyDoi: cong(gioQuyDoiDoan) }
}

/** Giờ địa phương `HH:mm` của một thời điểm ISO (UTC) – theo múi giờ trình duyệt. */
export function gioCuaThoiDiem(iso: string): string {
  const d = new Date(iso)
  return `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`
}

/** Ngày địa phương `yyyy-MM-dd` của một thời điểm ISO. */
export function ngayCuaThoiDiem(iso: string): string {
  const d = new Date(iso)
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
}

/** Badge phiếu: đã duyệt nhưng chưa xác nhận giờ ⇒ "Chờ xác nhận giờ" (thông tin – 05 §4). */
export function trangThaiPhieu(p: { trangThai: TrangThaiDon; daXacNhanGio: boolean }): { khoa: string; bienThe: StatusVariant } {
  if (p.trangThai === 'DA_DUYET' && !p.daXacNhanGio) return { khoa: 'tangCa.trangThai.choXacNhan', bienThe: 'info' }
  if (p.trangThai === 'DA_DUYET') return { khoa: 'tangCa.trangThai.daXacNhan', bienThe: 'success' }
  return { khoa: `donTu.trangThai.${p.trangThai}`, bienThe: BIEN_THE_TRANG_THAI_DON[p.trangThai] }
}

/** Mã cảnh báo backend của phiếu OT có bản dịch. */
export const CANH_BAO_OT = ['W7001', 'W7003'] as const
export function laCanhBaoOT(ma: string): ma is (typeof CANH_BAO_OT)[number] {
  return (CANH_BAO_OT as readonly string[]).includes(ma)
}

const MOT_PHUT = 60_000
const MOT_NGAY_MS = 86_400_000

/**
 * Dựng khoảng thực tế (ms) từ hai giờ `HH:mm` quanh khoảng đã duyệt – cùng quy tắc với backend (`KhoangThucTe`):
 * bắt đầu tính từ ngày của giờ duyệt, sớm hơn giờ duyệt ⇒ sang hôm sau; kết thúc ≤ bắt đầu ⇒ sang hôm sau.
 * Trả `null` khi giờ sai hoặc nằm ngoài khoảng đã duyệt (E7017).
 */
export function khoangThucTe(batDauIso: string, ketThucIso: string, gioBatDau: string, gioKetThuc: string): { tu: number; den: number } | null {
  const mBd = /^(\d{2}):(\d{2})/.exec(gioBatDau)
  const mKt = /^(\d{2}):(\d{2})/.exec(gioKetThuc)
  if (!mBd || !mKt) return null
  const duyetTu = new Date(batDauIso).getTime()
  const duyetDen = new Date(ketThucIso).getTime()
  const goc = new Date(batDauIso)
  goc.setHours(0, 0, 0, 0)
  let tu = goc.getTime() + (Number(mBd[1]) * 60 + Number(mBd[2])) * MOT_PHUT
  if (tu < duyetTu) tu += MOT_NGAY_MS
  let den = goc.getTime() + (Number(mKt[1]) * 60 + Number(mKt[2])) * MOT_PHUT
  while (den <= tu) den += MOT_NGAY_MS
  return tu >= duyetTu && den <= duyetDen ? { tu, den } : null
}

/** Cắt phân đoạn đã duyệt theo khoảng thực tế – ước tính trước khi lưu (hệ số chính xác do backend tính lại). */
export function catPhanDoan(ds: readonly PhanDoanOtFieldsFragment[], tu: number, den: number): PhanDoanOtFieldsFragment[] {
  const kq: PhanDoanOtFieldsFragment[] = []
  for (const d of ds) {
    const a = Math.max(tu, new Date(d.tuLuc).getTime())
    const b = Math.min(den, new Date(d.denLuc).getTime())
    if (b <= a) continue
    kq.push({ ...d, tuLuc: new Date(a).toISOString(), denLuc: new Date(b).toISOString(), soGio: Math.round(((b - a) / 3_600_000) * 100) / 100 })
  }
  return kq
}

/** "22:00–06:00 (+1)" – thêm "(+n)" khi kết thúc ở ngày lịch sau ngày bắt đầu. */
export function khoangGio(batDauIso: string, ketThucIso: string): string {
  const soNgay = Math.round(
    (new Date(`${ngayCuaThoiDiem(ketThucIso)}T00:00:00`).getTime() - new Date(`${ngayCuaThoiDiem(batDauIso)}T00:00:00`).getTime()) / MOT_NGAY_MS,
  )
  return `${gioCuaThoiDiem(batDauIso)}–${gioCuaThoiDiem(ketThucIso)}${soNgay > 0 ? ` (+${soNgay})` : ''}`
}
