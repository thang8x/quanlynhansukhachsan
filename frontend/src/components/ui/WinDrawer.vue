<script setup lang="ts">
import { ref, toRef, useId } from 'vue'
import { X } from 'lucide-vue-next'
import { useFocusTrap } from '@/composables/useFocusTrap'

/**
 * Ngăn kéo bên phải (Acrylic, bóng flyout) cho form sửa nhanh / xem chi tiết mà vẫn thấy danh sách phía sau.
 * Rộng `width` (mặc định 480px), mobile chiếm toàn màn hình. Esc / nút X / bấm nền để đóng (trừ khi `persistent`).
 */
const props = withDefaults(
  defineProps<{
    title?: string
    subtitle?: string
    width?: string
    /** Không cho đóng (VD: đang lưu). */
    persistent?: boolean
  }>(),
  { width: '480px' },
)

const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ close: [] }>()

const idTieuDe = `drawer-${useId()}`
const khung = ref<HTMLElement | null>(null)
const { onKeydown } = useFocusTrap(khung, toRef(open))

function dong(): void {
  if (props.persistent) return
  open.value = false
  emit('close')
}
</script>

<template>
  <Teleport to="body">
    <Transition
      enter-active-class="transition-opacity duration-200 ease-out"
      enter-from-class="opacity-0"
      leave-active-class="transition-opacity duration-150 ease-in"
      leave-to-class="opacity-0"
    >
      <div v-if="open" class="fixed inset-0 z-50 bg-black/20 dark:bg-black/40" @mousedown.self="dong">
        <aside
          ref="khung"
          role="dialog"
          aria-modal="true"
          :aria-labelledby="props.title ? idTieuDe : undefined"
          tabindex="-1"
          class="win-acrylic win-drawer absolute inset-y-0 right-0 flex w-full flex-col border-l border-stroke shadow-flyout outline-none sm:w-[var(--rong-drawer)]"
          :style="{ '--rong-drawer': props.width }"
          @keydown.esc.stop="dong"
          @keydown="onKeydown"
        >
          <header class="flex items-start justify-between gap-4 px-6 pb-3 pt-5">
            <slot name="header">
              <div class="min-w-0">
                <h2 :id="idTieuDe" class="truncate text-xl font-semibold text-fg">{{ props.title }}</h2>
                <p v-if="props.subtitle" class="mt-1 text-sm text-fg-muted">{{ props.subtitle }}</p>
              </div>
            </slot>
            <button
              type="button"
              aria-label="Đóng"
              :disabled="props.persistent"
              class="-mr-2 grid size-8 shrink-0 place-items-center rounded text-fg-muted transition-colors hover:bg-subtle-hover disabled:opacity-40"
              @click="dong"
            >
              <X :size="16" :stroke-width="1.75" />
            </button>
          </header>

          <div class="min-h-0 flex-1 overflow-y-auto px-6 py-2 text-sm text-fg">
            <slot />
          </div>

          <footer v-if="$slots.footer" class="flex flex-col-reverse gap-2 border-t border-stroke bg-subtle px-6 py-4 sm:flex-row sm:justify-end">
            <slot name="footer" />
          </footer>
        </aside>
      </div>
    </Transition>
  </Teleport>
</template>

<style scoped>
.win-drawer {
  animation: win-drawer-in 0.25s cubic-bezier(0.1, 0.9, 0.2, 1);
}
@keyframes win-drawer-in {
  from {
    transform: translateX(40px);
    opacity: 0;
  }
}
@media (prefers-reduced-motion: reduce) {
  .win-drawer {
    animation: none;
  }
}
</style>
