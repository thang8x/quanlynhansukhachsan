<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { Settings2 } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinDataTable, WinInfoBar } from '@/components/ui'
import BadgeTrangThaiBangLuong from '@/components/luong/BadgeTrangThaiBangLuong.vue'
import { useDanhSachKyLuong } from '@/composables/useBienDongLuong'
import { useQuyen } from '@/composables/useQuyen'
import type { KyLuongLuongFieldsFragment } from '@/graphql/generated/graphql'
import type { LuaChon, TableColumn } from '@/types/ui'
import { dinhDangSo, dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Danh sách kỳ lương (F6A-3 – module-6/05 §3.1): lọc theo năm (giữ trong `?nam=`), bấm dòng mở không gian kỳ.
 * Số NV / thực lĩnh có khi bảng lương đã tính (đợt 6B).
 */
type Ky = KyLuongLuongFieldsFragment
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const { coQuyen } = useQuyen()

const namNay = new Date().getFullYear()
const nam = computed<number | null>({
  get: () => {
    const q = Number(route.query.nam)
    return Number.isInteger(q) && q > 2000 ? q : namNay
  },
  set: (v) => { void router.replace({ query: { ...route.query, nam: v ? String(v) : undefined } }) },
})
const namOptions = computed<LuaChon<number>[]>(() =>
  Array.from({ length: 5 }, (_, i) => namNay + 1 - i).map((n) => ({ value: n, label: String(n) })))

const { danhSach, loading, error } = useDanhSachKyLuong(nam)
const kichThuoc = 20

const COT = computed<TableColumn<Ky>[]>(() => [
  { key: 'thang', label: t('luong.danhSach.cot.ky'), width: '120px', format: (_, r) => `${String(r.thang).padStart(2, '0')}/${r.nam}` },
  { key: 'trangThai', label: t('luong.danhSach.cot.cong'), width: '150px', format: (v) => t(`luong.trangThaiKy.${String(v)}`) },
  { key: 'bangLuong', label: t('luong.danhSach.cot.bangLuong'), width: '230px' },
  { key: 'soNhanVien', label: t('luong.danhSach.cot.soNhanVien'), align: 'right', width: '100px',
    value: (r) => r.bangLuong?.soNhanVien ?? null, format: (v) => dinhDangSo(v as number | null) },
  { key: 'quyServiceCharge', label: t('luong.danhSach.cot.quySvc'), align: 'right', width: '170px',
    format: (v) => (v ? dinhDangTien(v as number) : t('chung.khongCo')) },
  { key: 'thucLinh', label: t('luong.danhSach.cot.thucLinh'), align: 'right', width: '180px',
    value: (r) => r.bangLuong?.tongThucLinh ?? null, format: (v) => dinhDangTien(v as number | null) },
])

const moKy = (r: Ky) => router.push({ name: 'luong.bang-luong.ky', params: { kyLuongId: r.id } })
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex flex-wrap items-end gap-4">
      <div class="flex max-w-3xl flex-col gap-1">
        <h1 class="text-2xl font-semibold text-fg">{{ t('luong.danhSach.tieuDe') }}</h1>
        <p class="text-sm text-fg-muted">{{ t('luong.danhSach.moTa') }}</p>
      </div>
      <div class="ml-auto flex items-end gap-2">
        <WinComboBox v-model="nam" :options="namOptions" :label="t('luong.danhSach.nam')" class="w-32" />
        <WinButton
          v-if="coQuyen('CAU_HINH.SUA_LUONG') || coQuyen('BANG_LUONG.XEM')" :icon="Settings2"
          @click="router.push({ name: 'luong.cau-hinh' })"
        >
          {{ t('luong.cauHinh.tieuDe') }}
        </WinButton>
      </div>
    </header>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinDataTable
      :columns="COT" :rows="danhSach" :row-key="(r) => r.id" :loading="loading && !danhSach.length" :page-size="kichThuoc"
      :caption="t('luong.danhSach.tieuDe')" :empty-title="t('luong.danhSach.rong')" :empty-description="t('luong.danhSach.rongMoTa')"
      clickable @row-click="moKy"
    >
      <template #cell-thang="{ row }">
        <span class="font-semibold tabular-nums">{{ String(row.thang).padStart(2, '0') }}/{{ row.nam }}</span>
      </template>
      <template #cell-bangLuong="{ row }">
        <BadgeTrangThaiBangLuong :trang-thai="row.bangLuong?.trangThai ?? null" :can-tinh-lai="row.bangLuong?.canTinhLai" />
      </template>
    </WinDataTable>
  </div>
</template>
