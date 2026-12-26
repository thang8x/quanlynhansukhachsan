<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Moon } from 'lucide-vue-next'
import { manhTrenDai, quaNuaDem, sangGio, type DoanGio } from '@/utils/gioCa'

/**
 * Dải thời gian 24h của một ca (module-5/05 §3.1): mỗi đoạn là một thanh màu theo `mauHienThi`; đoạn qua nửa đêm
 * tách hai mảnh (cuối dải + đầu dải, mảnh hôm sau sọc chéo) kèm biểu tượng trăng. Ca nghỉ hiện dải trống có gạch.
 */
const props = withDefaults(defineProps<{
  doanGio: readonly DoanGio[]
  mau?: string | null
  laCaNghi?: boolean
  /** Hiện mốc giờ 0 / 6 / 12 / 18 / 24 dưới dải (dùng trong form xem trước). */
  hienMoc?: boolean
}>(), { mau: null, laCaNghi: false, hienMoc: false })

const { t } = useI18n()
const MOT_NGAY = 1440
const MOC = [0, 6, 12, 18, 24]

const manh = computed(() => (props.laCaNghi ? [] : manhTrenDai(props.doanGio)))
const coQuaDem = computed(() => !props.laCaNghi && quaNuaDem(props.doanGio))
const mauThanh = computed(() => props.mau || 'var(--color-accent)')
const pt = (phut: number) => `${(phut / MOT_NGAY) * 100}%`

const nhan = computed(() => {
  if (props.laCaNghi || props.doanGio.length === 0) return t('caLich.ca.daiNghi')
  return props.doanGio.map((d) => t('caLich.ca.daiThoiGian', { tu: d.gioBatDau.slice(0, 5), den: d.gioKetThuc.slice(0, 5) }))
    .join(', ')
})
</script>

<template>
  <div class="flex min-w-0 items-center gap-2" role="img" :aria-label="nhan" :title="nhan">
    <div class="w-full min-w-24">
      <div class="relative h-3 overflow-hidden rounded-[3px] bg-subtle ring-1 ring-inset ring-stroke">
        <!-- Vạch 6h mờ để mắt đọc được vị trí trong ngày. -->
        <span v-for="g in [6, 12, 18]" :key="g" class="absolute inset-y-0 w-px bg-stroke" :style="{ left: pt(g * 60) }" />
        <span
          v-for="(m, i) in manh" :key="i"
          class="absolute inset-y-0 rounded-[2px]"
          :class="m.laPhanHomSau ? 'dai-hom-sau' : ''"
          :style="{ left: pt(m.tu), width: pt(m.den - m.tu), backgroundColor: mauThanh }"
        />
        <span v-if="laCaNghi" class="dai-nghi absolute inset-0" />
      </div>
      <div v-if="hienMoc" class="relative mt-1 h-3 text-[10px] tabular-nums text-fg-subtle" aria-hidden="true">
        <span
          v-for="g in MOC" :key="g" class="absolute -translate-x-1/2 first:translate-x-0 last:-translate-x-full"
          :style="{ left: pt(g * 60) }"
        >{{ g === 24 ? '24:00' : sangGio(g * 60) }}</span>
      </div>
    </div>
    <Moon v-if="coQuaDem" class="size-3.5 shrink-0 text-fg-muted" :stroke-width="1.75" aria-hidden="true" />
  </div>
</template>

<style scoped>
/* Phần sau nửa đêm: sọc chéo trên cùng màu để phân biệt với phần đầu ngày của chính ca đó. */
.dai-hom-sau {
  background-image: repeating-linear-gradient(135deg, rgb(255 255 255 / 0.35) 0 3px, transparent 3px 6px);
}
.dai-nghi {
  background-image: repeating-linear-gradient(135deg, var(--color-stroke-strong) 0 1px, transparent 1px 6px);
}
</style>
