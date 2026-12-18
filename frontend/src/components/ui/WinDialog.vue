<script setup lang="ts">
import { CircleAlert } from 'lucide-vue-next'
import WinButton from './WinButton.vue'
import WinModal from './WinModal.vue'

/**
 * ContentDialog Win11: hộp thoại xác nhận ngắn (Duyệt / Từ chối / Xóa…).
 * Nút chính bên trái theo chuẩn Windows; `tone="danger"` cho thao tác không hoàn tác.
 * Khi `loading` dialog không đóng được cho tới khi xử lý xong.
 */
const props = withDefaults(
  defineProps<{
    title: string
    message?: string
    confirmText?: string
    cancelText?: string
    tone?: 'default' | 'danger'
    loading?: boolean
  }>(),
  { confirmText: 'Đồng ý', cancelText: 'Hủy', tone: 'default' },
)

const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ confirm: []; cancel: [] }>()

function huy(): void {
  if (props.loading) return
  open.value = false
  emit('cancel')
}
</script>

<template>
  <WinModal v-model:open="open" size="sm" :persistent="props.loading" hide-close @close="emit('cancel')">
    <template #header>
      <div class="flex items-start gap-3">
        <CircleAlert v-if="props.tone === 'danger'" :size="22" :stroke-width="1.75" class="mt-0.5 shrink-0 text-danger-fg" aria-hidden="true" />
        <h2 class="text-xl font-semibold text-fg">{{ props.title }}</h2>
      </div>
    </template>

    <slot>
      <p class="text-fg-muted">{{ props.message }}</p>
    </slot>

    <template #footer>
      <WinButton
        class="sm:min-w-28"
        :variant="props.tone === 'danger' ? 'danger' : 'accent'"
        :loading="props.loading"
        autofocus
        @click="emit('confirm')"
      >
        {{ props.confirmText }}
      </WinButton>
      <WinButton class="sm:min-w-28" :disabled="props.loading" @click="huy">{{ props.cancelText }}</WinButton>
    </template>
  </WinModal>
</template>
