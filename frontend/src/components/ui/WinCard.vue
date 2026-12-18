<script setup lang="ts">
import type { IconComponent } from '@/types/ui'

/** Layer Card Win11: nền trắng/#2B2B2B, viền siêu mảnh, bo 8px, bóng rất nhẹ. */
const props = withDefaults(
  defineProps<{
    title?: string
    subtitle?: string
    icon?: IconComponent
    padding?: 'none' | 'sm' | 'md'
    /** Thẻ bấm được (hover nhẹ). */
    interactive?: boolean
  }>(),
  { padding: 'md' },
)

const LOP_PADDING = { none: '', sm: 'p-3', md: 'p-5' } as const
</script>

<template>
  <section
    class="win-layer flex flex-col"
    :class="{ 'cursor-default transition-colors duration-150 hover:bg-card-hover': props.interactive }"
  >
    <header
      v-if="props.title || $slots.header || $slots.actions"
      class="flex items-start justify-between gap-3"
      :class="props.padding === 'none' ? 'border-b border-stroke px-5 py-3.5' : [LOP_PADDING[props.padding], 'pb-0']"
    >
      <slot name="header">
        <div class="flex min-w-0 items-center gap-2.5">
          <component :is="props.icon" v-if="props.icon" :size="18" :stroke-width="1.75" class="shrink-0 text-accent" aria-hidden="true" />
          <div class="min-w-0">
            <h2 class="truncate text-base font-semibold text-fg">{{ props.title }}</h2>
            <p v-if="props.subtitle" class="mt-0.5 text-xs text-fg-muted">{{ props.subtitle }}</p>
          </div>
        </div>
      </slot>
      <div v-if="$slots.actions" class="flex shrink-0 items-center gap-1"><slot name="actions" /></div>
    </header>

    <div class="flex-1" :class="[LOP_PADDING[props.padding], { 'pt-4': props.padding !== 'none' && (props.title || $slots.header) }]">
      <slot />
    </div>

    <footer v-if="$slots.footer" class="flex items-center justify-end gap-2 rounded-b-lg border-t border-stroke bg-subtle px-5 py-3">
      <slot name="footer" />
    </footer>
  </section>
</template>
