<script setup lang="ts">
import { nextTick, onBeforeUnmount, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { ArrowRightLeft } from 'lucide-vue-next'
import type { TrangThaiHoSoTuyenDung } from '@/graphql/generated/graphql'

/**
 * Menu "Chuyển sang…" trên thẻ hồ sơ – phương án bàn phím cho kéo-thả kanban (05 §5).
 * Chỉ liệt kê bước backend cho phép (`chuyenSangDuoc`). ↑/↓ di chuyển, Esc đóng.
 */
const props = defineProps<{ dich: readonly TrangThaiHoSoTuyenDung[] }>()
const emit = defineEmits<{ chon: [dich: TrangThaiHoSoTuyenDung] }>()
const { t } = useI18n()

const mo = ref(false)
const goc = ref<HTMLElement | null>(null)
const muc = ref<HTMLButtonElement[]>([])

async function batTat(): Promise<void> {
  mo.value = !mo.value
  if (!mo.value) return
  await nextTick()
  muc.value[0]?.focus()
  document.addEventListener('pointerdown', ngoai)
}
function dong(): void {
  mo.value = false
  document.removeEventListener('pointerdown', ngoai)
}
function ngoai(e: PointerEvent): void {
  if (goc.value && !goc.value.contains(e.target as Node)) dong()
}
function phim(e: KeyboardEvent, i: number): void {
  const n = muc.value.length
  if (e.key === 'ArrowDown') muc.value[(i + 1) % n]?.focus()
  else if (e.key === 'ArrowUp') muc.value[(i - 1 + n) % n]?.focus()
  else if (e.key === 'Escape') dong()
  else return
  e.preventDefault()
}
function chon(d: TrangThaiHoSoTuyenDung): void {
  dong()
  emit('chon', d)
}
onBeforeUnmount(() => document.removeEventListener('pointerdown', ngoai))
</script>

<template>
  <div v-if="props.dich.length > 0" ref="goc" class="relative">
    <button
      type="button" class="grid size-7 place-items-center rounded text-fg-muted hover:bg-subtle-hover hover:text-fg"
      :aria-label="t('tuyenDung.hoSo.chuyenSang')" :title="t('tuyenDung.hoSo.chuyenSang')" aria-haspopup="menu" :aria-expanded="mo"
      @click.stop="batTat"
    >
      <ArrowRightLeft :size="15" :stroke-width="1.75" />
    </button>
    <div
      v-if="mo" role="menu" class="win-acrylic absolute right-0 top-8 z-30 flex min-w-44 flex-col rounded-lg border border-stroke p-1 shadow-flyout"
    >
      <button
        v-for="(d, i) in props.dich" :key="d" ref="muc" type="button" role="menuitem"
        class="rounded px-3 py-1.5 text-left text-sm text-fg hover:bg-subtle-hover focus:bg-subtle-hover focus:outline-none"
        :class="d === 'KHONG_TUYEN' ? 'text-danger-fg' : ''"
        @click.stop="chon(d)" @keydown="phim($event, i)"
      >
        {{ t(`tuyenDung.enum.trangThaiHoSo.${d}`) }}
      </button>
    </div>
  </div>
</template>
