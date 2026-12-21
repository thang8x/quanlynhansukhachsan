<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Ban, CheckCheck, CirclePause, CirclePlay, Pencil, Send, Undo2, UserPlus, XCircle, Archive } from 'lucide-vue-next'
import { WinButton } from '@/components/ui'
import DialogYKien from './DialogYKien.vue'
import FormPhieuNhuCau from './FormPhieuNhuCau.vue'
import { useQuyen } from '@/composables/useQuyen'
import { useGhiPhieuNhuCau, type HanhDongPhieu } from '@/composables/useTuyenDung'
import type { PhieuNhuCauFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/** Thanh hành động chi tiết phiếu – nút theo `hanhDongDuocPhep` (máy trạng thái + vai trò, D10). */
const props = defineProps<{ phieu: PhieuNhuCauFieldsFragment; soHoSoDangMo: number }>()
const emit = defineEmits<{ themHoSo: [] }>()
const { t } = useI18n()
const { coQuyen } = useQuyen()
const thongBao = useThongBaoStore()
const { dangLuu, xuLyAsync } = useGhiPhieuNhuCau()

const duoc = computed(() => new Set(props.phieu.hanhDongDuocPhep))
const duocThemHoSo = computed(() => props.phieu.trangThai === 'DANG_TUYEN' && coQuyen('TUYEN_DUNG.QUAN_LY'))
const moSua = ref(false)

/** Hành động cần dialog ý kiến – cấu hình theo nghiệp vụ (BR-20: trả lại / từ chối / hủy bắt buộc). */
interface CauHinhDialog { tieuDe: string; moTa?: string; batBuoc: boolean; nguyHiem: boolean }
const dialog = ref<{ hanhDong: HanhDongPhieu; cauHinh: CauHinhDialog } | null>(null)
const moDialog = computed({ get: () => dialog.value !== null, set: (v) => { if (!v) dialog.value = null } })

function cauHinh(h: HanhDongPhieu): CauHinhDialog | null {
  switch (h) {
    case 'TRA_LAI': return { tieuDe: t('tuyenDung.phieu.dialog.traLai'), moTa: t('tuyenDung.phieu.dialog.moTaTraLai'), batBuoc: true, nguyHiem: false }
    case 'TU_CHOI': return { tieuDe: t('tuyenDung.phieu.dialog.tuChoi'), moTa: t('tuyenDung.phieu.dialog.moTaTuChoi'), batBuoc: true, nguyHiem: true }
    case 'HUY': return { tieuDe: t('tuyenDung.phieu.dialog.huy'), moTa: t('thongBao.Q5001'), batBuoc: true, nguyHiem: true }
    case 'DONG': return { tieuDe: t('tuyenDung.phieu.dialog.dong'), moTa: props.soHoSoDangMo > 0 ? t('thongBao.Q5002', { so: props.soHoSoDangMo }) : undefined, batBuoc: false, nguyHiem: false }
    case 'TAM_DUNG': return { tieuDe: t('tuyenDung.phieu.dialog.tamDung'), batBuoc: false, nguyHiem: false }
    default: return null
  }
}

async function thucHien(h: HanhDongPhieu, yKien: string | null): Promise<void> {
  const kq = await xuLyAsync(h, props.phieu, yKien)
  thongBao.thanhCong(h === 'GUI' ? t('thongBao.N5003') : t('thongBao.N5004', { trangThai: t(`tuyenDung.enum.trangThaiPhieu.${kq.trangThai}`) }))
}

async function bam(h: HanhDongPhieu): Promise<void> {
  const ch = cauHinh(h)
  if (ch) {
    dialog.value = { hanhDong: h, cauHinh: ch }
    return
  }
  try {
    await thucHien(h, null)
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}

const NUT: { h: HanhDongPhieu; nhan: string; icon: typeof Send; chinh?: boolean }[] = [
  { h: 'GUI', nhan: 'gui', icon: Send, chinh: true },
  { h: 'THAM_DINH_DAT', nhan: 'thamDinhDat', icon: CheckCheck, chinh: true },
  { h: 'DUYET', nhan: 'duyet', icon: CheckCheck, chinh: true },
  { h: 'MO_LAI', nhan: 'moLai', icon: CirclePlay, chinh: true },
  { h: 'TRA_LAI', nhan: 'traLai', icon: Undo2 },
  { h: 'TAM_DUNG', nhan: 'tamDung', icon: CirclePause },
  { h: 'DONG', nhan: 'dong', icon: Archive },
  { h: 'TU_CHOI', nhan: 'tuChoi', icon: XCircle },
  { h: 'HUY', nhan: 'huy', icon: Ban },
]
const nutHien = computed(() => NUT.filter((n) => duoc.value.has(n.h)))
</script>

<template>
  <div class="flex flex-wrap items-center gap-2">
    <WinButton v-if="duocThemHoSo" variant="accent" :icon="UserPlus" @click="emit('themHoSo')">{{ t('tuyenDung.phieu.hanhDong.themHoSo') }}</WinButton>
    <WinButton
      v-for="n in nutHien" :key="n.h" :variant="n.chinh ? 'accent' : n.h === 'HUY' || n.h === 'TU_CHOI' ? 'subtle' : 'standard'"
      :icon="n.icon" :loading="dangLuu && !dialog" @click="bam(n.h)"
    >
      {{ t(`tuyenDung.phieu.hanhDong.${n.nhan}`) }}
    </WinButton>
    <WinButton v-if="duoc.has('CAP_NHAT')" :icon="Pencil" @click="moSua = true">{{ t('tuyenDung.phieu.hanhDong.sua') }}</WinButton>
  </div>

  <FormPhieuNhuCau v-model:open="moSua" :phieu="props.phieu" />
  <DialogYKien
    v-if="dialog" v-model:open="moDialog" :title="dialog.cauHinh.tieuDe" :mo-ta="dialog.cauHinh.moTa"
    :xac-nhan="dialog.cauHinh.tieuDe" :bat-buoc="dialog.cauHinh.batBuoc" :tone="dialog.cauHinh.nguyHiem ? 'danger' : 'default'"
    :thuc-hien="(y) => thucHien(dialog!.hanhDong, y)"
  />
</template>
