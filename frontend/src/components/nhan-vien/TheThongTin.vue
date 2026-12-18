<script setup lang="ts">
import { Pencil } from 'lucide-vue-next'
import { WinButton } from '@/components/ui'

export interface DongThongTin {
  nhan: string
  giaTri: string | null | undefined
  /** Chiếm cả hàng (địa chỉ, ghi chú dài). */
  rong?: boolean
}

/** Thẻ hiển thị nhóm thông tin dạng nhãn – giá trị (chỉ đọc), nút "Sửa" tùy chọn. */
const props = defineProps<{ tieuDe: string; dong: DongThongTin[]; duocSua?: boolean; ghiChu?: string }>()
defineEmits<{ sua: [] }>()
</script>

<template>
  <section class="win-layer flex flex-col gap-3 p-4" :aria-label="props.tieuDe">
    <header class="flex items-center justify-between gap-2">
      <h2 class="text-base font-semibold text-fg">{{ props.tieuDe }}</h2>
      <WinButton v-if="props.duocSua" size="sm" variant="subtle" :icon="Pencil" @click="$emit('sua')">Sửa</WinButton>
    </header>
    <p v-if="props.ghiChu" class="text-xs text-fg-muted">{{ props.ghiChu }}</p>
    <dl class="grid gap-x-6 gap-y-3 sm:grid-cols-2">
      <div v-for="d in props.dong" :key="d.nhan" :class="{ 'sm:col-span-2': d.rong }">
        <dt class="text-xs text-fg-muted">{{ d.nhan }}</dt>
        <dd class="mt-0.5 break-words text-sm text-fg">{{ d.giaTri || '—' }}</dd>
      </div>
    </dl>
  </section>
</template>
