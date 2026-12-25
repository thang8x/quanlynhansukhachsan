<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Check, GripVertical } from 'lucide-vue-next'
import { WinSpinner } from '@/components/ui'
import type { DonTrenLich } from '@/composables/useLichNghiPhep'
import { useKeoThaDon } from '@/composables/useKeoThaDon'
import { useMoTaDon } from '@/composables/useMoTaDon'
import type { LoaiNghi } from '@/graphql/generated/graphql'
import { laDaDong } from '@/utils/donNghi'
import { keoMepDuoc, type KhoangDon } from '@/utils/keoThaDon'

/**
 * Thanh đơn trên Gantt (module-4/05 §3.11): màu theo nhóm loại nghỉ + luôn kèm chữ; đã duyệt nền đặc ✓; chờ duyệt viền
 * nét đứt + tay kéo ⠿ khi `doiThoiGian`. Vị trí theo nửa ngày (sáng = nửa trái, chiều = nửa phải), cắt theo khung lưới.
 */
const props = defineProps<{ don: DonTrenLich; ngayGoc: string; soNua: number; rongNgayPx: number; dangCho: boolean }>()
const emit = defineEmits<{ chon: []; doi: [khoang: KhoangDon] }>()
const { t } = useI18n()
const { soLuong } = useMoTaDon()

const MAU: Record<LoaiNghi, string> = {
  PHEP_NAM: 'bg-accent-soft text-accent border-accent',
  NGHI_BU: 'bg-info-bg text-info-fg border-info-fg',
  NGHI_LE: 'bg-brass-bg text-brass-fg border-brass-fg',
  VIEC_RIENG_CO_LUONG: 'bg-brass-bg text-brass-fg border-brass-fg',
  OM_DAU: 'bg-success-bg text-success-fg border-success-fg',
  THAI_SAN: 'bg-success-bg text-success-fg border-success-fg',
  KHONG_LUONG: 'bg-subtle-hover text-fg-muted border-stroke-strong',
}
const donVi = computed(() => props.don.loaiNghiPhep.donViToiThieu)
const keoDuoc = computed(() => props.don.doiThoiGian && !props.dangCho)
const keo = useKeoThaDon({
  khoang: () => props.don, ngayGoc: () => props.ngayGoc, donVi, rongNgayPx: () => props.rongNgayPx, batKeo: keoDuoc,
  ketThuc: (k) => emit('doi', k),
})

const nua = computed(() => props.rongNgayPx / 2)
const hien = computed(() => {
  const a = Math.max(0, keo.viTri.value.batDau)
  const b = Math.min(props.soNua - 1, keo.viTri.value.ketThuc)
  return { left: a * nua.value, width: Math.max(nua.value, (b - a + 1) * nua.value) }
})
const daDuyet = computed(() => props.don.trangThai === 'DA_DUYET')
const nhan = computed(() => t('donTu.lich.the', {
  loai: props.don.loaiNghiPhep.ten, so: soLuong(props.don), trangThai: t(`donTu.trangThai.${props.don.trangThai}`),
}))

function onKeydown(e: KeyboardEvent): void {
  if (keo.phim(e)) { e.preventDefault(); return }
  if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); emit('chon') }
}
function onClick(): void {
  if (keo.daDiChuyen.value) { keo.daDiChuyen.value = false; return }
  emit('chon')
}
</script>

<template>
  <div
    role="button" tabindex="0" :aria-label="nhan" :title="nhan"
    class="absolute top-1 flex h-7 items-center gap-1 overflow-hidden rounded border px-1 text-xs font-semibold outline-none transition-shadow focus-visible:ring-2 focus-visible:ring-accent"
    :class="[
      MAU[props.don.loaiNghiPhep.nhom],
      daDuyet ? 'border-transparent' : 'border-dashed bg-[repeating-linear-gradient(135deg,transparent_0_6px,rgb(0_0_0/0.04)_6px_12px)]',
      laDaDong(props.don.trangThai) ? 'opacity-40' : '',
      keo.dangKeo.value ? 'z-20 shadow-flyout' : 'z-10',
      keoDuoc ? 'cursor-grab' : 'cursor-pointer',
    ]"
    :style="{ left: `${hien.left}px`, width: `${hien.width - 2}px` }"
    @pointerdown="keo.batDau($event, 'than')" @pointermove="keo.diChuyen" @pointerup="keo.xong" @pointercancel="keo.huy"
    @click="onClick" @keydown="onKeydown"
  >
    <span
      v-if="keoDuoc && keoMepDuoc(donVi)" class="absolute inset-y-0 left-0 w-1.5 cursor-ew-resize" aria-hidden="true"
      @pointerdown="keo.batDau($event, 'trai')"
    />
    <GripVertical v-if="keoDuoc" :size="12" :stroke-width="1.75" class="shrink-0" aria-hidden="true" />
    <Check v-else-if="daDuyet" :size="12" :stroke-width="2.25" class="shrink-0" aria-hidden="true" />
    <span class="truncate">{{ props.don.loaiNghiPhep.ten }} · {{ soLuong(props.don) }}</span>
    <WinSpinner v-if="props.dangCho" size="sm" class="ml-auto" />
    <span
      v-if="keoDuoc && keoMepDuoc(donVi)" class="absolute inset-y-0 right-0 w-1.5 cursor-ew-resize" aria-hidden="true"
      @pointerdown="keo.batDau($event, 'phai')"
    />
  </div>
</template>
