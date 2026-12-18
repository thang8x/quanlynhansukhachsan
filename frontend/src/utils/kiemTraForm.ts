/** Kiểm tra nhanh phía client cho form nhỏ (backend vẫn kiểm lại – `DU_LIEU_KHONG_HOP_LE`). */

/** Chuỗi bắt buộc, có độ dài tối đa. Trả thông điệp lỗi hoặc `undefined`. */
export function loiBatBuoc(giaTri: string, doDaiToiDa: number, tenTruong = 'giá trị'): string | undefined {
  const s = giaTri.trim()
  if (!s) return `Vui lòng nhập ${tenTruong}.`
  if (s.length > doDaiToiDa) return `Tối đa ${doDaiToiDa} ký tự.`
  return undefined
}

/** Số nguyên không âm (chuỗi từ ô nhập). `batBuoc = false` cho phép bỏ trống. */
export function loiSoNguyen(giaTri: string, batBuoc = true): string | undefined {
  const s = giaTri.trim()
  if (!s) return batBuoc ? 'Vui lòng nhập số.' : undefined
  return /^\d{1,9}$/.test(s) ? undefined : 'Phải là số nguyên không âm.'
}

/** Số thập phân không âm, chấp nhận dấu phẩy hoặc chấm và dấu phân cách nghìn kiểu VN ("1.500.000"). */
export function docSoThapPhan(giaTri: string): number | null {
  const s = giaTri.trim().replace(/\s/g, '')
  if (!s) return null
  // "1.500.000" hoặc "1.500.000,5" → bỏ dấu chấm nghìn; "0,85" → 0.85; "0.85" giữ nguyên
  const chuan = /^\d{1,3}(\.\d{3})+(,\d+)?$/.test(s) ? s.replace(/\./g, '').replace(',', '.') : s.replace(',', '.')
  if (!/^\d+(\.\d+)?$/.test(chuan)) return null
  return Number(chuan)
}

/** Xóa mọi lỗi trường của một object lỗi reactive. */
export function xoaLoi(loi: Record<string, string | undefined>): void {
  for (const k of Object.keys(loi)) delete loi[k]
}
