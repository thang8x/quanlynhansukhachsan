<script setup lang="ts">
import { computed } from 'vue'
import type { IconComponent } from '@/types/ui'
import WinSpinner from './WinSpinner.vue'

/**
 * Nút Fluent Win11.
 * - `accent`: hành động chính (nền #0067C0) · `standard`: mặc định · `subtle`: không viền (toolbar) · `danger`: thao tác xóa/hủy.
 * - `loading`: hiện ProgressRing và chặn bấm lặp.
 */
const props = withDefaults(
  defineProps<{
    variant?: 'accent' | 'standard' | 'subtle' | 'danger'
    size?: 'sm' | 'md' | 'lg'
    type?: 'button' | 'submit' | 'reset'
    icon?: IconComponent
    iconRight?: IconComponent
    loading?: boolean
    disabled?: boolean
    block?: boolean
    /** Chỉ có icon (bắt buộc truyền `ariaLabel`). */
    iconOnly?: boolean
    ariaLabel?: string
  }>(),
  { variant: 'standard', size: 'md', type: 'button' },
)

defineEmits<{ click: [event: MouseEvent] }>()

const biVoHieu = computed(() => props.disabled || props.loading)

const lopBienThe: Record<NonNullable<typeof props.variant>, string> = {
  accent:
    'bg-accent text-fg-on-accent border-black/10 border-b-black/30 hover:bg-accent-hover active:opacity-90 dark:text-black dark:border-white/10',
  standard:
    'bg-control text-fg border-stroke-strong/50 border-b-stroke-strong hover:bg-control-hover active:bg-subtle active:text-fg-muted',
  subtle: 'bg-transparent text-fg border-transparent hover:bg-subtle-hover active:bg-subtle',
  danger: 'bg-danger-fg text-white border-black/10 hover:opacity-90 active:opacity-80 dark:text-black',
}

const lopKichThuoc = computed(() => {
  if (props.iconOnly) return { sm: 'size-7', md: 'size-8', lg: 'size-10' }[props.size]
  return { sm: 'h-7 px-2.5 text-xs gap-1.5', md: 'h-8 px-3 text-sm gap-2', lg: 'h-10 px-4 text-sm gap-2' }[props.size]
})

const kichThuocIcon = computed(() => (props.size === 'sm' ? 14 : 16))
</script>

<template>
  <button
    :type="props.type"
    :disabled="biVoHieu"
    :aria-busy="props.loading || undefined"
    :aria-label="props.ariaLabel"
    class="relative inline-flex shrink-0 cursor-default select-none items-center justify-center rounded border font-medium transition-colors duration-150 disabled:pointer-events-none disabled:opacity-50"
    :class="[lopBienThe[props.variant], lopKichThuoc, { 'w-full': props.block }]"
    @click="$emit('click', $event)"
  >
    <WinSpinner v-if="props.loading" size="sm" />
    <component :is="props.icon" v-else-if="props.icon" :size="kichThuocIcon" :stroke-width="1.75" aria-hidden="true" />
    <span v-if="!props.iconOnly && $slots.default" class="truncate"><slot /></span>
    <component :is="props.iconRight" v-if="props.iconRight && !props.iconOnly" :size="kichThuocIcon" :stroke-width="1.75" aria-hidden="true" />
  </button>
</template>
