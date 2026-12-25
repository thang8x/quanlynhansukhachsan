import type { HinhThucBuOt, TaoPhieuOtInput, XemTruocPhieuOtInput } from '@/graphql/generated/graphql'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'
import { phutTuGio } from '@/utils/gio'

/**
 * Form lập phiếu tăng ca (đợt 4D – module-4/02 §5.4, 05 §3.4). Giờ giữ dạng `HH:mm`; giờ kết thúc ≤ giờ bắt đầu
 * nghĩa là sang ngày hôm sau (qua đêm). Backend kiểm lại toàn bộ (hạn lập, trần, trùng giờ, kỳ…).
 */

export interface FormPhieuOT {
  nhanVienIds: number[]
  ngayOT: string
  gioBatDau: string
  gioKetThuc: string
  hinhThucBu: HinhThucBuOt
  laLamLeTrongCa: boolean
  lyDo: string
}
export type TruongPhieuOT = 'nhanVienIds' | 'ngayOT' | 'gioBatDau' | 'gioKetThuc' | 'lyDo'

/** Số NV tối đa một lần lập (khớp giới hạn backend). */
export const SO_NV_TOI_DA = 50
/** Khoảng tối thiểu (giờ) – E7012. */
export const GIO_TOI_THIEU = 0.5

export const formPhieuOTRong = (ngay: string, nhanVienIds: number[] = []): FormPhieuOT => ({
  nhanVienIds, ngayOT: ngay, gioBatDau: '', gioKetThuc: '', hinhThucBu: 'TRA_TIEN', laLamLeTrongCa: false, lyDo: '',
})

/** Giờ kết thúc ≤ giờ bắt đầu ⇒ kết thúc vào ngày hôm sau. */
export function quaDem(gioBatDau: string, gioKetThuc: string): boolean {
  const a = phutTuGio(gioBatDau)
  const b = phutTuGio(gioKetThuc)
  return a !== null && b !== null && b <= a
}

/** Độ dài khoảng (giờ, 2 số lẻ); thiếu / sai giờ hoặc bắt đầu = kết thúc ⇒ 0. */
export function soGioKhoang(gioBatDau: string, gioKetThuc: string): number {
  const a = phutTuGio(gioBatDau)
  const b = phutTuGio(gioKetThuc)
  if (a === null || b === null || a === b) return 0
  const phut = b > a ? b - a : b + 24 * 60 - a
  return Math.round((phut / 60) * 100) / 100
}

export interface TuyChonKiemTraOT {
  canNhanVien: boolean
}

export function kiemTraPhieuOT(f: FormPhieuOT, ten: (k: string) => string, tc: TuyChonKiemTraOT): LoiTruong<TruongPhieuOT> {
  const loi: LoiTruong<TruongPhieuOT> = {}
  const batBuoc = (k: TruongPhieuOT) => ({ ma: 'E0010', thamSo: { truong: ten(k) } })
  if (tc.canNhanVien && f.nhanVienIds.length === 0) loi.nhanVienIds = batBuoc('nhanVienIds')
  if (!f.ngayOT) loi.ngayOT = batBuoc('ngayOT')
  if (!f.gioBatDau) loi.gioBatDau = batBuoc('gioBatDau')
  if (!f.gioKetThuc) loi.gioKetThuc = batBuoc('gioKetThuc')
  else if (f.gioBatDau && soGioKhoang(f.gioBatDau, f.gioKetThuc) < GIO_TOI_THIEU) loi.gioKetThuc = { ma: 'E7012' }
  return loi
}

/** Đủ dữ liệu để gọi xem trước (không cần lý do / hình thức bù). */
export function duDeXemTruocOT(f: FormPhieuOT): boolean {
  return f.nhanVienIds.length > 0 && f.nhanVienIds.length <= SO_NV_TOI_DA && !!f.ngayOT
    && soGioKhoang(f.gioBatDau, f.gioKetThuc) >= GIO_TOI_THIEU
}

/** `HH:mm` → `LocalTime` `HH:mm:00`. */
export const sangLocalTime = (gio: string): string => `${gio.slice(0, 5)}:00`

export function sangInputXemTruocOT(f: FormPhieuOT): XemTruocPhieuOtInput {
  return {
    nhanVienIds: [...f.nhanVienIds],
    ngayOT: f.ngayOT,
    gioBatDau: sangLocalTime(f.gioBatDau),
    gioKetThuc: sangLocalTime(f.gioKetThuc),
    laLamLeTrongCa: f.laLamLeTrongCa,
  }
}

export function sangInputTaoOT(f: FormPhieuOT): TaoPhieuOtInput {
  return { ...sangInputXemTruocOT(f), hinhThucBu: f.hinhThucBu, lyDo: f.lyDo.trim() || null }
}

/** Thêm NV vào danh sách (bỏ trùng, giữ thứ tự, không quá giới hạn). */
export function themNhanVien(ds: readonly number[], id: number): number[] {
  return ds.includes(id) || ds.length >= SO_NV_TOI_DA ? [...ds] : [...ds, id]
}
