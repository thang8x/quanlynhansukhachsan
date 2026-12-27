<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import { vachTrucY, type DiemBieuDo } from '@/utils/dinhBienMua'

/**
 * Biểu đồ đường phòng bán theo ngày: kế hoạch (liền, slot 1) ↔ thực tế (đứt, slot 2) – một trục y, crosshair + tooltip,
 * chú giải + nhãn cuối đường. Bảng số liệu = lưới tháng ngay bên dưới (bảng thay thế cho người dùng trình đọc màn hình).
 */
const props = defineProps<{ diem: readonly DiemBieuDo[] }>()
const { t } = useI18n()
const W = 720
const H = 220
const L = 44
const R = 72
const T = 12
const B = 28
const rong = W - L - R
const cao = H - T - B

const vach = computed(() => vachTrucY(Math.max(0, ...props.diem.flatMap((d) => [d.keHoach ?? 0, d.thucTe ?? 0]))))
const max = computed(() => vach.value[vach.value.length - 1] ?? 1)
const x = (i: number) => L + (props.diem.length <= 1 ? rong / 2 : (i * rong) / (props.diem.length - 1))
const y = (v: number) => T + cao - (v / max.value) * cao

function duong(k: 'keHoach' | 'thucTe'): string {
  let d = ''
  let dangVe = false
  props.diem.forEach((p, i) => {
    const v = p[k]
    if (v == null) { dangVe = false; return }
    d += `${dangVe ? 'L' : 'M'}${x(i).toFixed(1)},${y(v).toFixed(1)}`
    dangVe = true
  })
  return d
}
const cuoi = (k: 'keHoach' | 'thucTe') => {
  for (let i = props.diem.length - 1; i >= 0; i--) { const v = props.diem[i]![k]; if (v != null) return { i, v } }
  return null
}
const nhanCuoi = computed(() => {
  const ds = (["keHoach", "thucTe"] as const).flatMap((k) => { const c = cuoi(k); return c ? [{ ...c, k, yNhan: y(c.v) + 4 }] : [] })
  // Hai nhãn cuối quá gần ⇒ tách 7px mỗi bên để không chồng.
  if (ds.length === 2 && Math.abs(ds[0]!.yNhan - ds[1]!.yNhan) < 14) {
    const [tren, duoi] = ds[0]!.yNhan <= ds[1]!.yNhan ? [ds[0]!, ds[1]!] : [ds[1]!, ds[0]!]
    const giua = (tren.yNhan + duoi.yNhan) / 2
    tren.yNhan = giua - 7
    duoi.yNhan = giua + 7
  }
  return ds
})
const nhanX = computed(() => props.diem.map((p, i) => ({ i, nhan: p.ngay.slice(8, 10) })).filter((_, i, a) => i % 5 === 0 || i === a.length - 1))

const hover = ref<number | null>(null)
function diChuot(e: MouseEvent): void {
  const svg = e.currentTarget as SVGSVGElement
  const r = svg.getBoundingClientRect()
  const px = ((e.clientX - r.left) / r.width) * W
  const n = props.diem.length
  hover.value = n ? Math.min(n - 1, Math.max(0, Math.round(((px - L) / rong) * (n - 1)))) : null
}
const diemHover = computed(() => (hover.value === null ? null : props.diem[hover.value] ?? null))
const so = (v: number | null) => (v == null ? '—' : dinhDangSo(v))
</script>

