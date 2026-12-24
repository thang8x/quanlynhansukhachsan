<script setup lang="ts">
import { ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinDialog, WinInfoBar, WinTextArea } from '@/components/ui'
import { DO_DAI_HOP_DONG } from '@/utils/formHopDong'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Hộp thoại xác nhận có ô lý do / ý kiến dùng chung cho duyệt (ý kiến không bắt buộc), trả lại, thu hồi, hủy
 * (lý do bắt buộc – E6011). `thucHien` ném lỗi ⇒ hiện InfoBar trong hộp thoại, không đóng.
 */
const props = defineProps<{
  tieuDe: string
  cauHoi: string
  nhanO: string
  nutXacNhan: string
  batBuoc: boolean
  goiY?: string
  tone?: 'default' | 'danger'
  thucHien: (noiDung: string) => Promise<void>
}>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()

const noiDung = ref('')
const loi = ref('')
const loiChung = ref('')
const dangChay = ref(false)
watch(open, (mo) => {
  if (!mo) return
  noiDung.value = ''
  loi.value = ''
  loiChung.value = ''
})

async function xacNhan(): Promise<void> {
  loiChung.value = ''
  loi.value = props.batBuoc && !noiDung.value.trim() ? t('thongBao.E6011') : ''
  if (loi.value) return
  dangChay.value = true
  try {
    await props.thucHien(noiDung.value.trim())
    open.value = false
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  } finally {
    dangChay.value = false
  }
}
</script>

<template>
  <WinDialog
    v-model:open="open" :title="props.tieuDe" :confirm-text="props.nutXacNhan" :cancel-text="t('chung.dong')"
    :tone="props.tone ?? 'default'" :loading="dangChay" @confirm="xacNhan"
  >
    <div class="flex flex-col gap-3">
      <p v-if="props.cauHoi" class="text-fg-muted">{{ props.cauHoi }}</p>
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinTextArea
        v-model="noiDung" :label="props.nhanO" :hint="props.goiY" :required="props.batBuoc" :rows="3"
        :maxlength="DO_DAI_HOP_DONG.lyDo" :error="loi"
      />
    </div>
  </WinDialog>
</template>
