<script setup lang="ts">
import { computed, nextTick, ref, watch } from 'vue'
import { ChevronRight } from 'lucide-vue-next'
import type { NutCay } from '@/types/ui'
import { khopTuKhoa } from '@/utils/chuoi'

type IdNut = NutCay['id']

interface DongCay {
  nut: NutCay
  cap: number
  chaId: IdNut | null
  coCon: boolean
  moRong: boolean
  viTri: number
  soAnhEm: number
}

/**
 * Cây Fluent (kiểu Explorer Win11): vạch pill ở nút đang chọn, số phụ bên phải.
 * `tuKhoa` lọc không dấu và tự mở nhánh chứa kết quả. Bàn phím: ↑/↓ · → mở/vào con · ← đóng/về cha · Home/End · Enter chọn.
 */
const props = withDefaults(defineProps<{ nodes: NutCay[]; tuKhoa?: string; ariaLabel?: string }>(), { tuKhoa: '' })

const chon = defineModel<IdNut | null>({ default: null })
const moRong = defineModel<IdNut[]>('expanded', { default: () => [] })

const goc = ref<HTMLElement | null>(null)
const tieuDiem = ref<IdNut | null>(chon.value)

/** Nút khớp từ khóa hoặc có hậu duệ khớp. */
function coKhop(nut: NutCay): boolean {
  return khopTuKhoa(nut.label, props.tuKhoa) || (nut.children ?? []).some(coKhop)
}

const dsDong = computed<DongCay[]>(() => {
  const dangLoc = props.tuKhoa.trim() !== ''
  const daMo = new Set(moRong.value)
  const kq: DongCay[] = []
  const duyet = (ds: NutCay[], cap: number, chaId: IdNut | null): void => {
    const hien = dangLoc ? ds.filter(coKhop) : ds
    hien.forEach((nut, i) => {
      const con = nut.children ?? []
      const mo = con.length > 0 && (dangLoc || daMo.has(nut.id))
      kq.push({ nut, cap, chaId, coCon: con.length > 0, moRong: mo, viTri: i + 1, soAnhEm: hien.length })
      if (mo) duyet(con, cap + 1, nut.id)
    })
  }
  duyet(props.nodes, 1, null)
  return kq
})

const idTieuDiemHieuLuc = computed(() =>
  dsDong.value.some((d) => d.nut.id === tieuDiem.value) ? tieuDiem.value : (dsDong.value[0]?.nut.id ?? null),
)

function batTat(dong: DongCay, mo?: boolean): void {
  if (!dong.coCon) return
  const muonMo = mo ?? !dong.moRong
  moRong.value = muonMo
    ? [...new Set([...moRong.value, dong.nut.id])]
    : moRong.value.filter((id) => id !== dong.nut.id)
}

function chonNut(dong: DongCay): void {
  tieuDiem.value = dong.nut.id
  chon.value = dong.nut.id
}

async function focusNut(id: IdNut | null | undefined): Promise<void> {
  if (id == null) return
  tieuDiem.value = id
  await nextTick()
  goc.value?.querySelector<HTMLElement>('[tabindex="0"]')?.focus()
}

function onKeydown(su: KeyboardEvent): void {
  const ds = dsDong.value
  const i = ds.findIndex((d) => d.nut.id === idTieuDiemHieuLuc.value)
  const dong = ds[i]
  if (!dong) return
  const xuLy: Record<string, () => void> = {
    ArrowDown: () => void focusNut(ds[Math.min(i + 1, ds.length - 1)]?.nut.id),
    ArrowUp: () => void focusNut(ds[Math.max(i - 1, 0)]?.nut.id),
    Home: () => void focusNut(ds[0]?.nut.id),
    End: () => void focusNut(ds[ds.length - 1]?.nut.id),
    ArrowRight: () => (dong.coCon && !dong.moRong ? batTat(dong, true) : dong.moRong && void focusNut(ds[i + 1]?.nut.id)),
    ArrowLeft: () => (dong.moRong ? batTat(dong, false) : void focusNut(dong.chaId)),
    Enter: () => chonNut(dong),
    ' ': () => chonNut(dong),
  }
  const thucHien = xuLy[su.key]
  if (!thucHien) return
  su.preventDefault()
  thucHien()
}

watch(chon, (id) => {
  if (id != null) tieuDiem.value = id
})
</script>

<template>
  <ul ref="goc" role="tree" :aria-label="props.ariaLabel" class="flex flex-col gap-0.5" @keydown="onKeydown">
    <li
      v-for="dong in dsDong"
      :key="String(dong.nut.id)"
      role="treeitem"
      :aria-level="dong.cap"
      :aria-setsize="dong.soAnhEm"
      :aria-posinset="dong.viTri"
      :aria-expanded="dong.coCon ? dong.moRong : undefined"
      :aria-selected="dong.nut.id === chon"
      :tabindex="dong.nut.id === idTieuDiemHieuLuc ? 0 : -1"
      class="relative flex h-8 cursor-default items-center gap-1 rounded pr-2 text-sm outline-none transition-colors duration-150 focus-visible:ring-2 focus-visible:ring-accent"
      :class="[
        dong.nut.id === chon ? 'bg-subtle-hover font-semibold' : 'hover:bg-subtle-hover',
        dong.nut.mo ? 'text-fg-subtle' : 'text-fg',
      ]"
      :style="{ paddingLeft: `${(dong.cap - 1) * 20 + 4}px` }"
      @click="chonNut(dong)"
    >
      <span v-if="dong.nut.id === chon" class="win-pill" aria-hidden="true" />
      <button
        v-if="dong.coCon"
        type="button"
        tabindex="-1"
        :aria-label="dong.moRong ? 'Thu gọn' : 'Mở rộng'"
        class="grid size-6 shrink-0 place-items-center rounded text-fg-muted hover:bg-subtle-hover"
        @click.stop="batTat(dong)"
      >
        <ChevronRight :size="14" :stroke-width="1.75" class="transition-transform duration-150" :class="{ 'rotate-90': dong.moRong }" />
      </button>
      <span v-else class="size-6 shrink-0" aria-hidden="true" />
      <span class="min-w-0 flex-1 truncate">{{ dong.nut.label }}</span>
      <span v-if="dong.nut.phu !== undefined" class="shrink-0 text-xs font-normal tabular-nums text-fg-muted">{{ dong.nut.phu }}</span>
    </li>
    <li v-if="dsDong.length === 0" class="px-3 py-2 text-sm text-fg-muted"><slot name="empty">Không có mục phù hợp</slot></li>
  </ul>
</template>
