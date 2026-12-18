<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import WinInfoBar from './WinInfoBar.vue'

/** Vùng hiển thị toast (góc dưới phải) – gắn một lần trong App.vue, gọi qua `useThongBaoStore()`. */
const thongBaoStore = useThongBaoStore()
const { danhSach } = storeToRefs(thongBaoStore)
</script>

<template>
  <Teleport to="body">
    <div class="pointer-events-none fixed inset-x-4 bottom-4 z-[60] flex flex-col items-end gap-2 sm:left-auto sm:w-96" aria-live="polite">
      <TransitionGroup
        enter-active-class="transition duration-200 ease-out"
        enter-from-class="translate-y-2 opacity-0"
        leave-active-class="transition duration-150 ease-in"
        leave-to-class="opacity-0"
      >
        <WinInfoBar
          v-for="tb in danhSach"
          :key="tb.id"
          :severity="tb.severity"
          :title="tb.title"
          :message="tb.message"
          closable
          class="win-acrylic pointer-events-auto w-full shadow-flyout"
          @close="thongBaoStore.dong(tb.id)"
        />
      </TransitionGroup>
    </div>
  </Teleport>
</template>
