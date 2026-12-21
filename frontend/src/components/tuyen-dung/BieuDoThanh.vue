<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { BarChart } from 'echarts/charts'
import { GridComponent, LegendComponent, TooltipComponent } from 'echarts/components'
import { init, use, type ComposeOption, type ECharts } from 'echarts/core'
import { SVGRenderer } from 'echarts/renderers'
import type { BarSeriesOption } from 'echarts/charts'
import type { GridComponentOption, LegendComponentOption, TooltipComponentOption } from 'echarts/components'

use([BarChart, GridComponent, LegendComponent, TooltipComponent, SVGRenderer])

export type TuyChonBieuDo = ComposeOption<BarSeriesOption | GridComponentOption | LegendComponentOption | TooltipComponentOption>
/** Màu đọc từ token CSS hiện hành (đổi theo sáng / tối) – biểu đồ không tự chọn màu. */
export interface MauBieuDo { chuoi1: string; chuoi2: string; nhat: string; chu: string; chuPhu: string; luoi: string; nen: string }

/**
 * Biểu đồ thanh ngang (skill dataviz): thanh mảnh bo 4px ở đầu dữ liệu, lưới mờ, tooltip khi rê.
 * `tuyChon(mau)` dựng option từ màu token; vẽ lại khi đổi kích thước hoặc chế độ sáng / tối.
 */
const props = defineProps<{ tuyChon: (mau: MauBieuDo) => TuyChonBieuDo; chieuCao: number; moTa: string }>()
const khung = ref<HTMLDivElement | null>(null)
let bieuDo: ECharts | null = null
let quanSat: ResizeObserver | null = null
let quanSatTheme: MutationObserver | null = null

function docMau(): MauBieuDo {
  const s = getComputedStyle(document.documentElement)
  const v = (ten: string) => s.getPropertyValue(ten).trim()
  return {
    chuoi1: v('--viz-series-1'), chuoi2: v('--viz-series-2'), nhat: v('--viz-muted'), chu: v('--win-fg'),
    chuPhu: v('--win-fg-muted'), luoi: v('--win-stroke'), nen: v('--win-card'),
  }
}
function ve(): void {
  bieuDo?.setOption(props.tuyChon(docMau()), true)
}

onMounted(() => {
  if (!khung.value) return
  bieuDo = init(khung.value, undefined, { renderer: 'svg' })
  ve()
  quanSat = new ResizeObserver(() => bieuDo?.resize())
  quanSat.observe(khung.value)
  quanSatTheme = new MutationObserver(ve)
  quanSatTheme.observe(document.documentElement, { attributes: true, attributeFilter: ['class'] })
})
watch(() => props.tuyChon, ve)
onBeforeUnmount(() => {
  quanSat?.disconnect()
  quanSatTheme?.disconnect()
  bieuDo?.dispose()
})
</script>

<template>
  <div ref="khung" role="img" :aria-label="props.moTa" :style="{ height: `${props.chieuCao}px` }" class="w-full" />
</template>
