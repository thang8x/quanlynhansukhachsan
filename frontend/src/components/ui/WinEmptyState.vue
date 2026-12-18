<script setup lang="ts">
import { Inbox } from 'lucide-vue-next'
import type { IconComponent } from '@/types/ui'

/** Trạng thái rỗng: biểu tượng, tiêu đề, mô tả và hành động (slot `action`). */
const props = withDefaults(
  defineProps<{ title: string; description?: string; icon?: IconComponent; compact?: boolean }>(),
  { icon: () => Inbox },
)
</script>

<template>
  <div class="flex flex-col items-center justify-center text-center" :class="props.compact ? 'gap-2 px-4 py-6' : 'gap-3 px-6 py-12'">
    <div class="grid place-items-center rounded-full bg-accent-soft text-accent" :class="props.compact ? 'size-10' : 'size-14'">
      <component :is="props.icon" :size="props.compact ? 20 : 28" :stroke-width="1.75" aria-hidden="true" />
    </div>
    <div class="max-w-sm">
      <p class="font-semibold text-fg" :class="props.compact ? 'text-sm' : 'text-base'">{{ props.title }}</p>
      <p v-if="props.description" class="mt-1 text-sm text-fg-muted">{{ props.description }}</p>
    </div>
    <div v-if="$slots.action" class="mt-1"><slot name="action" /></div>
  </div>
</template>
