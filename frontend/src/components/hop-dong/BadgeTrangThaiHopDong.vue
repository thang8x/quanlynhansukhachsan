<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinBadge } from '@/components/ui'
import { khoaTrangThaiHopDong, kieuBadgeHopDong, type TrangThaiHopDong } from '@/utils/hopDong'

/** Badge trạng thái hợp đồng / phụ lục (module-3/05 §4) – luôn có chữ đi kèm màu. */
const props = defineProps<{ trangThai: TrangThaiHopDong; size?: 'sm' | 'md' }>()
const { t } = useI18n()
const kieu = computed(() => kieuBadgeHopDong(props.trangThai))
</script>

<template>
  <WinBadge :variant="kieu.variant" :size="props.size" dot :class="[kieu.lop, { 'line-through': kieu.gachChu }]">
    {{ t(khoaTrangThaiHopDong(props.trangThai)) }}
  </WinBadge>
</template>
