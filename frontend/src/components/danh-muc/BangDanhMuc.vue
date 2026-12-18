<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { Pencil, Plus, Power, PowerOff, Search } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinDialog, WinEmptyState, WinInfoBar, WinSkeleton, WinTextBox } from '@/components/ui'
import DanhMucDrawer from '@/components/danh-muc/DanhMucDrawer.vue'
import { useDataTable } from '@/composables/useDataTable'
import { useLoaiDanhMuc, useLuuDanhMuc, useMucDanhMuc } from '@/composables/useDanhMuc'
import type { DanhMucFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Danh mục dùng chung": trái là loại (kèm số mục), phải là bảng mục của loại (module-2/05 §3.5). */
const { danhSach: dsLoai, loading: dangTaiLoai, error: loiLoai } = useLoaiDanhMuc()
const maLoai = ref<string | null>(null)
const loai = computed(() => dsLoai.value.find((l) => l.ma === maLoai.value) ?? null)

watch(dsLoai, (ds) => {
  const dau = ds[0]
  if (!loai.value && dau) maLoai.value = dau.ma
}, { immediate: true })

const { danhSach: dsMuc, loading: dangTaiMuc, error: loiMuc } = useMucDanhMuc(maLoai)

const COT: TableColumn<DanhMucFieldsFragment>[] = [
  { key: 'ma', label: 'Mã', sortable: true, width: '140px' },
  { key: 'ten', label: 'Tên', sortable: true },
  { key: 'tenVietTat', label: 'Viết tắt', width: '120px' },
  { key: 'thuTu', label: 'Thứ tự', sortable: true, align: 'right', width: '90px' },
  { key: 'dangHoatDong', label: 'Trạng thái', width: '130px' },
  { key: 'thaoTac', label: '', align: 'right', width: '96px' },
]
const { search, sort, page, pageSize, total, pageRows } = useDataTable(dsMuc, {
  columns: COT,
  searchBy: (m) => [m.ma, m.ten, m.tenVietTat],
  initialSort: { key: 'thuTu', direction: 'asc' },
})
watch(maLoai, () => (search.value = ''))

// Thêm / sửa
const moDrawer = ref(false)
const mucDangSua = ref<DanhMucFieldsFragment | null>(null)
function moForm(muc: DanhMucFieldsFragment | null): void {
  mucDangSua.value = muc
  moDrawer.value = true
}

// Ngừng / kích hoạt lại – luôn xác nhận
const { dangLuu, ngungAsync } = useLuuDanhMuc()
const thongBao = useThongBaoStore()
const mucXacNhan = ref<DanhMucFieldsFragment | null>(null)
const moXacNhan = ref(false)
function hoiDoiTrangThai(muc: DanhMucFieldsFragment): void {
  mucXacNhan.value = muc
  moXacNhan.value = true
}
async function doiTrangThai(): Promise<void> {
  const muc = mucXacNhan.value
  if (!muc) return
  try {
    await ngungAsync(muc.id, muc.dangHoatDong)
    thongBao.thanhCong(muc.dangHoatDong ? 'Đã ngừng sử dụng' : 'Đã kích hoạt lại', muc.ten)
  } catch (e) {
    thongBao.loi('Không đổi được trạng thái', chuanHoaLoi(e).message)
  } finally {
    moXacNhan.value = false
  }
}
</script>

<template>
  <div class="grid gap-4 lg:grid-cols-[260px_1fr]">
    <nav class="win-layer h-fit p-2" aria-label="Loại danh mục">
      <WinSkeleton v-if="dangTaiLoai && !dsLoai.length" :lines="6" />
      <WinInfoBar v-else-if="loiLoai" severity="error" :message="chuanHoaLoi(loiLoai).message" />
      <ul v-else class="flex flex-col gap-0.5">
        <li v-for="l in dsLoai" :key="l.ma">
          <button
            type="button"
            class="relative flex w-full items-center justify-between gap-2 rounded-md px-3 py-2 text-left text-sm transition-colors duration-150 hover:bg-subtle-hover"
            :class="{ 'bg-subtle-hover font-semibold': l.ma === maLoai }"
            :aria-current="l.ma === maLoai ? 'true' : undefined"
            @click="maLoai = l.ma"
          >
            <span v-if="l.ma === maLoai" class="absolute left-0 top-1/2 h-4 w-[3px] -translate-y-1/2 rounded-full bg-accent" aria-hidden="true" />
            <span class="truncate">{{ l.ten }}</span>
            <span class="text-xs text-fg-muted">{{ l.soMuc }}</span>
          </button>
        </li>
      </ul>
    </nav>

    <WinEmptyState v-if="!loai && !dangTaiLoai" title="Chưa có loại danh mục" class="win-layer" />
    <WinDataTable
      v-else
      v-model:sort="sort"
      v-model:page="page"
      v-model:page-size="pageSize"
      :columns="COT"
      :rows="pageRows"
      :row-key="(m) => m.id"
      :total="total"
      :loading="dangTaiMuc"
      :caption="loai ? `Danh mục ${loai.ten}` : undefined"
      empty-title="Chưa có mục nào"
      :empty-description="loai?.choPhepThem ? 'Bấm “Thêm” để tạo mục đầu tiên.' : undefined"
    >
      <template #toolbar>
        <h2 class="mr-auto text-base font-semibold">{{ loai?.ten }}</h2>
        <WinTextBox v-model="search" type="search" placeholder="Tìm mã, tên…" :icon="Search" clearable class="w-60" aria-label="Tìm trong danh mục" />
        <WinButton v-if="loai?.choPhepThem" variant="accent" :icon="Plus" @click="moForm(null)">Thêm</WinButton>
      </template>
      <template #cell-dangHoatDong="{ row }">
        <WinBadge :variant="row.dangHoatDong ? 'success' : 'neutral'" dot>
          {{ row.dangHoatDong ? 'Đang dùng' : 'Đã ngừng' }}
        </WinBadge>
      </template>
      <template #cell-thaoTac="{ row }">
        <div class="flex justify-end gap-1">
          <WinButton variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="`Sửa ${row.ten}`" @click="moForm(row)" />
          <WinButton
            variant="subtle"
            size="sm"
            icon-only
            :icon="row.dangHoatDong ? PowerOff : Power"
            :aria-label="row.dangHoatDong ? `Ngừng ${row.ten}` : `Kích hoạt ${row.ten}`"
            @click="hoiDoiTrangThai(row)"
          />
        </div>
      </template>
    </WinDataTable>
    <WinInfoBar v-if="loiMuc" severity="error" :message="chuanHoaLoi(loiMuc).message" class="lg:col-start-2" />
  </div>

  <DanhMucDrawer v-if="loai" v-model:open="moDrawer" :ma-loai="loai.ma" :ten-loai="loai.ten" :muc="mucDangSua" />
  <WinDialog
    v-model:open="moXacNhan"
    :title="mucXacNhan?.dangHoatDong ? 'Ngừng sử dụng mục này?' : 'Kích hoạt lại mục này?'"
    :message="mucXacNhan?.dangHoatDong
      ? `“${mucXacNhan?.ten}” sẽ không còn xuất hiện trong các ô chọn. Hồ sơ đang dùng mục này vẫn giữ nguyên.`
      : `“${mucXacNhan?.ten}” sẽ xuất hiện lại trong các ô chọn.`"
    :confirm-text="mucXacNhan?.dangHoatDong ? 'Ngừng' : 'Kích hoạt'"
    :tone="mucXacNhan?.dangHoatDong ? 'danger' : 'default'"
    :loading="dangLuu"
    @confirm="doiTrangThai"
  />
</template>
