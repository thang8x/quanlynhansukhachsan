<script setup lang="ts">
/** ProgressRing kiểu Windows 11 (vòng tải không xác định). */
const props = withDefaults(defineProps<{ size?: 'sm' | 'md' | 'lg'; label?: string }>(), {
  size: 'md',
  label: 'Đang tải',
})

const KICH_THUOC = { sm: 16, md: 24, lg: 40 } as const
</script>

<template>
  <svg
    role="progressbar"
    :aria-label="props.label"
    :width="KICH_THUOC[props.size]"
    :height="KICH_THUOC[props.size]"
    viewBox="0 0 16 16"
    class="win-spinner shrink-0"
  >
    <circle cx="8" cy="8" r="7" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" />
  </svg>
</template>

<style scoped>
.win-spinner {
  animation: win-spin 2s linear infinite;
}
.win-spinner circle {
  stroke-dasharray: 44;
  stroke-dashoffset: 33;
  transform-origin: center;
  animation: win-dash 1.5s ease-in-out infinite;
}
@keyframes win-spin {
  to {
    transform: rotate(360deg);
  }
}
@keyframes win-dash {
  0% {
    stroke-dashoffset: 42;
  }
  50% {
    stroke-dashoffset: 14;
    transform: rotate(135deg);
  }
  100% {
    stroke-dashoffset: 42;
    transform: rotate(450deg);
  }
}
@media (prefers-reduced-motion: reduce) {
  .win-spinner,
  .win-spinner circle {
    animation-duration: 4s;
  }
}
</style>
