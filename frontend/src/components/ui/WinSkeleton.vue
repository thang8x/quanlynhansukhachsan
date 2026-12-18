<script setup lang="ts">
import { computed } from 'vue'

/**
 * Khung chờ khi đang tải (shimmer).
 * - `text`: `lines` dòng chữ, dòng cuối ngắn hơn · `rect`: khối (thẻ KPI, ảnh) · `circle`: avatar.
 */
const props = withDefaults(
  defineProps<{ shape?: 'text' | 'rect' | 'circle'; lines?: number; width?: string; height?: string }>(),
  { shape: 'text', lines: 1 },
)

const kieu = computed(() => ({
  width: props.width ?? (props.shape === 'circle' ? '40px' : '100%'),
  height: props.height ?? (props.shape === 'text' ? '12px' : props.shape === 'circle' ? props.width ?? '40px' : '80px'),
}))
</script>

<template>
  <div v-if="props.shape === 'text'" class="flex flex-col gap-2" :style="{ width: kieu.width }" aria-hidden="true">
    <span
      v-for="dong in props.lines"
      :key="dong"
      class="win-skeleton rounded"
      :style="{ height: kieu.height, width: dong === props.lines && props.lines > 1 ? '60%' : '100%' }"
    />
  </div>
  <span
    v-else
    class="win-skeleton block"
    :class="props.shape === 'circle' ? 'rounded-full' : 'rounded-lg'"
    :style="kieu"
    aria-hidden="true"
  />
</template>

<style scoped>
.win-skeleton {
  background: linear-gradient(90deg, var(--win-subtle) 25%, var(--win-subtle-hover) 50%, var(--win-subtle) 75%);
  background-size: 200% 100%;
  animation: win-shimmer 1.4s ease-in-out infinite;
}
@keyframes win-shimmer {
  from {
    background-position: 200% 0;
  }
  to {
    background-position: -200% 0;
  }
}
@media (prefers-reduced-motion: reduce) {
  .win-skeleton {
    animation: none;
  }
}
</style>
