<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Ban, CheckCheck, FilePlus2, Pencil, Send, ThumbsDown, ThumbsUp, Undo2 } from 'lucide-vue-next'
import { WinBadge, WinButton, WinEmptyState, WinInfoBar } from '@/components/ui'
import DialogYKien from './DialogYKien.vue'
import FormDeNghi from './FormDeNghi.vue'
import { useQuyTrinhTuyenDung } from '@/composables/useQuyTrinhTuyenDung'
import type { DeNghiFieldsFragment, HanhDongTuyenDung } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay, dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'
import { MAU_TRANG_THAI_DE_NGHI } from '@/utils/tuyenDung'

/** Tab Đề nghị (F2E.4): các lần đề nghị, nút theo `hanhDongDuocPhep`; phản hồi của ứng viên. */
const props = defineProps<{ hoSoId: number; deNghi: readonly DeNghiFieldsFragment[]; duocLap: boolean; macDinh: { boPhanId: number; chucDanhId: number } }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const q = useQuyTrinhTuyenDung()

const dsMoiTruoc = computed(() => [...props.deNghi].reverse())
const moForm = ref(false)
const dangSua = ref<DeNghiFieldsFragment | null>(null)
function lap(d: DeNghiFieldsFragment | null): void {
  dangSua.value = d
  moForm.value = true
}

type Dialog = { d: DeNghiFieldsFragment; h: HanhDongTuyenDung }
const dialog = ref<Dialog | null>(null)
const moDialog = computed({ get: () => dialog.value !== null, set: (v) => { if (!v) dialog.value = null } })
const cauHinh = computed(() => {
  switch (dialog.value?.h) {
    case 'TRA_LAI': return { tieuDe: t('tuyenDung.deNghi.dialog.traLai'), batBuoc: true, nguyHiem: false, moTa: undefined }
    case 'HUY': return { tieuDe: t('tuyenDung.deNghi.dialog.huy'), batBuoc: false, nguyHiem: true, moTa: t('thongBao.Q5005') }
    case 'TU_CHOI': return { tieuDe: t('tuyenDung.deNghi.dialog.tuChoi'), batBuoc: false, nguyHiem: true, moTa: t('tuyenDung.deNghi.dialog.moTaTuChoi') }
    default: return { tieuDe: t('tuyenDung.deNghi.dialog.dongY'), batBuoc: false, nguyHiem: false, moTa: t('tuyenDung.deNghi.dialog.moTaDongY') }
  }
})

