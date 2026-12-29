<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { CircleCheck, CircleDashed, Clock, Lock, PencilLine, TriangleAlert } from 'lucide-vue-next'
import { WinBadge } from '@/components/ui'
import type { TrangThaiBangLuong } from '@/graphql/generated/graphql'
import type { IconComponent, StatusVariant } from '@/types/ui'

/**
 * Badge trạng thái bảng lương (module-6/05 §4) – luôn kèm icon + nhãn. `trangThai` null = chưa tính.
 * `canTinhLai` hiện thêm badge cảnh báo "Cần tính lại".
 */
const props = defineProps<{ trangThai: TrangThaiBangLuong | null; canTinhLai?: boolean }>()
const { t } = useI18n()

const KIEU: Record<TrangThaiBangLuong | 'CHUA_TINH', { variant: StatusVariant; icon: IconComponent }> = {
  CHUA_TINH: { variant: 'neutral', icon: CircleDashed },
  NHAP: { variant: 'neutral', icon: PencilLine },
  CHO_GM_DUYET: { variant: 'accent', icon: Clock },
  DA_DUYET: { variant: 'success', icon: CircleCheck },
  DA_KHOA: { variant: 'info', icon: Lock },
}
const khoa = computed(() => props.trangThai ?? 'CHUA_TINH')
</script>

<template>
  <span class="inline-flex flex-wrap items-center gap-1.5">
    <WinBadge :variant="KIEU[khoa].variant" :icon="KIEU[khoa].icon" size="sm">{{ t(`luong.trangThaiBang.${khoa}`) }}</WinBadge>
    <WinBadge v-if="canTinhLai" variant="warning" :icon="TriangleAlert" size="sm">{{ t('luong.trangThaiBang.CAN_TINH_LAI') }}</WinBadge>
  </span>
</template>
