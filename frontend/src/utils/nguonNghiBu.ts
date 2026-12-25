import type { SoDuNghiFieldsFragment } from '@/graphql/generated/graphql'

/** Logic thuần của bảng nguồn nghỉ bù (module-4/05 §3.1, đợt 4E). */

export type NguonNghiBu = SoDuNghiFieldsFragment['nguonNghiBu'][number]

/** Nguồn còn giờ, hạn sớm nhất trước (FIFO – cùng thứ tự backend trừ giờ). */
export function nguonConGio(ds: readonly NguonNghiBu[]): NguonNghiBu[] {
  return ds.filter((n) => n.conLai > 0)
    .sort((a, b) => a.hanDung.localeCompare(b.hanDung) || a.ngayHieuLuc.localeCompare(b.ngayHieuLuc) || a.butToanId - b.butToanId)
}

/**
 * Id các nguồn thuộc phần "sắp hết hạn". Ngưỡng ngày là tham số backend (`NGHI_BU_SAP_HET_HAN_NGAY`) nên không lặp lại ở FE:
 * backend trả tổng `nghiBuSapHetHan` = Σ còn lại của các nguồn có hạn ≤ ngưỡng ⇒ lấy dồn các nguồn hạn sớm nhất đến khi đủ tổng.
 */
export function idSapHetHan(ds: readonly NguonNghiBu[], tongSapHet: number): Set<number> {
  const kq = new Set<number>()
  let conPhaiDu = Math.round(tongSapHet * 100)
  for (const n of nguonConGio(ds)) {
    if (conPhaiDu <= 0) break
    kq.add(n.butToanId)
    conPhaiDu -= Math.round(n.conLai * 100)
  }
  return kq
}
