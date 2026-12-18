<script setup lang="ts">
import { computed } from 'vue'
import { ChevronLeft, ChevronRight } from 'lucide-vue-next'
import WinButton from './WinButton.vue'
import { dinhDangSo } from '@/utils/dinhDang'

/** Thanh phân trang cursor Trước/Sau (danh sách lớn từ server – PRD §9.1). */
const props = defineProps<{
  trang: number
  kichThuoc: number
  soDong: number
  tongSo: number
  coTrangSau: boolean
  loading?: boolean
  /** Danh từ đếm, VD "tài khoản". */
  donVi: string
}>()
const emit = defineEmits<{ trangSau: []; trangTruoc: [] }>()

const tuDong = computed(() => (props.trang - 1) * props.kichThuoc + (props.soDong ? 1 : 0))
const denDong = computed(() => (props.trang - 1) * props.kichThuoc + props.soDong)
</script>

<template>
  <nav class="flex flex-wrap items-center justify-between gap-2 px-1 text-sm text-fg-muted" aria-label="Phân trang">
    <span aria-live="polite">
      <template v-if="props.tongSo > 0">
        {{ dinhDangSo(tuDong) }}–{{ dinhDangSo(denDong) }} / {{ dinhDangSo(props.tongSo) }} {{ props.donVi }}
      </template>
      <template v-else>0 {{ props.donVi }}</template>
    </span>
    <span class="flex items-center gap-2">
      <WinButton size="sm" :icon="ChevronLeft" :disabled="props.trang <= 1 || props.loading" @click="emit('trangTruoc')">Trước</WinButton>
      <span class="min-w-14 text-center">Trang {{ props.trang }}</span>
      <WinButton size="sm" :icon-right="ChevronRight" :disabled="!props.coTrangSau || props.loading" @click="emit('trangSau')">Sau</WinButton>
    </span>
  </nav>
</template>
