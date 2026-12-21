<script setup lang="ts">
import { ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinDialog, WinInfoBar, WinTextArea } from '@/components/ui'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Xác nhận một bước xử lý kèm ý kiến (trả lại / từ chối / hủy / đóng…). `batBuoc` ⇒ chặn khi trống (E0009, BR-20).
 * `thucHien(yKien)` ném lỗi ⇒ hiện trong dialog, không đóng.
 */
const props = withDefaults(
  defineProps<{
    title: string
    moTa?: string
    nhan?: string
    xacNhan: string
    batBuoc?: boolean
    tone?: 'default' | 'danger'
    thucHien: (yKien: string | null) => Promise<void>
  }>(),
  { batBuoc: false, tone: 'default' },
)
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()

const yKien = ref('')
const loi = ref('')
const loiChung = ref('')
const dangLuu = ref(false)
watch(open, (mo) => {
  if (!mo) return
  yKien.value = ''
  loi.value = ''
  loiChung.value = ''
})

async function xacNhan(): Promise<void> {
  loiChung.value = ''
  loi.value = props.batBuoc && !yKien.value.trim() ? t('thongBao.E0009') : ''
  if (loi.value) return
  dangLuu.value = true
  try {
    await props.thucHien(yKien.value.trim() || null)
    open.value = false
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  } finally {
    dangLuu.value = false
  }
}
</script>

<template>
  <WinDialog
    v-model:open="open"
    :title="props.title"
    :confirm-text="props.xacNhan"
    :cancel-text="t('chung.dong')"
    :tone="props.tone"
    :loading="dangLuu"
    @confirm="xacNhan"
  >
    <div class="flex flex-col gap-3">
      <p v-if="props.moTa" class="text-fg-muted">{{ props.moTa }}</p>
      <slot />
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinTextArea
        v-model="yKien" :label="props.nhan ?? t('tuyenDung.phieu.truong.yKien')" :required="props.batBuoc"
        :maxlength="1000" :rows="3" :error="loi"
      />
    </div>
  </WinDialog>
</template>
