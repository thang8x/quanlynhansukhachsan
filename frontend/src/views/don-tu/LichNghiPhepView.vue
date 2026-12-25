<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import LichNghiPhep from '@/components/don-tu/lich-nghi/LichNghiPhep.vue'

/** Trang "Lịch nghỉ phép" (F4C.3 – module-4/05 §3.11). Phạm vi NV theo `DON.XEM` do backend lọc. */
const { t } = useI18n()
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('donTu.lich.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('donTu.lich.moTa') }}</p>
    </header>
    <LichNghiPhep dong-bo-url />
  </div>
</template>
