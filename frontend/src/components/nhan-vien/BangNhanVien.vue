<script setup lang="ts">
import { computed } from 'vue'
import { ChevronLeft, ChevronRight } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinSkeleton } from '@/components/ui'
import AnhDaiDien from './AnhDaiDien.vue'
import { KICH_THUOC_TRANG } from '@/composables/useDanhSachNhanVien'
import { MAU_TRANG_THAI_NV, NHAN_TRANG_THAI_NV } from '@/composables/useNhanVien'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import type { NhanVienDongFieldsFragment } from '@/graphql/generated/graphql'
import type { SortState, TableColumn } from '@/types/ui'

/**
 * Bảng NV (05 §3.2): desktop dạng bảng, mobile dạng thẻ. Phân trang cursor (Trước/Sau) vì
 * `danhSachNhanVien` là Connection – không nhảy trang theo số.
 */
const props = defineProps<{
  rows: readonly NhanVienDongFieldsFragment[]
  loading: boolean
  tongSo: number
  trang: number
  coTrangSau: boolean
}>()
const sort = defineModel<SortState | null>('sort', { required: true })
const kichThuoc = defineModel<number>('kichThuoc', { required: true })
const emit = defineEmits<{ mo: [nv: NhanVienDongFieldsFragment]; trangSau: []; trangTruoc: [] }>()

const COT: TableColumn<NhanVienDongFieldsFragment>[] = [
  { key: 'hoTen', label: 'Nhân viên', sortable: true },
  { key: 'maNhanVien', label: 'Mã NV', sortable: true, width: '110px' },
  { key: 'boPhan', label: 'Bộ phận', sortable: true, value: (r) => r.boPhan.ten },
  { key: 'chucDanh', label: 'Chức danh', value: (r) => r.chucDanh.ten },
  { key: 'ngayVaoLam', label: 'Ngày vào làm', sortable: true, width: '130px', format: (v) => dinhDangNgay(v as string) },
  { key: 'soDienThoai', label: 'Điện thoại', width: '130px' },
  { key: 'trangThai', label: 'Trạng thái', width: '130px' },
]

const tuDong = computed(() => (props.trang - 1) * kichThuoc.value + (props.rows.length ? 1 : 0))
const denDong = computed(() => (props.trang - 1) * kichThuoc.value + props.rows.length)
</script>

<template>
  <div class="flex flex-col gap-3">
    <!-- Desktop -->
    <div class="hidden md:block">
      <WinDataTable
        v-model:sort="sort"
        :columns="COT"
        :rows="props.rows"
        :row-key="(r) => r.id"
        :loading="props.loading && props.rows.length === 0"
        clickable
        caption="Danh sách nhân viên"
        empty-title="Không có nhân viên phù hợp"
        empty-description="Thử đổi từ khóa hoặc bộ lọc."
        @row-click="emit('mo', $event)"
      >
        <template v-if="$slots.toolbar" #toolbar><slot name="toolbar" /></template>
        <template #cell-hoTen="{ row }">
          <span class="flex items-center gap-2.5">
            <AnhDaiDien :ho-ten="row.hoTen" :url="row.anhDaiDienUrl" />
            <span class="font-medium text-fg">{{ row.hoTen }}</span>
          </span>
        </template>
        <template #cell-trangThai="{ row }">
          <WinBadge :variant="MAU_TRANG_THAI_NV[row.trangThai]" dot>{{ NHAN_TRANG_THAI_NV[row.trangThai] }}</WinBadge>
        </template>
      </WinDataTable>
    </div>

    <!-- Mobile: thẻ -->
    <div class="flex flex-col gap-2 md:hidden">
      <div v-if="$slots.toolbar" class="win-layer p-3"><slot name="toolbar" /></div>
      <template v-if="props.loading && props.rows.length === 0">
        <WinSkeleton v-for="i in 4" :key="i" class="h-16 w-full" />
      </template>
      <p v-else-if="props.rows.length === 0" class="win-layer p-6 text-center text-sm text-fg-muted">Không có nhân viên phù hợp.</p>
      <button
        v-for="nv in props.rows"
        :key="nv.id"
        type="button"
        class="win-layer flex items-center gap-3 p-3 text-left transition-colors duration-150 hover:bg-subtle-hover"
        @click="emit('mo', nv)"
      >
        <AnhDaiDien :ho-ten="nv.hoTen" :url="nv.anhDaiDienUrl" kich-thuoc="md" />
        <span class="min-w-0 flex-1">
          <span class="block truncate font-medium text-fg">{{ nv.hoTen }}</span>
          <span class="block truncate text-xs text-fg-muted">{{ nv.maNhanVien }} · {{ nv.chucDanh.ten }} · {{ nv.boPhan.ten }}</span>
        </span>
        <WinBadge :variant="MAU_TRANG_THAI_NV[nv.trangThai]" size="sm">{{ NHAN_TRANG_THAI_NV[nv.trangThai] }}</WinBadge>
      </button>
    </div>

    <!-- Phân trang cursor -->
    <nav class="flex flex-wrap items-center justify-between gap-2 text-sm text-fg-muted" aria-label="Phân trang">
      <span aria-live="polite">
        <template v-if="props.tongSo > 0">{{ dinhDangSo(tuDong) }}–{{ dinhDangSo(denDong) }} / {{ dinhDangSo(props.tongSo) }} nhân viên</template>
        <template v-else>0 nhân viên</template>
      </span>
      <span class="flex items-center gap-2">
        <label class="flex items-center gap-1.5">
          <span>Mỗi trang</span>
          <select v-model.number="kichThuoc" class="h-8 rounded border border-stroke-strong/40 bg-control px-2 text-fg">
            <option v-for="n in KICH_THUOC_TRANG" :key="n" :value="n">{{ n }}</option>
          </select>
        </label>
        <WinButton size="sm" :icon="ChevronLeft" :disabled="props.trang <= 1 || props.loading" @click="emit('trangTruoc')">Trước</WinButton>
        <span class="min-w-14 text-center">Trang {{ props.trang }}</span>
        <WinButton size="sm" :icon-right="ChevronRight" :disabled="!props.coTrangSau || props.loading" @click="emit('trangSau')">Sau</WinButton>
      </span>
    </nav>
  </div>
</template>
