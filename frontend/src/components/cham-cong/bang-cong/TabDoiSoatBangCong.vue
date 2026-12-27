<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { FileSpreadsheet } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCheckbox, WinCursorPager, WinDataTable, WinInfoBar } from '@/components/ui'
import type { DoiSoatBangCongQuery } from '@/graphql/generated/graphql'
import { KICH_THUOC_TRANG_BANG_CONG, useDoiSoatBangCong, useXuatBangCong } from '@/composables/useBangCong'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { khoaMa } from '@/utils/bangCong'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import type { Ky } from '@/utils/kyDonTu'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Đối soát" (module-5/05 §3.10, 02 §7.5): bộ đếm ĐS-01..08 (01–03 chặn chốt), bảng dòng lệch, xuất Excel (HR toàn KS).
 */
type Dong = NonNullable<NonNullable<DoiSoatBangCongQuery['doiSoatBangCong']['dong']>['nodes']>[number]
const props = defineProps<{ ky: Ky; boPhanId: number | null; bat: boolean; choXuat: boolean }>()
const { t, te } = useI18n()
const thongBao = useThongBaoStore()
const chiChan = ref(false)
const ds = useDoiSoatBangCong(() => props.ky, () => props.boPhanId, chiChan, () => props.bat)
const xuat = useXuatBangCong()
const MA_CHAN = new Set(['DS-01', 'DS-02', 'DS-03'])

const so = (v: number | null | undefined) => (v == null ? '—' : dinhDangSo(v))
const cot = computed<TableColumn<Dong>[]>(() => [
  { key: 'ma', label: t('bangCong.doiSoat.cot.ma'), width: '96px' },
  { key: 'nhanVien', label: t('bangCong.doiSoat.cot.nhanVien') },
  { key: 'ngay', label: t('bangCong.doiSoat.cot.ngay'), width: '120px', format: (v) => (v ? dinhDangNgay(v as string) : '—') },
  { key: 'giaTriBangCong', label: t('bangCong.doiSoat.cot.bangCong'), align: 'right', width: '110px', format: (v) => so(v as number | null) },
  { key: 'giaTriNguon', label: t('bangCong.doiSoat.cot.nguon'), align: 'right', width: '110px', format: (v) => so(v as number | null) },
  { key: 'chiTiet', label: t('bangCong.doiSoat.cot.chiTiet') },
])

/** Mô tả dòng: mã con (ĐS-07) ⇒ nhãn cảnh báo; mã W ⇒ nội dung thông báo; dòng chặn ⇒ đã thể hiện qua giá trị. */
function moTaDong(r: Dong): string {
  if (r.chiTiet) return te(`bangCong.canhBaoDong.${r.chiTiet}`) ? t(`bangCong.canhBaoDong.${r.chiTiet}`) : r.chiTiet
  return r.maThongBao.startsWith('W') ? t(`thongBao.${r.maThongBao}`) : '—'
}

async function xuatExcel(): Promise<void> {
  try {
    await xuat.xuat('doi-soat', props.ky, props.boPhanId)
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <ul class="grid gap-2 sm:grid-cols-2 xl:grid-cols-4" :aria-label="t('bangCong.tab.doiSoat')">
      <li v-for="m in ds.tongTheoMa.value" :key="m.ma" class="win-layer flex items-center gap-3 px-3 py-2">
        <span class="flex-1 text-sm text-fg">{{ t(`bangCong.doiSoat.ma.${khoaMa(m.ma)}`) }}</span>
        <WinBadge v-if="MA_CHAN.has(m.ma) && m.soLuong > 0" variant="danger" size="sm">{{ t('bangCong.dieuKien.chan') }}</WinBadge>
        <span class="text-lg font-semibold tabular-nums" :class="m.soLuong === 0 ? 'text-fg-subtle' : MA_CHAN.has(m.ma) ? 'text-danger-fg' : 'text-warning-fg'">
          {{ m.soLuong }}
        </span>
      </li>
    </ul>

    <WinInfoBar v-if="ds.error.value" severity="error" :message="chuanHoaLoi(ds.error.value).message" />
    <WinDataTable
      :columns="cot" :rows="ds.danhSach.value" :row-key="(r) => `${r.ma}:${r.nhanVienId}:${r.ngay}:${r.chiTiet}`"
      :loading="ds.loading.value && !ds.danhSach.value.length" :caption="t('bangCong.tab.doiSoat')" :empty-title="t('bangCong.doiSoat.rong')"
    >
      <template #toolbar>
        <WinCheckbox v-model="chiChan" :label="t('bangCong.doiSoat.chiChan')" />
        <WinButton v-if="props.choXuat" class="ml-auto" :icon="FileSpreadsheet" :loading="xuat.dangXuat.value" @click="xuatExcel">
          {{ t('bangCong.nut.xuatExcel') }}
        </WinButton>
      </template>
      <template #cell-ma="{ row }">
        <WinBadge :variant="row.chan ? 'danger' : 'warning'" size="sm">{{ row.ma }}</WinBadge>
      </template>
      <template #cell-nhanVien="{ row }">
        <span v-if="row.nhanVien" class="flex flex-col">
          <span class="font-medium text-fg">{{ row.nhanVien.hoTen }}</span>
          <span class="text-xs text-fg-muted">{{ row.nhanVien.maNhanVien }}</span>
        </span>
        <span v-else class="text-fg-subtle">—</span>
      </template>
      <template #cell-chiTiet="{ row }">
        <span class="text-fg-muted">{{ moTaDong(row) }}</span>
      </template>
    </WinDataTable>
    <WinCursorPager
      :trang="ds.trang.value" :kich-thuoc="KICH_THUOC_TRANG_BANG_CONG" :so-dong="ds.danhSach.value.length" :tong-so="ds.tongSo.value"
      :co-trang-sau="ds.coTrangSau.value" :loading="ds.loading.value" :don-vi="t('bangCong.doiSoat.donVi')"
      @trang-sau="ds.trangSau" @trang-truoc="ds.trangTruoc"
    />
  </div>
</template>
