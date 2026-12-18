<script setup lang="ts">
import { computed, nextTick, ref, watch } from 'vue'
import { ChevronLeft, ChevronRight } from 'lucide-vue-next'
import { chuyenThanhNgay, sangLocalDate } from '@/utils/dinhDang'

/**
 * Lịch tháng Fluent (dùng trong `WinDatePicker`). Tuần bắt đầu thứ Hai.
 * Bàn phím trên lưới: ←/→ ±1 ngày · ↑/↓ ±7 ngày · PageUp/PageDown ±1 tháng · Home/End đầu/cuối tuần · Enter chọn.
 */
const props = defineProps<{
  /** `yyyy-MM-dd` hoặc rỗng. */
  value: string
  min?: string
  max?: string
}>()
const emit = defineEmits<{ chon: [ngay: string] }>()

const THU = ['T2', 'T3', 'T4', 'T5', 'T6', 'T7', 'CN']
const TEN_THANG = Array.from({ length: 12 }, (_, i) => `Tháng ${i + 1}`)
const SO_NAM_TRUOC = 100
const SO_NAM_SAU = 10

const homNay = sangLocalDate(new Date())
const tieuDiem = ref(props.value || clamp(homNay))
const luoi = ref<HTMLElement | null>(null)

const ngayTieuDiem = computed(() => chuyenThanhNgay(tieuDiem.value) ?? new Date())
const thang = computed(() => ngayTieuDiem.value.getMonth())
const nam = computed(() => ngayTieuDiem.value.getFullYear())

const dsNam = computed(() => {
  const hienTai = new Date().getFullYear()
  const tu = props.min ? Number(props.min.slice(0, 4)) : hienTai - SO_NAM_TRUOC
  const den = props.max ? Number(props.max.slice(0, 4)) : hienTai + SO_NAM_SAU
  return Array.from({ length: Math.max(den - tu + 1, 1) }, (_, i) => tu + i)
})

/** 42 ô (6 tuần) bắt đầu từ thứ Hai trước/đúng ngày 1 của tháng. */
const dsO = computed(() => {
  const dauThang = new Date(nam.value, thang.value, 1)
  const lech = (dauThang.getDay() + 6) % 7
  return Array.from({ length: 42 }, (_, i) => {
    const d = new Date(nam.value, thang.value, 1 - lech + i)
    const giaTri = sangLocalDate(d)
    return { giaTri, ngay: d.getDate(), trongThang: d.getMonth() === thang.value, biKhoa: ngoaiKhoang(giaTri) }
  })
})

function ngoaiKhoang(ngay: string): boolean {
  return Boolean((props.min && ngay < props.min) || (props.max && ngay > props.max))
}

function clamp(ngay: string): string {
  if (props.min && ngay < props.min) return props.min
  if (props.max && ngay > props.max) return props.max
  return ngay
}

function congNgay(soNgay: number): void {
  const d = ngayTieuDiem.value
  tieuDiem.value = clamp(sangLocalDate(new Date(d.getFullYear(), d.getMonth(), d.getDate() + soNgay)))
}

function datThang(namMoi: number, thangMoi: number): void {
  const soNgayTrongThang = new Date(namMoi, thangMoi + 1, 0).getDate()
  const ngay = Math.min(ngayTieuDiem.value.getDate(), soNgayTrongThang)
  tieuDiem.value = clamp(sangLocalDate(new Date(namMoi, thangMoi, ngay)))
}

function congThang(soThang: number): void {
  const tong = nam.value * 12 + thang.value + soThang
  datThang(Math.floor(tong / 12), tong % 12)
}

