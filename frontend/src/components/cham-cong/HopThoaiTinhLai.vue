<script setup lang="ts">
import { ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinDatePicker, WinInfoBar, WinModal } from '@/components/ui'
import { useGhiChamCong } from '@/composables/useChamCong'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/** Hộp thoại "Tính lại ngày công" (module-5/05 §3.7): khoảng ngày ≤ 31 (backend chặn E8010), kỳ đã chốt bỏ qua. */
const props = defineProps<{ boPhanId: number | null; ngay: string }>()
const mo = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiChamCong()
const tuNgay = ref('')
const denNgay = ref('')
const loi = ref('')

watch(mo, (v) => {
  if (!v) return
  tuNgay.value = props.ngay
  denNgay.value = props.ngay
  loi.value = ''
})

async function tinhLai(): Promise<void> {
  if (!tuNgay.value || !denNgay.value) return
  loi.value = ''
  try {
    const kq = await ghi.tinhLaiAsync(props.boPhanId, tuNgay.value, denNgay.value)
    thongBao.thanhCong(t('thongBao.N8015', { n: kq.soNgayCong }))
    mo.value = false
  } catch (e) {
    loi.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinModal v-model:open="mo" :title="t('chamCong.tinhLai.tieuDe')" size="sm" :persistent="ghi.dangLuu.value">
    <div class="flex flex-col gap-4">
      <p class="text-sm text-fg-muted">{{ t('chamCong.tinhLai.moTa') }}</p>
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <div class="grid grid-cols-2 gap-3">
        <WinDatePicker v-model="tuNgay" :label="t('chamCong.tinhLai.tuNgay')" required />
        <WinDatePicker v-model="denNgay" :label="t('chamCong.tinhLai.denNgay')" :min="tuNgay" required />
      </div>
    </div>
    <template #footer>
      <WinButton @click="mo = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :disabled="!tuNgay || !denNgay" :loading="ghi.dangLuu.value" @click="tinhLai">
        {{ t('chamCong.tinhLai.xacNhan') }}
      </WinButton>
    </template>
  </WinModal>
</template>
