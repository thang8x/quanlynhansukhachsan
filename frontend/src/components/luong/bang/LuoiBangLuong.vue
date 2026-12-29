<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { OctagonAlert, Search, TriangleAlert } from 'lucide-vue-next'
import { WinCheckbox, WinComboBox, WinCursorPager, WinDataTable, WinInfoBar, WinTextBox } from '@/components/ui'
import DrawerChiTietLuong from '@/components/luong/bang/DrawerChiTietLuong.vue'
import { KICH_THUOC_TRANG_BANG_LUONG, useDongBangLuong, type BoLocBangLuong } from '@/composables/useBangLuong'
import { useTuKhoaTre } from '@/composables/useTrangCursor'
import type { BangLuongFieldsFragment, DongBangLuongFieldsFragment } from '@/graphql/generated/graphql'
import type { LuaChon, TableColumn } from '@/types/ui'
import { dinhDangSo, dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Bảng lương" (module-6/05 §3.2): lọc bộ phận (trong bảng) / tìm NV / chỉ dòng cảnh báo, cursor 50 dòng,
 * cột tổng nhóm (KT-08) thu nhập & khấu trừ; bấm dòng ⇒ drawer chi tiết.
 */
type Dong = DongBangLuongFieldsFragment
const props = defineProps<{ kyLuongId: number; bang: BangLuongFieldsFragment }>()
const { t } = useI18n()

const boPhanId = ref<number | null>(null)
const chiCoCanhBao = ref(false)
const { tuKhoa, daAp } = useTuKhoaTre()
const boLoc = computed<BoLocBangLuong>(() => ({ boPhanId: boPhanId.value, timKiem: daAp.value, chiCoCanhBao: chiCoCanhBao.value }))
const ds = useDongBangLuong(() => props.kyLuongId, boLoc, true)

// Bộ phận lấy từ chính bảng lương (bộ phận snapshot) – không lẫn bộ phận không có dòng.
const boPhanOptions = computed<LuaChon<number>[]>(() =>
  props.bang.tongTheoBoPhan.map((b) => ({ value: b.boPhanId, label: b.tenBoPhan, moTa: `${b.soNhanVien}` })))

const tien = (v: unknown) => dinhDangTien(v as number)
const TN = computed(() => t('bangLuong.nhomCot.thuNhap'))
const KT = computed(() => t('bangLuong.nhomCot.khauTru'))
const COT = computed<TableColumn<Dong>[]>(() => [
  { key: 'maNhanVien', label: t('bangLuong.cot.maNhanVien'), width: '96px' },
  { key: 'hoTen', label: t('bangLuong.cot.hoTen') },
  { key: 'tenBoPhan', label: t('bangLuong.cot.boPhan'), width: '140px' },
  { key: 'congHuongLuong', label: t('bangLuong.cot.congHuongLuong'), align: 'right', width: '84px', format: (v) => dinhDangSo(v as number) },
  { key: 'tongLuongThoiGian', label: t('bangLuong.cot.luongThoiGian'), align: 'right', width: '120px', format: tien, group: TN.value },
  { key: 'tongOT', label: t('bangLuong.cot.ot'), align: 'right', width: '104px', format: tien, group: TN.value },
  { key: 'tongPhuCap', label: t('bangLuong.cot.phuCap'), align: 'right', width: '104px', format: tien, group: TN.value },
  { key: 'tongSVC', label: t('bangLuong.cot.svc'), align: 'right', width: '104px', format: tien, group: TN.value },
  { key: 'tongThuNhap', label: t('bangLuong.cot.tongThuNhap'), align: 'right', width: '124px', format: tien, group: TN.value },
  { key: 'khauTruBaoHiem', label: t('bangLuong.cot.baoHiem'), align: 'right', width: '104px', format: tien, group: KT.value },
  { key: 'thueTNCN', label: t('bangLuong.cot.thue'), align: 'right', width: '100px', format: tien, group: KT.value },
  { key: 'tongKhauTruKhac', label: t('bangLuong.cot.khauTruKhac'), align: 'right', width: '110px', format: tien, group: KT.value },
  { key: 'thucLinh', label: t('bangLuong.cot.thucLinh'), align: 'right', width: '128px' },
  { key: 'soCanhBao', label: t('bangLuong.cot.canhBao'), align: 'center', width: '84px' },
])

const moChiTiet = ref(false)
const dongChon = ref<number | null>(null)
function chon(d: Dong): void {
  dongChon.value = d.id
  moChiTiet.value = true
}
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinInfoBar v-if="ds.error.value" severity="error" :message="chuanHoaLoi(ds.error.value).message" />
    <WinDataTable
      :columns="COT" :rows="ds.danhSach.value" :row-key="(r) => r.id" :loading="ds.loading.value && !ds.danhSach.value.length"
      :page-size="KICH_THUOC_TRANG_BANG_LUONG" :caption="t('luong.ky.tab.bangLuong')" clickable
      :empty-title="t('bangLuong.rong')" :empty-description="t('bangLuong.rongMoTa')" @row-click="chon"
    >
      <template #toolbar>
        <WinComboBox v-model="boPhanId" :options="boPhanOptions" :placeholder="t('bangLuong.loc.tatCaBoPhan')" clearable class="w-52" />
        <WinTextBox v-model="tuKhoa" type="search" :icon="Search" :placeholder="t('bangLuong.loc.timKiem')" class="w-56" />
        <WinCheckbox v-model="chiCoCanhBao" :label="t('bangLuong.loc.chiCanhBao')" />
      </template>
      <template #cell-thucLinh="{ row }">
        <span class="font-semibold tabular-nums" :class="row.thucLinh < 0 ? 'text-danger-fg' : 'text-fg'">{{ dinhDangTien(row.thucLinh) }}</span>
      </template>
      <template #cell-soCanhBao="{ row }">
        <span
          v-if="row.soCanhBao > 0" class="inline-flex items-center gap-1 text-xs font-semibold tabular-nums"
          :class="row.coCanhBaoChan ? 'text-danger-fg' : 'text-warning-fg'"
          :title="t('bangLuong.soCanhBao', { n: row.soCanhBao })" :aria-label="t('bangLuong.soCanhBao', { n: row.soCanhBao })"
        >
          <component :is="row.coCanhBaoChan ? OctagonAlert : TriangleAlert" class="size-4" :stroke-width="1.75" aria-hidden="true" />
          {{ row.soCanhBao }}
        </span>
      </template>
    </WinDataTable>
    <WinCursorPager
      :trang="ds.trang.value" :kich-thuoc="KICH_THUOC_TRANG_BANG_LUONG" :so-dong="ds.danhSach.value.length" :tong-so="ds.tongSo.value"
      :co-trang-sau="ds.coTrangSau.value" :loading="ds.loading.value" :don-vi="t('bangLuong.donVi')"
      @trang-sau="ds.trangSau" @trang-truoc="ds.trangTruoc"
    />
  </div>
  <DrawerChiTietLuong v-model:open="moChiTiet" :dong-id="dongChon" />
</template>
