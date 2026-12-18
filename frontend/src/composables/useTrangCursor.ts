import { computed, ref, watch, type ComputedRef, type WatchSource } from 'vue'

/** PageInfo tối thiểu của Connection HotChocolate. */
interface PageInfoToiThieu {
  hasNextPage: boolean
  endCursor?: string | null
}

/**
 * Phân trang cursor kiểu Trước/Sau: giữ ngăn xếp endCursor từng trang đã qua.
 * Khi `nguonDatLai` đổi (bộ lọc), quay về trang 1.
 */
export function useTrangCursor(nguonDatLai: WatchSource[], pageInfo: ComputedRef<PageInfoToiThieu | null | undefined>) {
  const cursors = ref<string[]>([])
  const trang = ref(1)

  watch(nguonDatLai, () => {
    trang.value = 1
    cursors.value = []
  }, { deep: true })

  const after = computed(() => (trang.value > 1 ? (cursors.value[trang.value - 2] ?? null) : null))
  const coTrangSau = computed(() => pageInfo.value?.hasNextPage ?? false)

  function trangSau(): void {
    const cuoi = pageInfo.value?.endCursor
    if (!coTrangSau.value || !cuoi) return
    cursors.value[trang.value - 1] = cuoi
    trang.value++
  }
  function trangTruoc(): void {
    if (trang.value > 1) trang.value--
  }

  return { trang, after, coTrangSau, trangSau, trangTruoc }
}

/** Ô tìm kiếm áp vào bộ lọc sau `ms` (mặc định 300ms). */
export function useTuKhoaTre(ms = 300) {
  const tuKhoa = ref('')
  const daAp = ref('')
  let hen: number | undefined
  watch(tuKhoa, (v) => {
    window.clearTimeout(hen)
    hen = window.setTimeout(() => (daAp.value = v.trim()), ms)
  })
  return { tuKhoa, daAp }
}
