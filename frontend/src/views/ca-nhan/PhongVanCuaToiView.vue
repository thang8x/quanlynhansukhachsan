<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import LichPhongVanCuaToi from '@/components/tuyen-dung/LichPhongVanCuaToi.vue'

/** Lịch phỏng vấn của tôi (F2E.3 – route `ca-nhan.phong-van`): mọi NV được phân công phỏng vấn. */
const { t } = useI18n()
</script>

<template>
  <div class="flex flex-col gap-4">
    <p class="text-sm text-fg-muted">{{ t('tuyenDung.phongVan.cuaToi.moTa') }}</p>
    <LichPhongVanCuaToi />
  </div>
</template>