async function thucHien(dl: Dialog, yKien: string | null): Promise<void> {
  if (dl.h === 'TRA_LAI') await q.traLaiDeNghiAsync(dl.d, yKien ?? '')
  else if (dl.h === 'HUY') await q.huyDeNghiAsync(dl.d, yKien)
  else await q.phanHoiAsync(dl.d, dl.h === 'GHI_NHAN_PHAN_HOI', yKien)
  thongBao.thanhCong(dl.h === 'GHI_NHAN_PHAN_HOI' || dl.h === 'TU_CHOI' ? t('thongBao.N5016') : t('thongBao.N5014'))
}
async function nhanh(d: DeNghiFieldsFragment, h: 'GUI' | 'DUYET'): Promise<void> {
  try {
    const kq = h === 'GUI' ? await q.guiDeNghiAsync(d) : await q.duyetDeNghiAsync(d)
    thongBao.thanhCong(t('thongBao.N5015', { trangThai: t(`tuyenDung.enum.trangThaiDeNghi.${kq.trangThai}`) }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
const lyDo = (d: DeNghiFieldsFragment) => d.lyDoCanDuyet.map((x) => t(`tuyenDung.deNghi.lyDoCanDuyet.${x}`)).join('; ')
</script>

<template>
  <div class="flex flex-col gap-4">
    <div v-if="props.duocLap" class="flex justify-end">
      <WinButton variant="accent" :icon="FilePlus2" @click="lap(null)">{{ t('tuyenDung.deNghi.lapDeNghi') }}</WinButton>
    </div>
    <WinEmptyState v-if="props.deNghi.length === 0" compact :title="t('tuyenDung.deNghi.rong')" />
    <article v-for="d in dsMoiTruoc" :key="d.id" class="win-layer flex flex-col gap-3 p-4" :class="d.trangThai === 'DA_HUY' ? 'opacity-60' : ''">
      <header class="flex flex-wrap items-center gap-2">
        <h3 class="font-semibold text-fg">{{ t('tuyenDung.deNghi.lan', { so: d.lanDeNghi }) }}</h3>
        <WinBadge :variant="MAU_TRANG_THAI_DE_NGHI[d.trangThai]" dot>{{ t(`tuyenDung.enum.trangThaiDeNghi.${d.trangThai}`) }}</WinBadge>
        <span class="ml-auto text-sm text-fg-muted">{{ d.chucDanh.ten }}, {{ d.boPhan.ten }}</span>
      </header>
      <WinInfoBar v-if="d.canDuyet && (d.trangThai === 'NHAP' || d.trangThai === 'CHO_DUYET')" severity="warning" :message="t('thongBao.W5003', { lyDo: lyDo(d) })" />
      <dl class="grid gap-x-6 gap-y-2 text-sm sm:grid-cols-3">
        <div><dt class="text-xs text-fg-muted">{{ t('tuyenDung.deNghi.truong.luongChinhThuc') }}</dt><dd class="text-lg font-semibold tabular-nums text-fg">{{ dinhDangTien(d.luongChinhThuc) }}</dd></div>
        <div><dt class="text-xs text-fg-muted">{{ t('tuyenDung.deNghi.truong.luongThuViec') }}</dt><dd class="tabular-nums text-fg">{{ dinhDangTien(d.luongThuViec) }}</dd></div>
        <div><dt class="text-xs text-fg-muted">{{ t('tuyenDung.deNghi.truong.soNgayThuViec') }}</dt><dd class="tabular-nums text-fg">{{ d.soNgayThuViec }}</dd></div>
        <div><dt class="text-xs text-fg-muted">{{ t('tuyenDung.deNghi.truong.ngayVaoLamDuKien') }}</dt><dd class="tabular-nums text-fg">{{ dinhDangNgay(d.ngayVaoLamDuKien) }}</dd></div>
        <div><dt class="text-xs text-fg-muted">{{ t('tuyenDung.deNghi.truong.hanPhanHoi') }}</dt><dd class="tabular-nums text-fg">{{ dinhDangNgay(d.hanPhanHoi) }}</dd></div>
        <div v-if="d.capBac"><dt class="text-xs text-fg-muted">{{ t('tuyenDung.deNghi.truong.capBacId') }}</dt><dd class="text-fg">{{ t('chung.capBac', { bac: d.capBac.bac, ten: d.capBac.ten }) }}</dd></div>
      </dl>
      <p v-if="d.ghiChu" class="text-sm text-fg-muted">{{ d.ghiChu }}</p>
      <footer v-if="d.hanhDongDuocPhep.length" class="flex flex-wrap gap-2 border-t border-stroke pt-3">
        <WinButton v-if="d.hanhDongDuocPhep.includes('GUI')" variant="accent" size="sm" :icon="Send" :loading="q.dangLuu.value" @click="nhanh(d, 'GUI')">{{ t('tuyenDung.deNghi.hanhDong.gui') }}</WinButton>
        <WinButton v-if="d.hanhDongDuocPhep.includes('DUYET')" variant="accent" size="sm" :icon="CheckCheck" :loading="q.dangLuu.value" @click="nhanh(d, 'DUYET')">{{ t('tuyenDung.deNghi.hanhDong.duyet') }}</WinButton>
        <WinButton v-if="d.hanhDongDuocPhep.includes('GHI_NHAN_PHAN_HOI')" variant="accent" size="sm" :icon="ThumbsUp" @click="dialog = { d, h: 'GHI_NHAN_PHAN_HOI' }">{{ t('tuyenDung.deNghi.hanhDong.dongY') }}</WinButton>
        <WinButton v-if="d.hanhDongDuocPhep.includes('TU_CHOI')" size="sm" :icon="ThumbsDown" @click="dialog = { d, h: 'TU_CHOI' }">{{ t('tuyenDung.deNghi.hanhDong.tuChoi') }}</WinButton>
        <WinButton v-if="d.hanhDongDuocPhep.includes('CAP_NHAT')" size="sm" :icon="Pencil" @click="lap(d)">{{ t('tuyenDung.deNghi.hanhDong.sua') }}</WinButton>
        <WinButton v-if="d.hanhDongDuocPhep.includes('TRA_LAI')" size="sm" :icon="Undo2" @click="dialog = { d, h: 'TRA_LAI' }">{{ t('tuyenDung.deNghi.hanhDong.traLai') }}</WinButton>
        <WinButton v-if="d.hanhDongDuocPhep.includes('HUY')" size="sm" variant="subtle" :icon="Ban" @click="dialog = { d, h: 'HUY' }">{{ t('tuyenDung.deNghi.hanhDong.huy') }}</WinButton>
      </footer>
    </article>
  </div>
  <FormDeNghi v-model:open="moForm" :ho-so-id="props.hoSoId" :de-nghi="dangSua" :mac-dinh="props.macDinh" />
  <DialogYKien
    v-if="dialog" v-model:open="moDialog" :title="cauHinh.tieuDe" :mo-ta="cauHinh.moTa" :xac-nhan="cauHinh.tieuDe"
    :bat-buoc="cauHinh.batBuoc" :tone="cauHinh.nguyHiem ? 'danger' : 'default'" :thuc-hien="(y) => thucHien(dialog!, y)"
  />
</template>
