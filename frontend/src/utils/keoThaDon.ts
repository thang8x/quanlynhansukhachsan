import type { BuoiNghi, DonViNghi } from '@/graphql/generated/graphql'
import { congNgay, khoangNgay } from '@/utils/donNghi'

/**
 * Toán kéo thả thẻ đơn trên Gantt (module-4/05 §3.11). Vị trí tính theo **nửa ngày** kể từ ngày đầu của lưới:
 * ô ngày i có hai nửa 2i (sáng) và 2i+1 (chiều). Khoảng đơn = [batDau, ketThuc] gồm cả hai nửa đầu mút.
 */

export interface KhoangDon {
  tuNgay: string
  denNgay: string
  buoiBatDau: BuoiNghi
  buoiKetThuc: BuoiNghi
}

export interface ViTriNua {
  batDau: number
  ketThuc: number
}

export type KieuKeo = 'than' | 'trai' | 'phai'

export function sangViTri(k: KhoangDon, ngayGoc: string): ViTriNua {
  const a = khoangNgay(ngayGoc, k.tuNgay) * 2 + (k.buoiBatDau === 'CHIEU' ? 1 : 0)
  const b = khoangNgay(ngayGoc, k.denNgay) * 2 + (k.buoiKetThuc === 'SANG' ? 0 : 1)
  return { batDau: a, ketThuc: b }
}

export function tuViTri(v: ViTriNua, ngayGoc: string): KhoangDon {
  const ngayDau = Math.floor(v.batDau / 2)
  const ngayCuoi = Math.floor(v.ketThuc / 2)
  const motNgay = ngayDau === ngayCuoi
  const dauLaChieu = v.batDau % 2 === 1
  const cuoiLaSang = v.ketThuc % 2 === 0
  let buoiBatDau: BuoiNghi = dauLaChieu ? 'CHIEU' : 'CA_NGAY'
  let buoiKetThuc: BuoiNghi = cuoiLaSang ? 'SANG' : 'CA_NGAY'
  if (motNgay && (dauLaChieu || cuoiLaSang)) {
    // Nửa ngày trong cùng một ô: buổi đầu = buổi cuối (quy tắc đơn vị NuaNgay).
    buoiBatDau = dauLaChieu ? 'CHIEU' : 'SANG'
    buoiKetThuc = buoiBatDau
  }
  return { tuNgay: congNgay(ngayGoc, ngayDau), denNgay: congNgay(ngayGoc, ngayCuoi), buoiBatDau, buoiKetThuc }
}

/** Bước bắt dính tính theo nửa ngày: nửa ngày ⇒ 1, còn lại ⇒ 2. */
export const buocBatDinh = (donVi: DonViNghi): number => (donVi === 'NUA_NGAY' ? 1 : 2)

/** Nghỉ bù (đơn vị giờ) không kéo mép – đổi giờ qua hộp thoại. */
export const keoMepDuoc = (donVi: DonViNghi): boolean => donVi !== 'GIO'

/** Đổi độ dời pixel thành số bước bắt dính (làm tròn gần nhất). */
export function pxSangBuoc(dx: number, rongNgayPx: number, donVi: DonViNghi): number {
  if (rongNgayPx <= 0) return 0
  const nua = dx / (rongNgayPx / 2)
  const buoc = buocBatDinh(donVi)
  return Math.round(nua / buoc)
}

/**
 * Áp dịch chuyển `soBuoc` bước cho kiểu kéo. Kéo thân giữ nguyên độ dài; kéo mép không cho khoảng đảo chiều
 * (tối thiểu một bước). Trả `null` khi không hợp lệ (kéo mép đơn giờ).
 */
export function dichChuyen(v: ViTriNua, kieu: KieuKeo, soBuoc: number, donVi: DonViNghi): ViTriNua | null {
  if (kieu !== 'than' && !keoMepDuoc(donVi)) return null
  const buoc = buocBatDinh(donVi)
  const d = soBuoc * buoc
  if (kieu === 'than') return { batDau: v.batDau + d, ketThuc: v.ketThuc + d }
  if (kieu === 'trai') return { batDau: Math.min(v.batDau + d, v.ketThuc - buoc + 1), ketThuc: v.ketThuc }
  return { batDau: v.batDau, ketThuc: Math.max(v.ketThuc + d, v.batDau + buoc - 1) }
}

/** Phím mũi tên trên thẻ đang chọn: ← / → dời; Shift kéo mép phải; Alt kéo mép trái. */
export function phimSangKeo(key: string, shift: boolean, alt: boolean): { kieu: KieuKeo; soBuoc: number } | null {
  const huong = key === 'ArrowLeft' ? -1 : key === 'ArrowRight' ? 1 : 0
  if (huong === 0) return null
  return { kieu: alt ? 'trai' : shift ? 'phai' : 'than', soBuoc: huong }
}

export function cungKhoang(a: KhoangDon, b: KhoangDon): boolean {
  return a.tuNgay === b.tuNgay && a.denNgay === b.denNgay && a.buoiBatDau === b.buoiBatDau && a.buoiKetThuc === b.buoiKetThuc
}
