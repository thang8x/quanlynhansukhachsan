<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { TriangleAlert } from 'lucide-vue-next'
import { WinBadge, WinDataTable } from '@/components/ui'
import type { DongBangCongFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { BIEN_THE_DONG, NHOM_COT, soHoacCham } from '@/utils/bangCong'
import type { Ky } from '@/utils/kyDonTu'

/**
 * Bảng chi tiết bảng công (module-5/05 §3.10): cột NV đầu, nhóm cột "Công" / "Giờ" / "Tăng ca"; số 0 hiện "·".
 * Dòng có cảnh báo có biểu tượng; bấm dòng ⇒ phát `chon`.
 */
type Dong = DongBangCongFieldsFragment
const props = defineProps<{ ky: Ky; danhSach: readonly Dong[]; loading: boolean }>()
const emit = defineEmits<{ chon: [dong: Dong] }>()
const { t } = useI18n()

const cot = computed<TableColumn<Dong>[]>(() => [
  { key: 'hoTen', label: t('bangCong.cot.nhanVien') },
  { key: 'trangThai', label: t('bangCong.cot.trangThai'), width: '120px' },
  ...NHOM_COT.flatMap((n) => n.cot.map((k): TableColumn<Dong> => ({
    key: k, label: t(`bangCong.cot.${k}`), group: t(`bangCong.nhom.${n.khoa}`), align: 'right', width: '76px',
    format: (v) => soHoacCham(v as number),
  }))),
])
</script>

<template>
  <WinDataTable
    :columns="cot" :rows="props.danhSach" :row-key="(r) => r.nhanVienId" :loading="props.loading && !props.danhSach.length" clickable
    :caption="t('bangCong.ky', props.ky)" :empty-title="t('bangCong.rong')" @row-click="emit('chon', $event)"
  >
    <template #toolbar><slot name="toolbar" /></template>
    <template #cell-hoTen="{ row }">
      <span class="flex items-center gap-2">
        <span class="flex flex-col">
          <span class="whitespace-nowrap font-medium text-fg">{{ row.hoTen }}</span>
          <span class="text-xs text-fg-muted">{{ row.maNhanVien }}</span>
        </span>
        <TriangleAlert
          v-if="row.canhBao.length" class="size-4 shrink-0 text-warning-fg" :stroke-width="1.75"
          :aria-label="row.canhBao.map((c) => t(`bangCong.canhBaoDong.${c}`)).join(', ')"
        />
      </span>
    </template>
    <template #cell-trangThai="{ row }">
      <WinBadge :variant="BIEN_THE_DONG[row.trangThai]" size="sm">{{ t(`bangCong.trangThaiDong.${row.trangThai}`) }}</WinBadge>
    </template>
  </WinDataTable>
</template>
