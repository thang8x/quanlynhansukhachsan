<script setup lang="ts">
import { computed, ref } from 'vue'
import { Pencil, Plus, Power, PowerOff, Search } from 'lucide-vue-next'
import { WinBadge, WinButton, WinComboBox, WinDataTable, WinDialog, WinInfoBar, WinTextBox } from '@/components/ui'
import ChucDanhDrawer from '@/components/to-chuc/ChucDanhDrawer.vue'
import { useDataTable } from '@/composables/useDataTable'
import { useQuyen } from '@/composables/useQuyen'
import { NHAN_TRINH_DO, useCayBoPhan, useChucDanh, useLuuToChuc } from '@/composables/useToChuc'
import type { ChucDanhFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { luaChonBoPhan } from '@/utils/cayBoPhan'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Chức danh": toàn bộ chức danh, lọc theo bộ phận (gồm chức danh dùng chung từ cấp trên). */
const { coQuyen } = useQuyen()
const quanLy = computed(() => coQuyen('TO_CHUC.QUAN_LY'))

const { danhSach: dsBoPhan } = useCayBoPhan(true)
const locBoPhan = ref<number | null>(null)
const { danhSach, loading, error } = useChucDanh(locBoPhan, false)
const luaChonBp = computed(() => luaChonBoPhan(dsBoPhan.value))

const COT: TableColumn<ChucDanhFieldsFragment>[] = [
  { key: 'ma', label: 'Mã', sortable: true, width: '130px' },
  { key: 'ten', label: 'Tên chức danh', sortable: true },
  { key: 'boPhan', label: 'Bộ phận', sortable: true, value: (c) => c.boPhan.ten },
  { key: 'trinhDoYeuCau', label: 'Trình độ', width: '150px', format: (v) => NHAN_TRINH_DO[v as ChucDanhFieldsFragment['trinhDoYeuCau']] },
  { key: 'soNgayThuViecToiDa', label: 'Thử việc tối đa', align: 'right', width: '130px', format: (v) => `${String(v)} ngày` },
  { key: 'dangHoatDong', label: 'Trạng thái', width: '120px' },
  { key: 'thaoTac', label: '', align: 'right', width: '96px' },
]
const { search, sort, page, pageSize, total, pageRows } = useDataTable(danhSach, {
  columns: COT,
  searchBy: (c) => [c.ma, c.ten, c.boPhan.ten],
  initialSort: { key: 'boPhan', direction: 'asc' },
})

const moDrawer = ref(false)
const dangSua = ref<ChucDanhFieldsFragment | null>(null)
function moForm(c: ChucDanhFieldsFragment | null): void {
  dangSua.value = c
  moDrawer.value = true
}

const { dangLuu, ngungChucDanhAsync } = useLuuToChuc()
const thongBao = useThongBaoStore()
const xacNhan = ref<ChucDanhFieldsFragment | null>(null)
const moXacNhan = ref(false)
async function doiTrangThai(): Promise<void> {
  const c = xacNhan.value
  if (!c) return
  try {
    await ngungChucDanhAsync(c.id, c.dangHoatDong)
    thongBao.thanhCong(c.dangHoatDong ? 'Đã ngừng chức danh' : 'Đã kích hoạt lại chức danh', c.ten)
  } catch (e) {
    thongBao.loi('Không đổi được trạng thái', chuanHoaLoi(e).message)
  } finally {
    moXacNhan.value = false
  }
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
    :row-key="(c) => c.id"
    :total="total"
    :loading="loading"
    caption="Danh sách chức danh"
    empty-title="Chưa có chức danh"
  >
    <template #toolbar>
      <WinComboBox v-model="locBoPhan" :options="luaChonBp" placeholder="Tất cả bộ phận" clearable class="mr-auto w-72" />
      <WinTextBox v-model="search" type="search" placeholder="Tìm mã, tên…" :icon="Search" clearable class="w-56" aria-label="Tìm chức danh" />
      <WinButton v-if="quanLy" variant="accent" :icon="Plus" @click="moForm(null)">Thêm chức danh</WinButton>
    </template>
    <template #cell-dangHoatDong="{ row }">
      <WinBadge :variant="row.dangHoatDong ? 'success' : 'neutral'" dot>{{ row.dangHoatDong ? 'Đang dùng' : 'Đã ngừng' }}</WinBadge>
    </template>
    <template #cell-thaoTac="{ row }">
      <div v-if="quanLy" class="flex justify-end gap-1">
        <WinButton variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="`Sửa ${row.ten}`" @click="moForm(row)" />
        <WinButton
          variant="subtle"
          size="sm"
          icon-only
          :icon="row.dangHoatDong ? PowerOff : Power"
          :aria-label="row.dangHoatDong ? `Ngừng ${row.ten}` : `Kích hoạt ${row.ten}`"
          @click="xacNhan = row; moXacNhan = true"
        />
      </div>
    </template>
  </WinDataTable>

  <ChucDanhDrawer v-model:open="moDrawer" :chuc-danh="dangSua" :ds-bo-phan="dsBoPhan" />
  <WinDialog
    v-model:open="moXacNhan"
    :title="xacNhan?.dangHoatDong ? 'Ngừng chức danh này?' : 'Kích hoạt lại chức danh này?'"
    :message="xacNhan?.dangHoatDong
      ? `“${xacNhan?.ten}” sẽ không còn được chọn cho hồ sơ mới. Nhân viên đang giữ chức danh này không bị ảnh hưởng.`
      : `“${xacNhan?.ten}” sẽ xuất hiện lại trong các ô chọn.`"
    :confirm-text="xacNhan?.dangHoatDong ? 'Ngừng' : 'Kích hoạt'"
    :tone="xacNhan?.dangHoatDong ? 'danger' : 'default'"
    :loading="dangLuu"
    @confirm="doiTrangThai"
  />
</template>
