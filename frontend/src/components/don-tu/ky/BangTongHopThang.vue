<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinDataTable } from '@/components/ui'
import { useLoaiNghi } from '@/composables/useCauHinhNghiPhep'
import type { DongTongHopThangFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangSo } from '@/utils/dinhDang'
import { cotNghi, cotOT, gioOT, soNgayNghi, tongGioQuyDoi, type Ky } from '@/utils/kyDonTu'

/**
 * Bảng tổng hợp nghỉ & OT tháng (module-4/05 §3.8): cột động theo loại nghỉ / (loại ngày × đêm) có phát sinh,
 * tiếp theo là các cột sổ số dư (bù quy đổi, chênh, hết hạn, thanh toán nghỉ việc, tồn quy đổi).
 */
type Dong = DongTongHopThangFieldsFragment
const props = defineProps<{ ky: Ky; danhSach: readonly Dong[]; loading: boolean }>()
const { t } = useI18n()
const { danhSach: dsLoai } = useLoaiNghi()
const tenLoai = computed(() => new Map(dsLoai.value.map((l) => [l.ma, l.ten])))

const so = (v: number) => (v === 0 ? '–' : dinhDangSo(v))
const cotSo = (key: string, label: string, giaTri: (r: Dong) => number): TableColumn<Dong> =>
  ({ key, label, align: 'right', width: '104px', format: (_v: unknown, r: Dong) => so(giaTri(r)) })

const cot = computed<TableColumn<Dong>[]>(() => [
  { key: 'nhanVien', label: t('kyDonTu.bang.nhanVien') },
  ...cotNghi(props.danhSach).map((ma) => cotSo(`nghi:${ma}`, tenLoai.value.get(ma) ?? ma, (r) => soNgayNghi(r, ma))),
  ...cotOT(props.danhSach).map((c) => {
    const loai = t(`tangCa.loaiNgay.${c.loaiNgay}`)
    return cotSo(`ot:${c.khoa}`, c.laDem ? t('kyDonTu.bang.otDem', { loai }) : t('kyDonTu.bang.ot', { loai }), (r) => gioOT(r, c))
  }),
  cotSo('quyDoi', t('kyDonTu.bang.quyDoi'), tongGioQuyDoi),
  cotSo('buQuyDoi', t('kyDonTu.bang.buQuyDoi'), (r) => r.gioNghiBuQuyDoi),
  cotSo('chenh', t('kyDonTu.bang.chenh'), (r) => r.gioPhanChenh),
  cotSo('hetHan', t('kyDonTu.bang.hetHan'), (r) => r.gioHetHanChuyenTien),
  cotSo('phepThanhToan', t('kyDonTu.bang.phepThanhToan'), (r) => r.ngayPhepThanhToan),
  cotSo('buThanhToan', t('kyDonTu.bang.buThanhToan'), (r) => r.gioBuThanhToan),
  cotSo('tonQuyDoi', t('kyDonTu.bang.tonQuyDoi'), (r) => r.ngayPhepTonQuyDoi),
  { key: 'thieuGiayTo', label: t('kyDonTu.bang.thieuGiayTo'), align: 'right', width: '96px' },
])
</script>

<template>
  <WinDataTable
    :columns="cot" :rows="[...props.danhSach]" :row-key="(r) => r.nhanVien.id" :loading="props.loading && props.danhSach.length === 0"
    :caption="t('kyDonTu.bang.tieuDe', props.ky)" :empty-title="t('kyDonTu.bang.rong')"
  >
    <template #toolbar>
      <slot name="toolbar" />
    </template>
    <template #cell-nhanVien="{ row }">
      <span class="flex flex-col">
        <span class="whitespace-nowrap">{{ row.nhanVien.hoTen }} <span class="font-mono text-xs text-fg-muted">({{ row.nhanVien.maNhanVien }})</span></span>
        <span class="text-xs text-fg-muted">{{ row.nhanVien.tenBoPhan }}</span>
      </span>
    </template>
    <template #cell-thieuGiayTo="{ row }">
      <span class="tabular-nums" :class="row.thieuGiayTo > 0 ? 'font-semibold text-warning-fg' : 'text-fg-subtle'">
        {{ row.thieuGiayTo > 0 ? row.thieuGiayTo : '–' }}
      </span>
    </template>
  </WinDataTable>
</template>
