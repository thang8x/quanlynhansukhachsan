<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { ChevronLeft, ChevronRight } from 'lucide-vue-next'
import { WinButton, WinInfoBar, WinSkeleton } from '@/components/ui'
import ChipCa from '@/components/ca-lich/ChipCa.vue'
import TheDoiCaChoDongY from '@/components/ca-lich/doi-ca/TheDoiCaChoDongY.vue'
import { useLaKhoiHanhChinh, useLichCuaToi } from '@/composables/useLichLamViec'
import type { OLichFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgay, sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'
import { khoangThang, thangKe, thuTrongTuan, tuanCuaThang } from '@/utils/luoiLich'

/**
 * Lịch của tôi (F5B.2 – module-5/05 §3.6): lịch tháng ca đã công bố, ngày lễ, đơn nghỉ, nhãn "Đã đổi". Bấm ngày có ca
 * (từ hôm nay) ⇒ trang đề nghị đổi / nhường ca. Điện thoại: danh sách ngày thay cho lưới.
 */
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const homNay = sangLocalDate(new Date())
const thang = computed({
  get: () => (typeof route.query.thang === 'string' && /^\d{4}-\d{2}$/.test(route.query.thang) ? route.query.thang : homNay.slice(0, 7)),
  set: (v: string) => { void router.replace({ query: { thang: v } }) },
})
const khoang = computed(() => khoangThang(thang.value))
const { danhSach, loading, error } = useLichCuaToi(() => khoang.value.tu, () => khoang.value.den)
const theoNgay = computed(() => new Map(danhSach.value.map((o) => [o.ngay, o])))
const tuan = computed(() => tuanCuaThang(thang.value))
const coCa = computed(() => danhSach.value.filter((o) => o.id !== null))

const laBo = useLaKhoiHanhChinh()
const doiDuoc = (o: OLichFieldsFragment | undefined) => !laBo.value && !!o?.id && o.trangThai === 'DA_CONG_BO' && o.ngay >= homNay && !o.laNgayLe
function moDoi(o: OLichFieldsFragment | undefined): void {
  if (o && doiDuoc(o)) void router.push({ name: 'ca-nhan.lich.doi-ca', query: { lich: o.id, ngay: o.ngay } })
}
const nhanThang = computed(() => `${thang.value.slice(5)}/${thang.value.slice(0, 4)}`)
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex flex-wrap items-end gap-3">
      <div class="mr-auto flex max-w-3xl flex-col gap-1">
        <h1 class="text-2xl font-semibold text-fg">{{ t('lich.cuaToi.tieuDe') }}</h1>
        <p class="text-sm text-fg-muted">{{ t('lich.cuaToi.moTa') }}</p>
      </div>
      <div class="flex items-center gap-1">
        <WinButton variant="subtle" icon-only :icon="ChevronLeft" :aria-label="t('lich.boLoc.thangTruoc')" @click="thang = thangKe(thang, -1)" />
        <span class="w-20 text-center font-semibold tabular-nums">{{ nhanThang }}</span>
        <WinButton variant="subtle" icon-only :icon="ChevronRight" :aria-label="t('lich.boLoc.thangSau')" @click="thang = thangKe(thang, 1)" />
      </div>
    </header>

    <TheDoiCaChoDongY />
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-if="loading && !danhSach.length" :lines="6" />

    <div v-else class="hidden overflow-hidden rounded-lg border border-stroke bg-card sm:block">
      <div class="grid grid-cols-7 border-b border-stroke bg-subtle text-center text-xs font-semibold text-fg-muted">
        <span v-for="d in [1, 2, 3, 4, 5, 6, 0]" :key="d" class="py-2">{{ t(`lich.thu.d${d}`) }}</span>
      </div>
      <div v-for="(w, i) in tuan" :key="i" class="grid grid-cols-7 border-b border-stroke last:border-b-0">
        <component
          :is="doiDuoc(theoNgay.get(n ?? '')) ? 'button' : 'div'" v-for="(n, j) in w" :key="j" type="button"
          class="flex min-h-24 flex-col gap-1 border-r border-stroke p-2 text-left last:border-r-0"
          :class="[!n ? 'bg-mica/40' : theoNgay.get(n)?.laNgayLe ? 'bg-brass-bg/50' : '', doiDuoc(theoNgay.get(n ?? '')) ? 'transition-colors duration-150 hover:bg-subtle focus-visible:outline-2 focus-visible:outline-accent' : '']"
          :aria-label="n ? `${dinhDangNgay(n)} ${theoNgay.get(n)?.maCa ?? t('lich.cuaToi.khongCa')}` : undefined"
          @click="moDoi(theoNgay.get(n ?? ''))"
        >
          <template v-if="n">
            <span class="text-xs tabular-nums" :class="n === homNay ? 'font-bold text-accent' : 'text-fg-muted'">{{ Number(n.slice(8)) }}</span>
            <template v-if="theoNgay.get(n)?.maCa">
              <ChipCa :ma="theoNgay.get(n)!.maCa" :mau="theoNgay.get(n)!.mauCa" :la-ca-nghi="!theoNgay.get(n)!.gioCa" class="self-start" />
              <span v-if="theoNgay.get(n)!.gioCa" class="text-[11px] tabular-nums text-fg-muted">{{ theoNgay.get(n)!.gioCa }}</span>
              <span v-if="theoNgay.get(n)!.daThayDoiSauCongBo" class="text-[11px] text-brass-fg">{{ t('lich.cuaToi.daDoi') }}</span>
            </template>
            <span v-if="theoNgay.get(n)?.nghiCoDon" class="text-[11px] text-info-fg">{{ t('lich.o.nghi') }}</span>
            <span v-if="theoNgay.get(n)?.laNgayLe" class="text-[11px] text-brass-fg">{{ t('lich.o.le') }}</span>
          </template>
        </component>
      </div>
    </div>

    <ul class="flex flex-col divide-y divide-stroke rounded-lg border border-stroke bg-card sm:hidden">
      <li v-for="o in coCa" :key="o.ngay">
        <button type="button" class="flex min-h-12 w-full items-center gap-3 px-3 py-2 text-left" :disabled="!doiDuoc(o)" @click="moDoi(o)">
          <span class="w-20 text-sm tabular-nums text-fg-muted">{{ t(`lich.thu.d${thuTrongTuan(o.ngay)}`) }} {{ o.ngay.slice(8) }}</span>
          <ChipCa :ma="o.maCa" :mau="o.mauCa" :la-ca-nghi="!o.gioCa" />
          <span class="text-sm tabular-nums text-fg">{{ o.gioCa }}</span>
          <span v-if="o.daThayDoiSauCongBo" class="ml-auto text-xs text-brass-fg">{{ t('lich.cuaToi.daDoi') }}</span>
        </button>
      </li>
    </ul>
  </div>
</template>
