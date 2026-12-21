<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { gheTuyenDung, SO_GHE_HIEN_TOI_DA } from '@/utils/tuyenDung'

/**
 * Tiến độ phiếu nhu cầu dạng "ghế cần lấp" (05 §3.8): mỗi vị trí một chấm – đồng = đã tiếp nhận,
 * viền xanh = ứng viên đang ở bước nhận việc, rỗng = còn trống. Quá 12 vị trí ⇒ thanh tỉ lệ.
 */
const props = withDefaults(defineProps<{ soLuong: number; soDaTiepNhan: number; soNhanViec?: number }>(), { soNhanViec: 0 })
const { t } = useI18n()

const ghe = computed(() => gheTuyenDung(props.soLuong, props.soDaTiepNhan, props.soNhanViec))
const sapCo = computed(() => ghe.value.filter((g) => g === 'sapCo').length)
const moTa = computed(() => t('tuyenDung.phieu.ghe.moTa', { daCo: props.soDaTiepNhan, tong: props.soLuong, sapCo: sapCo.value }))
const phanTram = (so: number) => `${Math.round((so / Math.max(1, props.soLuong)) * 100)}%`
</script>

<template>
  <span class="inline-flex items-center gap-2" role="img" :aria-label="moTa" :title="moTa">
    <span v-if="props.soLuong <= SO_GHE_HIEN_TOI_DA" class="inline-flex flex-wrap items-center gap-1">
      <span
        v-for="(g, i) in ghe"
        :key="i"
        class="size-2.5 rounded-full"
        :class="{
          'bg-brass': g === 'daCo',
          'ring-2 ring-inset ring-accent': g === 'sapCo',
          'ring-1 ring-inset ring-stroke-strong': g === 'trong',
        }"
      />
    </span>
    <span v-else class="relative h-1.5 w-20 overflow-hidden rounded-full bg-subtle-hover">
      <span class="absolute inset-y-0 left-0 bg-accent/60" :style="{ width: phanTram(props.soDaTiepNhan + sapCo) }" />
      <span class="absolute inset-y-0 left-0 bg-brass" :style="{ width: phanTram(props.soDaTiepNhan) }" />
    </span>
    <span class="text-xs tabular-nums text-fg-muted">{{ props.soDaTiepNhan }}/{{ props.soLuong }}</span>
  </span>
</template>
