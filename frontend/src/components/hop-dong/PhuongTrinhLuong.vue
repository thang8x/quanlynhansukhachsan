<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { dinhDangTien } from '@/utils/dinhDang'

/**
 * Lương thỏa thuận dạng phương trình "cơ bản + hiệu quả = thỏa thuận" (L1, 05 §3.2) – số thẳng cột, canh phải.
 * Hiển thị cùng một cách ở drawer, chi tiết, khung "Trước khi lưu" và "Hợp đồng của tôi".
 */
const props = defineProps<{ coBan: number | null | undefined; hieuQua: number | null | undefined; thoaThuan: number | null | undefined }>()
const { t } = useI18n()
</script>

<template>
  <dl class="grid grid-cols-[auto_1fr] items-baseline gap-x-3 gap-y-1 text-sm">
    <dt class="text-fg-muted">{{ t('hopDong.truong.luongCoBan') }}</dt>
    <dd class="text-right tabular-nums">{{ dinhDangTien(props.coBan) }}</dd>
    <dt class="text-fg-muted">+ {{ t('hopDong.truong.luongHieuQua') }}</dt>
    <dd class="text-right tabular-nums">{{ dinhDangTien(props.hieuQua) }}</dd>
    <dt class="border-t border-stroke pt-1 font-semibold text-fg">= {{ t('hopDong.truong.luongThoaThuan') }}</dt>
    <dd class="border-t border-stroke pt-1 text-right text-base font-semibold tabular-nums text-fg">{{ dinhDangTien(props.thoaThuan) }}</dd>
  </dl>
</template>
