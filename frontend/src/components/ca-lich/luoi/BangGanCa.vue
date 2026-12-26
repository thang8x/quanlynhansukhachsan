<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { Eraser } from 'lucide-vue-next'
import ChipCa from '@/components/ca-lich/ChipCa.vue'

/**
 * Bảng gán ca phía trên lưới (module-5/05 §3.5 – thay cho menu nổi): bấm ca để gán cho ô / vùng đang chọn,
 * hoặc gõ mã ca trên bàn phím khi lưới đang focus. "Xóa ca" = Delete.
 */
defineProps<{
  ca: readonly { id: number; ma: string; ten: string; laCaNghi: boolean; mauHienThi?: string | null }[]
  soO: number
  tat: boolean
}>()
const emit = defineEmits<{ gan: [caId: number | null] }>()
const { t } = useI18n()
</script>

<template>
  <div class="flex flex-wrap items-center gap-1.5" role="toolbar" :aria-label="t('lich.menu.tieuDe')">
    <span class="mr-1 text-xs text-fg-muted">{{ t('lich.menu.tieuDe') }}</span>
    <button
      v-for="c in ca" :key="c.id" type="button" :disabled="tat || soO === 0" :title="c.ten"
      class="rounded-md p-0.5 transition-colors duration-150 hover:bg-subtle disabled:cursor-not-allowed disabled:opacity-40
        focus-visible:outline-2 focus-visible:outline-accent"
      @click="emit('gan', c.id)"
    >
      <ChipCa :ma="c.ma" :mau="c.mauHienThi" :la-ca-nghi="c.laCaNghi" />
    </button>
    <button
      type="button" :disabled="tat || soO === 0"
      class="inline-flex items-center gap-1 rounded-md px-2 py-1 text-xs text-fg-muted transition-colors duration-150 hover:bg-subtle
        disabled:cursor-not-allowed disabled:opacity-40 focus-visible:outline-2 focus-visible:outline-accent"
      @click="emit('gan', null)"
    >
      <Eraser class="size-3.5" :stroke-width="1.75" aria-hidden="true" />{{ t('lich.menu.xoa') }}
    </button>
    <span class="ml-auto hidden text-[11px] text-fg-subtle lg:inline">{{ t('lich.menu.huongDan') }}</span>
  </div>
</template>
