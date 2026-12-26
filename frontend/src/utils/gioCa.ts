/**
 * Toán giờ của ca phía FE (module-5/02 §2) – khớp `GioCa` ở backend để xem trước khi nhập form và vẽ dải 24h.
 * Giờ dạng `HH:mm` (hoặc `HH:mm:ss` từ `LocalTime`); thời điểm tính bằng phút kể từ 00:00 ngày của ca.
 */

export interface DoanGio {
  gioBatDau: string
  gioKetThuc: string
}

/** Một đoạn đã đặt lên trục phút (có thể vượt 1440 khi qua nửa đêm). */
export interface KhoangPhut {
  tu: number
  den: number
}

/** Mảnh vẽ trên dải 0–24h (đoạn qua đêm tách thành hai mảnh). */
export interface ManhDai extends KhoangPhut {
  laPhanHomSau: boolean
}

export type LoiCa = 'E8002' | 'E8003' | 'E8008'

const MOT_NGAY = 1440
export const SO_DOAN_TOI_DA = 2

/** `HH:mm[:ss]` → phút trong ngày; sai định dạng ⇒ null. */
export function phutTrongNgay(gio: string): number | null {
  const m = /^(\d{1,2}):(\d{2})(?::\d{2})?$/.exec(gio.trim())
  if (!m) return null
  const h = Number(m[1])
  const p = Number(m[2])
  return h < 24 && p < 60 ? h * 60 + p : null
}

/** Phút → `HH:mm` (quấn theo ngày). */
export function sangGio(phut: number): string {
  const p = ((phut % MOT_NGAY) + MOT_NGAY) % MOT_NGAY
  return `${String(Math.floor(p / 60)).padStart(2, '0')}:${String(p % 60).padStart(2, '0')}`
}

function phutDoan(ds: readonly DoanGio[]): [number, number][] | null {
  const kq: [number, number][] = []
  for (const d of ds) {
    const a = phutTrongNgay(d.gioBatDau)
    const b = phutTrongNgay(d.gioKetThuc)
    if (a === null || b === null) return null
    kq.push([a, b])
  }
  return kq
}

/** Đoạn sau bắt đầu ở thời điểm sớm nhất ≥ kết thúc đoạn trước (giống backend). */
export function datLenTruc(ds: readonly DoanGio[]): KhoangPhut[] {
  const p = phutDoan(ds)
  if (!p) return []
  const kq: KhoangPhut[] = []
  let truoc: number | null = null
  for (const [a, b] of p) {
    let tu: number = truoc === null ? a : Math.floor(truoc / MOT_NGAY) * MOT_NGAY + a
    if (truoc !== null && tu < truoc) tu += MOT_NGAY
    let den = Math.floor(tu / MOT_NGAY) * MOT_NGAY + b
    if (den <= tu) den += MOT_NGAY
    kq.push({ tu, den })
    truoc = den
  }
  return kq
}

const trongDoan = (t: number, a: number, b: number) => (a < b ? t >= a && t < b : t >= a || t < b)

/** Mã lỗi như backend: E8008 (ca nghỉ có đoạn / ca làm thiếu đoạn), E8002 (chồng / > 2 đoạn / rỗng), E8003 (> 24h). */
export function kiemTraDoanGio(ds: readonly DoanGio[], laCaNghi: boolean): LoiCa | null {
  if (laCaNghi) return ds.length === 0 ? null : 'E8008'
  if (ds.length === 0) return 'E8008'
  if (ds.length > SO_DOAN_TOI_DA) return 'E8002'
  const p = phutDoan(ds)
  if (!p) return 'E8002'
  if (p.some(([a, b]) => a === b)) return 'E8002'
  if (p.length === 2) {
    const [[a1, b1], [a2, b2]] = p as [[number, number], [number, number]]
    if (trongDoan(a2, a1, b1) || trongDoan(a1, a2, b2)) return 'E8002'
  }
  const k = datLenTruc(ds)
  return k[k.length - 1]!.den - k[0]!.tu > MOT_NGAY ? 'E8003' : null
}

const lamTron2 = (x: number) => Math.round(x * 100) / 100

/** Giờ chuẩn = tổng thời lượng − nghỉ giữa ca không tính công (≥ 0). */
export function gioChuan(ds: readonly DoanGio[], phutNghi: number, nghiTinhCong: boolean): number {
  const tong = datLenTruc(ds).reduce((s, k) => s + (k.den - k.tu), 0)
  return lamTron2(Math.max(0, tong - (nghiTinhCong ? 0 : phutNghi)) / 60)
}

/** Giờ rơi vào khung đêm [demTu, demDen) – mặc định 22:00–06:00 (tham số OT_DEM_* của M4). */
export function gioDem(ds: readonly DoanGio[], demTu = '22:00', demDen = '06:00'): number {
  const a = phutTrongNgay(demTu) ?? 1320
  const b = phutTrongNgay(demDen) ?? 360
  const doDai = b > a ? b - a : b + MOT_NGAY - a
  let phut = 0
  for (const k of datLenTruc(ds)) {
    for (let lech = -1; lech <= 2; lech++) {
      const tu = lech * MOT_NGAY + a
      phut += Math.max(0, Math.min(k.den, tu + doDai) - Math.max(k.tu, tu))
    }
  }
  return lamTron2(phut / 60)
}

/** Có đoạn kết thúc sang ngày hôm sau (sau 00:00). */
export const quaNuaDem = (ds: readonly DoanGio[]) => datLenTruc(ds).some((k) => k.den > MOT_NGAY)

/** Cắt các đoạn thành mảnh trong 0–1440 để vẽ dải 24h; phần sau nửa đêm vẽ ở đầu dải. */
export function manhTrenDai(ds: readonly DoanGio[]): ManhDai[] {
  const kq: ManhDai[] = []
  for (const k of datLenTruc(ds)) {
    for (let ngay = 0; ngay * MOT_NGAY < k.den; ngay++) {
      const tu = Math.max(k.tu, ngay * MOT_NGAY)
      const den = Math.min(k.den, (ngay + 1) * MOT_NGAY)
      if (den > tu) kq.push({ tu: tu - ngay * MOT_NGAY, den: den - ngay * MOT_NGAY, laPhanHomSau: ngay > 0 })
    }
  }
  return kq
}

/** W8001: |công quy đổi − giờ chuẩn / 8| > 0,1 (bỏ qua ca nghỉ). */
export const lechCongQuyDoi = (cong: number, gio: number, laCaNghi: boolean) =>
  !laCaNghi && Math.abs(cong - gio / 8) > 0.1
