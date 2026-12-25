<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Moon } from 'lucide-vue-next'
import { WinDataTable } from '@/components/ui'
import BadgeTrangThaiPhieu from './BadgeTrangThaiPhieu.vue'
import { useMoTaDon } from '@/composables/useMoTaDon'
import type { PhieuTomTat } from '@/composables/usePhieuOT'
import type { TableColumn } from '@/types/ui'
import { dinhDangSo } from '@/utils/dinhDang'
import { khoangGio } from '@/utils/phieuOT'

/** Bảng phiếu OT dùng chung (danh sách, Đơn của tôi – module-4/05 §3.1, §3.4). Slot `toolbar` cho bộ lọc. */
const props = defineProps<{
  rows: readonly PhieuTomTat[]
  loading: boolean
  hienNhanVien: boolean
  emptyTitle: string
  emptyDescription?: string
  caption: string
}>()
const emit = defineEmits<{ rowClick: [phieu: PhieuTomTat] }>()
const { t } = useI18n()
const { ngayCoThu } = useMoTaDon()

const cot = computed<TableColumn<PhieuTomTat>[]>(() => [
  ...(props.hienNhanVien ? [{ key: 'nhanVien', label: t('tangCa.danhSach.cot.nhanVien') }] : []),
  { key: 'ngayOT', label: t('tangCa.danhSach.cot.ngayOT'), width: '120px' },
  { key: 'khoang', label: t('tangCa.danhSach.cot.khoang'), width: '150px' },
  { key: 'soGio', label: t('tangCa.danhSach.cot.soGio'), width: '90px', align: 'right' },
  { key: 'gioQuyDoi', label: t('tangCa.danhSach.cot.quyDoi'), width: '90px', align: 'right' },
  { key: 'hinhThuc', label: t('tangCa.danhSach.cot.hinhThuc'), width: '110px' },
  { key: 'trangThai', label: t('tangCa.danhSach.cot.trangThai'), width: '170px' },
])
</script>

<template>
  <WinDataTable
    :columns="cot" :rows="props.rows" :row-key="(r) => r.id" :loading="props.loading" :caption="props.caption"
    :empty-title="props.emptyTitle" :empty-description="props.emptyDescription" clickable @row-click="emit('rowClick', $event)"
  >
    <template v-if="$slots.toolbar" #toolbar><slot name="toolbar" /></template>
    <template #cell-nhanVien="{ row }">
      <span class="flex flex-col">
        <span>{{ row.nhanVien.hoTen }} <span class="font-mono text-xs text-fg-muted">({{ row.nhanVien.maNhanVien }})</span></span>
        <span class="text-xs text-fg-muted">{{ row.nhanVien.tenBoPhan }}</span>
      </span>
    </template>
    <template #cell-ngayOT="{ row }">{{ ngayCoThu(row.ngayOT) }}</template>
    <template #cell-khoang="{ row }">
      <span class="inline-flex items-center gap-1 tabular-nums">
        {{ khoangGio(row.thoiDiemBatDau, row.thoiDiemKetThuc) }}
        <Moon v-if="row.soGioDem > 0" :size="14" :stroke-width="1.75" class="text-fg-muted" :aria-label="t('tangCa.phanDoan.dem')" />
      </span>
    </template>
    <template #cell-soGio="{ row }">
      <span class="tabular-nums">{{ dinhDangSo(row.gioCongNhan ?? row.soGio) }}</span>
    </template>
    <template #cell-gioQuyDoi="{ row }"><span class="tabular-nums">{{ dinhDangSo(row.gioQuyDoi) }}</span></template>
    <template #cell-hinhThuc="{ row }">{{ t(`tangCa.hinhThucBu.${row.hinhThucBu}`) }}</template>
    <template #cell-trangThai="{ row }"><BadgeTrangThaiPhieu :trang-thai="row.trangThai" :da-xac-nhan-gio="row.daXacNhanGio" /></template>
  </WinDataTable>
</template>
