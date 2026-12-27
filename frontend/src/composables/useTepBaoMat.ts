import { onScopeDispose, ref, toValue, watch, type MaybeRefOrGetter } from 'vue'
import { useXacThucStore } from '@/stores/useXacThucStore'
import { duongDanApi } from '@/utils/duongDanApi'
import { LoiUngDung, MA_LOI_KET_NOI } from '@/utils/loi'

/**
 * Tệp qua endpoint có kiểm quyền `GET /tep/{loai}/{id}` (D5) – cần header Bearer nên không dùng thẳng
 * `<img src>` / `<a href>`; tải bằng fetch rồi tạo blob URL. 401 ⇒ làm mới token một lần rồi thử lại.
 */
async function layTep(duongDan: string): Promise<Blob> {
  const xacThuc = useXacThucStore()
  const goi = () =>
    fetch(duongDanApi(duongDan), { headers: xacThuc.accessToken ? { Authorization: `Bearer ${xacThuc.accessToken}` } : {} })

  let res: Response
  try {
    res = await goi()
    if (res.status === 401 && (await xacThuc.lamMoi())) res = await goi()
  } catch (e) {
    throw new LoiUngDung(MA_LOI_KET_NOI, e instanceof Error ? e.message : '')
  }
  if (res.status === 403) throw new LoiUngDung('KHONG_DU_QUYEN', '')
  if (res.status === 404) throw new LoiUngDung('TEP_KHONG_TON_TAI', '')
  if (!res.ok) throw new LoiUngDung('LOI_KHONG_XAC_DINH', `HTTP ${String(res.status)}`)
  return res.blob()
}

/** Tải tệp về máy với tên gợi ý. Ném `LoiUngDung` khi thiếu quyền / không tồn tại. */
export async function taiXuongTep(duongDan: string, tenFile: string): Promise<void> {
  const url = URL.createObjectURL(await layTep(duongDan))
  try {
    const a = document.createElement('a')
    a.href = url
    a.download = tenFile
    document.body.appendChild(a)
    a.click()
    a.remove()
  } finally {
    // Trình duyệt cần URL còn sống tới khi bắt đầu tải.
    window.setTimeout(() => URL.revokeObjectURL(url), 30_000)
  }
}

/** Blob URL cho ảnh bảo mật (ảnh đại diện); null khi chưa có / lỗi. Tự thu hồi URL cũ. */
export function useAnhBaoMat(duongDan: MaybeRefOrGetter<string | null | undefined>) {
  const url = ref<string | null>(null)
  let phienBan = 0

  function thuHoi(): void {
    if (url.value) URL.revokeObjectURL(url.value)
    url.value = null
  }

  watch(
    () => toValue(duongDan),
    async (moi) => {
      const lan = ++phienBan
      thuHoi()
      if (!moi) return
      try {
        const blob = await layTep(moi)
        if (lan === phienBan) url.value = URL.createObjectURL(blob)
      } catch {
        /* ảnh lỗi ⇒ hiện chữ cái đầu thay thế */
      }
    },
    { immediate: true },
  )
  onScopeDispose(thuHoi)
  return url
}
