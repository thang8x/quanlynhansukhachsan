<script setup lang="ts">
import { computed } from 'vue'
import { ChevronLeft, ChevronRight } from 'lucide-vue-next'
import { dinhDangSo } from '@/utils/dinhDang'

/** Phân trang cho bảng dữ liệu: "1–20 trên 135" + số trang rút gọn (1 … 4 5 6 … 12). */
const props = withDefaults(defineProps<{ total: number; pageSizeOptions?: number[]; showPageSize?: boolean }>(), {
  pageSizeOptions: () => [10, 20, 50, 100],
  showPageSize: true,
})

const page = defineModel<number>('page', { required: true })
const pageSize = defineModel<number>('pageSize', { required: true })

const soTrang = computed(() => Math.max(1, Math.ceil(props.total / pageSize.value)))
const tu = computed(() => (props.total === 0 ? 0 : (page.value - 1) * pageSize.value + 1))
const den = computed(() => Math.min(page.value * pageSize.value, props.total))

/** Danh sách nút trang; `null` = dấu "…". */
const cacTrang = computed<Array<number | null>>(() => {
  const tong = soTrang.value
  if (tong <= 7) return Array.from({ length: tong }, (_, i) => i + 1)

  const batDau = Math.max(2, page.value - 1)
  const ketThuc = Math.min(tong - 1, page.value + 1)
  const ds: Array<number | null> = [1]
  if (batDau > 2) ds.push(null)
  for (let trang = batDau; trang <= ketThuc; trang++) ds.push(trang)
  if (ketThuc < tong - 1) ds.push(null)
  ds.push(tong)
  return ds
})

function chuyenTrang(trang: number): void {
  page.value = Math.min(Math.max(1, trang), soTrang.value)
}

const LOP_NUT =
  'grid h-8 min-w-8 place-items-center rounded px-2 text-sm transition-colors duration-150 hover:bg-subtle-hover disabled:pointer-events-none disabled:opacity-40'
</script>

<template>
  <nav class="flex flex-wrap items-center justify-between gap-3 text-sm text-fg-muted" aria-label="Phân trang">
    <div class="flex items-center gap-3">
      <span>{{ dinhDangSo(tu) }}–{{ dinhDangSo(den) }} trên {{ dinhDangSo(props.total) }}</span>
      <label v-if="props.showPageSize" class="flex items-center gap-1.5">
        <span class="hidden sm:inline">Số dòng</span>
        <select
          v-model.number="pageSize"
          class="h-7 rounded border border-stroke-strong/40 bg-control px-1.5 text-fg outline-none focus-visible:border-accent"
        >
          <option v-for="so in props.pageSizeOptions" :key="so" :value="so">{{ so }}</option>
        </select>
      </label>
    </div>

    <div class="flex items-center gap-0.5">
      <button type="button" :class="LOP_NUT" :disabled="page <= 1" aria-label="Trang trước" @click="chuyenTrang(page - 1)">
        <ChevronLeft :size="16" :stroke-width="1.75" />
      </button>
      <template v-for="(trang, i) in cacTrang" :key="trang ?? `cach-${i}`">
        <span v-if="trang === null" class="px-1" aria-hidden="true">…</span>
        <button
          v-else
          type="button"
          :class="[LOP_NUT, trang === page ? 'bg-accent-soft font-semibold text-accent hover:bg-accent-soft' : 'text-fg']"
          :aria-current="trang === page ? 'page' : undefined"
          @click="chuyenTrang(trang)"
        >
          {{ trang }}
        </button>
      </template>
      <button type="button" :class="LOP_NUT" :disabled="page >= soTrang" aria-label="Trang sau" @click="chuyenTrang(page + 1)">
        <ChevronRight :size="16" :stroke-width="1.75" />
      </button>
    </div>
  </nav>
</template>
