<script setup lang="ts">
import { ref, toRef, useId } from 'vue'
import { X } from 'lucide-vue-next'
import { useFocusTrap } from '@/composables/useFocusTrap'

/**
 * Modal Win11 (Acrylic, bo 8px, bóng 0 8px 32px): khung chung cho form, chi tiết…
 * Đóng bằng Esc / nút X / bấm nền (trừ khi `persistent`). Focus được giữ trong modal.
 */
const props = withDefaults(
  defineProps<{
    title?: string
    subtitle?: string
    size?: 'sm' | 'md' | 'lg' | 'xl'
    /** Không cho đóng bằng Esc/nền/nút X (VD: đang lưu). */
    persistent?: boolean
    hideClose?: boolean
  }>(),
  { size: 'md' },
)

const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ close: [] }>()

const idTieuDe = `modal-${useId()}`
const khung = ref<HTMLElement | null>(null)
const { onKeydown } = useFocusTrap(khung, toRef(open))

const LOP_KICH_THUOC = { sm: 'max-w-sm', md: 'max-w-lg', lg: 'max-w-3xl', xl: 'max-w-5xl' } as const

function dong(): void {
  if (props.persistent) return
  open.value = false
  emit('close')
}
</script>

<template>
  <Teleport to="body">
    <Transition
      enter-active-class="transition duration-200 ease-out"
      enter-from-class="opacity-0"
      leave-active-class="transition duration-150 ease-in"
      leave-to-class="opacity-0"
    >
      <div
        v-if="open"
        class="fixed inset-0 z-50 flex items-end justify-center bg-black/30 p-0 sm:items-center sm:p-6 dark:bg-black/50"
        @mousedown.self="dong"
      >
        <div
          ref="khung"
          role="dialog"
          aria-modal="true"
          :aria-labelledby="props.title ? idTieuDe : undefined"
          tabindex="-1"
          class="win-acrylic win-modal flex max-h-[92vh] w-full flex-col overflow-hidden rounded-t-lg border border-stroke shadow-flyout outline-none sm:rounded-lg"
          :class="LOP_KICH_THUOC[props.size]"
          @keydown.esc.stop="dong"
          @keydown="onKeydown"
        >
          <header v-if="props.title || $slots.header" class="flex items-start justify-between gap-4 px-6 pb-2 pt-5">
            <slot name="header">
              <div class="min-w-0">
                <h2 :id="idTieuDe" class="text-xl font-semibold text-fg">{{ props.title }}</h2>
                <p v-if="props.subtitle" class="mt-1 text-sm text-fg-muted">{{ props.subtitle }}</p>
              </div>
            </slot>
            <button
              v-if="!props.hideClose"
              type="button"
              aria-label="Đóng"
              :disabled="props.persistent"
              class="-mr-2 grid size-8 shrink-0 place-items-center rounded text-fg-muted transition-colors hover:bg-subtle-hover disabled:opacity-40"
              @click="dong"
            >
              <X :size="16" :stroke-width="1.75" />
            </button>
          </header>

          <div class="min-h-0 flex-1 overflow-y-auto px-6 py-3 text-sm text-fg">
            <slot />
          </div>

          <footer v-if="$slots.footer" class="flex flex-col-reverse gap-2 border-t border-stroke bg-subtle px-6 py-4 sm:flex-row sm:justify-end">
            <slot name="footer" />
          </footer>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<style scoped>
.win-modal {
  animation: win-modal-in 0.2s cubic-bezier(0.1, 0.9, 0.2, 1);
}
@keyframes win-modal-in {
  from {
    transform: scale(1.05);
    opacity: 0;
  }
}
@media (prefers-reduced-motion: reduce) {
  .win-modal {
    animation: none;
  }
}
</style>
