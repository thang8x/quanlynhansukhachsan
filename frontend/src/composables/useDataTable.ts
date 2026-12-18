import { computed, ref, toValue, watch, type MaybeRefOrGetter } from 'vue'
import type { SortState, TableColumn } from '@/types/ui'

/** Bỏ dấu tiếng Việt + chữ thường để tìm kiếm không phân biệt dấu ("Nguyễn" ~ "nguyen"). */
export function chuanHoaTimKiem(chuoi: string): string {
  return chuoi.normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/đ/g, 'd').replace(/Đ/g, 'D').toLowerCase().trim()
}

export function giaTriCot<T>(cot: TableColumn<T>, dong: T): unknown {
  return cot.value ? cot.value(dong) : (dong as Record<string, unknown>)[cot.key]
}

function soSanh(a: unknown, b: unknown): number {
  if (a == null) return b == null ? 0 : 1
  if (b == null) return -1
  if (typeof a === 'number' && typeof b === 'number') return a - b
  return String(a).localeCompare(String(b), 'vi', { numeric: true, sensitivity: 'base' })
}

export interface UseDataTableOptions<T> {
  columns: MaybeRefOrGetter<TableColumn<T>[]>
  /** Các trường để tìm kiếm; mặc định mọi cột. */
  searchBy?: (row: T) => Array<string | number | null | undefined>
  pageSize?: number
  initialSort?: SortState | null
}

/**
 * Lọc + sắp xếp + phân trang phía client cho `WinDataTable`.
 * Dữ liệu lớn (phân trang phía máy chủ) thì truyền thẳng `page/sort/total` từ query vào bảng.
 */
export function useDataTable<T>(rows: MaybeRefOrGetter<readonly T[]>, options: UseDataTableOptions<T>) {
  const search = ref('')
  const sort = ref<SortState | null>(options.initialSort ?? null)
  const page = ref(1)
  const pageSize = ref(options.pageSize ?? 20)

  const filtered = computed(() => {
    const tuKhoa = chuanHoaTimKiem(search.value)
    const ds = toValue(rows)
    if (!tuKhoa) return ds.slice()
    const cot = toValue(options.columns)
    return ds.filter((dong) => {
      const giaTri = options.searchBy ? options.searchBy(dong) : cot.map((c) => giaTriCot(c, dong))
      return giaTri.some((v) => v != null && chuanHoaTimKiem(String(v)).includes(tuKhoa))
    })
  })

  const sorted = computed(() => {
    const s = sort.value
    const cot = s && toValue(options.columns).find((c) => c.key === s.key)
    if (!s || !cot) return filtered.value
    const heSo = s.direction === 'asc' ? 1 : -1
    return filtered.value.slice().sort((a, b) => heSo * soSanh(giaTriCot(cot, a), giaTriCot(cot, b)))
  })

  const total = computed(() => sorted.value.length)
  const pageRows = computed(() => {
    const batDau = (page.value - 1) * pageSize.value
    return sorted.value.slice(batDau, batDau + pageSize.value)
  })

  // Về trang 1 khi đổi bộ lọc; kẹp trang khi dữ liệu co lại
  watch([search, sort, pageSize], () => (page.value = 1))
  watch(total, (tong) => {
    const trangCuoi = Math.max(1, Math.ceil(tong / pageSize.value))
    if (page.value > trangCuoi) page.value = trangCuoi
  })

  return { search, sort, page, pageSize, total, pageRows }
}
