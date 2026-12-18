<script setup lang="ts">
import { ref, watch } from 'vue'
import { Check, Copy } from 'lucide-vue-next'
import { WinButton, WinInfoBar, WinModal } from '@/components/ui'

/**
 * Hiển thị mật khẩu tạm **một lần duy nhất** (BR-18) – đóng là mất, backend không lưu bản rõ.
 * Mật khẩu bị xóa khỏi bộ nhớ component khi đóng.
 */
const props = defineProps<{ tenDangNhap: string; matKhau: string | null }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ dong: [] }>()

const daSao = ref(false)
const loiSao = ref(false)
watch(open, (mo) => {
  daSao.value = false
  loiSao.value = false
  if (!mo) emit('dong')
})

async function saoChep(): Promise<void> {
  if (!props.matKhau) return
  try {
    await navigator.clipboard.writeText(props.matKhau)
    daSao.value = true
    loiSao.value = false
  } catch {
    loiSao.value = true
  }
}
</script>

<template>
  <WinModal v-model:open="open" title="Mật khẩu tạm thời" :subtitle="props.tenDangNhap" size="sm" persistent>
    <div class="flex flex-col gap-4">
      <WinInfoBar
        severity="warning"
        message="Mật khẩu chỉ hiển thị một lần. Hãy sao chép và gửi cho người dùng qua kênh an toàn – họ phải đổi mật khẩu ở lần đăng nhập đầu."
      />
      <div class="flex items-center gap-2 rounded-md border border-stroke bg-subtle px-3 py-2">
        <code class="flex-1 select-all break-all font-mono text-base tracking-wide" aria-label="Mật khẩu tạm">{{ props.matKhau }}</code>
        <WinButton :icon="daSao ? Check : Copy" size="sm" @click="saoChep">{{ daSao ? 'Đã sao chép' : 'Sao chép' }}</WinButton>
      </div>
      <p v-if="loiSao" class="text-sm text-danger-fg" role="alert">Trình duyệt chặn sao chép tự động – hãy bôi đen và sao chép thủ công.</p>
    </div>
    <template #footer>
      <WinButton variant="accent" @click="open = false">Tôi đã lưu mật khẩu</WinButton>
    </template>
  </WinModal>
</template>
