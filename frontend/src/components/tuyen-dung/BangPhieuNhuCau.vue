<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { CalendarClock, Plus, Search } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCursorPager, WinDataTable, WinInfoBar, WinTextBox } from '@/components/ui'
import GheTuyenDung from './GheTuyenDung.vue'
import { KICH_THUOC_TRANG_PHIEU, type DanhSachPhieuNhuCau } from '@/composables/useTuyenDung'
import type { PhieuNhuCauFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgay, sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'
import { MAU_TRANG_THAI_PHIEU, sapDenHan } from '@/utils/tuyenDung'

/** Bảng phiếu nhu cầu (F2E.1 – 05 §3.8). Nhóm / từ khóa nằm ở `ds` do view giữ. */
const props = defineProps<{ ds: DanhSachPhieuNhuCau; duocTao: boolean }>()
const emit = defineEmits<{ taoMoi: [] }>()
const { t } = useI18n()
const router = useRouter()
const homNay = sangLocalDate(new Date())

const cot = computed<TableColumn<PhieuNhuCauFieldsFragment>[]>(() => [
  { key: 'soPhieu', label: t('tuyenDung.phieu.cot.soPhieu'), width: '150px' },
  { key: 'viTri', label: t('tuyenDung.phieu.cot.viTri') },
  { key: 'boPhan', label: t('tuyenDung.phieu.cot.boPhan'), width: '170px' },
  { key: 'ghe', label: t('tuyenDung.phieu.cot.ghe'), width: '170px' },
  { key: 'ngayCanCo', label: t('tuyenDung.phieu.cot.canCo'), width: '130px' },
  { key: 'trangThai', label: t('tuyenDung.phieu.cot.trangThai'), width: '160px' },
])
const canhBao = (p: PhieuNhuCauFieldsFragment) =>
  (p.trangThai === 'DANG_TUYEN' || p.trangThai === 'TAM_DUNG') && sapDenHan(p.ngayCanCo, homNay, p.soLuong - p.soDaTiepNhan)

function moChiTiet(p: PhieuNhuCauFieldsFragment): void {
  void router.push({ name: 'nhan-su.tuyen-dung.phieu', params: { id: p.id } })
}
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinDataTable
      :columns="cot" :rows="props.ds.danhSach.value" :row-key="(r) => r.id"
      :loading="props.ds.loading.value && props.ds.danhSach.value.length === 0" :caption="t('tuyenDung.tab.phieu')"
      :empty-title="t('tuyenDung.phieu.rong')" :empty-description="t('tuyenDung.phieu.rongMoTa')" clickable @row-click="moChiTiet"
    >
      <template #toolbar>
        <WinTextBox
          v-model="props.ds.tuKhoa.value" type="search" :placeholder="t('tuyenDung.phieu.timKiem')" :aria-label="t('chung.timKiem')"
          :icon="Search" clearable class="w-72"
        />
        <WinButton v-if="props.duocTao" variant="accent" :icon="Plus" class="ml-auto" @click="emit('taoMoi')">{{ t('tuyenDung.phieu.taoMoi') }}</WinButton>
      </template>
      <template #cell-soPhieu="{ row }"><span class="font-mono text-[13px]">{{ row.soPhieu }}</span></template>
      <template #cell-viTri="{ row }">
        <span class="flex flex-col">
          <span class="text-fg">{{ row.chucDanh.ten }}</span>
          <span class="text-xs text-fg-muted">{{ t(`tuyenDung.enum.lyDo.${row.lyDo}`) }}</span>
        </span>
      </template>
      <template #cell-boPhan="{ row }">{{ row.boPhan.ten }}</template>
      <template #cell-ghe="{ row }"><GheTuyenDung :so-luong="row.soLuong" :so-da-tiep-nhan="row.soDaTiepNhan" /></template>
      <template #cell-ngayCanCo="{ row }">
        <span class="inline-flex items-center gap-1 tabular-nums" :class="canhBao(row) ? 'font-semibold text-warning-fg' : ''">
          <CalendarClock v-if="canhBao(row)" :size="14" :stroke-width="1.75" :aria-label="t('tuyenDung.phieu.sapDenHan')" />
          {{ dinhDangNgay(row.ngayCanCo) }}
        </span>
      </template>
      <template #cell-trangThai="{ row }">
        <WinBadge :variant="MAU_TRANG_THAI_PHIEU[row.trangThai]" dot>{{ t(`tuyenDung.enum.trangThaiPhieu.${row.trangThai}`) }}</WinBadge>
      </template>
    </WinDataTable>
    <WinInfoBar v-if="props.ds.error.value" severity="error" :message="chuanHoaLoi(props.ds.error.value).message" />
    <WinCursorPager
      :trang="props.ds.trang.value" :kich-thuoc="KICH_THUOC_TRANG_PHIEU" :so-dong="props.ds.danhSach.value.length"
      :tong-so="props.ds.tongSo.value" :co-trang-sau="props.ds.coTrangSau.value" :loading="props.ds.loading.value"
      :don-vi="t('tuyenDung.phieu.donVi')" @trang-sau="props.ds.trangSau" @trang-truoc="props.ds.trangTruoc"
    />
  </div>
</template>
