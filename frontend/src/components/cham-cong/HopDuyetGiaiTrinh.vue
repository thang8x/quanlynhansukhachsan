<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinDataTable, WinDialog, WinInfoBar, WinModal, WinTextArea } from '@/components/ui'
import { useThaoTacGiaiTrinh, type useGiaiTrinhChoDuyet } from '@/composables/useChamCong'
import type { DonGiaiTrinhFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { gioTheoNgayCong } from '@/utils/chamCong'
import { dinhDangNgay, dinhDangNgayGio } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab *Giải trình* của hộp duyệt (module-5/05 §3.9): so sánh giờ đang ghi nhận với giờ đề nghị.
 * Duyệt từng đơn (backend tính lại ngày công), từ chối bắt buộc lý do. Toast dùng lại N7002 / N7004 của M4.
 */
type Don = DonGiaiTrinhFieldsFragment
const props = defineProps<{ ds: ReturnType<typeof useGiaiTrinhChoDuyet> }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const thaoTac = useThaoTacGiaiTrinh()
const hauTo = computed(() => t('chamCong.homSau'))

const cot = computed<TableColumn<Don>[]>(() => [
  { key: 'nhanVien', label: t('chamCong.cot.nhanVien') },
  { key: 'ngay', label: t('chamCong.giaiTrinh.cot.ngay'), width: '130px', format: (v) => dinhDangNgay(v as string) },
  { key: 'ngayCong', label: t('chamCong.giaiTrinh.cot.hienTai'), width: '140px' },
  { key: 'gioVaoDeNghi', label: t('chamCong.giaiTrinh.cot.deNghi'), width: '140px' },
  { key: 'lyDo', label: t('chamCong.giaiTrinh.lyDo'), format: (v) => (v ? String(v) : t('chung.khongCo')) },
  { key: 'ngayGui', label: t('chamCong.giaiTrinh.cot.ngayGui'), width: '150px', format: (v) => dinhDangNgayGio(v as string) },
  { key: 'id', label: '', align: 'right', width: '190px' },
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
    thongBao.thanhCong(t('thongBao.N7002'))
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
    thongBao.thanhCong(t('thongBao.N7004'))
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
      :columns="cot" :rows="props.ds.danhSach.value" :row-key="(r) => r.id"
      :loading="props.ds.loading.value && !props.ds.danhSach.value.length" :caption="t('chamCong.giaiTrinh.tab')"
      :empty-title="t('donTu.duyet.rong')"
    >
      <template #toolbar><slot name="loc" /></template>
      <template #cell-nhanVien="{ row }">
        <div class="flex flex-col">
          <span class="font-medium text-fg">{{ row.nhanVien.hoTen }}</span>
          <span class="text-xs text-fg-muted">{{ row.nhanVien.maNhanVien }}<template v-if="row.ngayCong"> · {{ row.ngayCong.maCa }}</template></span>
        </div>
      </template>
      <template #cell-ngayCong="{ row }">
        <span class="tabular-nums text-fg-muted">
          {{ gioTheoNgayCong(row.ngayCong?.gioVaoThucTe, row.ngay, hauTo) }} – {{ gioTheoNgayCong(row.ngayCong?.gioRaThucTe, row.ngay, hauTo) }}
        </span>
      </template>
      <template #cell-gioVaoDeNghi="{ row }">
        <span class="font-medium tabular-nums text-fg">
          {{ gioTheoNgayCong(row.gioVaoDeNghi, row.ngay, hauTo) }} – {{ gioTheoNgayCong(row.gioRaDeNghi, row.ngay, hauTo) }}
        </span>
      </template>
      <template #cell-id="{ row }">
        <div class="flex justify-end gap-2">
          <WinButton size="sm" :disabled="!row.thaoTac.tuChoi" @click="canTuChoi = row">{{ t('chamCong.giaiTrinh.tuChoi') }}</WinButton>
          <WinButton size="sm" variant="accent" :disabled="!row.thaoTac.duyet" @click="canDuyet = row">{{ t('chamCong.giaiTrinh.duyet') }}</WinButton>
        </div>
      </template>
    </WinDataTable>
  </div>
  <WinDialog
    v-model:open="moDuyet" :title="t('chamCong.giaiTrinh.tieuDeDuyet', { nv: canDuyet?.nhanVien.hoTen ?? '' })"
    :message="canDuyet ? `${dinhDangNgay(canDuyet.ngay)} · ${gioTheoNgayCong(canDuyet.gioVaoDeNghi, canDuyet.ngay, hauTo)} – ${gioTheoNgayCong(canDuyet.gioRaDeNghi, canDuyet.ngay, hauTo)}` : ''"
    :confirm-text="t('chamCong.giaiTrinh.duyet')" :cancel-text="t('chung.huy')" :loading="thaoTac.dangLuu.value" @confirm="duyet"
  />
  <WinModal v-model:open="moTuChoi" :title="t('chamCong.giaiTrinh.tieuDeTuChoi')" size="sm">
    <WinTextArea v-model="lyDo" :label="t('chamCong.giaiTrinh.lyDo')" :maxlength="500" required />
    <template #footer>
      <WinButton @click="moTuChoi = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :disabled="!lyDo.trim()" :loading="thaoTac.dangLuu.value" @click="tuChoi">
        {{ t('chamCong.giaiTrinh.tuChoi') }}
      </WinButton>
    </template>
  </WinModal>
</template>
