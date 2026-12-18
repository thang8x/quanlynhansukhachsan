<script setup lang="ts">
import { CircleAlert, CircleCheck, Info, TriangleAlert, X } from 'lucide-vue-next'
import type { InfoSeverity } from '@/types/ui'

/** InfoBar Win11: thông báo nội tuyến (VD: lỗi đăng nhập, cảnh báo trên form). */
const props = withDefaults(
  defineProps<{ severity?: InfoSeverity; title?: string; message?: string; closable?: boolean }>(),
  { severity: 'info' },
)
defineEmits<{ close: [] }>()

const CAU_HINH = {
  info: { icon: Info, lop: 'bg-info-bg', mauIcon: 'text-info-fg' },
  success: { icon: CircleCheck, lop: 'bg-success-bg', mauIcon: 'text-success-fg' },
  warning: { icon: TriangleAlert, lop: 'bg-warning-bg', mauIcon: 'text-warning-fg' },
  error: { icon: CircleAlert, lop: 'bg-danger-bg', mauIcon: 'text-danger-fg' },
} as const
</script>

<template>
  <div
    :role="props.severity === 'error' || props.severity === 'warning' ? 'alert' : 'status'"
    class="flex items-start gap-3 rounded-lg border border-stroke px-4 py-3 text-sm text-fg"
    :class="CAU_HINH[props.severity].lop"
  >
    <component :is="CAU_HINH[props.severity].icon" :size="18" :stroke-width="1.75" class="mt-px shrink-0" :class="CAU_HINH[props.severity].mauIcon" aria-hidden="true" />
    <div class="min-w-0 flex-1">
      <span v-if="props.title" class="mr-2 font-semibold">{{ props.title }}</span>
      <span v-if="props.message">{{ props.message }}</span>
      <slot />
    </div>
    <button
      v-if="props.closable"
      type="button"
      aria-label="Đóng thông báo"
      class="-my-1 -mr-2 grid size-7 shrink-0 place-items-center rounded text-fg-muted hover:bg-subtle-hover"
      @click="$emit('close')"
    >
      <X :size="16" :stroke-width="1.75" />
    </button>
  </div>
</template>
