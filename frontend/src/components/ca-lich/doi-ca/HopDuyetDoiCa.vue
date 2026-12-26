<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinDataTable, WinDialog, WinInfoBar, WinModal, WinTextArea } from '@/components/ui'
import CapCaDoi from './CapCaDoi.vue'
import { useThaoTacDoiCa, type useDoiCaChoDuyet } from '@/composables/useLichLamViec'
import type { DonDoiCaFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgayGio } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab *Đổi ca* của hộp duyệt (module-5/05 §3.11): chỉ đơn người nhận đã đồng ý. Duyệt từng đơn (backend kiểm lại
 * ràng buộc – không duyệt nhiều), từ chối bắt buộc lý do.
 */
type Don = DonDoiCaFieldsFragment
const props = defineProps<{ ds: ReturnType<typeof useDoiCaChoDuyet> }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const thaoTac = useThaoTacDoiCa()

const cot = computed<TableColumn<Don>[]>(() => [
  { key: 'cap', label: t('lich.doiCa.cot.ca') },
  { key: 'lyDo', label: t('donTu.chiTiet.lyDo'), format: (v) => (v ? String(v) : t('chung.khongCo')) },
  { key: 'ngayGui', label: t('lich.doiCa.cot.ngayGui'), width: '150px', format: (v) => dinhDangNgayGio(v as string) },
  { key: 'id', label: t('caLich.thaoTac'), align: 'right', width: '190px' },
])

const canDuyet = ref<Don | null>(null)
const moDuyet = computed({ get: () => canDuyet.value !== null, set: (v: boolean) => { if (!v) canDuyet.value = null } })
const canTuChoi = ref<Don | null>(null)
const moTuChoi = computed({ get: () => canTuChoi.value !== null, set: (v: boolean) => { if (!v) canTuChoi.value = null } })
const lyDo = ref('')

async function duyet(): Promise<void> {
  const d = canDuyet.value
  if (!d) return
  try {
    await thaoTac.duyetAsync(d.id, d.rowVersion, null)
    thongBao.thanhCong(t('thongBao.N8012'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    canDuyet.value = null
  }
}

async function tuChoi(): Promise<void> {
  const d = canTuChoi.value
  if (!d || !lyDo.value.trim()) return
  try {
    await thaoTac.tuChoiAsync(d.id, d.rowVersion, lyDo.value.trim())
    thongBao.thanhCong(t('thongBao.N8017'))
    canTuChoi.value = null
    lyDo.value = ''
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-3 pt-3">
    <WinInfoBar v-if="props.ds.error.value" severity="error" :message="chuanHoaLoi(props.ds.error.value).message" />
    <WinDataTable
      :columns="cot" :rows="props.ds.danhSach.value" :row-key="(r) => r.id" :loading="props.ds.loading.value && !props.ds.danhSach.value.length"
      :caption="t('lich.doiCa.tab')" :empty-title="t('donTu.duyet.rong')"
    >
      <template #toolbar><slot name="loc" /></template>
      <template #cell-cap="{ row }"><CapCaDoi :don="row" /></template>
      <template #cell-id="{ row }">
        <div class="flex justify-end gap-2">
          <WinButton size="sm" :disabled="!row.thaoTac.tuChoi" @click="canTuChoi = row">{{ t('lich.doiCa.tuChoi') }}</WinButton>
          <WinButton size="sm" variant="accent" :disabled="!row.thaoTac.duyet" @click="canDuyet = row">{{ t('lich.doiCa.duyet') }}</WinButton>
        </div>
      </template>
    </WinDataTable>
  </div>
  <WinDialog
    v-model:open="moDuyet" :title="t('lich.doiCa.tieuDeDuyet')"
    :message="t('lich.doiCa.moTaDuyet', { a: canDuyet?.nhanVien.hoTen ?? '', b: canDuyet?.nhanVienNhan.hoTen ?? '' })"
    :confirm-text="t('lich.doiCa.duyet')" :cancel-text="t('chung.huy')" :loading="thaoTac.dangLuu.value" @confirm="duyet"
  />
  <WinModal v-model:open="moTuChoi" :title="t('lich.doiCa.tieuDeTuChoi')" size="sm">
    <WinTextArea v-model="lyDo" :label="t('lich.doiCa.truong.lyDo')" :maxlength="500" required />
    <template #footer>
      <WinButton @click="moTuChoi = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :disabled="!lyDo.trim()" :loading="thaoTac.dangLuu.value" @click="tuChoi">
        {{ t('lich.doiCa.tuChoi') }}
      </WinButton>
    </template>
  </WinModal>
</template>
