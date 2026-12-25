<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Ban, Check, ClockCheck, Hourglass, X } from 'lucide-vue-next'
import { WinButton, WinDialog, WinInfoBar, WinTextArea } from '@/components/ui'
import HopThoaiXacNhanGioOT from './HopThoaiXacNhanGioOT.vue'
import type { XuLyLoi } from '@/composables/useDonNghi'
import { useThaoTacPhieuOT, type PhieuTomTat } from '@/composables/usePhieuOT'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Nút thao tác trên một phiếu OT (module-4/05 §1, §3.5) – hiện theo `thaoTac.*` do backend quyết định (vẫn kiểm lại).
 * Duyệt / từ chối / hủy dùng một hộp thoại có ô ý kiến / lý do (từ chối bắt buộc; hủy phiếu đã xác nhận giờ bắt buộc);
 * xác nhận giờ có hộp thoại riêng. Mutation riêng của phiếu OT (quyết định 2026-12-25). Đổi sang nghỉ bù (4E): chỉ xác nhận.
 */
type CheDo = 'duyet' | 'tuChoi' | 'huy' | 'doiNghiBu'
const props = defineProps<{ phieu: PhieuTomTat; size?: 'sm' | 'md' }>()
const emit = defineEmits<{ daXuLy: [] }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const thaoTac = useThaoTacPhieuOT()

const cheDo = ref<CheDo | null>(null)
const vanBan = ref('')
const loi = ref('')
const moHopThoai = computed({ get: () => cheDo.value !== null, set: (v) => { if (!v) cheDo.value = null } })
const moXacNhanGio = ref(false)
const tt = computed(() => props.phieu.thaoTac)
const coNut = computed(() => tt.value.duyet || tt.value.tuChoi || tt.value.huy || tt.value.xacNhanGio || tt.value.doiNghiBu)

const CAU_HINH: Record<CheDo, { tieuDe: () => string; thongDiep: () => string; nhan: () => string; batBuoc: () => boolean; nguyHiem: boolean }> = {
  duyet: {
    tieuDe: () => t('tangCa.thaoTac.tieuDeDuyet', { nv: props.phieu.nhanVien.hoTen }), thongDiep: () => '',
    nhan: () => t('donTu.thaoTac.duyet'), batBuoc: () => false, nguyHiem: false,
  },
  tuChoi: {
    tieuDe: () => t('tangCa.thaoTac.tieuDeTuChoi'), thongDiep: () => t('thongBao.Q7003', { nv: props.phieu.nhanVien.hoTen }),
    nhan: () => t('donTu.thaoTac.tuChoi'), batBuoc: () => true, nguyHiem: true,
  },
  huy: {
    tieuDe: () => t('tangCa.thaoTac.tieuDeHuy'), thongDiep: () => t('tangCa.thaoTac.xacNhanHuy', { id: props.phieu.id }),
    nhan: () => t('tangCa.thaoTac.huy'), batBuoc: () => props.phieu.daXacNhanGio, nguyHiem: true,
  },
  doiNghiBu: {
    tieuDe: () => t('tangCa.thaoTac.tieuDeDoiNghiBu'), thongDiep: () => t('tangCa.thaoTac.xacNhanDoiNghiBu'),
    nhan: () => t('tangCa.thaoTac.doiNghiBu'), batBuoc: () => false, nguyHiem: false,
  },
}
const THONG_BAO: Record<CheDo, string> = {
  duyet: 'thongBao.N7002', tuChoi: 'thongBao.N7004', huy: 'thongBao.N7005', doiNghiBu: 'thongBao.N7009',
}
const cauHinh = computed(() => (cheDo.value ? CAU_HINH[cheDo.value] : null))

function mo(c: CheDo): void {
  cheDo.value = c
  vanBan.value = ''
  loi.value = ''
}

/** Xung đột phiên bản ⇒ báo và tải lại; còn lại hiện trong hộp thoại hoặc toast. */
const xuLyLoi: XuLyLoi = (e, datLoi) => {
  const l = chuanHoaLoi(e)
  if (l.ma === 'DU_LIEU_DA_THAY_DOI') {
    thongBao.canhBao(t('donTu.thaoTac.doiDuoc'))
    cheDo.value = null
    moXacNhanGio.value = false
    emit('daXuLy')
  } else if (datLoi) datLoi(l.message)
  else thongBao.loi(l.message)
}

async function xacNhan(): Promise<void> {
  const c = cheDo.value
  if (!c) return
  if (CAU_HINH[c].batBuoc() && !vanBan.value.trim()) {
    loi.value = t('thongBao.E7026')
    return
  }
  const { id, rowVersion } = props.phieu
  try {
    if (c === 'duyet') {
      const kq = await thaoTac.duyetAsync(id, rowVersion, vanBan.value)
      if (kq.canhBao.includes('W7001')) thongBao.canhBao(t('thongBao.W7001'))
    } else if (c === 'tuChoi') await thaoTac.tuChoiAsync(id, rowVersion, vanBan.value)
    else if (c === 'huy') await thaoTac.huyAsync(id, rowVersion, vanBan.value)
    else await thaoTac.doiNghiBuAsync(id, rowVersion)
    thongBao.thanhCong(t(THONG_BAO[c]))
    cheDo.value = null
    emit('daXuLy')
  } catch (e) {
    xuLyLoi(e, (m) => (loi.value = m))
  }
}
</script>

<template>
  <div v-if="coNut" class="flex flex-wrap gap-2">
    <WinButton v-if="tt.duyet" variant="accent" :size="props.size" :icon="Check" @click="mo('duyet')">{{ t('donTu.thaoTac.duyet') }}</WinButton>
    <WinButton v-if="tt.tuChoi" :size="props.size" :icon="X" @click="mo('tuChoi')">{{ t('donTu.thaoTac.tuChoi') }}</WinButton>
    <WinButton v-if="tt.xacNhanGio" variant="accent" :size="props.size" :icon="ClockCheck" @click="moXacNhanGio = true">
      {{ t('tangCa.thaoTac.xacNhanGio') }}
    </WinButton>
    <WinButton v-if="tt.doiNghiBu" :size="props.size" :icon="Hourglass" @click="mo('doiNghiBu')">
      {{ t('tangCa.thaoTac.doiNghiBu') }}
    </WinButton>
    <WinButton v-if="tt.huy" variant="subtle" :size="props.size" :icon="Ban" @click="mo('huy')">{{ t('tangCa.thaoTac.huy') }}</WinButton>
  </div>

  <WinDialog
    v-if="cauHinh" v-model:open="moHopThoai" :title="cauHinh.tieuDe()" :confirm-text="cauHinh.nhan()" :cancel-text="t('chung.dong')"
    :tone="cauHinh.nguyHiem ? 'danger' : 'default'" :loading="thaoTac.dangLuu.value" @confirm="xacNhan"
  >
    <div class="flex flex-col gap-3">
      <p v-if="cauHinh.thongDiep()" class="text-fg-muted">{{ cauHinh.thongDiep() }}</p>
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <WinTextArea
        v-if="cheDo !== 'doiNghiBu'" v-model="vanBan" :label="cheDo === 'duyet' ? t('donTu.thaoTac.yKien') : t('donTu.thaoTac.lyDo')"
        :required="cauHinh.batBuoc()" :maxlength="500" :rows="3"
      />
    </div>
  </WinDialog>
  <HopThoaiXacNhanGioOT
    v-if="moXacNhanGio" v-model:open="moXacNhanGio" :phieu="props.phieu" :xu-ly-loi="xuLyLoi" @da-xu-ly="emit('daXuLy')"
  />
</template>
