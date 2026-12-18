<script setup lang="ts">
import { computed, ref } from 'vue'
import { Lock, Pencil, Plus } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinInfoBar } from '@/components/ui'
import CapBacDrawer from '@/components/to-chuc/CapBacDrawer.vue'
import { useQuyen } from '@/composables/useQuyen'
import { useCapBac } from '@/composables/useToChuc'
import type { CapBacFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangSo, dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Cấp bậc": khung lương chỉ hiện với `TO_CHUC.QUAN_LY` hoặc `BANG_LUONG.XEM`
 * (backend trả 0 cho người khác – không suy luận từ số 0).
 */
const { coQuyen } = useQuyen()
const quanLy = computed(() => coQuyen('TO_CHUC.QUAN_LY'))
const xemLuong = computed(() => quanLy.value || coQuyen('BANG_LUONG.XEM'))

const { danhSach, loading, error } = useCapBac()
const dsSapXep = computed(() => [...danhSach.value].sort((a, b) => a.bac - b.bac))

const COT = computed<TableColumn<CapBacFieldsFragment>[]>(() => [
  { key: 'bac', label: 'Bậc', align: 'center', width: '70px' },
  { key: 'ma', label: 'Mã', width: '100px' },
  { key: 'ten', label: 'Tên cấp bậc' },
  ...(xemLuong.value ? [{ key: 'khungLuong', label: 'Khung lương', align: 'right' as const }] : []),
  { key: 'heSoDiemSVC', label: 'Hệ số SVC', align: 'right', width: '110px', format: (v) => dinhDangSo(v as number) },
  { key: 'thaoTac', label: '', align: 'right', width: '56px' },
])

const moDrawer = ref(false)
const dangSua = ref<CapBacFieldsFragment | null>(null)
function moForm(c: CapBacFieldsFragment | null): void {
  dangSua.value = c
  moDrawer.value = true
}
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinInfoBar
    v-if="!xemLuong"
    severity="info"
    title="Khung lương được ẩn"
    message="Bạn không có quyền xem thông tin lương."
    class="mb-4"
  />
  <WinDataTable :columns="COT" :rows="dsSapXep" :row-key="(c) => c.id" :loading="loading" caption="Cấp bậc" empty-title="Chưa có cấp bậc">
    <template v-if="quanLy" #toolbar>
      <span class="mr-auto text-sm text-fg-muted">Bậc dùng để xếp lương và chia service charge.</span>
      <WinButton variant="accent" :icon="Plus" @click="moForm(null)">Thêm cấp bậc</WinButton>
    </template>
    <template #cell-khungLuong="{ row }">
      <span v-if="row.daCauHinhKhung">{{ dinhDangTien(row.luongToiThieu) }} – {{ dinhDangTien(row.luongToiDa) }}</span>
      <WinBadge v-else variant="warning" :icon="Lock">Chưa cấu hình</WinBadge>
    </template>
    <template #cell-thaoTac="{ row }">
      <WinButton v-if="quanLy" variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="`Sửa ${row.ten}`" @click="moForm(row)" />
    </template>
  </WinDataTable>

  <CapBacDrawer v-model:open="moDrawer" :cap-bac="dangSua" />
</template>
