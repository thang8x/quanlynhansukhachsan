<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinComboBox, WinDataTable, WinInfoBar } from '@/components/ui'
import { useTongHopGioOT } from '@/composables/usePhieuOT'
import { useCayBoPhan } from '@/composables/useToChuc'
import type { TongHopGioOtQuery } from '@/graphql/generated/graphql'
import type { LuaChon, TableColumn } from '@/types/ui'
import { dinhDangSo, sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'
import { bienTheTran, phanTramThanh } from '@/utils/phieuOT'

/**
 * Báo cáo giờ OT (F4D.2 – module-4/05 §2 `don-tu.bao-cao-ot`): NV × giờ theo loại ngày, giờ đêm, quy đổi, % trần
 * (trần tháng khi chọn tháng, trần năm khi "Cả năm"). Chỉ tính phiếu đã duyệt; phạm vi `DON.XEM` do backend lọc.
 */
type Dong = TongHopGioOtQuery['tongHopGioOT'][number]
const { t } = useI18n()
const homNay = sangLocalDate(new Date())
const namHienTai = Number(homNay.slice(0, 4))
const nam = ref(namHienTai)
const thang = ref<number | null>(Number(homNay.slice(5, 7)))
const boPhanId = ref<number | null>(null)
const { danhSach, loading, error } = useTongHopGioOT(nam, thang, boPhanId)
const { danhSach: dsBoPhan } = useCayBoPhan()
const luaChonBoPhan = computed<LuaChon<number>[]>(() => dsBoPhan.value.map((b) => ({ value: b.id, label: b.ten, moTa: b.ma })))
const luaChonNam = computed<LuaChon<number>[]>(() => [namHienTai, namHienTai - 1, namHienTai - 2].map((n) => ({ value: n, label: String(n) })))
const luaChonThang = computed<LuaChon<number>[]>(() =>
  Array.from({ length: 12 }, (_, i) => ({ value: i + 1, label: t('tangCa.baoCao.thangGiaTri', { n: i + 1 }) })))
const namChon = computed({ get: () => nam.value, set: (v: number | null) => (nam.value = v ?? namHienTai) })
const so = (k: keyof Dong) => ({ align: 'right' as const, width: '96px', format: (_v: unknown, r: Dong) => dinhDangSo(r[k] as number) })

const cot = computed<TableColumn<Dong>[]>(() => [
  { key: 'nhanVien', label: t('tangCa.baoCao.cot.nhanVien') },
  { key: 'gioNgayThuong', label: t('tangCa.baoCao.cot.ngayThuong'), ...so('gioNgayThuong') },
  { key: 'gioNghiTuan', label: t('tangCa.baoCao.cot.nghiTuan'), ...so('gioNghiTuan') },
  { key: 'gioLe', label: t('tangCa.baoCao.cot.le'), ...so('gioLe') },
  { key: 'gioDem', label: t('tangCa.baoCao.cot.dem'), ...so('gioDem') },
  { key: 'tongGio', label: t('tangCa.baoCao.cot.tong'), ...so('tongGio') },
  { key: 'gioQuyDoi', label: t('tangCa.baoCao.cot.quyDoi'), ...so('gioQuyDoi') },
  { key: 'tyLeTran', label: t('tangCa.baoCao.cot.tran'), width: '160px' },
  { key: 'soPhieu', label: t('tangCa.baoCao.cot.soPhieu'), width: '80px', align: 'right' },
])
const LOP: Record<string, string> = { neutral: 'bg-fg-muted/60', warning: 'bg-brass', danger: 'bg-danger-fg' }
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('tangCa.baoCao.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('tangCa.baoCao.moTa') }}</p>
    </header>

    <WinDataTable
      :columns="cot" :rows="danhSach" :row-key="(r) => r.nhanVien.id" :loading="loading && danhSach.length === 0"
      :caption="t('tangCa.baoCao.tieuDe')" :empty-title="t('tangCa.baoCao.rong')"
    >
      <template #toolbar>
        <WinComboBox v-model="namChon" :options="luaChonNam" :aria-label="t('tangCa.baoCao.nam')" class="w-28" />
        <WinComboBox
          v-model="thang" :options="luaChonThang" :placeholder="t('tangCa.baoCao.caNam')" :aria-label="t('tangCa.baoCao.thang')"
          clearable class="w-36"
        />
        <WinComboBox
          v-model="boPhanId" :options="luaChonBoPhan" :placeholder="t('donTu.danhSach.locBoPhan')"
          :aria-label="t('donTu.danhSach.locBoPhan')" clearable class="w-48"
        />
      </template>
      <template #cell-nhanVien="{ row }">
        <span class="flex flex-col">
          <span>{{ row.nhanVien.hoTen }} <span class="font-mono text-xs text-fg-muted">({{ row.nhanVien.maNhanVien }})</span></span>
          <span class="text-xs text-fg-muted">{{ row.nhanVien.tenBoPhan }}</span>
        </span>
      </template>
      <template #cell-tyLeTran="{ row }">
        <span class="flex items-center gap-2">
          <span class="h-1.5 flex-1 overflow-hidden rounded-full bg-subtle-hover" aria-hidden="true">
            <span class="block h-full rounded-full" :class="LOP[bienTheTran(row.tongGio, row.tran)]" :style="{ width: `${phanTramThanh(row.tongGio, row.tran)}%` }" />
          </span>
          <span class="w-12 text-right text-xs tabular-nums">{{ dinhDangSo(Math.round(row.tyLeTran * 1000) / 10) }}%</span>
        </span>
      </template>
      <template #cell-soPhieu="{ row }"><span class="tabular-nums">{{ row.soPhieu }}</span></template>
    </WinDataTable>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
  </div>
</template>
