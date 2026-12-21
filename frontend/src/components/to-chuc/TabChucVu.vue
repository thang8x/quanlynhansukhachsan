<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Stamp } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinInfoBar } from '@/components/ui'
import { useQuyen } from '@/composables/useQuyen'
import { useChucVu } from '@/composables/useToChuc'
import type { DanhSachChucVuQuery } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Chức vụ" – chỉ xem; bổ nhiệm qua quyết định (2D, lối tắt "Lập QĐ bổ nhiệm"). Phụ cấp bị che nếu không có quyền xem lương. */
type ChucVu = DanhSachChucVuQuery['danhSachChucVu'][number]

const { t } = useI18n()
const router = useRouter()
const { coQuyen } = useQuyen()
const duocLapQd = computed(() => coQuyen('QUYET_DINH.QUAN_LY'))
const { danhSach, loading, error } = useChucVu()
const dsSapXep = computed(() => [...danhSach.value].sort((a, b) => a.capQuanLy - b.capQuanLy))

const COT: TableColumn<ChucVu>[] = [
  { key: 'ma', label: 'Mã', width: '120px' },
  { key: 'ten', label: 'Tên chức vụ' },
  { key: 'capQuanLy', label: 'Cấp quản lý', align: 'center', width: '120px' },
  { key: 'mucPhuCapMacDinh', label: 'Phụ cấp mặc định', align: 'right', width: '170px', format: (v) => (v ? dinhDangTien(v as number) : '—') },
  { key: 'dangHoatDong', label: 'Trạng thái', width: '120px' },
]
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinDataTable :columns="COT" :rows="dsSapXep" :row-key="(c) => c.id" :loading="loading" caption="Chức vụ" empty-title="Chưa có chức vụ">
    <template #toolbar>
      <span class="text-sm text-fg-muted">Gán chức vụ cho nhân viên bằng quyết định bổ nhiệm.</span>
      <WinButton
        v-if="duocLapQd" :icon="Stamp" class="ml-auto"
        @click="router.push({ name: 'nhan-su.quyet-dinh', query: { tao: 'BO_NHIEM' } })"
      >
        {{ t('quyetDinh.nhiemKy.lapBoNhiem') }}
      </WinButton>
    </template>
    <template #cell-dangHoatDong="{ row }">
      <WinBadge :variant="row.dangHoatDong ? 'success' : 'neutral'" dot>{{ row.dangHoatDong ? 'Đang dùng' : 'Đã ngừng' }}</WinBadge>
    </template>
  </WinDataTable>
</template>
