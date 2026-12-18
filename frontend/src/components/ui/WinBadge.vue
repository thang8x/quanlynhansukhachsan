<script setup lang="ts">
import type { IconComponent, StatusVariant } from '@/types/ui'

/**
 * Badge trạng thái: nền pastel + chữ đậm cùng tông.
 * VD: HĐ hiệu lực `success` (#DFF6DD/#107C10) · sắp hết hạn `warning` (#FFF4CE/#9D5D00) · đã hết hạn `danger`
 * · `brass` (vàng đồng #D97706) cho huy hiệu đặc thù khách sạn.
 */
const props = withDefaults(defineProps<{ variant?: StatusVariant; icon?: IconComponent; dot?: boolean; size?: 'sm' | 'md' }>(), {
  variant: 'neutral',
  size: 'md',
})

const LOP_BIEN_THE: Record<StatusVariant, string> = {
  neutral: 'bg-subtle-hover text-fg-muted',
  accent: 'bg-accent-soft text-accent',
  success: 'bg-success-bg text-success-fg',
  warning: 'bg-warning-bg text-warning-fg',
  danger: 'bg-danger-bg text-danger-fg',
  info: 'bg-info-bg text-info-fg',
  brass: 'bg-brass-bg text-brass-fg',
}
</script>

<template>
  <span
    class="inline-flex shrink-0 items-center gap-1 whitespace-nowrap rounded font-semibold"
    :class="[LOP_BIEN_THE[props.variant], props.size === 'sm' ? 'h-5 px-1.5 text-[11px]' : 'h-6 px-2 text-xs']"
  >
    <span v-if="props.dot" class="size-1.5 rounded-full bg-current" aria-hidden="true" />
    <component :is="props.icon" v-else-if="props.icon" :size="12" :stroke-width="2" aria-hidden="true" />
    <slot />
  </span>
</template>
