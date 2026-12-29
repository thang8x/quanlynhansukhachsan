<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinInfoBar, WinTabs } from '@/components/ui'
import TabBieuThue from '@/components/luong/cau-hinh/TabBieuThue.vue'
import TabKhoanLuong from '@/components/luong/cau-hinh/TabKhoanLuong.vue'
import TabThamSo from '@/components/luong/cau-hinh/TabThamSo.vue'
import { useQuyen } from '@/composables/useQuyen'
import type { TheTab } from '@/types/ui'

/**
 * Màn "Cấu hình lương" (F6A-2 – module-6/05 §3.6): 3 tab Khoản lương / Biểu thuế / Tham số.
 * Ghi cần `CAU_HINH.SUA_LUONG`; người chỉ có quyền xem thấy chế độ chỉ đọc. Tab giữ trong `?tab=`.
 */
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const { coQuyen } = useQuyen()
const coTheSua = computed(() => coQuyen('CAU_HINH.SUA_LUONG'))

const tabs = computed<TheTab[]>(() => [
  { key: 'khoan', label: t('luong.cauHinh.tab.khoan') },
  { key: 'bieu-thue', label: t('luong.cauHinh.tab.bieuThue') },
  { key: 'tham-so', label: t('luong.cauHinh.tab.thamSo') },
])

const tab = computed({
  get: () => {
    const q = typeof route.query.tab === 'string' ? route.query.tab : ''
    return tabs.value.some((x) => x.key === q) ? q : 'khoan'
  },
  set: (v: string) => { void router.replace({ query: { ...route.query, tab: v } }) },
})
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('luong.cauHinh.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('luong.cauHinh.moTa') }}</p>
    </header>
    <WinInfoBar v-if="!coTheSua" severity="info" :message="t('luong.cauHinh.chiXem')" />
    <WinTabs v-model="tab" :tabs="tabs" :aria-label="t('luong.cauHinh.tieuDe')" giu-noi-dung>
      <template #panel-khoan><TabKhoanLuong :co-the-sua="coTheSua" /></template>
      <template #panel-bieu-thue><TabBieuThue :co-the-sua="coTheSua" /></template>
      <template #panel-tham-so><TabThamSo :co-the-sua="coTheSua" /></template>
    </WinTabs>
  </div>
</template>
