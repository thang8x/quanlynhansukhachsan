<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { ChevronLeft } from 'lucide-vue-next'
import { WinButton, WinEmptyState, WinInfoBar, WinSkeleton, WinTabs } from '@/components/ui'
import BadgeTrangThaiBangLuong from '@/components/luong/BadgeTrangThaiBangLuong.vue'
import LuoiBienDong from '@/components/luong/ky/LuoiBienDong.vue'
import TabSvcHeSo from '@/components/luong/ky/TabSvcHeSo.vue'
import { useChiTietKyLuong } from '@/composables/useBienDongLuong'
import { useQuyen } from '@/composables/useQuyen'
import type { TheTab } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Không gian làm việc của một kỳ lương (F6A-3 – module-6/05 §3.2): đầu trang kỳ + trạng thái,
 * tab Biến động / Quỹ SVC & hệ số HQ (tab Bảng lương thuộc đợt 6B). Đầu vào khóa khi `choPhepNhapLieu` = false.
 */
const props = defineProps<{ kyLuongId: number }>()
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const { coQuyen } = useQuyen()

const { ky, loading, error } = useChiTietKyLuong(() => props.kyLuongId)
const coQuyenGhi = computed(() => coQuyen('BANG_LUONG.TINH'))
const choPhepNhap = computed(() => (ky.value?.choPhepNhapLieu ?? false) && coQuyenGhi.value)

const tabs = computed<TheTab[]>(() => [
  { key: 'bien-dong', label: t('luong.ky.tab.bienDong') },
  { key: 'svc-he-so', label: t('luong.ky.tab.svcHeSo') },
])
const tab = computed({
  get: () => {
    const q = typeof route.query.tab === 'string' ? route.query.tab : ''
    return tabs.value.some((x) => x.key === q) ? q : 'bien-dong'
  },
  set: (v: string) => { void router.replace({ query: { ...route.query, tab: v } }) },
})
const veDanhSach = computed(() => ({ name: 'luong.bang-luong', query: ky.value ? { nam: String(ky.value.nam) } : {} }))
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
          <BadgeTrangThaiBangLuong :trang-thai="ky.bangLuong?.trangThai ?? null" :can-tinh-lai="ky.bangLuong?.canTinhLai" />
          <span class="text-sm text-fg-muted tabular-nums">
            {{ dinhDangNgay(ky.tuNgay) }} – {{ dinhDangNgay(ky.denNgay) }} · {{ t(`luong.trangThaiKy.${ky.trangThai}`) }}
          </span>
        </div>
      </header>
      <WinInfoBar v-if="!ky.choPhepNhapLieu" severity="warning" :message="t('luong.ky.khoaNhap')" />
      <WinInfoBar v-else-if="ky.bangLuong?.canTinhLai" severity="warning" :message="t('luong.ky.canTinhLai')" />
      <WinInfoBar v-else-if="!ky.bangLuong" severity="info" :message="t('luong.ky.chuaCoBang')" />
      <WinTabs v-model="tab" :tabs="tabs" :aria-label="t('luong.danhSach.tieuDe')">
        <template #panel-bien-dong><LuoiBienDong :ky="ky" :cho-phep-nhap="ky.choPhepNhapLieu" :co-quyen-ghi="coQuyenGhi" /></template>
        <template #panel-svc-he-so><TabSvcHeSo :ky="ky" :cho-phep-nhap="choPhepNhap" /></template>
      </WinTabs>
    </template>
  </div>
</template>
