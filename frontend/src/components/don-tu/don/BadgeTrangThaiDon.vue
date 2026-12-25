<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { WinBadge } from '@/components/ui'
import type { TrangThaiDon } from '@/graphql/generated/graphql'
import { BIEN_THE_TRANG_THAI_DON } from '@/utils/donNghi'

/** Badge trạng thái đơn (module-4/05 §4) – màu luôn kèm chữ. */
const props = defineProps<{ trangThai: TrangThaiDon; size?: 'sm' | 'md' }>()
const { t } = useI18n()
</script>

<template>
  <WinBadge :variant="BIEN_THE_TRANG_THAI_DON[props.trangThai]" :size="props.size ?? 'sm'" dot>
    {{ t(`donTu.trangThai.${props.trangThai}`) }}
  </WinBadge>
</template>
