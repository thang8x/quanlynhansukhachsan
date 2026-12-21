<script setup lang="ts">
import { ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinDialog, WinInfoBar, WinTextBox } from '@/components/ui'
import { useGhiQuyetDinh } from '@/composables/useQuyetDinh'
import type { QuyetDinhFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { DO_DAI_QD } from '@/utils/formQuyetDinh'
import { chuanHoaLoi } from '@/utils/loi'

/** Hủy quyết định (NHAP / DA_KY → DA_HUY) – bắt buộc lý do (Q4002). */
const props = defineProps<{ quyetDinh: QuyetDinhFieldsFragment }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const { dangLuu, huyAsync } = useGhiQuyetDinh()
const thongBao = useThongBaoStore()

const lyDo = ref('')
const loi = ref('')
const loiChung = ref('')
watch(open, (mo) => {
  if (!mo) return
  lyDo.value = ''
  loi.value = ''
  loiChung.value = ''
})

async function huy(): Promise<void> {
  loiChung.value = ''
  loi.value = lyDo.value.trim() ? '' : t('thongBao.E0009')
  if (loi.value) return
  try {
    await huyAsync(props.quyetDinh.id, lyDo.value.trim(), props.quyetDinh.rowVersion)
    thongBao.thanhCong(t('thongBao.N4005'))
    open.value = false
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDialog
    v-model:open="open"
    :title="t('quyetDinh.form.huy')"
    :confirm-text="t('quyetDinh.hanhDong.huy')"
    :cancel-text="t('chung.dong')"
    tone="danger"
    :loading="dangLuu"
    @confirm="huy"
  >
    <div class="flex flex-col gap-3">
      <p class="text-fg-muted">{{ t('thongBao.Q4002') }}</p>
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinTextBox v-model="lyDo" :label="t('quyetDinh.truong.lyDoHuy')" required :maxlength="DO_DAI_QD.lyDo" :error="loi" />
    </div>
  </WinDialog>
</template>
