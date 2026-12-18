<script setup lang="ts">
import { ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import AppSidebar from '@/components/layout/AppSidebar.vue'
import AppTitleBar from '@/components/layout/AppTitleBar.vue'
import { useCheDoSidebar } from '@/composables/useCheDoSidebar'
import { useFocusTrap } from '@/composables/useFocusTrap'

/**
 * Khung ứng dụng kiểu Win11 Settings: title bar 48px trên, sidebar trái, vùng nội dung cuộn độc lập.
 * Màn vừa/hẹp: ☰ mở sidebar đầy đủ dạng overlay (giữ focus, Esc/bấm nền/chọn mục để đóng).
 */
const route = useRoute()
const { cheDo, moOverlay, batTat, dongOverlay } = useCheDoSidebar()

const khungOverlay = ref<HTMLElement | null>(null)
const { onKeydown } = useFocusTrap(khungOverlay, moOverlay)

watch(() => route.fullPath, dongOverlay)
</script>

<template>
  <div class="flex h-dvh flex-col">
    <a
      href="#noi-dung"
      class="sr-only focus:not-sr-only focus:absolute focus:left-2 focus:top-2 focus:z-50 focus:rounded-md focus:bg-card focus:px-3 focus:py-2"
    >
      Bỏ qua menu
    </a>
    <AppTitleBar @bat-tat-menu="batTat" />

    <div class="flex min-h-0 flex-1">
      <AppSidebar v-if="cheDo !== 'drawer'" :thu-gon="cheDo === 'thu-gon'" class="shrink-0" />

      <main id="noi-dung" class="min-w-0 flex-1 overflow-y-auto" tabindex="-1">
        <div class="mx-auto flex w-full max-w-7xl flex-col gap-4 p-4 md:p-6">
          <h1 v-if="route.meta.tieuDe && !route.meta.anTieuDe" class="text-2xl font-semibold">{{ route.meta.tieuDe }}</h1>
          <RouterView />
        </div>
      </main>
    </div>

    <Transition name="overlay">
      <div
        v-if="moOverlay && cheDo !== 'day-du'"
        class="fixed inset-0 top-12 z-40 flex"
        @keydown.esc="dongOverlay"
        @keydown="onKeydown"
      >
        <div ref="khungOverlay" class="h-full shadow-flyout">
          <AppSidebar @chon="dongOverlay" />
        </div>
        <button type="button" class="flex-1 bg-black/30" aria-label="Đóng menu" tabindex="-1" @click="dongOverlay" />
      </div>
    </Transition>
  </div>
</template>

<style scoped>
.overlay-enter-active,
.overlay-leave-active {
  transition: opacity 150ms ease;
}
.overlay-enter-from,
.overlay-leave-to {
  opacity: 0;
}
@media (prefers-reduced-motion: reduce) {
  .overlay-enter-active,
  .overlay-leave-active {
    transition: none;
  }
}
</style>
