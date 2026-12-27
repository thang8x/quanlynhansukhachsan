<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinTabs } from '@/components/ui'
import TabCa from '@/components/ca-lich/TabCa.vue'
import TabDinhBien from '@/components/ca-lich/TabDinhBien.vue'
import TabKip from '@/components/ca-lich/TabKip.vue'
import TabMauXoayVong from '@/components/ca-lich/TabMauXoayVong.vue'
import TabDinhMuc from '@/components/ca-lich/dinh-bien-mua/TabDinhMuc.vue'
import TabMuaKinhDoanh from '@/components/ca-lich/dinh-bien-mua/TabMuaKinhDoanh.vue'
import type { TheTab } from '@/types/ui'

/**
 * Màn "Ca & mẫu xoay vòng" (F5A.1 – module-5/05 §3.1–§3.4): 6 tab (5F.1 thêm Mùa kinh doanh, Định mức năng suất), cần `CA.XEM` (route guard); thao tác ghi cần
 * `CA.QUAN_LY`. Tab đang mở giữ trong `?tab=` để quay lại từ trang form đúng chỗ.
 */
const { t } = useI18n()
const route = useRoute()
const router = useRouter()

const tabs = computed<TheTab[]>(() => [
  { key: 'ca', label: t('caLich.tab.ca') },
  { key: 'mau', label: t('caLich.tab.mau') },
  { key: 'kip', label: t('caLich.tab.kip') },
  { key: 'dinh-bien', label: t('caLich.tab.dinhBien') },
  { key: 'mua', label: t('dinhBienMua.tab.mua') },
  { key: 'dinh-muc', label: t('dinhBienMua.tab.dinhMuc') },
])

const tab = computed({
  get: () => {
    const q = typeof route.query.tab === 'string' ? route.query.tab : ''
    return tabs.value.some((x) => x.key === q) ? q : 'ca'
  },
  set: (v: string) => { void router.replace({ query: { ...route.query, tab: v } }) },
})
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('caLich.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('caLich.moTa') }}</p>
    </header>
    <WinTabs v-model="tab" :tabs="tabs" :aria-label="t('caLich.tieuDe')" giu-noi-dung>
      <template #panel-ca><TabCa /></template>
      <template #panel-mau><TabMauXoayVong /></template>
      <template #panel-kip><TabKip /></template>
      <template #panel-dinh-bien><TabDinhBien /></template>
      <template #panel-mua><TabMuaKinhDoanh /></template>
      <template #panel-dinh-muc><TabDinhMuc /></template>
    </WinTabs>
  </div>
</template>
