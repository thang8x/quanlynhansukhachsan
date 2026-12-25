<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Paperclip } from 'lucide-vue-next'
import { WinDataTable } from '@/components/ui'
import BadgeTrangThaiDon from './BadgeTrangThaiDon.vue'
import type { DonTomTat } from '@/composables/useDonNghi'
import { useMoTaDon } from '@/composables/useMoTaDon'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgayGio } from '@/utils/dinhDang'

/** Bảng đơn nghỉ dùng chung (danh sách đơn, Đơn của tôi – module-4/05 §3.1). Slot `toolbar` chuyển tiếp cho bộ lọc. */
const props = defineProps<{
  rows: readonly DonTomTat[]
  loading: boolean
  hienNhanVien: boolean
  emptyTitle: string
  emptyDescription?: string
  caption: string
}>()
const emit = defineEmits<{ rowClick: [don: DonTomTat] }>()
const { t } = useI18n()
const { khoang, soLuong } = useMoTaDon()

const cot = computed<TableColumn<DonTomTat>[]>(() => [
  ...(props.hienNhanVien ? [{ key: 'nhanVien', label: t('donTu.danhSach.cot.nhanVien') }] : []),
  { key: 'loai', label: t('donTu.danhSach.cot.loai'), width: '180px' },
  { key: 'thoiGian', label: t('donTu.danhSach.cot.thoiGian') },
  { key: 'soLuong', label: t('donTu.danhSach.cot.soLuong'), width: '110px', align: 'right' },
  { key: 'trangThai', label: t('donTu.danhSach.cot.trangThai'), width: '150px' },
  { key: 'ngayGui', label: t('donTu.danhSach.cot.ngayGui'), width: '150px', format: (_v, r) => dinhDangNgayGio(r.ngayGui) },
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
    <template #cell-loai="{ row }">
      <span class="flex items-center gap-1.5">
        {{ row.loaiNghiPhep.ten }}
        <Paperclip v-if="row.giayTo" :size="14" :stroke-width="1.75" class="text-fg-muted" :aria-label="t('donTu.chiTiet.giayTo')" />
      </span>
    </template>
    <template #cell-thoiGian="{ row }">{{ khoang(row) }}</template>
    <template #cell-soLuong="{ row }"><span class="tabular-nums">{{ soLuong(row) }}</span></template>
    <template #cell-trangThai="{ row }"><BadgeTrangThaiDon :trang-thai="row.trangThai" /></template>
  </WinDataTable>
</template>
