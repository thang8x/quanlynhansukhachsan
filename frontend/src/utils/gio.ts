/** Tiện ích giờ trong ngày dạng `HH:mm` (dùng cho `WinTimePicker`, phiếu OT 4D). */

/** `HH:mm` → số phút từ 00:00; sai định dạng ⇒ null. */
export function phutTuGio(gio: string): number | null {
  const m = /^([01]\d|2[0-3]):([0-5]\d)(:[0-5]\d)?$/.exec(gio)
  return m ? Number(m[1]) * 60 + Number(m[2]) : null
}

/** Số phút → `HH:mm`. */
export const gioTuPhut = (phut: number): string =>
  `${String(Math.floor(phut / 60)).padStart(2, '0')}:${String(phut % 60).padStart(2, '0')}`

/** Các mốc giờ cách nhau `buoc` phút trong [tu, den]. Bước không hợp lệ ⇒ 15. */
export function danhSachGio(buoc = 15, tu = '00:00', den = '23:59'): string[] {
  const b = Number.isInteger(buoc) && buoc > 0 && buoc <= 60 && 60 % buoc === 0 ? buoc : 15
  const dau = phutTuGio(tu) ?? 0
  const cuoi = phutTuGio(den) ?? 24 * 60 - 1
  const kq: string[] = []
  for (let p = Math.ceil(dau / b) * b; p <= cuoi; p += b) kq.push(gioTuPhut(p))
  return kq
}
