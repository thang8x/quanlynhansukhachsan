<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { WinDataTable } from '@/components/ui'
import HanhTrinhUngVien from './HanhTrinhUngVien.vue'
import type { HoSoTomTatFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'

/** Bảng hồ sơ ứng viên – mỗi dòng kèm dải hành trình gọn (tab Hồ sơ chế độ bảng, chi tiết phiếu). */
const props = withDefaults(defineProps<{ ds: readonly HoSoTomTatFieldsFragment[]; loading?: boolean }>(), { loading: false })
const { t } = useI18n()
const router = useRouter()

const cot = computed<TableColumn<HoSoTomTatFieldsFragment>[]>(() => [
  { key: 'hoTen', label: t('tuyenDung.hoSo.cot.hoSo') },
  { key: 'hanhTrinh', label: t('tuyenDung.hoSo.cot.hanhTrinh'), width: '240px' },
  { key: 'nguon', label: t('tuyenDung.hoSo.cot.nguon'), width: '190px' },
  { key: 'ngayNop', label: t('tuyenDung.hoSo.cot.ngayNop'), width: '120px', format: (v) => dinhDangNgay(v as string) },
])
</script>

<template>
  <WinDataTable
    :columns="cot" :rows="props.ds" :row-key="(r) => r.id" :loading="props.loading && props.ds.length === 0"
    :caption="t('tuyenDung.tab.hoSo')" :empty-title="t('tuyenDung.hoSo.rong')" :empty-description="t('tuyenDung.hoSo.rongMoTa')"
    clickable @row-click="(r) => router.push({ name: 'nhan-su.tuyen-dung.ho-so', params: { id: r.id } })"
  >
    <template #cell-hoTen="{ row }">
      <span class="flex flex-col">
        <span class="text-fg">{{ row.hoTen }}</span>
        <span class="font-mono text-xs text-fg-muted">{{ row.maHoSo }}</span>
      </span>
    </template>
    <template #cell-hanhTrinh="{ row }">
      <span class="flex flex-col gap-1">
        <HanhTrinhUngVien :trang-thai="row.trangThai" />
        <span class="text-xs" :class="row.trangThai === 'KHONG_TUYEN' ? 'text-danger-fg' : 'text-fg-muted'">
          {{ t(`tuyenDung.enum.trangThaiHoSo.${row.trangThai}`) }}
        </span>
      </span>
    </template>
    <template #cell-nguon="{ row }">{{ row.nguonUngTuyen.ten }}</template>
  </WinDataTable>
</template>
