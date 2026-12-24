<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinEmptyState, WinTabs } from '@/components/ui'
import TabLoaiPhuCap from '@/components/hop-dong/cau-hinh/TabLoaiPhuCap.vue'
import TabLuongToiThieuVung from '@/components/hop-dong/cau-hinh/TabLuongToiThieuVung.vue'
import TabMauVanBan from '@/components/hop-dong/mau-van-ban/TabMauVanBan.vue'
import TabNguoiKy from '@/components/hop-dong/cau-hinh/TabNguoiKy.vue'
import TabThongTinDonVi from '@/components/hop-dong/cau-hinh/TabThongTinDonVi.vue'
import { useQuyen } from '@/composables/useQuyen'
import type { TheTab } from '@/types/ui'

/**
 * Màn "Cấu hình hợp đồng" (F3A.1 – module-3/05): 5 tab (3C thêm "Mẫu văn bản"), ẩn theo quyền xem; tab đang mở giữ trong `?tab=`
 * để quay lại từ trang form đúng chỗ.
 */
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const { coQuyen } = useQuyen()

const tabs = computed<TheTab[]>(() => [
  ...(coQuyen('HOP_DONG.QUAN_LY') || coQuyen('MAU_VAN_BAN.QUAN_LY') ? [{ key: 'nguoi-ky', label: t('hopDong.cauHinh.tab.nguoiKy') }] : []),
  ...(coQuyen('HOP_DONG.QUAN_LY') || coQuyen('MAU_VAN_BAN.QUAN_LY') ? [{ key: 'mau-van-ban', label: t('vanBan.mau.tab') }] : []),
  ...(coQuyen('HOP_DONG.XEM') ? [{ key: 'phu-cap', label: t('hopDong.cauHinh.tab.phuCap') }] : []),
  ...(coQuyen('CAU_HINH.XEM')
    ? [{ key: 'don-vi', label: t('hopDong.cauHinh.tab.donVi') }, { key: 'luong-toi-thieu', label: t('hopDong.cauHinh.tab.luongToiThieu') }]
    : []),
])

const tab = computed({
  get: () => {
    const q = typeof route.query.tab === 'string' ? route.query.tab : ''
    return tabs.value.some((x) => x.key === q) ? q : (tabs.value[0]?.key ?? '')
  },
  set: (v: string) => { void router.replace({ query: { ...route.query, tab: v } }) },
})
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('hopDong.cauHinh.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('hopDong.cauHinh.moTa') }}</p>
    </header>
    <WinEmptyState v-if="tabs.length === 0" :title="t('hopDong.form.khongCoQuyen')" />
    <WinTabs v-else v-model="tab" :tabs="tabs" :aria-label="t('hopDong.cauHinh.tieuDe')" giu-noi-dung>
      <template #panel-nguoi-ky><TabNguoiKy /></template>
      <template #panel-mau-van-ban><TabMauVanBan /></template>
      <template #panel-phu-cap><TabLoaiPhuCap /></template>
      <template #panel-don-vi><TabThongTinDonVi /></template>
      <template #panel-luong-toi-thieu><TabLuongToiThieuVung /></template>
    </WinTabs>
  </div>
</template>
