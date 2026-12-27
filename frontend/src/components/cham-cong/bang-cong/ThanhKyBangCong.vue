<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { ChevronLeft, ChevronRight } from 'lucide-vue-next'
import { WinBadge, WinButton } from '@/components/ui'
import type { TrangThaiBangCongKyFieldsFragment } from '@/graphql/generated/graphql'
import { BIEN_THE_KY } from '@/utils/bangCong'
import { dinhDangNgay, dinhDangNgayGio } from '@/utils/dinhDang'
import type { Ky } from '@/utils/kyDonTu'

/**
 * Dải kỳ bảng công (module-5/05 §3.10): bước kỳ ◀ ▶, trạng thái kỳ lương, hạn xác nhận (đỏ khi quá hạn), thời điểm tổng hợp.
 * Nút thao tác do trang truyền qua slot `hanh-dong` (theo quyền).
 */
const props = defineProps<{ ky: Ky; trangThai: TrangThaiBangCongKyFieldsFragment | null; homNay: string }>()
const emit = defineEmits<{ doiKy: [delta: number] }>()
const { t } = useI18n()
const quaHan = computed(() => {
  const h = props.trangThai?.hanXacNhan
  return props.trangThai?.trangThaiKy === 'MO' && h != null && props.homNay > h
})
</script>

<template>
  <section class="win-layer flex flex-wrap items-center gap-x-6 gap-y-3 p-4" :aria-label="t('bangCong.ky', props.ky)">
    <div class="flex items-center gap-1">
      <WinButton variant="subtle" size="sm" :icon="ChevronLeft" :aria-label="t('bangCong.kyTruoc')" @click="emit('doiKy', -1)" />
      <p class="min-w-32 px-1 text-center text-xl font-semibold tabular-nums text-fg">{{ t('bangCong.ky', props.ky) }}</p>
      <WinButton variant="subtle" size="sm" :icon="ChevronRight" :aria-label="t('bangCong.kySau')" @click="emit('doiKy', 1)" />
    </div>

    <div v-if="props.trangThai" class="flex flex-col gap-0.5">
      <WinBadge :variant="BIEN_THE_KY[props.trangThai.trangThaiKy]" dot>{{ t(`bangCong.trangThaiKy.${props.trangThai.trangThaiKy}`) }}</WinBadge>
      <span v-if="props.trangThai.hanXacNhan" class="text-xs tabular-nums" :class="quaHan ? 'font-semibold text-danger-fg' : 'text-fg-muted'">
        {{ quaHan ? t('bangCong.quaHan') : t('bangCong.hanXacNhan', { ngay: dinhDangNgay(props.trangThai.hanXacNhan) }) }}
      </span>
    </div>
    <span v-if="props.trangThai?.thoiDiemTongHop" class="text-xs text-fg-muted">
      {{ t('bangCong.tongHopLuc', { luc: dinhDangNgayGio(props.trangThai.thoiDiemTongHop) }) }}
    </span>

    <div class="ml-auto flex flex-wrap gap-2">
      <slot name="hanh-dong" />
    </div>
  </section>
</template>
