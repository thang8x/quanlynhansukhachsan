/**
 * Gắn tiền tố API cho URL tương đối do backend trả về (VD `/tep/tai-lieu/1`).
 * Trên Azure Static Web Apps, Linked Backend chỉ proxy `/api/*` ⇒ build Production đặt `VITE_API_PREFIX=/api`.
 * Dev/E2E không đặt biến ⇒ giữ nguyên đường dẫn (Vite proxy `/tep`).
 */
export function duongDanApi(duongDan: string, tienTo: string = import.meta.env.VITE_API_PREFIX ?? ''): string {
  const goc = tienTo.replace(/\/+$/, '')
  if (!goc || !duongDan.startsWith('/') || duongDan === goc || duongDan.startsWith(`${goc}/`)) return duongDan
  return `${goc}${duongDan}`
}