function onKeydown(su: KeyboardEvent): void {
  const thuTrongTuan = (ngayTieuDiem.value.getDay() + 6) % 7
  const hanhDong: Record<string, () => void> = {
    ArrowLeft: () => congNgay(-1),
    ArrowRight: () => congNgay(1),
    ArrowUp: () => congNgay(-7),
    ArrowDown: () => congNgay(7),
    PageUp: () => congThang(-1),
    PageDown: () => congThang(1),
    Home: () => congNgay(-thuTrongTuan),
    End: () => congNgay(6 - thuTrongTuan),
    Enter: () => chon(tieuDiem.value),
    ' ': () => chon(tieuDiem.value),
  }
  const thucHien = hanhDong[su.key]
  if (!thucHien) return
  su.preventDefault()
  thucHien()
  void focusTieuDiem()
}

function chon(ngay: string): void {
  if (!ngoaiKhoang(ngay)) emit('chon', ngay)
}

async function focusTieuDiem(): Promise<void> {
  await nextTick()
  luoi.value?.querySelector<HTMLElement>('[tabindex="0"]')?.focus()
}

watch(
  () => props.value,
  (v) => {
    if (v) tieuDiem.value = v
  },
)

defineExpose({ focus: focusTieuDiem })
</script>

<template>
  <div class="w-72 select-none p-3">
    <div class="mb-2 flex items-center gap-1">
      <button type="button" aria-label="Tháng trước" class="grid size-8 place-items-center rounded text-fg-muted hover:bg-subtle-hover" @click="congThang(-1)">
        <ChevronLeft :size="16" :stroke-width="1.75" />
      </button>
      <select
        :value="thang"
        aria-label="Tháng"
        class="h-8 min-w-0 flex-1 rounded bg-transparent px-1 text-sm font-semibold text-fg hover:bg-subtle-hover"
        @change="datThang(nam, Number(($event.target as HTMLSelectElement).value))"
      >
        <option v-for="(ten, i) in TEN_THANG" :key="ten" :value="i">{{ ten }}</option>
      </select>
      <select
        :value="nam"
        aria-label="Năm"
        class="h-8 w-20 rounded bg-transparent px-1 text-sm font-semibold text-fg hover:bg-subtle-hover"
        @change="datThang(Number(($event.target as HTMLSelectElement).value), thang)"
      >
        <option v-for="n in dsNam" :key="n" :value="n">{{ n }}</option>
      </select>
      <button type="button" aria-label="Tháng sau" class="grid size-8 place-items-center rounded text-fg-muted hover:bg-subtle-hover" @click="congThang(1)">
        <ChevronRight :size="16" :stroke-width="1.75" />
      </button>
    </div>

    <div ref="luoi" role="grid" :aria-label="`${TEN_THANG[thang]} ${nam}`" @keydown="onKeydown">
      <div role="row" class="grid grid-cols-7">
        <span v-for="t in THU" :key="t" role="columnheader" class="grid h-8 place-items-center text-xs text-fg-muted">{{ t }}</span>
      </div>
      <div role="row" class="grid grid-cols-7 gap-y-0.5">
        <button
          v-for="o in dsO"
          :key="o.giaTri"
          type="button"
          role="gridcell"
          :tabindex="o.giaTri === tieuDiem ? 0 : -1"
          :aria-selected="o.giaTri === props.value"
          :aria-current="o.giaTri === homNay ? 'date' : undefined"
          :disabled="o.biKhoa"
          class="mx-auto grid size-9 place-items-center rounded-full text-sm transition-colors duration-100 disabled:opacity-30"
          :class="[
            o.giaTri === props.value
              ? 'bg-accent text-fg-on-accent hover:bg-accent-hover dark:text-black'
              : 'hover:bg-subtle-hover',
            o.trongThang ? 'text-fg' : 'text-fg-subtle',
            o.giaTri === homNay && o.giaTri !== props.value ? 'font-semibold text-accent ring-1 ring-accent' : '',
          ]"
          @click="(tieuDiem = o.giaTri), chon(o.giaTri)"
        >
          {{ o.ngay }}
        </button>
      </div>
    </div>
  </div>
</template>
