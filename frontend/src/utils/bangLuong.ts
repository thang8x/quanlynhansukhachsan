import type { LoaiKhoanLuong, MucRangBuoc } from '@/graphql/generated/graphql'
import type { InfoSeverity, StatusVariant } from '@/types/ui'

/** Tiện ích hiển thị bảng lương – đợt 6B (module-6/05 §3.2–3.3). Thuần TS, có unit test. */

interface CoLoai { loai: LoaiKhoanLuong; soTien: number }

/** Tách khoản theo nhóm Thu nhập / Khấu trừ, giữ thứ tự backend (thứ tự hiển thị). */
export function tachKhoan<T extends CoLoai>(ds: readonly T[]): { thuNhap: T[]; khauTru: T[]; tongThuNhap: number; tongKhauTru: number } {
  const thuNhap = ds.filter((k) => k.loai === 'THU_NHAP')
  const khauTru = ds.filter((k) => k.loai === 'KHAU_TRU')
  const tong = (x: T[]) => x.reduce((s, k) => s + k.soTien, 0)
  return { thuNhap, khauTru, tongThuNhap: tong(thuNhap), tongKhauTru: tong(khauTru) }
}

/** Tỷ trọng 0–1; tổng ≤ 0 ⇒ 0 (tránh chia 0 / tổng âm). */
export function tyTrong(giaTri: number, tong: number): number {
  if (!(tong > 0)) return 0
  return Math.min(1, Math.max(0, giaTri / tong))
}

export const BIEN_THE_MUC: Record<MucRangBuoc, StatusVariant> = { CHAN: 'danger', CANH_BAO: 'warning' }
export const MUC_INFOBAR: Record<MucRangBuoc, InfoSeverity> = { CHAN: 'error', CANH_BAO: 'warning' }

/** Gom cảnh báo theo mã (cùng mã nhiều NV ⇒ một dòng kèm số lượng), CHAN trước. */
export function gomCanhBao<T extends { ma: string; muc: MucRangBuoc }>(ds: readonly T[]): { dau: T; soLuong: number }[] {
  const nhom = new Map<string, { dau: T; soLuong: number }>()
  for (const c of ds) {
    const x = nhom.get(c.ma)
    if (x) x.soLuong++
    else nhom.set(c.ma, { dau: c, soLuong: 1 })
  }
  return [...nhom.values()].sort((a, b) => (a.dau.muc === b.dau.muc ? 0 : a.dau.muc === 'CHAN' ? -1 : 1))
}

/** Thời gian tính cho N9001: giây, 1 số lẻ (định dạng theo ngôn ngữ ở nơi hiển thị). */
export const giayTuMs = (ms: number) => Math.round(Math.max(0, ms) / 100) / 10
