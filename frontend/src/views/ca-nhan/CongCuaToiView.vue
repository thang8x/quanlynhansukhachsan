<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { ChevronLeft, ChevronRight, FilePen, FilePlus } from 'lucide-vue-next'
import { WinBadge, WinButton, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import DrawerNgayCong from '@/components/cham-cong/DrawerNgayCong.vue'
import { useCongCuaToi } from '@/composables/useChamCong'
import { useQuyen } from '@/composables/useQuyen'
import type { NgayCongFieldsFragment } from '@/graphql/generated/graphql'
import { BIEN_THE_TRANG_THAI, gioTheoNgayCong, tachThang } from '@/utils/chamCong'
import { dinhDangSo, sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'
import { thangKe, thuTrongTuan } from '@/utils/luoiLich'

/**
 * Công của tôi (F5C.2 – module-5/05 §3.9): tổng tháng + danh sách ngày công. Ngày còn hạn có nút *Giải trình*
 * (mở drawer); ngày thiếu chấm / vắng có lối tắt *Bổ sung đơn nghỉ* (M4). Tháng giữ trong `?thang=`.
 */
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const { coQuyen } = useQuyen()
const homNay = sangLocalDate(new Date())
const thang = computed({
  get: () => (typeof route.query.thang === 'string' && /^\d{4}-\d{2}$/.test(route.query.thang) ? route.query.thang : homNay.slice(0, 7)),
  set: (v: string) => { void router.replace({ query: { thang: v } }) },
})
const ky = computed(() => tachThang(thang.value))
const { cong, loading, error } = useCongCuaToi(() => ky.value.nam, () => ky.value.thang)
const ngay = computed(() => [...(cong.value?.ngay ?? [])].sort((a, b) => b.ngay.localeCompare(a.ngay)))
const nhanThang = computed(() => `${thang.value.slice(5)}/${thang.value.slice(0, 4)}`)
const hauTo = computed(() => t('chamCong.homSau'))

const the = computed(() => {
  const x = cong.value?.tong
  if (!x) return []
  return [
    { nhan: t('chamCong.cuaToi.tong.soCong'), giaTri: dinhDangSo(x.soCong) },
    { nhan: t('chamCong.cuaToi.tong.soCongNghi'), giaTri: dinhDangSo(x.soCongNghi) },
    { nhan: t('chamCong.cuaToi.tong.muonSom'), giaTri: t('chamCong.cuaToi.tong.phut', { muon: x.tongPhutDiMuon, som: x.tongPhutVeSom }) },
    { nhan: t('chamCong.cuaToi.tong.thieuCham'), giaTri: t('chamCong.cuaToi.tong.ngay', { n: x.soNgayThieuCham }), canhBao: x.soNgayThieuCham > 0 },
    { nhan: t('chamCong.cuaToi.tong.vang'), giaTri: t('chamCong.cuaToi.tong.ngay', { n: x.soNgayVang }), canhBao: x.soNgayVang > 0 },
    { nhan: t('chamCong.cuaToi.tong.otCongNhan'), giaTri: t('chamCong.cuaToi.tong.gio', { n: dinhDangSo(x.gioOTCongNhan) }) },
  ]
})

const canBoSung = (n: NgayCongFieldsFragment) => (n.trangThai === 'THIEU_CHAM' || n.trangThai === 'VANG_KHONG_PHEP') && coQuyen('DON.TAO')
function boSungDon(n: NgayCongFieldsFragment): void {
  void router.push({ name: 'ca-nhan.don.nghi-phep.tao', query: { tu: n.ngay } })
}
const chon = ref(0)
const moDrawer = computed({ get: () => chon.value > 0, set: (v: boolean) => { if (!v) chon.value = 0 } })
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex flex-wrap items-end gap-3">
      <div class="mr-auto flex max-w-3xl flex-col gap-1">
        <h1 class="text-2xl font-semibold text-fg">{{ t('chamCong.cuaToi.tieuDe') }}</h1>
        <p class="text-sm text-fg-muted">{{ t('chamCong.cuaToi.moTa') }}</p>
      </div>
      <div class="flex items-center gap-1">
        <WinButton variant="subtle" icon-only :icon="ChevronLeft" :aria-label="t('lich.boLoc.thangTruoc')" @click="thang = thangKe(thang, -1)" />
        <span class="w-20 text-center font-semibold tabular-nums">{{ nhanThang }}</span>
        <WinButton
          variant="subtle" icon-only :icon="ChevronRight" :aria-label="t('lich.boLoc.thangSau')" :disabled="thang >= homNay.slice(0, 7)"
          @click="thang = thangKe(thang, 1)"
        />
      </div>
    </header>

    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-if="loading && !cong" :lines="6" />
    <template v-else-if="cong">
      <dl class="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-6">
        <div v-for="x in the" :key="x.nhan" class="flex flex-col gap-1 rounded-lg border border-stroke bg-card px-4 py-3">
          <dt class="text-xs text-fg-muted">{{ x.nhan }}</dt>
          <dd class="text-xl font-semibold tabular-nums" :class="x.canhBao ? 'text-danger-fg' : 'text-fg'">{{ x.giaTri }}</dd>
        </div>
      </dl>

      <WinEmptyState v-if="!ngay.length" :title="t('chamCong.cuaToi.rong')" compact />
      <ul v-else class="flex flex-col divide-y divide-stroke overflow-hidden rounded-lg border border-stroke bg-card">
        <li v-for="n in ngay" :key="n.id" class="flex flex-wrap items-center gap-x-4 gap-y-2 px-4 py-2.5 transition-colors duration-150 hover:bg-subtle">
          <button
            type="button" class="flex min-w-0 flex-1 flex-wrap items-center gap-x-4 gap-y-1 text-left focus-visible:outline-2 focus-visible:outline-accent"
            @click="chon = n.id"
          >
            <span class="w-24 text-sm tabular-nums text-fg-muted">{{ t(`lich.thu.d${thuTrongTuan(n.ngay)}`) }} {{ n.ngay.slice(8) }}/{{ n.ngay.slice(5, 7) }}</span>
            <span class="w-28 text-sm"><span class="font-medium text-fg">{{ n.maCa }}</span> <span class="tabular-nums text-fg-muted">{{ n.gioCa }}</span></span>
            <span class="w-32 text-sm font-medium tabular-nums text-fg">
              {{ gioTheoNgayCong(n.gioVaoThucTe, n.ngay, hauTo) }} – {{ gioTheoNgayCong(n.gioRaThucTe, n.ngay, hauTo) }}
            </span>
            <WinBadge :variant="BIEN_THE_TRANG_THAI[n.trangThai]" dot>{{ t(`chamCong.trangThai.${n.trangThai}`) }}</WinBadge>
            <WinBadge v-if="n.giaiTrinh?.trangThai === 'CHO_DUYET'" variant="warning" size="sm">{{ t('chamCong.giaiTrinh.choDuyet') }}</WinBadge>
            <span class="ml-auto text-sm tabular-nums text-fg-muted">{{ dinhDangSo(n.soCong + n.soCongNghi) }}</span>
          </button>
          <div class="flex gap-2">
            <WinButton v-if="canBoSung(n)" size="sm" variant="subtle" :icon="FilePlus" @click="boSungDon(n)">{{ t('chamCong.cuaToi.boSungDon') }}</WinButton>
            <WinButton v-if="n.thaoTac.giaiTrinh" size="sm" :icon="FilePen" @click="chon = n.id">{{ t('chamCong.cuaToi.giaiTrinh') }}</WinButton>
          </div>
        </li>
      </ul>
    </template>

    <DrawerNgayCong v-if="chon > 0" :id="chon" v-model:open="moDrawer" />
  </div>
</template>
