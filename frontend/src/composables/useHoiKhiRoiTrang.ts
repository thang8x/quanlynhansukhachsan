import { computed, onBeforeUnmount, onMounted, ref, toValue, type MaybeRefOrGetter } from 'vue'
import { onBeforeRouteLeave, useRouter, type RouteLocationRaw } from 'vue-router'

/**
 * Hỏi trước khi rời trang form khi còn thay đổi chưa lưu (điều hướng trong app + đóng tab) – khuôn của `FormHoSoView`.
 * Gắn `moRoiTrang` vào `WinDialog`, `roiTrang` vào sự kiện xác nhận. Gọi `boQua()` trước khi tự điều hướng sau khi lưu.
 */
export function useHoiKhiRoiTrang(daDoi: MaybeRefOrGetter<boolean>) {
  const router = useRouter()
  const dichCho = ref<RouteLocationRaw | null>(null)
  const moRoiTrang = computed({ get: () => dichCho.value !== null, set: (v: boolean) => { if (!v) dichCho.value = null } })
  let choPhepRoi = false

  onBeforeRouteLeave((den) => {
    if (choPhepRoi || !toValue(daDoi)) return true
    dichCho.value = den.fullPath
    return false
  })

  function roiTrang(): void {
    choPhepRoi = true
    const den = dichCho.value
    dichCho.value = null
    if (den) void router.push(den)
  }

  function boQua(): void {
    choPhepRoi = true
  }

  const chanDongTab = (e: BeforeUnloadEvent) => { if (toValue(daDoi)) e.preventDefault() }
  onMounted(() => window.addEventListener('beforeunload', chanDongTab))
  onBeforeUnmount(() => window.removeEventListener('beforeunload', chanDongTab))

  return { moRoiTrang, roiTrang, boQua }
}
