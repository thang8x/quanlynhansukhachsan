<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { dinhDangSo } from '@/utils/dinhDang'
import { bienTheTran, phanTramThanh } from '@/utils/phieuOT'

/**
 * Thanh trần giờ OT (module-4/05 §3.4): nhãn, "giờ / trần", thanh tỷ lệ. Màu theo mức: < 80% trung tính,
 * 80–100% cảnh báo, vượt trần nguy hiểm – luôn kèm số để không chỉ dựa vào màu.
 */
const props = defineProps<{ nhan: string; gio: number; tran: number }>()
const { t } = useI18n()
const bienThe = computed(() => bienTheTran(props.gio, props.tran))
const rong = computed(() => phanTramThanh(props.gio, props.tran))
const LOP: Record<string, string> = { neutral: 'bg-fg-muted/60', warning: 'bg-brass', danger: 'bg-danger-fg' }
</script>

<template>
  <div class="flex min-w-40 flex-1 flex-col gap-1">
    <div class="flex items-baseline justify-between gap-2 text-xs">
      <span class="text-fg-muted">{{ props.nhan }}</span>
      <span class="font-semibold tabular-nums" :class="bienThe === 'danger' ? 'text-danger-fg' : bienThe === 'warning' ? 'text-warning-fg' : 'text-fg'">
        {{ t('tangCa.xemTruoc.gioTrenTran', { gio: dinhDangSo(props.gio), tran: dinhDangSo(props.tran) }) }}
      </span>
    </div>
    <div
      class="h-1.5 overflow-hidden rounded-full bg-subtle-hover" role="meter" :aria-label="props.nhan"
      :aria-valuenow="props.gio" aria-valuemin="0" :aria-valuemax="props.tran"
    >
      <div class="h-full rounded-full transition-[width] duration-300 motion-reduce:transition-none" :class="LOP[bienThe]" :style="{ width: `${rong}%` }" />
    </div>
  </div>
</template>
