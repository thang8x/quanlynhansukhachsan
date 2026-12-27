<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import OLich from './OLich.vue'
import type { LuoiLichQuery, NhomLaoDong } from '@/graphql/generated/graphql'
import { dinhDangNgay } from '@/utils/dinhDang'
import {
  caHienThi, caHopNhom, diChuyen, huongTuPhim, khoaO, mucNangNhat, thuTrongTuan, vung, type BanNhap, type ViTri,
} from '@/utils/luoiLich'

/**
 * Lưới lịch NV × ngày (module-5/05 §3.5): cột NV cố định, cuộn ngang theo ngày, hàng định biên cuối.
 * Bàn phím: mũi tên di chuyển, Shift + mũi tên chọn vùng, gõ mã ca để gán, Delete / Backspace xóa ca.
 */
type Luoi = NonNullable<LuoiLichQuery['lichLamViecBoPhan']>
export interface CaLuoi { id: number; ma: string; ten: string; laCaNghi: boolean; laCaHanhChinh?: boolean | null; mauHienThi?: string | null }
export interface OCanGan { nhanVienId: number; ngay: string; caDaLuu: number | null }

const props = defineProps<{ luoi: Luoi; ngay: readonly string[]; ca: readonly CaLuoi[]; banNhap: BanNhap; coTheSua: boolean }>()
const emit = defineEmits<{ gan: [o: OCanGan[], caId: number | null]; chon: [soO: number, nhom: NhomLaoDong[]] }>()
const { t } = useI18n()

const caTheoId = computed(() => new Map(props.ca.map((c) => [c.id, c])))
const caTheoMa = computed(() => new Map(props.ca.map((c) => [c.ma.toUpperCase(), c.id])))
const ngayLe = computed(() => new Map(props.luoi.ngayLe.map((x) => [x.ngay, x.ten])))
const kyChot = computed(() => new Set(props.luoi.kyDaChot))
const dinhBienCa = computed(() => [...new Set(props.luoi.dinhBien.map((d) => d.caId))])
const dinhBien = computed(() => new Map(props.luoi.dinhBien.map((d) => [`${d.caId}|${d.ngay}`, d])))
const luoiCot = computed(() => ({ gridTemplateColumns: `13rem repeat(${props.ngay.length}, minmax(2.5rem, 1fr))` }))

const viTri = ref<ViTri>({ hang: 0, cot: 0 })
const neo = ref<ViTri | null>(null)
const dangChon = computed(() => (neo.value ? vung(neo.value, viTri.value) : [viTri.value]))
const tapChon = computed(() => new Set(dangChon.value.map((v) => `${v.hang}|${v.cot}`)))

function oTai(v: ViTri): OCanGan | null {
  const h = props.luoi.hang[v.hang]
  const n = props.ngay[v.cot]
  if (!h || !n) return null
  return { nhanVienId: h.nhanVienId, ngay: n, caDaLuu: h.o[v.cot]?.caId ?? null }
}

function oSuaDuoc(v: ViTri): boolean {
  const o = props.luoi.hang[v.hang]?.o[v.cot]
  return props.coTheSua && !!o && o.trangThai !== 'DA_KHOA' && !kyChot.value.has(o.ngay)
}

function chonO(v: ViTri, mo: boolean): void {
  if (mo) neo.value ??= viTri.value
  else neo.value = null
  viTri.value = v
  baoChon()
}

function baoChon(): void {
  const nhom = dangChon.value.map((v) => props.luoi.hang[v.hang]?.nhomLaoDong).filter((n): n is NhomLaoDong => !!n)
  emit('chon', dangChon.value.length, nhom)
}

/** Bỏ qua ô mà ca không hợp nhóm lao động của hàng (RB-12) – BE vẫn chặn E8044. */
function hopNhom(v: ViTri, caId: number | null): boolean {
  const h = props.luoi.hang[v.hang]
  const ca = caId === null ? null : caTheoId.value.get(caId)
  const n = props.ngay[v.cot]
  return !ca || !h || !n || caHopNhom(ca, h.nhomLaoDong, ngayLe.value.has(n))
}

function gan(caId: number | null): void {
  const o = dangChon.value.filter((v) => oSuaDuoc(v) && hopNhom(v, caId)).map(oTai).filter((x): x is OCanGan => x !== null)
  if (o.length) emit('gan', o, caId)
}
defineExpose({ gan })
watch(() => props.luoi.hang, baoChon, { immediate: true })

let bo = ''
let hen: ReturnType<typeof setTimeout> | undefined
function phim(e: KeyboardEvent): void {
  const huong = huongTuPhim(e.key)
  if (huong) {
    e.preventDefault()
    chonO(diChuyen(viTri.value, huong, props.luoi.hang.length, props.ngay.length), e.shiftKey)
    return
  }
  if (e.key === 'Delete' || e.key === 'Backspace') { e.preventDefault(); gan(null); return }
  if (e.key === 'Escape') { neo.value = null; baoChon(); return }
  if (e.key.length !== 1 || e.ctrlKey || e.metaKey || e.altKey) return
  bo = (bo + e.key).toUpperCase()
  clearTimeout(hen)
  hen = setTimeout(() => (bo = ''), 700)
  const khop = caTheoMa.value.get(bo)
  if (khop !== undefined && ![...caTheoMa.value.keys()].some((m) => m !== bo && m.startsWith(bo))) { gan(khop); bo = '' }
}