<template>
  <figure class="bd-root flex flex-col gap-2">
    <figcaption class="flex flex-wrap items-baseline justify-between gap-2">
      <span class="text-sm font-semibold text-fg">{{ t('dinhBienMua.keHoach.bieuDo.tieuDe') }}</span>
      <span class="flex items-center gap-4 text-xs text-fg-muted">
        <span class="inline-flex items-center gap-1.5"><svg width="18" height="6" aria-hidden="true"><line x1="0" y1="3" x2="18" y2="3" class="bd-kh" /></svg>{{ t('dinhBienMua.keHoach.keHoach') }}</span>
        <span class="inline-flex items-center gap-1.5"><svg width="18" height="6" aria-hidden="true"><line x1="0" y1="3" x2="18" y2="3" class="bd-tt" /></svg>{{ t('dinhBienMua.keHoach.thucTe') }}</span>
      </span>
    </figcaption>
    <div class="relative">
      <svg
        :viewBox="`0 0 ${W} ${H}`" class="h-auto w-full" role="img" :aria-label="t('dinhBienMua.keHoach.bieuDo.moTa')"
        @mousemove="diChuot" @mouseleave="hover = null"
      >
        <g class="text-[10px]">
          <template v-for="v in vach" :key="v">
            <line :x1="L" :x2="W - R" :y1="y(v)" :y2="y(v)" class="bd-luoi" />
            <text :x="L - 6" :y="y(v) + 3" text-anchor="end" class="bd-chu">{{ dinhDangSo(v) }}</text>
          </template>
          <text v-for="n in nhanX" :key="n.i" :x="x(n.i)" :y="H - 8" text-anchor="middle" class="bd-chu">{{ n.nhan }}</text>
        </g>
        <path :d="duong('keHoach')" class="bd-kh" fill="none" />
        <path :d="duong('thucTe')" class="bd-tt" fill="none" />
        <text v-for="n in nhanCuoi" :key="n.k" :x="x(n.i) + 8" :y="n.yNhan" class="bd-chu text-[11px]">
          {{ t(n.k === 'keHoach' ? 'dinhBienMua.keHoach.keHoach' : 'dinhBienMua.keHoach.thucTe') }}
        </text>
        <g v-if="hover !== null && diemHover">
          <line :x1="x(hover)" :x2="x(hover)" :y1="T" :y2="T + cao" class="bd-truc" />
          <circle v-if="diemHover.keHoach != null" :cx="x(hover)" :cy="y(diemHover.keHoach)" r="4" class="bd-diem-kh" />
          <circle v-if="diemHover.thucTe != null" :cx="x(hover)" :cy="y(diemHover.thucTe)" r="4" class="bd-diem-tt" />
        </g>
      </svg>
      <div
        v-if="hover !== null && diemHover"
        class="pointer-events-none absolute top-1 rounded-md border border-stroke bg-card px-3 py-2 text-xs shadow-lg"
        :style="{ left: `${Math.min(70, (x(hover) / W) * 100)}%` }"
      >
        <div class="font-semibold text-fg">{{ dinhDangNgay(diemHover.ngay) }}</div>
        <div class="tabular-nums text-fg-muted">{{ t('dinhBienMua.keHoach.keHoach') }}: <span class="text-fg">{{ so(diemHover.keHoach) }}</span></div>
        <div class="tabular-nums text-fg-muted">{{ t('dinhBienMua.keHoach.thucTe') }}: <span class="text-fg">{{ so(diemHover.thucTe) }}</span></div>
      </div>
    </div>
  </figure>
</template>

<style scoped>
.bd-root { --series-1: #257de0; --series-2: #f47230; }
:global(.dark) .bd-root { --series-1: #338ced; --series-2: #e76624; }
.bd-kh { stroke: var(--series-1); stroke-width: 2; stroke-linejoin: round; stroke-linecap: round; }
.bd-tt { stroke: var(--series-2); stroke-width: 2; stroke-dasharray: 5 4; stroke-linejoin: round; stroke-linecap: round; }
.bd-luoi { stroke: var(--color-stroke, rgba(0, 0, 0, 0.08)); stroke-width: 1; }
.bd-truc { stroke: var(--color-fg-muted, #666); stroke-width: 1; stroke-dasharray: 2 3; }
.bd-chu { fill: var(--color-fg-muted, #666); }
.bd-diem-kh { fill: var(--series-1); stroke: var(--color-card, #fff); stroke-width: 2; }
.bd-diem-tt { fill: var(--series-2); stroke: var(--color-card, #fff); stroke-width: 2; }
</style>
