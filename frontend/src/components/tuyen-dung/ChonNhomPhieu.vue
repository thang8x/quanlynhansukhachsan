<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { DS_NHOM_PHIEU, type NhomPhieu } from '@/composables/useTuyenDung'

/** Thanh chọn nhóm phiếu kiểu Win11 SelectorBar: nhãn + số đếm, vạch accent dưới mục đang chọn. */
const props = defineProps<{ soLuong: Record<NhomPhieu, number> }>()
const nhom = defineModel<NhomPhieu>({ required: true })
const { t } = useI18n()

function phim(e: KeyboardEvent): void {
  const i = DS_NHOM_PHIEU.indexOf(nhom.value)
  const ke = e.key === 'ArrowRight' ? i + 1 : e.key === 'ArrowLeft' ? i - 1 : null
  if (ke === null) return
  e.preventDefault()
  nhom.value = DS_NHOM_PHIEU[(ke + DS_NHOM_PHIEU.length) % DS_NHOM_PHIEU.length]!
}
</script>

<template>
  <div class="flex flex-wrap gap-1" role="radiogroup" :aria-label="t('tuyenDung.tab.phieu')" @keydown="phim">
    <button
      v-for="n in DS_NHOM_PHIEU" :key="n" type="button" role="radio" :aria-checked="nhom === n" :tabindex="nhom === n ? 0 : -1"
      class="relative inline-flex items-center gap-1.5 rounded px-3 py-1.5 text-sm transition-colors duration-150 hover:bg-subtle-hover"
      :class="nhom === n ? 'font-semibold text-fg' : 'text-fg-muted'"
      @click="nhom = n"
    >
      {{ t(`tuyenDung.phieu.nhom.${n}`) }}
      <span
        v-if="props.soLuong[n] > 0" class="rounded-full px-1.5 text-xs tabular-nums"
        :class="n === 'canToiXuLy' ? 'bg-accent text-fg-on-accent' : 'bg-subtle-hover text-fg-muted'"
      >{{ props.soLuong[n] }}</span>
      <span v-if="nhom === n" class="absolute inset-x-3 -bottom-px h-[3px] rounded-full bg-accent" aria-hidden="true" />
    </button>
  </div>
</template>
