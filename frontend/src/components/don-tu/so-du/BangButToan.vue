<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinComboBox, WinCursorPager, WinDataTable, WinInfoBar } from '@/components/ui'
import { KICH_THUOC_TRANG_BUT_TOAN, useSoButToan } from '@/composables/useSoDuNghi'
import type { ButToanNghiFieldsFragment, LoaiQuyNghi } from '@/graphql/generated/graphql'
import type { LuaChon, TableColumn } from '@/types/ui'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import { DS_LOAI_QUY, laButToanGiam } from '@/utils/formSoDu'
import { chuanHoaLoi } from '@/utils/loi'

/** Sổ bút toán của một NV (module-4/05 §3.6): lọc quỹ / năm phép, mới nhất trước, số âm tô đỏ. */
const props = defineProps<{ nhanVienId: number; namHienTai: number }>()
const { t } = useI18n()
const so = useSoButToan(() => props.nhanVienId)

const luaChonQuy = computed<LuaChon<LoaiQuyNghi>[]>(() => DS_LOAI_QUY.map((q) => ({ value: q, label: t(`soDu.quy.${q}`) })))
const quyLoc = computed({ get: () => so.loaiQuy.value, set: (v) => (so.loaiQuy.value = v ?? null) })
const luaChonNam = computed<LuaChon<number>[]>(() =>
  [0, 1, 2, 3].map((d) => props.namHienTai + 1 - d).map((n) => ({ value: n, label: String(n) })))
const namLoc = computed({ get: () => so.namPhep.value, set: (v) => (so.namPhep.value = v ?? null) })

const cot = computed<TableColumn<ButToanNghiFieldsFragment>[]>(() => [
  { key: 'ngayHieuLuc', label: t('soDu.butToan.cot.ngay'), width: '120px', format: (v) => dinhDangNgay(v as string) },
  { key: 'loaiButToan', label: t('soDu.butToan.cot.loai'), width: '190px' },
  { key: 'loaiQuy', label: t('soDu.butToan.cot.quy'), width: '130px', format: (v) => t(`soDu.quy.${String(v)}`) },
  { key: 'namPhep', label: t('soDu.butToan.cot.namPhep'), width: '90px', align: 'right' },
  { key: 'soLuong', label: t('soDu.butToan.cot.soLuong'), width: '110px', align: 'right' },
  { key: 'ngayHetHan', label: t('soDu.butToan.cot.han'), width: '120px', format: (v) => (v ? dinhDangNgay(v as string) : '') },
  { key: 'nguon', label: t('soDu.butToan.cot.nguon'), width: '150px' },
  { key: 'ghiChu', label: t('soDu.butToan.cot.ghiChu') },
])
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinDataTable
      :columns="cot" :rows="so.danhSach.value" :row-key="(r) => r.id"
      :loading="so.loading.value && so.danhSach.value.length === 0"
      :caption="t('soDu.butToan.tieuDe')" :empty-title="t('soDu.butToan.rong')"
    >
      <template #toolbar>
        <h2 class="mr-auto text-base font-semibold text-fg">{{ t('soDu.butToan.tieuDe') }}</h2>
        <WinComboBox
          v-model="quyLoc" :options="luaChonQuy" :placeholder="t('soDu.butToan.tatCaQuy')"
          :aria-label="t('soDu.butToan.cot.quy')" clearable class="w-44"
        />
        <WinComboBox
          v-model="namLoc" :options="luaChonNam" :placeholder="t('soDu.butToan.cot.namPhep')"
          :aria-label="t('soDu.butToan.cot.namPhep')" clearable class="w-32"
        />
      </template>
      <template #cell-loaiButToan="{ row }">{{ t(`soDu.loaiButToan.${row.loaiButToan}`) }}</template>
      <template #cell-soLuong="{ row }">
        <span class="tabular-nums" :class="laButToanGiam(row.loaiButToan, row.soLuong) ? 'text-danger-fg' : 'text-fg'">
          {{ row.soLuong > 0 ? '+' : '' }}{{ dinhDangSo(row.soLuong) }}
        </span>
      </template>
      <template #cell-nguon="{ row }">
        <span class="text-xs text-fg-muted">
          <template v-if="row.donTuId">{{ t('soDu.butToan.don', { id: row.donTuId }) }}</template>
          <template v-else-if="row.butToanGocId">{{ t('soDu.butToan.goc', { id: row.butToanGocId }) }}</template>
          <template v-else>{{ row.nguoiTao ?? t('soDu.butToan.heThong') }}</template>
        </span>
      </template>
      <template #cell-ghiChu="{ row }">
        <span class="line-clamp-2 text-sm text-fg-muted">{{ row.ghiChu }}</span>
      </template>
    </WinDataTable>
    <WinInfoBar v-if="so.error.value" severity="error" :message="chuanHoaLoi(so.error.value).message" />
    <WinCursorPager
      :trang="so.trang.value" :kich-thuoc="KICH_THUOC_TRANG_BUT_TOAN" :so-dong="so.danhSach.value.length"
      :tong-so="so.tongSo.value" :co-trang-sau="so.coTrangSau.value" :loading="so.loading.value"
      :don-vi="t('soDu.butToan.donVi')" @trang-sau="so.trangSau" @trang-truoc="so.trangTruoc"
    />
  </div>
</template>