const nenCot = (n: string) => (ngayLe.value.has(n) ? 'bg-brass-bg/60' : [0, 6].includes(thuTrongTuan(n)) ? 'bg-subtle' : '')
const nhanTrangThai = (tt: string | null | undefined) =>
  tt === 'NHAP' ? t('lich.o.nhap') : tt === 'DA_CONG_BO' ? t('lich.o.daCongBo') : tt === 'DA_KHOA' ? t('lich.o.daKhoa') : t('lich.o.trong')
const dichViPham = (v: { maThongBao: string }) => t(`thongBao.${v.maThongBao}` as never)
</script>

<template>
  <div class="overflow-auto rounded-lg border border-stroke bg-card" style="max-height: calc(100vh - 18rem)">
    <div
      role="grid" :aria-rowcount="luoi.hang.length + 1" :aria-colcount="ngay.length + 1" :aria-label="t('lich.tieuDe')"
      tabindex="0" class="grid min-w-max gap-px p-1 text-sm focus-visible:outline-2 focus-visible:outline-accent" :style="luoiCot"
      @keydown="phim"
    >
      <div role="columnheader" class="sticky left-0 top-0 z-30 flex items-end bg-card px-2 py-1 text-xs font-semibold text-fg-muted">
        {{ t('lich.cotNhanVien') }}
      </div>
      <div
        v-for="n in ngay" :key="n" role="columnheader" :title="ngayLe.get(n)"
        class="sticky top-0 z-20 flex flex-col items-center rounded-[4px] bg-card py-1 text-[11px] leading-tight" :class="nenCot(n)"
      >
        <span class="text-fg-muted">{{ t(`lich.thu.d${thuTrongTuan(n)}`) }}</span>
        <span class="font-semibold tabular-nums" :class="ngayLe.has(n) ? 'text-brass-fg' : 'text-fg'">{{ n.slice(8) }}</span>
      </div>

      <template v-for="(h, i) in luoi.hang" :key="h.nhanVienId">
        <div role="rowheader" class="sticky left-0 z-10 flex min-w-0 flex-col justify-center bg-card px-2 leading-tight">
          <span class="truncate text-fg">{{ h.hoTen }}</span>
          <span class="truncate text-[11px] text-fg-muted">
            {{ h.maNhanVien }} · {{ h.maKip ? t('lich.kip', { ma: h.maKip }) : t('lich.khongKip') }}<template v-if="h.laDieuDong"> · {{ t('lich.dieuDong') }}</template><template v-if="h.nhomLaoDong === 'BO'"> · {{ t('lich.khoiHanhChinh') }}</template>
          </span>
        </div>
        <div v-for="(o, j) in h.o" :key="o.ngay" :class="nenCot(o.ngay)" class="rounded-[4px]" @click="chonO({ hang: i, cot: j }, $event.shiftKey)">
          <OLich
            :ma="caTheoId.get(caHienThi(banNhap, h.nhanVienId, o.ngay, o.caId) ?? -1)?.ma ?? null"
            :mau="caTheoId.get(caHienThi(banNhap, h.nhanVienId, o.ngay, o.caId) ?? -1)?.mauHienThi ?? null"
            :la-ca-nghi="caTheoId.get(caHienThi(banNhap, h.nhanVienId, o.ngay, o.caId) ?? -1)?.laCaNghi ?? false"
            :trang-thai="o.trangThai ?? null" :thay-doi="khoaO(h.nhanVienId, o.ngay) in banNhap" :da-sua="o.daThayDoiSauCongBo"
            :nghi="!!o.nghiCoDon" :muc="khoaO(h.nhanVienId, o.ngay) in banNhap ? null : mucNangNhat(o.viPham)"
            :chon="viTri.hang === i && viTri.cot === j" :trong-vung="tapChon.has(`${i}|${j}`)"
            :khoa="o.trangThai === 'DA_KHOA' || kyChot.has(o.ngay)"
            :nhan="t('lich.o.moTa', { nv: h.hoTen, ngay: dinhDangNgay(o.ngay), ca: caTheoId.get(o.caId ?? -1)?.ma ?? t('lich.o.trong'), trangThai: nhanTrangThai(o.trangThai) })"
            :goi-y="[...(o.nguon === 'TU_DONG' ? [t('lich.tuDong.nguon')] : []), ...o.viPham.map(dichViPham)].join('\n')"
            :tu-dong="o.nguon === 'TU_DONG' && !(khoaO(h.nhanVienId, o.ngay) in banNhap)"
          />
        </div>
      </template>

      <template v-for="caId in dinhBienCa" :key="`db-${caId}`">
        <div class="sticky left-0 z-10 flex items-center bg-card px-2 text-xs font-semibold text-fg-muted">
          {{ t('lich.dinhBien', { ma: caTheoId.get(caId)?.ma ?? '' }) }}
        </div>
        <div
          v-for="n in ngay" :key="n" class="flex h-7 items-center justify-center rounded-[4px] text-[11px] tabular-nums"
          :class="(dinhBien.get(`${caId}|${n}`)?.soNguoi ?? 0) < (dinhBien.get(`${caId}|${n}`)?.toiThieu ?? 0) ? 'bg-warning-bg font-semibold text-warning-fg' : 'text-fg-muted'"
        >
          <template v-if="dinhBien.get(`${caId}|${n}`)">{{ dinhBien.get(`${caId}|${n}`)!.soNguoi }}/{{ dinhBien.get(`${caId}|${n}`)!.toiThieu }}</template>
        </div>
      </template>
    </div>
  </div>
</template>
