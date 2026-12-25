<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinTabs } from '@/components/ui'
import TabDinhMucPhep from '@/components/don-tu/cau-hinh/TabDinhMucPhep.vue'
import TabKyPhepNam from '@/components/don-tu/cau-hinh/TabKyPhepNam.vue'
import TabLoaiNghi from '@/components/don-tu/cau-hinh/TabLoaiNghi.vue'
import TabNgayLe from '@/components/don-tu/cau-hinh/TabNgayLe.vue'
import type { TheTab } from '@/types/ui'

/**
 * Màn "Cấu hình nghỉ phép" (F4A.1 – module-4/05 §3.9): 4 tab (đợt 4B thêm "Kỳ phép năm"), toàn màn cần `PHEP.QUAN_LY` (route guard).
 * Tab đang mở giữ trong `?tab=` để quay lại từ trang form đúng chỗ.
 */
const { t } = useI18n()
const route = useRoute()
const router = useRouter()

const tabs = computed<TheTab[]>(() => [
  { key: 'loai-nghi', label: t('nghiPhep.cauHinh.tab.loaiNghi') },
  { key: 'ngay-le', label: t('nghiPhep.cauHinh.tab.ngayLe') },
  { key: 'dinh-muc', label: t('nghiPhep.cauHinh.tab.dinhMuc') },
  { key: 'ky-phep', label: t('soDu.kyPhep.tab') },
])

const tab = computed({
  get: () => {
    const q = typeof route.query.tab === 'string' ? route.query.tab : ''
    return tabs.value.some((x) => x.key === q) ? q : 'loai-nghi'
  },
  set: (v: string) => { void router.replace({ query: { ...route.query, tab: v } }) },
})
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('nghiPhep.cauHinh.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('nghiPhep.cauHinh.moTa') }}</p>
    </header>
    <WinTabs v-model="tab" :tabs="tabs" :aria-label="t('nghiPhep.cauHinh.tieuDe')" giu-noi-dung>
      <template #panel-loai-nghi><TabLoaiNghi /></template>
      <template #panel-ngay-le><TabNgayLe /></template>
      <template #panel-dinh-muc><TabDinhMucPhep /></template>
      <template #panel-ky-phep><TabKyPhepNam /></template>
    </WinTabs>
  </div>
</template>
