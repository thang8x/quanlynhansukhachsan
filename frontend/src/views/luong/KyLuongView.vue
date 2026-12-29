<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { CalendarCheck, ChevronLeft, FileSpreadsheet } from 'lucide-vue-next'
import { WinButton, WinEmptyState, WinInfoBar, WinSkeleton, WinTabs } from '@/components/ui'
import BadgeTrangThaiBangLuong from '@/components/luong/BadgeTrangThaiBangLuong.vue'
import DanhSachCanhBaoLuong from '@/components/luong/bang/DanhSachCanhBaoLuong.vue'
import LuoiBangLuong from '@/components/luong/bang/LuoiBangLuong.vue'
import TabTongBoPhan from '@/components/luong/bang/TabTongBoPhan.vue'
import ThanhHanhDongBangLuong from '@/components/luong/bang/ThanhHanhDongBangLuong.vue'
import TheTongLuong from '@/components/luong/bang/TheTongLuong.vue'
import LuoiBienDong from '@/components/luong/ky/LuoiBienDong.vue'
import TabSvcHeSo from '@/components/luong/ky/TabSvcHeSo.vue'
import { useBangLuong } from '@/composables/useBangLuong'
import { useChiTietKyLuong } from '@/composables/useBienDongLuong'
import { useQuyen } from '@/composables/useQuyen'
import type { TheTab } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Không gian làm việc của một kỳ lương (module-6/05 §3.2): đầu trang kỳ + trạng thái + thanh hành động,
 * thẻ tổng, tab Bảng lương (6B) / Biến động / Quỹ SVC & hệ số HQ (6A) / Tổng bộ phận (6B).
 * Đầu vào khóa khi `choPhepNhapLieu` = false.
 */
const props = defineProps<{ kyLuongId: number }>()
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const { coQuyen } = useQuyen()

const { ky, loading, error } = useChiTietKyLuong(() => props.kyLuongId)
const bl = useBangLuong(() => props.kyLuongId)
const bang = computed(() => bl.bang.value)
const coQuyenGhi = computed(() => coQuyen('BANG_LUONG.TINH'))
const choPhepNhap = computed(() => (ky.value?.choPhepNhapLieu ?? false) && coQuyenGhi.value)
const daChotCong = computed(() => !!ky.value && ky.value.trangThai !== 'MO')

const tabs = computed<TheTab[]>(() => [
  { key: 'bang-luong', label: t('luong.ky.tab.bangLuong') },
  { key: 'bien-dong', label: t('luong.ky.tab.bienDong') },
  { key: 'svc-he-so', label: t('luong.ky.tab.svcHeSo') },
  { key: 'tong-bo-phan', label: t('bangLuong.tongBoPhan.tieuDe') },
])
const tab = computed({
  get: () => {
    const q = typeof route.query.tab === 'string' ? route.query.tab : ''
    return tabs.value.some((x) => x.key === q) ? q : 'bang-luong'
  },
  set: (v: string) => { void router.replace({ query: { ...route.query, tab: v } }) },
})
const veDanhSach = computed(() => ({ name: 'luong.bang-luong', query: ky.value ? { nam: String(ky.value.nam) } : {} }))
const veBangCong = computed(() => ({ name: 'cham-cong.bang-cong', query: ky.value ? { nam: String(ky.value.nam), thang: String(ky.value.thang) } : {} }))
</script>

