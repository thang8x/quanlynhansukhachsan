/**
 * Xử lý chuỗi tiếng Việt phía client – cùng quy tắc với `ChuoiTiengViet` của backend (D8):
 * bỏ dấu, `đ → d`, chữ thường, gộp khoảng trắng.
 */
export function boDau(chuoi: string | null | undefined): string {
  if (!chuoi) return ''
  return chuoi
    .normalize('NFD')
    .replace(/\p{Mn}/gu, '')
    .replace(/đ/g, 'd')
    .replace(/Đ/g, 'D')
    .normalize('NFC')
}

/** Khóa so khớp tìm kiếm không dấu: "  Lê  Thị Hà " → "le thi ha". */
export function khoaTimKiem(chuoi: string | null | undefined): string {
  return boDau(chuoi).toLowerCase().split(/\s+/).filter(Boolean).join(' ')
}

/** `tuKhoa` rỗng ⇒ luôn khớp; so khớp không dấu, không phân biệt hoa thường. */
export function khopTuKhoa(noiDung: string | null | undefined, tuKhoa: string): boolean {
  const k = khoaTimKiem(tuKhoa)
  return k === '' || khoaTimKiem(noiDung).includes(k)
}
