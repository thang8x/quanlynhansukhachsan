<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { ChevronLeft, ChevronRight, FileUp, RefreshCw, Search } from 'lucide-vue-next'
import { WinBadge, WinButton, WinComboBox, WinDataTable, WinDatePicker, WinInfoBar, WinTextBox } from '@/components/ui'
import DrawerNgayCong from '@/components/cham-cong/DrawerNgayCong.vue'
import HopThoaiTinhLai from '@/components/cham-cong/HopThoaiTinhLai.vue'
import { useBoPhanCaLich } from '@/composables/useCaLich'
import { useBangChamCongNgay } from '@/composables/useChamCong'
import { useGiaTriTre } from '@/composables/useGiaTriTre'
import { useQuyen } from '@/composables/useQuyen'
import type { NgayCongFieldsFragment, TrangThaiNgayCong } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { BIEN_THE_TRANG_THAI, THU_TU_TRANG_THAI, gioTheoNgayCong, ngayKe, phutSangGio } from '@/utils/chamCong'
import { dinhDangSo, sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Bảng chấm công ngày (F5C.1 – module-5/05 §3.7): một ngày × bộ phận, lọc trạng thái bằng chip (kèm số lượng),
 * bấm dòng mở drawer chi tiết (log, nhập tay, giải trình). Ngày giữ trong `?ngay=`.
 */
type Dong = NgayCongFieldsFragment
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const { coQuyen } = useQuyen()
const homNay = sangLocalDate(new Date())
const ngay = computed({
  get: () => (typeof route.query.ngay === 'string' && /^\d{4}-\d{2}-\d{2}$/.test(route.query.ngay) ? route.query.ngay : homNay),
  set: (v: string) => { void router.replace({ query: { ...route.query, ngay: v || homNay } }) },
})

const { luaChon: dsBoPhan, macDinh } = useBoPhanCaLich('CHAM_CONG.XEM')
const boPhanId = ref<number | null>(null)
watch(macDinh, (v) => { if (boPhanId.value === null) boPhanId.value = v }, { immediate: true })
const timKiem = ref('')
const timKiemTre = useGiaTriTre(timKiem)
const trangThai = ref<TrangThaiNgayCong[]>([])

const { bang, loading, error } = useBangChamCongNgay(() => ({
  ngay: ngay.value, boPhanId: boPhanId.value, trangThai: trangThai.value, timKiem: timKiemTre.value,
}))
const dong = computed(() => bang.value?.dong ?? [])
const soTheoTrangThai = computed(() => new Map((bang.value?.tongTheoTrangThai ?? []).map((x) => [x.trangThai, x.soLuong])))
const tongSo = computed(() => [...soTheoTrangThai.value.values()].reduce((a, b) => a + b, 0))
const hauTo = computed(() => t('chamCong.homSau'))

function chonTrangThai(tt: TrangThaiNgayCong | null): void {
  trangThai.value = tt === null ? [] : trangThai.value.includes(tt) ? trangThai.value.filter((x) => x !== tt) : [...trangThai.value, tt]
}

const cot = computed<TableColumn<Dong>[]>(() => [
  { key: 'hoTen', label: t('chamCong.cot.nhanVien') },
  { key: 'maCa', label: t('chamCong.cot.ca'), width: '150px' },
  { key: 'gioVaoThucTe', label: t('chamCong.cot.vao'), width: '90px', format: (v, r) => gioTheoNgayCong(v as string | null, r.ngay, hauTo.value) },
  { key: 'gioRaThucTe', label: t('chamCong.cot.ra'), width: '90px', format: (v, r) => gioTheoNgayCong(v as string | null, r.ngay, hauTo.value) },
  { key: 'phutDiMuon', label: t('chamCong.cot.muon'), align: 'right', width: '70px', format: (v) => phutSangGio(v as number) },
  { key: 'phutVeSom', label: t('chamCong.cot.som'), align: 'right', width: '70px', format: (v) => phutSangGio(v as number) },
  { key: 'gioLamThucTe', label: t('chamCong.cot.gio'), align: 'right', width: '80px', format: (v) => dinhDangSo(v as number) },
  { key: 'soCong', label: t('chamCong.cot.cong'), align: 'right', width: '70px', format: (v) => dinhDangSo(v as number) },
  { key: 'trangThai', label: t('chamCong.cot.trangThai'), width: '170px' },
])

const chon = ref<number>(0)
const moDrawer = computed({ get: () => chon.value > 0, set: (v: boolean) => { if (!v) chon.value = 0 } })
const moTinhLai = ref(false)
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex flex-wrap items-end gap-3">
      <div class="mr-auto flex max-w-3xl flex-col gap-1">
        <h1 class="text-2xl font-semibold text-fg">{{ t('chamCong.tieuDe') }}</h1>
        <p class="text-sm text-fg-muted">{{ t('chamCong.moTa') }}</p>
      </div>
      <WinButton v-if="coQuyen('CHAM_CONG.SUA')" :icon="RefreshCw" @click="moTinhLai = true">{{ t('chamCong.nut.tinhLai') }}</WinButton>
      <WinButton v-if="coQuyen('CHAM_CONG.IMPORT')" variant="accent" :icon="FileUp" @click="router.push({ name: 'cham-cong.import' })">
        {{ t('chamCong.nut.import') }}
      </WinButton>
    </header>

    <div class="flex flex-wrap items-end gap-2">
      <div class="flex items-center gap-1">
        <WinButton variant="subtle" icon-only :icon="ChevronLeft" :aria-label="t('chamCong.boLoc.ngayTruoc')" @click="ngay = ngayKe(ngay, -1)" />
        <WinDatePicker v-model="ngay" :max="homNay" class="w-40" />
        <WinButton
          variant="subtle" icon-only :icon="ChevronRight" :aria-label="t('chamCong.boLoc.ngaySau')" :disabled="ngay >= homNay"
          @click="ngay = ngayKe(ngay, 1)"
        />
      </div>
      <WinComboBox
        v-model="boPhanId" :options="dsBoPhan" :placeholder="t('chamCong.boLoc.tatCaBoPhan')" :aria-label="t('chamCong.boLoc.boPhan')"
        :clearable="macDinh === null" class="w-56"
      />
      <WinTextBox v-model="timKiem" :placeholder="t('chamCong.boLoc.timKiem')" :aria-label="t('chamCong.boLoc.timKiem')" :icon="Search" class="w-64" />
    </div>

    <div class="flex flex-wrap gap-2" role="group" :aria-label="t('chamCong.cot.trangThai')">
      <button
        type="button" class="chip" :class="{ 'chip--chon': !trangThai.length }" :aria-pressed="!trangThai.length" @click="chonTrangThai(null)"
      >
        {{ t('chamCong.boLoc.tatCa') }} <span class="tabular-nums text-fg-muted">{{ tongSo }}</span>
      </button>
      <button
        v-for="tt in THU_TU_TRANG_THAI" :key="tt" type="button" class="chip" :class="{ 'chip--chon': trangThai.includes(tt) }"
        :aria-pressed="trangThai.includes(tt)" @click="chonTrangThai(tt)"
      >
        <WinBadge :variant="BIEN_THE_TRANG_THAI[tt]" dot size="sm">{{ t(`chamCong.trangThai.${tt}`) }}</WinBadge>
        <span class="tabular-nums text-fg-muted">{{ soTheoTrangThai.get(tt) ?? 0 }}</span>
      </button>
    </div>

    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinInfoBar v-if="bang && bang.soDangTrongCa > 0" severity="info" :message="t('chamCong.dangTrongCa', { n: bang.soDangTrongCa })" />
    <WinInfoBar v-if="bang && bang.coMatNgayNghi.length" severity="warning" :title="t('chamCong.coMatNgayNghi')">
      <ul class="mt-1 flex flex-col gap-0.5 text-sm">
        <li v-for="x in bang.coMatNgayNghi" :key="x.nhanVienId" class="tabular-nums">
          {{ x.maNhanVien }} · {{ x.hoTen }} · {{ gioTheoNgayCong(x.vaoDauTien, ngay, hauTo) }} – {{ gioTheoNgayCong(x.raCuoiCung, ngay, hauTo) }}
        </li>
      </ul>
    </WinInfoBar>

    <WinDataTable
      :columns="cot" :rows="dong" :row-key="(r) => r.id" :loading="loading && !dong.length" clickable
      :caption="t('chamCong.tieuDe')" :empty-title="t('chamCong.rong')" @row-click="chon = $event.id"
    >
      <template #cell-hoTen="{ row }">
        <div class="flex flex-col">
          <span class="font-medium text-fg">{{ row.hoTen }}</span>
          <span class="text-xs text-fg-muted">{{ row.maNhanVien }}</span>
        </div>
      </template>
      <template #cell-maCa="{ row }">
        <div class="flex flex-col">
          <span class="font-medium text-fg">{{ row.maCa }}</span>
          <span class="text-xs tabular-nums text-fg-muted">{{ row.gioCa }}</span>
        </div>
      </template>
      <template #cell-trangThai="{ row }">
        <div class="flex flex-wrap items-center gap-1">
          <WinBadge :variant="BIEN_THE_TRANG_THAI[row.trangThai]" dot>{{ t(`chamCong.trangThai.${row.trangThai}`) }}</WinBadge>
          <WinBadge v-if="row.laNhapTay" variant="brass" size="sm">{{ t('chamCong.nguon.NHAP_TAY') }}</WinBadge>
        </div>
      </template>
    </WinDataTable>

    <DrawerNgayCong v-if="chon > 0" :id="chon" v-model:open="moDrawer" />
    <HopThoaiTinhLai v-model:open="moTinhLai" :bo-phan-id="boPhanId" :ngay="ngay" />
  </div>
</template>

<style scoped>
.chip {
  display: inline-flex;
  align-items: center;
  gap: 0.5rem;
  min-height: 32px;
  padding: 0 0.75rem;
  border: 1px solid var(--win-stroke);
  border-radius: 6px;
  background: var(--win-card);
  font-size: 0.8125rem;
  transition: background-color 150ms;
}
.chip:hover { background: var(--win-subtle); }
.chip:focus-visible { outline: 2px solid var(--win-accent); outline-offset: 1px; }
.chip--chon { border-color: var(--win-accent); background: var(--win-accent-soft); }
</style>
