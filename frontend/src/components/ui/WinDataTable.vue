<script setup lang="ts" generic="T">
import { computed } from 'vue'
import { ArrowDown, ArrowUp, ArrowUpDown } from 'lucide-vue-next'
import type { SortState, TableColumn } from '@/types/ui'
import { giaTriCot } from '@/composables/useDataTable'
import WinEmptyState from './WinEmptyState.vue'
import WinPagination from './WinPagination.vue'
import WinSkeleton from './WinSkeleton.vue'

/**
 * Bảng dữ liệu kiểu File Explorer Win11: header nền nhạt, chỉ kẻ ngang 1px, hover dòng bo góc.
 * Chỉ hiển thị – lọc/sắp xếp/phân trang do `useDataTable` (phía client) hoặc query GraphQL (phía máy chủ).
 *
 * Slot: `toolbar` (ô tìm kiếm, bộ lọc) · `cell-<key>` ({ row, value }) · `empty`.
 */
const props = withDefaults(
  defineProps<{
    columns: TableColumn<T>[]
    rows: readonly T[]
    rowKey: (row: T) => string | number
    loading?: boolean
    /** Tổng số dòng (sau lọc) – có thì hiện phân trang. */
    total?: number
    emptyTitle?: string
    emptyDescription?: string
    /** Dòng bấm được (mở chi tiết). */
    clickable?: boolean
    caption?: string
  }>(),
  { emptyTitle: 'Không có dữ liệu', emptyDescription: undefined, total: undefined, caption: undefined },
)

const sort = defineModel<SortState | null>('sort', { default: null })
const page = defineModel<number>('page', { default: 1 })
const pageSize = defineModel<number>('pageSize', { default: 20 })
const emit = defineEmits<{ rowClick: [row: T] }>()

const LOP_CAN_LE = { left: 'text-left', center: 'text-center', right: 'text-right' } as const

function doiSapXep(cot: TableColumn<T>): void {
  if (!cot.sortable) return
  const hienTai = sort.value
  if (hienTai?.key !== cot.key) sort.value = { key: cot.key, direction: 'asc' }
  else if (hienTai.direction === 'asc') sort.value = { key: cot.key, direction: 'desc' }
  else sort.value = null
}

function ariaSort(cot: TableColumn<T>): 'ascending' | 'descending' | 'none' | undefined {
  if (!cot.sortable) return undefined
  if (sort.value?.key !== cot.key) return 'none'
  return sort.value.direction === 'asc' ? 'ascending' : 'descending'
}

function hienThi(cot: TableColumn<T>, dong: T): string {
  const giaTri = giaTriCot(cot, dong)
  if (cot.format) return cot.format(giaTri, dong)
  return giaTri == null || giaTri === '' ? '—' : String(giaTri)
}

/** Hàng tiêu đề nhóm: gộp các cột liền nhau cùng `group`; null khi không cột nào có nhóm. */
const nhomCot = computed(() => {
  if (!props.columns.some((c) => c.group)) return null
  const ds: { khoa: string; nhan: string; soCot: number }[] = []
  props.columns.forEach((c, i) => {
    const cuoi = ds[ds.length - 1]
    if (cuoi && c.group && cuoi.nhan === c.group) cuoi.soCot++
    else ds.push({ khoa: `${i}`, nhan: c.group ?? '', soCot: 1 })
  })
  return ds
})

function bamDong(dong: T): void {
  if (props.clickable) emit('rowClick', dong)
}
</script>

