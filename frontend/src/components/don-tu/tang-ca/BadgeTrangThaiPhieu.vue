<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinBadge } from '@/components/ui'
import type { TrangThaiDon } from '@/graphql/generated/graphql'
import { trangThaiPhieu } from '@/utils/phieuOT'

/** Badge phiếu OT (module-4/05 §4): như đơn nghỉ, riêng phiếu đã duyệt tách "chờ xác nhận giờ" / "đã xác nhận giờ". */
const props = defineProps<{ trangThai: TrangThaiDon; daXacNhanGio: boolean; size?: 'sm' | 'md' }>()
const { t } = useI18n()
const tt = computed(() => trangThaiPhieu(props))
</script>

<template>
  <WinBadge :variant="tt.bienThe" :size="props.size ?? 'sm'" dot>{{ t(tt.khoa) }}</WinBadge>
</template>
