<script setup lang="ts">
import { ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinInfoBar, WinModal, WinTextArea, WinTimePicker } from '@/components/ui'
import { kiemTraGioVaoRa, sangUtc } from '@/utils/chamCong'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Hộp thoại giờ vào / ra + lý do dùng chung cho **nhập tay** (TBP / HR) và **giải trình** (NV) – module-5/05 §3.7, §3.9.
 * Giờ nhập theo giờ địa phương của `ngay`; giờ ra ≤ giờ vào ⇒ sáng hôm sau. Lỗi backend hiện ở đầu hộp thoại.
 */
const props = defineProps<{
  ngay: string
  tieuDe: string
  moTa: string
  nhanLuu: string
  nhanVao: string
  nhanRa: string
  /** Dòng phụ (giờ đang ghi nhận…). */
  ghiChu?: string
  dangLuu: boolean
  luuAsync: (gioVao: string | null, gioRa: string | null, lyDo: string) => Promise<void>
}>()
const mo = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const gioVao = ref('')
const gioRa = ref('')
const lyDo = ref('')
const loi = ref('')

watch(mo, (v) => {
  if (v) [gioVao.value, gioRa.value, lyDo.value, loi.value] = ['', '', '', '']
})

async function luu(): Promise<void> {
  const ma = kiemTraGioVaoRa(gioVao.value, gioRa.value, lyDo.value)
  if (ma) {
    loi.value = t(`thongBao.${ma}`)
    return
  }
  loi.value = ''
  try {
    await props.luuAsync(
      gioVao.value ? sangUtc(props.ngay, gioVao.value) : null,
      gioRa.value ? sangUtc(props.ngay, gioRa.value, gioVao.value) : null,
      lyDo.value.trim(),
    )
    mo.value = false
  } catch (e) {
    loi.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinModal v-model:open="mo" :title="props.tieuDe" :persistent="props.dangLuu">
    <div class="flex flex-col gap-4">
      <p class="text-sm text-fg-muted">{{ props.moTa }}</p>
      <p v-if="props.ghiChu" class="text-sm tabular-nums text-fg">{{ props.ghiChu }}</p>
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <div class="grid grid-cols-2 gap-3">
        <WinTimePicker v-model="gioVao" :label="props.nhanVao" clearable :buoc="5" />
        <WinTimePicker v-model="gioRa" :label="props.nhanRa" clearable :buoc="5" :hint="t('chamCong.nhapTay.goiYQuaDem')" />
      </div>
      <WinTextArea v-model="lyDo" :label="t('chamCong.nhapTay.lyDo')" required :maxlength="500" :rows="3" />
    </div>
    <template #footer>
      <WinButton :disabled="props.dangLuu" @click="mo = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :loading="props.dangLuu" @click="luu">{{ props.nhanLuu }}</WinButton>
    </template>
  </WinModal>
</template>
