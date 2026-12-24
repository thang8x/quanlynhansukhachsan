<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Pencil, Plus } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinInfoBar } from '@/components/ui'
import { useLuongToiThieuVung, useThongTinDonVi } from '@/composables/useCauHinhHopDong'
import { useQuyen } from '@/composables/useQuyen'
import type { LuongToiThieuVungFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgay, dinhDangTien, sangLocalDate } from '@/utils/dinhDang'
import { DS_VUNG, mucDangApDung } from '@/utils/hopDong'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Lương tối thiểu vùng" (BR-36): bảng theo vùng & ngày hiệu lực; dòng đang áp dụng của mỗi vùng có badge,
 * vùng của khách sạn được tô. Thêm / sửa ở trang riêng (quyền `CAU_HINH.SUA_LUONG`).
 */
type Muc = LuongToiThieuVungFieldsFragment

const { t } = useI18n()
const router = useRouter()
const { coQuyen } = useQuyen()
const duocSua = computed(() => coQuyen('CAU_HINH.SUA_LUONG'))
const { danhSach, loading, error } = useLuongToiThieuVung()
const { donVi } = useThongTinDonVi()
const homNay = sangLocalDate(new Date())

const dsSapXep = computed(() =>
  [...danhSach.value].sort((a, b) => a.vung.localeCompare(b.vung) || b.ngayHieuLuc.localeCompare(a.ngayHieuLuc)))
const idDangApDung = computed(() =>
  new Set(DS_VUNG.map((v) => mucDangApDung(danhSach.value, v, homNay)?.id).filter((id): id is number => id !== undefined)))
const mucCuaDonVi = computed(() => (donVi.value ? mucDangApDung(danhSach.value, donVi.value.vung, homNay) : null))

const COT = computed<TableColumn<Muc>[]>(() => [
  { key: 'vung', label: t('hopDong.luongToiThieu.cot.vung'), width: '170px' },
  { key: 'mucThang', label: t('hopDong.luongToiThieu.cot.mucThang'), align: 'right', width: '170px', format: (v) => dinhDangTien(v as number) },
  { key: 'mucGio', label: t('hopDong.luongToiThieu.cot.mucGio'), align: 'right', width: '140px', format: (v) => dinhDangTien(v as number) },
  { key: 'ngayHieuLuc', label: t('hopDong.luongToiThieu.cot.ngayHieuLuc'), width: '220px' },
  { key: 'canCu', label: t('hopDong.luongToiThieu.cot.canCu'), format: (v) => (v ? String(v) : t('chung.khongCo')) },
  ...(duocSua.value ? [{ key: 'id', label: t('hopDong.thaoTac'), align: 'right' as const, width: '90px' }] : []),
])
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinInfoBar
    v-else-if="donVi && mucCuaDonVi" severity="info" class="mb-4"
    :message="t('hopDong.luongToiThieu.vungDonVi', { vung: t(`hopDong.vung.${donVi.vung}`), muc: dinhDangTien(mucCuaDonVi.mucThang) })"
  />
  <WinDataTable
    :columns="COT" :rows="dsSapXep" :row-key="(r) => r.id" :loading="loading" :caption="t('hopDong.cauHinh.tab.luongToiThieu')"
    :empty-title="t('hopDong.luongToiThieu.rong')"
  >
    <template v-if="duocSua" #toolbar>
      <WinButton
        variant="accent" :icon="Plus" class="ml-auto"
        @click="router.push({ name: 'nhan-su.hop-dong.cau-hinh.luong-toi-thieu.tao' })"
      >
        {{ t('hopDong.luongToiThieu.them') }}
      </WinButton>
    </template>
    <template #cell-vung="{ row }">
      <span :class="{ 'font-semibold text-accent': donVi?.vung === row.vung }">{{ t(`hopDong.vung.${row.vung}`) }}</span>
    </template>
    <template #cell-ngayHieuLuc="{ row }">
      <span class="inline-flex items-center gap-2">
        <span class="tabular-nums">{{ dinhDangNgay(row.ngayHieuLuc) }}</span>
        <WinBadge v-if="idDangApDung.has(row.id)" variant="success" size="sm" dot>{{ t('hopDong.luongToiThieu.dangApDung') }}</WinBadge>
      </span>
    </template>
    <template #cell-id="{ row }">
      <WinButton
        variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="t('chung.sua')" :title="t('chung.sua')"
        @click="router.push({ name: 'nhan-su.hop-dong.cau-hinh.luong-toi-thieu.sua', params: { id: row.id } })"
      />
    </template>
  </WinDataTable>
</template>
