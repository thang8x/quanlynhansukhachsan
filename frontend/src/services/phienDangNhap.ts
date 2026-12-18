/**
 * Lưu trữ phiên đăng nhập phía trình duyệt (không phụ thuộc Vue).
 * - Access token CHỈ giữ trong bộ nhớ (store); ở đây chỉ lưu refresh token.
 * - "Ghi nhớ đăng nhập" ⇒ localStorage (còn sau khi đóng trình duyệt); ngược lại sessionStorage (mất khi đóng tab).
 * - Backend xoay vòng refresh token và coi việc dùng lại token cũ là bị đánh cắp (thu hồi mọi phiên)
 *   ⇒ các tab phải làm mới TUẦN TỰ qua `voiKhoaLamMoi`.
 */

const KHOA_REFRESH_TOKEN = 'hotelhr.refreshToken'
const TEN_KHOA_LAM_MOI = 'hotelhr-lam-moi-token'
const KHOA_LAM_MOI_DU_PHONG = 'hotelhr.khoaLamMoi'
const THOI_HAN_KHOA_DU_PHONG_MS = 10_000

function doc(kho: Storage): string | null {
  try {
    return kho.getItem(KHOA_REFRESH_TOKEN)
  } catch {
    return null
  }
}

function xoa(kho: Storage): void {
  try {
    kho.removeItem(KHOA_REFRESH_TOKEN)
  } catch {
    /* chế độ riêng tư/khóa storage – bỏ qua */
  }
}

/** Lưu refresh token vào đúng kho theo lựa chọn "Ghi nhớ", xóa ở kho còn lại. */
export function luuRefreshToken(token: string, ghiNho: boolean): void {
  const [noiLuu, noiXoa] = ghiNho ? [localStorage, sessionStorage] : [sessionStorage, localStorage]
  xoa(noiXoa)
  try {
    noiLuu.setItem(KHOA_REFRESH_TOKEN, token)
  } catch {
    /* không lưu được ⇒ phiên chỉ sống trong tab hiện tại */
  }
}

/** Ưu tiên sessionStorage (phiên không ghi nhớ của tab này), rồi localStorage. */
export function docRefreshToken(): string | null {
  return doc(sessionStorage) ?? doc(localStorage)
}

/** Phiên hiện tại có đang ở chế độ "Ghi nhớ" không (để giữ nguyên khi lưu token đã xoay). */
export function dangGhiNho(): boolean {
  return doc(sessionStorage) === null && doc(localStorage) !== null
}

export function xoaPhien(): void {
  xoa(sessionStorage)
  xoa(localStorage)
}

const cho = (ms: number) => new Promise<void>((resolve) => window.setTimeout(resolve, ms))

/** Khóa dự phòng bằng localStorage (trình duyệt không có Web Locks): tự hết hạn sau 10s. */
async function voiKhoaDuPhong<T>(fn: () => Promise<T>): Promise<T> {
  const batDau = Date.now()
  for (;;) {
    let giuKhoaDen = 0
    try {
      giuKhoaDen = Number(localStorage.getItem(KHOA_LAM_MOI_DU_PHONG) ?? 0)
    } catch {
      return fn()
    }
    if (giuKhoaDen < Date.now() || Date.now() - batDau > THOI_HAN_KHOA_DU_PHONG_MS) break
    await cho(100)
  }
  try {
    localStorage.setItem(KHOA_LAM_MOI_DU_PHONG, String(Date.now() + THOI_HAN_KHOA_DU_PHONG_MS))
  } catch {
    /* bỏ qua */
  }
  try {
    return await fn()
  } finally {
    try {
      localStorage.removeItem(KHOA_LAM_MOI_DU_PHONG)
    } catch {
      /* bỏ qua */
    }
  }
}

/** Chạy `fn` độc quyền giữa mọi tab cùng origin. */
export function voiKhoaLamMoi<T>(fn: () => Promise<T>): Promise<T> {
  if (typeof navigator !== 'undefined' && 'locks' in navigator) {
    return navigator.locks.request(TEN_KHOA_LAM_MOI, fn)
  }
  return voiKhoaDuPhong(fn)
}

/**
 * Sự kiện đồng bộ phiên giữa các tab. `ghiNho`: phiên dùng chung localStorage – tab nhận chỉ đăng xuất theo
 * khi chính nó cũng là phiên ghi nhớ (phiên sessionStorage của tab khác là phiên độc lập).
 */
export type SuKienPhien = { loai: 'dang-xuat'; ghiNho: boolean }

const kenh: BroadcastChannel | null = typeof BroadcastChannel === 'undefined' ? null : new BroadcastChannel('hotelhr-phien')

export function phatSuKienPhien(suKien: SuKienPhien): void {
  kenh?.postMessage(suKien)
}

export function ngheSuKienPhien(xuLy: (suKien: SuKienPhien) => void): void {
  kenh?.addEventListener('message', (e: MessageEvent<SuKienPhien>) => xuLy(e.data))
}
