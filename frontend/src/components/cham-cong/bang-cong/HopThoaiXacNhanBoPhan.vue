<script setup lang="ts">
import { ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinInfoBar, WinModal, WinTextArea } from '@/components/ui'
import { useThaoTacBangCong } from '@/composables/useBangCong'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { Ky } from '@/utils/kyDonTu'
import { chuanHoaLoi } from '@/utils/loi'

/** Hộp thoại "Xác nhận bảng công bộ phận" (module-5/05 §3.10): ghi chú tùy chọn; E8053 / E7006 hiện trong hộp. */
const props = defineProps<{ ky: Ky; boPhanId: number; tenBoPhan: string }>()
const mo = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const thaoTac = useThaoTacBangCong()
const ghiChu = ref('')
const loi = ref('')

watch(mo, (v) => {
  if (!v) return
  ghiChu.value = ''
  loi.value = ''
})

async function xacNhan(): Promise<void> {
  loi.value = ''
  try {
    await thaoTac.xacNhanAsync(props.ky, props.boPhanId, ghiChu.value)
    mo.value = false
    thongBao.thanhCong(t('thongBao.N8003'))
  } catch (e) {
    loi.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinModal v-model:open="mo" :title="t('bangCong.xacNhan.tieuDe', { boPhan: props.tenBoPhan })" size="sm" :persistent="thaoTac.dangLuu.value">
    <div class="flex flex-col gap-4">
      <p class="text-sm text-fg-muted">{{ t('bangCong.xacNhan.moTa', props.ky) }}</p>
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <WinTextArea v-model="ghiChu" :label="t('bangCong.xacNhan.ghiChu')" :maxlength="500" :rows="3" />
    </div>
    <template #footer>
      <WinButton :disabled="thaoTac.dangLuu.value" @click="mo = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :loading="thaoTac.dangLuu.value" @click="xacNhan">{{ t('bangCong.nut.xacNhan') }}</WinButton>
    </template>
  </WinModal>
</template>
