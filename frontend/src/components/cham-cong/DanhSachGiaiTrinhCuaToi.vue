<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinBadge, WinButton, WinDataTable, WinDialog, WinInfoBar } from '@/components/ui'
import { useGiaiTrinhCuaToi, useThaoTacGiaiTrinh } from '@/composables/useChamCong'
import type { DonGiaiTrinhFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { StatusVariant, TableColumn } from '@/types/ui'
import { gioTheoNgayCong } from '@/utils/chamCong'
import { dinhDangNgay, dinhDangNgayGio } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab *Giải trình* trong Đơn của tôi (module-5/05 §3.9): giải trình đã gửi, trạng thái, hủy khi đang chờ (N7005). */
type Don = DonGiaiTrinhFieldsFragment
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { danhSach, loading, error } = useGiaiTrinhCuaToi()
const thaoTac = useThaoTacGiaiTrinh()
const hauTo = computed(() => t('chamCong.homSau'))
const canHuy = ref<Don | null>(null)
const moHuy = computed({ get: () => canHuy.value !== null, set: (v: boolean) => { if (!v) canHuy.value = null } })

const cot = computed<TableColumn<Don>[]>(() => [
  { key: 'ngay', label: t('chamCong.giaiTrinh.cot.ngay'), width: '130px', format: (v) => dinhDangNgay(v as string) },
  { key: 'gioVaoDeNghi', label: t('chamCong.giaiTrinh.cot.deNghi'), width: '150px' },
  { key: 'lyDo', label: t('chamCong.giaiTrinh.lyDo'), format: (v) => (v ? String(v) : t('chung.khongCo')) },
  { key: 'trangThai', label: t('chamCong.giaiTrinh.cot.trangThai'), width: '150px' },
  { key: 'ngayGui', label: t('chamCong.giaiTrinh.cot.ngayGui'), width: '150px', format: (v) => dinhDangNgayGio(v as string) },
  { key: 'id', label: '', align: 'right', width: '110px' },
])
const MAU: Readonly<Record<string, StatusVariant>> = { CHO_DUYET: 'warning', DA_DUYET: 'success', TU_CHOI: 'danger', DA_HUY: 'neutral' }

async function huy(): Promise<void> {
  const d = canHuy.value
  if (!d) return
  try {
    await thaoTac.huyAsync(d.id, d.rowVersion)
    thongBao.thanhCong(t('thongBao.N7005'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    canHuy.value = null
  }
}
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinDataTable
      :columns="cot" :rows="danhSach" :row-key="(r) => r.id" :loading="loading && !danhSach.length"
      :caption="t('chamCong.giaiTrinh.tab')" :empty-title="t('chamCong.giaiTrinh.rong')"
    >
      <template #cell-gioVaoDeNghi="{ row }">
        <span class="tabular-nums">{{ gioTheoNgayCong(row.gioVaoDeNghi, row.ngay, hauTo) }} – {{ gioTheoNgayCong(row.gioRaDeNghi, row.ngay, hauTo) }}</span>
      </template>
      <template #cell-trangThai="{ row }">
        <WinBadge :variant="MAU[row.trangThai] ?? 'neutral'" dot>{{ t(`donTu.trangThai.${row.trangThai}`) }}</WinBadge>
      </template>
      <template #cell-id="{ row }">
        <WinButton v-if="row.thaoTac.huy" size="sm" variant="subtle" @click="canHuy = row">{{ t('chamCong.giaiTrinh.huy') }}</WinButton>
      </template>
    </WinDataTable>
  </div>
  <WinDialog
    v-model:open="moHuy" :title="t('chamCong.giaiTrinh.tieuDeHuy', { ngay: canHuy ? dinhDangNgay(canHuy.ngay) : '' })"
    :message="canHuy ? t('chamCong.giaiTrinh.deNghi', { vao: gioTheoNgayCong(canHuy.gioVaoDeNghi, canHuy.ngay, hauTo), ra: gioTheoNgayCong(canHuy.gioRaDeNghi, canHuy.ngay, hauTo) }) : ''" tone="danger"
    :confirm-text="t('chamCong.giaiTrinh.huy')" :cancel-text="t('chung.huy')" :loading="thaoTac.dangLuu.value" @confirm="huy"
  />
</template>
