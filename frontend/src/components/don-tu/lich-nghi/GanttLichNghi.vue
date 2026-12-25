<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import TheDonGantt from './TheDonGantt.vue'
import type { DonTrenLich, HangLich } from '@/composables/useLichNghiPhep'
import type { LoaiNgayLich } from '@/graphql/generated/graphql'
import { dinhDangSo } from '@/utils/dinhDang'
import { thuCuaNgay } from '@/utils/donNghi'
import type { KhoangDon } from '@/utils/keoThaDon'

/**
 * Lưới Gantt NV × ngày (module-4/05 §3.11): cột trái cố định (tên, bộ phận, phép còn), nền lễ theo cột, nghỉ tuần /
 * ngoài HĐ theo từng hàng, đường "Hôm nay", hàng tổng "Số người nghỉ" (ô vượt ngưỡng tô cảnh báo).
 * Bấm ô trống ⇒ `chonO` (trang quyết định có mở form gửi đơn hay không).
 */
const RONG_NGAY = 40
const props = defineProps<{
  hang: HangLich[]
  ngay: string[]
  ngayLe: Map<string, string>
  tongTheoNgay: Map<string, { soNguoi: number; vuotNguong: boolean }>
  homNay: string
  dangCho: ReadonlySet<number>
}>()
const emit = defineEmits<{
  chonDon: [id: number]
  doiDon: [don: DonTrenLich, nhanVienId: number, khoang: KhoangDon]
  chonO: [nhanVienId: number, ngay: string]
}>()
const { t } = useI18n()

const ngayGoc = computed(() => props.ngay[0] ?? props.homNay)
const soNua = computed(() => props.ngay.length * 2)
const cotLuoi = computed(() => `minmax(13rem, 15rem) repeat(${props.ngay.length}, ${RONG_NGAY}px)`)
const viTriHomNay = computed(() => props.ngay.indexOf(props.homNay))
const laCuoiTuan = (d: string) => [0, 6].includes(thuCuaNgay(d))
const loaiNgayHang = (h: HangLich) => new Map<string, LoaiNgayLich>(h.ngayKhongLamViec.map((x) => [x.ngay, x.loai]))
const banDo = computed(() => new Map(props.hang.map((h) => [h.nhanVien.id, loaiNgayHang(h)])))

function nenO(nvId: number, d: string): string {
  if (props.ngayLe.has(d)) return 'bg-brass-bg/60'
  const loai = banDo.value.get(nvId)?.get(d)
  if (loai === 'KHONG_THUOC_NHAN_SU') return 'bg-[repeating-linear-gradient(135deg,transparent_0_4px,rgb(0_0_0/0.06)_4px_8px)]'
  if (loai === 'NGHI_TUAN' || loai === 'LE') return 'bg-subtle'
  return ''
}
</script>

<template>
  <div class="win-layer max-h-[70vh] overflow-auto" role="grid" :aria-rowcount="props.hang.length + 2" :aria-colcount="props.ngay.length + 1">
    <div class="grid min-w-max" :style="{ gridTemplateColumns: cotLuoi }">
      <!-- Hàng tiêu đề: thứ + ngày; lễ có tên khi rê chuột -->
      <div class="sticky left-0 top-0 z-30 border-b border-r border-stroke bg-card px-3 py-2 text-xs font-semibold text-fg-muted" role="columnheader">
        {{ t('donTu.lich.nhanVien') }}
      </div>
      <div
        v-for="d in props.ngay" :key="d" role="columnheader" :title="props.ngayLe.get(d)"
        class="sticky top-0 z-20 flex flex-col items-center border-b border-stroke bg-card py-1 text-xs tabular-nums"
        :class="[props.ngayLe.has(d) ? 'text-brass-fg' : laCuoiTuan(d) ? 'text-fg-subtle' : 'text-fg-muted', d === props.homNay ? 'font-semibold text-accent' : '']"
      >
        <span>{{ t(`nghiPhep.thu.${thuCuaNgay(d)}`) }}</span>
        <span>{{ d.slice(8, 10) }}</span>
      </div>

      <template v-for="h in props.hang" :key="h.nhanVien.id">
        <div class="sticky left-0 z-20 flex flex-col justify-center border-b border-r border-stroke bg-card px-3 py-1" role="rowheader">
          <span class="truncate text-sm text-fg">{{ h.nhanVien.hoTen }}</span>
          <span class="truncate text-xs text-fg-muted">
            {{ h.nhanVien.tenBoPhan }} · {{ t(`chung.nhomLaoDong.${h.nhomLaoDong}`).split(' (')[0] }}
            <template v-if="h.phepConLai != null"> · {{ t('donTu.lich.phepCon', { n: dinhDangSo(h.phepConLai) }) }}</template>
          </span>
        </div>
        <div class="relative h-9 border-b border-stroke" :style="{ gridColumn: `span ${props.ngay.length}` }" role="gridcell">
          <div class="absolute inset-0 flex">
            <button
              v-for="d in props.ngay" :key="d" type="button" tabindex="-1" :aria-label="`${h.nhanVien.hoTen} ${d}`"
              class="h-full shrink-0 border-r border-stroke/40 transition-colors duration-150 hover:bg-subtle-hover"
              :class="nenO(h.nhanVien.id, d)" :style="{ width: `${RONG_NGAY}px` }"
              @click="emit('chonO', h.nhanVien.id, d)"
            />
          </div>
          <span
            v-if="viTriHomNay >= 0" class="pointer-events-none absolute inset-y-0 z-0 w-px bg-accent/60" aria-hidden="true"
            :style="{ left: `${viTriHomNay * RONG_NGAY + RONG_NGAY / 2}px` }"
          />
          <TheDonGantt
            v-for="don in h.don" :key="don.id" :don="don" :ngay-goc="ngayGoc" :so-nua="soNua" :rong-ngay-px="RONG_NGAY"
            :dang-cho="props.dangCho.has(don.id)" @chon="emit('chonDon', don.id)" @doi="emit('doiDon', don, h.nhanVien.id, $event)"
          />
        </div>
      </template>

      <!-- Hàng tổng -->
      <div class="sticky bottom-0 left-0 z-30 border-r border-t border-stroke bg-card px-3 py-2 text-xs font-semibold text-fg-muted" role="rowheader">
        {{ t('donTu.lich.soNguoiNghi') }}
      </div>
      <div
        v-for="d in props.ngay" :key="`tong-${d}`" role="gridcell"
        class="sticky bottom-0 z-20 border-t border-stroke py-2 text-center text-xs tabular-nums"
        :class="props.tongTheoNgay.get(d)?.vuotNguong ? 'bg-warning-bg font-semibold text-warning-fg' : 'bg-card text-fg-muted'"
      >
        {{ props.tongTheoNgay.get(d)?.soNguoi || '' }}
      </div>
    </div>
  </div>
</template>
