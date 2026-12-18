<script setup lang="ts">
import { RefreshCw } from 'lucide-vue-next'
import { WinButton, WinCard, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import type { IconComponent } from '@/types/ui'
import { THONG_DIEP } from '@/utils/thongDiep'
import type { TrangThaiKhoi } from '@/composables/useKhoiDashboard'

/**
 * Vỏ chung của mọi khối Dashboard: WinCard + tiêu đề; tự vẽ skeleton / lỗi + "Thử lại" (chỉ refetch khối này)
 * / trạng thái "chưa triển khai" (cờ `daTrienKhai = false` từ backend). Slot mặc định chỉ render khi `san-sang`.
 */
const props = defineProps<{
  tieuDe: string
  icon?: IconComponent
  trangThai: TrangThaiKhoi
  /** VD: "Dữ liệu sẽ có khi triển khai phân hệ Hợp đồng (M3)." */
  thongDiepChuaTrienKhai?: string
  dongSkeleton?: number
}>()
defineEmits<{ thuLai: [] }>()
</script>

<template>
  <WinCard :title="props.tieuDe" :icon="props.icon" class="h-full" :aria-busy="props.trangThai === 'dang-tai'">
    <template v-if="$slots.actions" #actions><slot name="actions" /></template>

    <slot v-if="props.trangThai === 'dang-tai'" name="skeleton">
      <WinSkeleton :lines="props.dongSkeleton ?? 3" />
    </slot>
    <WinInfoBar v-else-if="props.trangThai === 'loi'" severity="error" :title="THONG_DIEP.khoiLoi">
      <WinButton size="sm" :icon="RefreshCw" class="mt-2" @click="$emit('thuLai')">Thử lại</WinButton>
    </WinInfoBar>
    <WinEmptyState
      v-else-if="props.trangThai === 'chua-trien-khai'"
      compact
      :icon="props.icon"
      title="Chưa có dữ liệu"
      :description="props.thongDiepChuaTrienKhai"
    />
    <slot v-else />
  </WinCard>
</template>
