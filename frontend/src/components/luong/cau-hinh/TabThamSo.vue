<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { History, Plus } from 'lucide-vue-next'
import { WinButton, WinDataTable, WinInfoBar } from '@/components/ui'
import DrawerThamSo from '@/components/luong/cau-hinh/DrawerThamSo.vue'
import { useThamSoLuong } from '@/composables/useCauHinhLuong'
import { useHienThiLuong } from '@/composables/useHienThiLuong'
import type { ThamSoLuongFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Tham số" (FR-CH-03, module-6/05 §3.6): giá trị hiện hành theo ngày hiệu lực; thêm giá trị mới / xem lịch sử ở drawer. */
type ThamSo = ThamSoLuongFieldsFragment
defineProps<{ coTheSua: boolean }>()
const { t } = useI18n()
const { tenThamSo, giaTriThamSo } = useHienThiLuong()
const { danhSach, loading, error } = useThamSoLuong()

const COT = computed<TableColumn<ThamSo>[]>(() => [
  { key: 'ten', label: t('luong.cauHinh.thamSo.cot.ten'), value: (r) => tenThamSo(r.ma, r.ten) },
  { key: 'giaTriHienHanh', label: t('luong.cauHinh.thamSo.cot.giaTri'), align: 'right', width: '200px',
    format: (_, r) => giaTriThamSo(r.kieu, r.giaTriHienHanh) },
  { key: 'ngayHieuLuc', label: t('luong.cauHinh.thamSo.cot.hieuLuc'), width: '140px', format: (v) => dinhDangNgay(v as string | null) },
  { key: 'ma', label: t('luong.thaoTac'), align: 'right', width: '90px' },
])

const kichThuoc = ref(50)
const moDrawer = ref(false)
const chon = ref<ThamSo | null>(null)
/** Lấy bản mới nhất theo mã để drawer thấy lịch sử vừa thêm. */
const thamSoChon = computed(() => danhSach.value.find((x) => x.ma === chon.value?.ma) ?? null)
function mo(x: ThamSo): void {
  chon.value = x
  moDrawer.value = true
}
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinDataTable
    v-model:page-size="kichThuoc" :columns="COT" :rows="danhSach" :row-key="(r) => r.ma" :loading="loading"
    :caption="t('luong.cauHinh.tab.thamSo')" :empty-title="t('luong.cauHinh.thamSo.rong')" clickable @row-click="mo"
  >
    <template #cell-ten="{ row }">
      <div class="flex flex-col">
        <span>{{ tenThamSo(row.ma, row.ten) }}</span>
        <span class="font-mono text-xs text-fg-muted">{{ row.ma }}</span>
      </div>
    </template>
    <template #cell-ma="{ row }">
      <WinButton
        variant="subtle" size="sm" icon-only :icon="coTheSua ? Plus : History"
        :aria-label="coTheSua ? t('luong.cauHinh.thamSo.themGiaTri') : t('luong.cauHinh.thamSo.lichSu')"
        :title="coTheSua ? t('luong.cauHinh.thamSo.themGiaTri') : t('luong.cauHinh.thamSo.lichSu')" @click.stop="mo(row)"
      />
    </template>
  </WinDataTable>
  <DrawerThamSo v-model:open="moDrawer" :tham-so="thamSoChon" :co-the-sua="coTheSua" />
</template>
