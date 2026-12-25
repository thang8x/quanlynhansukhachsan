import { computed, ref, watch, type Ref } from 'vue'

/**
 * Chọn nhiều dòng theo `id` (hộp duyệt – module-4/05 §3.3): bỏ các id không còn trong danh sách khi danh sách đổi,
 * ô "chọn tất cả" hai chiều.
 */
export function useChonNhieu<T extends { id: number }>(danhSach: Readonly<Ref<readonly T[]>>) {
  const chon = ref<Set<number>>(new Set())
  watch(danhSach, (moi) => {
    const con = new Set(moi.map((d) => d.id))
    chon.value = new Set([...chon.value].filter((id) => con.has(id)))
  })
  const tatCa = computed({
    get: () => danhSach.value.length > 0 && danhSach.value.every((d) => chon.value.has(d.id)),
    set: (v: boolean) => (chon.value = new Set(v ? danhSach.value.map((d) => d.id) : [])),
  })
  function datChon(id: number, v: boolean): void {
    const s = new Set(chon.value)
    if (v) s.add(id)
    else s.delete(id)
    chon.value = s
  }
  return { chon, tatCa, datChon }
}
