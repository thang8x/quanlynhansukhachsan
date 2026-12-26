<script setup lang="ts">
/**
 * Ô mã ca dạng chip màu (mẫu xoay vòng, xem trước kíp, định biên). Ca nghỉ: nền nhạt viền đứt; ô trống: dấu "·".
 * Chữ luôn kèm mã ca – không chỉ dựa vào màu.
 */
withDefaults(defineProps<{
  ma?: string | null
  mau?: string | null
  laCaNghi?: boolean
  /** Kích thước ô vuông cố định (trình soạn mẫu). */
  rong?: boolean
}>(), { ma: null, mau: null, laCaNghi: false, rong: false })
</script>

<template>
  <span
    class="inline-flex h-6 items-center justify-center rounded px-1.5 font-mono text-[11px] font-semibold tabular-nums"
    :class="[
      rong ? 'w-10' : 'min-w-8',
      !ma ? 'border border-dashed border-stroke-strong text-fg-subtle'
      : laCaNghi ? 'border border-dashed border-stroke-strong bg-subtle text-fg-muted' : 'text-fg-on-accent',
    ]"
    :style="ma && !laCaNghi ? { backgroundColor: mau || 'var(--color-accent)' } : undefined"
  >{{ ma ?? '·' }}</span>
</template>
