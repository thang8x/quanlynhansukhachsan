import { onScopeDispose, ref, watch, type Ref } from 'vue'

/**
 * Bản sao trễ (debounce) của một ref: chỉ cập nhật sau `msTre` ms không đổi. Dùng cho ô tìm kiếm gắn với query
 * để không gửi một request theo mỗi phím gõ (request trước bị Apollo hủy ⇒ backend nhận TaskCanceledException).
 */
export function useGiaTriTre<T>(nguon: Ref<T>, msTre = 300): Readonly<Ref<T>> {
  const giaTri = ref(nguon.value) as Ref<T>
  let hen: ReturnType<typeof setTimeout> | undefined
  watch(nguon, (v) => {
    clearTimeout(hen)
    hen = setTimeout(() => { giaTri.value = v }, msTre)
  })
  onScopeDispose(() => clearTimeout(hen))
  return giaTri
}
