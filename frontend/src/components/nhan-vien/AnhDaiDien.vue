<script setup lang="ts">
import { computed } from 'vue'
import { useAnhBaoMat } from '@/composables/useTepBaoMat'

/** Ảnh đại diện tròn; tải qua endpoint bảo mật, lỗi/không có ảnh ⇒ chữ cái đầu của tên. */
const props = withDefaults(defineProps<{ hoTen: string; url?: string | null; kichThuoc?: 'sm' | 'md' | 'lg' }>(), {
  url: null,
  kichThuoc: 'sm',
})

const anh = useAnhBaoMat(() => props.url)
const chuCai = computed(() => {
  const tu = props.hoTen.trim().split(/\s+/)
  const cuoi = tu[tu.length - 1] ?? ''
  const dau = tu.length > 1 ? (tu[0] ?? '') : ''
  return ((dau[0] ?? '') + (cuoi[0] ?? '')).toUpperCase()
})
const LOP = { sm: 'size-8 text-xs', md: 'size-12 text-base', lg: 'size-20 text-2xl' } as const
</script>

<template>
  <span
    class="inline-flex shrink-0 items-center justify-center overflow-hidden rounded-full bg-accent-soft font-semibold text-accent"
    :class="LOP[props.kichThuoc]"
  >
    <img v-if="anh" :src="anh" :alt="`Ảnh của ${props.hoTen}`" class="size-full object-cover" />
    <span v-else aria-hidden="true">{{ chuCai }}</span>
  </span>
</template>
