<script setup lang="ts">
import { computed } from 'vue'
import type { MucRangBuoc, TrangThaiLich } from '@/graphql/generated/graphql'

/**
 * Một ô NV × ngày của lưới lịch (module-5/05 §3.5) – nhẹ, không dùng Win* bên trong để lưới 50 × 62 ô vẫn mượt.
 * Viền đứt = nháp, ✦ góc trái dưới = phân ca tự động, viền liền = đã công bố, mờ + chấm = đã khóa; chấm cam = sửa sau công bố; ⛔ nền đỏ, ⚠️ góc vàng.
 */
const props = defineProps<{
  ma: string | null
  mau: string | null
  laCaNghi: boolean
  trangThai: TrangThaiLich | null
  /** Ô có trong bản nháp chưa lưu. */
  thayDoi: boolean
  daSua: boolean
  nghi: boolean
  muc: MucRangBuoc | null
  chon: boolean
  trongVung: boolean
  khoa: boolean
  nhan: string
  goiY: string
  /** Ô do phân ca tự động sinh (NguonLich.TU_DONG – 5F.2). */
  tuDong?: boolean
}>()

const nen = computed(() => (props.ma && !props.laCaNghi && !props.muc ? `color-mix(in srgb, ${props.mau || 'var(--color-accent)'} 18%, transparent)` : undefined))
</script>

<template>
  <div
    role="gridcell" :aria-label="nhan" :aria-selected="chon || trongVung" :title="goiY || undefined"
    class="o-lich relative flex h-8 select-none items-center justify-center rounded-[4px] border font-mono text-[11px] font-semibold tabular-nums"
    :class="[
      thayDoi ? 'border-accent border-dashed bg-accent-soft' : trangThai === 'NHAP' ? 'border-dashed border-stroke-strong' : trangThai ? 'border-stroke' : 'border-transparent',
      muc === 'CHAN' ? 'bg-danger-bg text-danger-fg' : laCaNghi ? 'text-fg-subtle' : 'text-fg',
      khoa ? 'opacity-60' : '',
      chon ? 'outline-2 outline-offset-0 outline-accent' : trongVung ? 'outline-1 outline-accent/60' : '',
    ]"
    :style="{ backgroundColor: muc === 'CHAN' || thayDoi ? undefined : nen }"
  >
    <span>{{ ma ?? '' }}</span>
    <span v-if="nghi" class="absolute bottom-0 right-0.5 text-[9px] font-bold text-info-fg" aria-hidden="true">P</span>
    <span v-if="daSua" class="absolute left-0.5 top-0.5 size-1.5 rounded-full bg-brass" aria-hidden="true" />
    <span v-if="muc === 'CANH_BAO'" class="goc-canh-bao absolute right-0 top-0" aria-hidden="true" />
    <span v-if="tuDong && trangThai !== 'DA_KHOA'" class="absolute bottom-0 left-0.5 text-[8px] leading-none text-accent" aria-hidden="true">✦</span>
    <span v-if="trangThai === 'DA_KHOA'" class="absolute bottom-0 left-0.5 text-[8px] text-fg-subtle" aria-hidden="true">●</span>
  </div>
</template>

<style scoped>
.goc-canh-bao {
  width: 0;
  height: 0;
  border-top: 8px solid var(--color-warning-fg);
  border-left: 8px solid transparent;
  border-top-right-radius: 3px;
}
</style>
