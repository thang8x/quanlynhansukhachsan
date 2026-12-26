<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinBadge, WinButton, WinDataTable, WinDialog } from '@/components/ui'
import CapCaDoi from './CapCaDoi.vue'
import { useDoiCaCuaToi, useThaoTacDoiCa } from '@/composables/useLichLamViec'
import type { DonDoiCaFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { StatusVariant, TableColumn } from '@/types/ui'
import { dinhDangNgayGio } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab *Đổi ca* trong Đơn của tôi (module-5/05 §3.6): đề nghị đã gửi, trạng thái, hủy khi chưa duyệt. */
type Don = DonDoiCaFieldsFragment
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { danhSach, loading } = useDoiCaCuaToi()
const thaoTac = useThaoTacDoiCa()
const canHuy = ref<Don | null>(null)
const moHuy = computed({ get: () => canHuy.value !== null, set: (v: boolean) => { if (!v) canHuy.value = null } })

const cot = computed<TableColumn<Don>[]>(() => [
  { key: 'cap', label: t('lich.doiCa.cot.ca') },
  { key: 'trangThai', label: t('lich.doiCa.cot.trangThai'), width: '170px' },
  { key: 'ngayGui', label: t('lich.doiCa.cot.ngayGui'), width: '150px', format: (v) => dinhDangNgayGio(v as string) },
  { key: 'id', label: '', align: 'right', width: '130px' },
])
const MAU: Readonly<Record<string, StatusVariant>> = { CHO_DUYET: 'warning', DA_DUYET: 'success', TU_CHOI: 'danger', DA_HUY: 'neutral' }

async function huy(): Promise<void> {
  const d = canHuy.value
  if (!d) return
  try {
    await thaoTac.huyAsync(d.id, d.rowVersion)
    thongBao.thanhCong(t('thongBao.N8018'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    canHuy.value = null
  }
}
</script>

<template>
  <WinDataTable
    :columns="cot" :rows="danhSach" :row-key="(r) => r.id" :loading="loading && !danhSach.length" :caption="t('lich.doiCa.tab')"
    :empty-title="t('lich.doiCa.rongCuaToi')"
  >
    <template #cell-cap="{ row }"><CapCaDoi :don="row" /></template>
    <template #cell-trangThai="{ row }">
      <WinBadge :variant="MAU[row.trangThai] ?? 'neutral'" dot>
        {{ row.choNguoiNhan ? t('lich.doiCa.choNguoiNhan') : t(`donTu.trangThai.${row.trangThai}`) }}
      </WinBadge>
    </template>
    <template #cell-id="{ row }">
      <WinButton v-if="row.thaoTac.huy" size="sm" variant="subtle" @click="canHuy = row">{{ t('lich.doiCa.huy') }}</WinButton>
    </template>
  </WinDataTable>
  <WinDialog
    v-model:open="moHuy" :title="t('lich.doiCa.huy')" :message="t('lich.doiCa.huy') + '?'" tone="danger"
    :confirm-text="t('lich.doiCa.huy')" :cancel-text="t('chung.huy')" :loading="thaoTac.dangLuu.value" @confirm="huy"
  />
</template>