<template>
  <div class="win-layer flex flex-col overflow-hidden">
    <div v-if="$slots.toolbar" class="flex flex-wrap items-center gap-2 border-b border-stroke px-4 py-3">
      <slot name="toolbar" />
    </div>

    <div class="overflow-x-auto">
      <table class="w-full border-separate border-spacing-0 text-sm" :aria-busy="props.loading || undefined">
        <caption v-if="props.caption" class="sr-only">{{ props.caption }}</caption>
        <thead>
          <tr v-if="nhomCot">
            <th
              v-for="n in nhomCot" :key="n.khoa" :colspan="n.soCot" :scope="n.nhan ? 'colgroup' : undefined"
              class="whitespace-nowrap bg-subtle px-4 pt-2 text-center text-xs font-semibold text-fg"
              :class="{ 'border-b border-stroke': n.nhan }"
            >
              {{ n.nhan }}
            </th>
          </tr>
          <tr>
            <th
              v-for="cot in props.columns"
              :key="cot.key"
              scope="col"
              :aria-sort="ariaSort(cot)"
              :style="{ width: cot.width }"
              class="whitespace-nowrap border-b border-stroke bg-subtle px-4 py-2.5 text-xs font-semibold text-fg-muted"
              :class="LOP_CAN_LE[cot.align ?? 'left']"
            >
              <button
                v-if="cot.sortable"
                type="button"
                class="-mx-1.5 inline-flex items-center gap-1 rounded px-1.5 py-0.5 hover:bg-subtle-hover hover:text-fg"
                @click="doiSapXep(cot)"
              >
                {{ cot.label }}
                <ArrowUp v-if="sort?.key === cot.key && sort.direction === 'asc'" :size="12" :stroke-width="2" class="text-accent" />
                <ArrowDown v-else-if="sort?.key === cot.key" :size="12" :stroke-width="2" class="text-accent" />
                <ArrowUpDown v-else :size="12" :stroke-width="1.75" class="opacity-50" />
              </button>
              <template v-else>{{ cot.label }}</template>
            </th>
          </tr>
        </thead>

        <tbody v-if="props.loading && props.rows.length === 0">
          <tr v-for="i in Math.min(pageSize, 6)" :key="`skeleton-${i}`">
            <td v-for="cot in props.columns" :key="cot.key" class="border-b border-stroke px-4 py-3">
              <WinSkeleton :width="i % 2 ? '70%' : '50%'" />
            </td>
          </tr>
        </tbody>

        <tbody v-else-if="props.rows.length > 0" :class="{ 'opacity-60 transition-opacity': props.loading }">
          <tr
            v-for="dong in props.rows"
            :key="props.rowKey(dong)"
            class="win-row group"
            :class="{ 'cursor-pointer': props.clickable }"
            :tabindex="props.clickable ? 0 : undefined"
            @click="bamDong(dong)"
            @keydown.enter="bamDong(dong)"
          >
            <td
              v-for="cot in props.columns"
              :key="cot.key"
              class="border-b border-stroke px-4 py-2.5 text-fg transition-colors duration-150 group-hover:bg-subtle-hover"
              :class="[LOP_CAN_LE[cot.align ?? 'left'], { 'tabular-nums': cot.align === 'right' }]"
            >
              <slot :name="`cell-${cot.key}`" :row="dong" :value="giaTriCot(cot, dong)">{{ hienThi(cot, dong) }}</slot>
            </td>
          </tr>
        </tbody>

        <tbody v-else>
          <tr>
            <td :colspan="props.columns.length">
              <slot name="empty">
                <WinEmptyState compact :title="props.emptyTitle" :description="props.emptyDescription" />
              </slot>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div v-if="props.total !== undefined && props.total > 0" class="border-t border-stroke px-4 py-2.5">
      <WinPagination v-model:page="page" v-model:page-size="pageSize" :total="props.total" />
    </div>
  </div>
</template>

<style scoped>
/* Bo góc hai đầu dòng khi hover như File Explorer */
.win-row td:first-child {
  border-top-left-radius: 6px;
  border-bottom-left-radius: 6px;
}
.win-row td:last-child {
  border-top-right-radius: 6px;
  border-bottom-right-radius: 6px;
}
.win-row:last-child td {
  border-bottom-color: transparent;
}
.win-row:focus-visible {
  outline: 2px solid var(--win-accent);
  outline-offset: -2px;
}
</style>