<template>
  <div class="flex flex-col gap-4">
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-if="loading && !ky" shape="text" :lines="4" />
    <WinEmptyState v-else-if="!ky" :title="t('luong.ky.khongTimThay')">
      <template #action>
        <WinButton :icon="ChevronLeft" @click="router.push(veDanhSach)">{{ t('luong.ky.quayLai') }}</WinButton>
      </template>
    </WinEmptyState>
    <template v-else>
      <header class="flex flex-col gap-2">
        <RouterLink :to="veDanhSach" class="inline-flex w-fit items-center gap-1 text-sm text-fg-muted hover:text-accent">
          <ChevronLeft class="size-4" :stroke-width="1.75" aria-hidden="true" />{{ t('luong.ky.quayLai') }}
        </RouterLink>
        <div class="flex flex-wrap items-center gap-3">
          <h1 class="text-2xl font-semibold text-fg tabular-nums">
            {{ t('luong.danhSach.ky', { thang: String(ky.thang).padStart(2, '0'), nam: ky.nam }) }}
          </h1>
          <BadgeTrangThaiBangLuong :trang-thai="bang?.trangThai ?? ky.bangLuong?.trangThai ?? null" :can-tinh-lai="bang?.canTinhLai ?? ky.bangLuong?.canTinhLai" />
          <span class="text-sm text-fg-muted tabular-nums">
            {{ dinhDangNgay(ky.tuNgay) }} – {{ dinhDangNgay(ky.denNgay) }} · {{ t(`luong.trangThaiKy.${ky.trangThai}`) }}
          </span>
          <ThanhHanhDongBangLuong
            class="ml-auto" :ky-luong-id="ky.id" :bang="bang" :da-chot-cong="daChotCong" :co-quyen-tinh="coQuyenGhi"
          />
        </div>
      </header>
      <WinInfoBar v-if="bl.error.value" severity="error" :message="chuanHoaLoi(bl.error.value).message" />
      <WinInfoBar v-if="bang?.lyDoTraLai" severity="error" :message="t('bangLuong.lyDoTraLai', { lyDo: bang.lyDoTraLai })" />
      <WinInfoBar v-if="!ky.choPhepNhapLieu" severity="warning" :message="t('luong.ky.khoaNhap')" />
      <WinInfoBar v-else-if="bang?.canTinhLai" severity="warning" :message="t('luong.ky.canTinhLai')" />
      <section v-if="bang?.canhBaoCapBang.length" class="flex flex-col gap-1.5" :aria-label="t('bangLuong.canhBaoCapBang')">
        <h2 class="text-sm font-semibold text-fg">{{ t('bangLuong.canhBaoCapBang') }}</h2>
        <DanhSachCanhBaoLuong :ds="bang.canhBaoCapBang" gom />
      </section>
      <WinSkeleton v-if="bl.loading.value && !bang" shape="text" :lines="2" />
      <TheTongLuong v-else-if="bang" :bang="bang" />

      <WinTabs v-model="tab" :tabs="tabs" :aria-label="t('luong.danhSach.tieuDe')">
        <template #panel-bang-luong>
          <WinEmptyState
            v-if="!daChotCong" :icon="CalendarCheck" :title="t('bangLuong.chuaChotCong.tieuDe')" :description="t('bangLuong.chuaChotCong.moTa')"
          >
            <template #action>
              <WinButton @click="router.push(veBangCong)">{{ t('bangLuong.chuaChotCong.lienKet') }}</WinButton>
            </template>
          </WinEmptyState>
          <WinEmptyState
            v-else-if="!bang && !bl.loading.value" :icon="FileSpreadsheet" :title="t('bangLuong.chuaTinh.tieuDe')"
            :description="coQuyenGhi ? t('bangLuong.chuaTinh.moTa') : t('bangLuong.chuaTinh.moTaChiXem')"
          />
          <LuoiBangLuong v-else-if="bang" :ky-luong-id="ky.id" :bang="bang" />
        </template>
        <template #panel-bien-dong>
          <WinInfoBar v-if="ky.choPhepNhapLieu && !bang" severity="info" :message="t('luong.ky.chuaCoBang')" class="mb-3" />
          <LuoiBienDong :ky="ky" :cho-phep-nhap="ky.choPhepNhapLieu" :co-quyen-ghi="coQuyenGhi" />
        </template>
        <template #panel-svc-he-so><TabSvcHeSo :ky="ky" :cho-phep-nhap="choPhepNhap" /></template>
        <template #panel-tong-bo-phan>
          <TabTongBoPhan v-if="bang" :bang="bang" />
          <WinEmptyState v-else compact :title="t('bangLuong.chuaTinh.tieuDe')" />
        </template>
      </WinTabs>
    </template>
  </div>
</template>
