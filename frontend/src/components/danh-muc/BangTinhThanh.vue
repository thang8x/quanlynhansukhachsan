<script setup lang="ts">
import { computed, ref } from 'vue'
import { Pencil, Search } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinInfoBar, WinTextBox } from '@/components/ui'
import TinhThanhDrawer from '@/components/danh-muc/TinhThanhDrawer.vue'
import { useDataTable } from '@/composables/useDataTable'
import { NHAN_LOAI_DON_VI, useTinhThanh } from '@/composables/useTinhThanh'
import type { TinhThanhFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Tỉnh thành": 34 đơn vị hiện hành + tên cũ đã sáp nhập (module-2/05 §3.5). */
type BoLoc = 'hien-hanh' | 'da-sap-nhap' | 'tat-ca'
const BO_LOC: { key: BoLoc; label: string }[] = [
  { key: 'hien-hanh', label: 'Hiện hành' },
  { key: 'da-sap-nhap', label: 'Đã sáp nhập' },
  { key: 'tat-ca', label: 'Tất cả' },
]

const { danhSach, loading, error } = useTinhThanh(true)
const boLoc = ref<BoLoc>('hien-hanh')
const demTheoLoc = computed<Record<BoLoc, number>>(() => {
  const hienHanh = danhSach.value.filter((t) => t.conHieuLuc).length
  return { 'hien-hanh': hienHanh, 'da-sap-nhap': danhSach.value.length - hienHanh, 'tat-ca': danhSach.value.length }
})
const dsLoc = computed(() =>
  danhSach.value.filter((t) => boLoc.value === 'tat-ca' || t.conHieuLuc === (boLoc.value === 'hien-hanh')),
)

const COT: TableColumn<TinhThanhFieldsFragment>[] = [
  { key: 'ma', label: 'Mã', sortable: true, width: '80px' },
  { key: 'ten', label: 'Tên', sortable: true },
  { key: 'loaiDonVi', label: 'Loại', width: '120px', format: (v) => NHAN_LOAI_DON_VI[v as TinhThanhFieldsFragment['loaiDonVi']] },
  { key: 'conHieuLuc', label: 'Trạng thái', width: '130px' },
  { key: 'sapNhapVao', label: 'Sáp nhập vào', value: (t) => t.sapNhapVao?.ten ?? null },
  { key: 'ngayHetHieuLuc', label: 'Hết hiệu lực', width: '130px', format: (v) => (v ? dinhDangNgay(v as string) : '—') },
  { key: 'thaoTac', label: '', align: 'right', width: '56px' },
]
const { search, sort, page, pageSize, total, pageRows } = useDataTable(dsLoc, {
  columns: COT,
  searchBy: (t) => [t.ma, t.ten, t.sapNhapVao?.ten],
  pageSize: 50,
})

const moDrawer = ref(false)
const dangSua = ref<TinhThanhFieldsFragment | null>(null)
function moForm(t: TinhThanhFieldsFragment): void {
  dangSua.value = t
  moDrawer.value = true
}
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinDataTable
    v-model:sort="sort"
    v-model:page="page"
    v-model:page-size="pageSize"
    :columns="COT"
    :rows="pageRows"
    :row-key="(t) => t.id"
    :total="total"
    :loading="loading"
    caption="Danh mục tỉnh thành"
    empty-title="Không có tỉnh thành phù hợp"
  >
    <template #toolbar>
      <div class="mr-auto inline-flex rounded-md bg-subtle p-0.5" role="radiogroup" aria-label="Lọc trạng thái">
        <button
          v-for="b in BO_LOC"
          :key="b.key"
          type="button"
          role="radio"
          :aria-checked="boLoc === b.key"
          class="rounded px-3 py-1 text-sm transition-colors duration-150"
          :class="boLoc === b.key ? 'bg-card font-semibold shadow-sm' : 'text-fg-muted hover:text-fg'"
          @click="boLoc = b.key"
        >
          {{ b.label }} <span class="text-xs text-fg-muted">{{ demTheoLoc[b.key] }}</span>
        </button>
      </div>
      <WinTextBox v-model="search" type="search" placeholder="Tìm mã, tên…" :icon="Search" clearable class="w-60" aria-label="Tìm tỉnh thành" />
    </template>
    <template #cell-conHieuLuc="{ row }">
      <WinBadge :variant="row.conHieuLuc ? 'success' : 'neutral'" dot>
        {{ row.conHieuLuc ? 'Hiện hành' : 'Đã sáp nhập' }}
      </WinBadge>
    </template>
    <template #cell-thaoTac="{ row }">
      <WinButton variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="`Sửa ${row.ten}`" @click="moForm(row)" />
    </template>
  </WinDataTable>

  <TinhThanhDrawer v-model:open="moDrawer" :tinh-thanh="dangSua" :tat-ca="danhSach" />
</template>
