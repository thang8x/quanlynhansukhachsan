<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Ban, CalendarClock, Check, FileUp, Scissors, X } from 'lucide-vue-next'
import { WinButton, WinDialog, WinInfoBar, WinTextArea } from '@/components/ui'
import HopThoaiBoSungGiayTo from './HopThoaiBoSungGiayTo.vue'
import HopThoaiDoiThoiGian from './HopThoaiDoiThoiGian.vue'
import HopThoaiRutNgan from './HopThoaiRutNgan.vue'
import { useThaoTacDon, type DonTomTat, type XuLyLoi } from '@/composables/useDonNghi'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Nút thao tác trên một đơn (module-4/05 §1): chỉ hiện khi `thaoTac.*` = true (BE quyết định, vẫn kiểm lại).
 * Duyệt / từ chối / hủy dùng một hộp thoại có ô ý kiến / lý do; rút ngắn, bổ sung giấy tờ, đổi thời gian có hộp thoại riêng.
 */
type CheDo = 'duyet' | 'tuChoi' | 'huy'
const props = defineProps<{ don: DonTomTat; size?: 'sm' | 'md' }>()
const emit = defineEmits<{ daXuLy: [] }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const thaoTac = useThaoTacDon()

const cheDo = ref<CheDo | null>(null)
const vanBan = ref('')
const loi = ref('')
const moHopThoai = computed({ get: () => cheDo.value !== null, set: (v) => { if (!v) cheDo.value = null } })
const moRutNgan = ref(false)
const moBoSung = ref(false)
const moDoiThoiGian = ref(false)
const coNut = computed(() => Object.values(props.don.thaoTac).some((v) => v === true))

const CAU_HINH: Record<CheDo, { tieuDe: () => string; thongDiep: () => string; nhan: () => string; batBuoc: boolean; nguyHiem: boolean }> = {
  duyet: {
    tieuDe: () => t('donTu.thaoTac.tieuDeDuyet', { nv: props.don.nhanVien.hoTen }), thongDiep: () => '',
    nhan: () => t('donTu.thaoTac.duyet'), batBuoc: false, nguyHiem: false,
  },
  tuChoi: {
    tieuDe: () => t('donTu.thaoTac.tieuDeTuChoi'), thongDiep: () => t('thongBao.Q7003', { nv: props.don.nhanVien.hoTen }),
    nhan: () => t('donTu.thaoTac.tuChoi'), batBuoc: true, nguyHiem: true,
  },
  huy: {
    tieuDe: () => t('donTu.thaoTac.tieuDeHuy'), thongDiep: () => t('thongBao.Q7002', { ma: `#${props.don.id}` }),
    nhan: () => t('donTu.thaoTac.huy'), batBuoc: false, nguyHiem: true,
  },
}
const cauHinh = computed(() => (cheDo.value ? CAU_HINH[cheDo.value] : null))

function mo(c: CheDo): void {
  cheDo.value = c
  vanBan.value = ''
  loi.value = ''
}

/** Lỗi chung của mọi thao tác: xung đột phiên bản ⇒ báo và tải lại; còn lại hiện trong hộp thoại hoặc toast. */
const xuLyLoi: XuLyLoi = (e, datLoi) => {
  const l = chuanHoaLoi(e)
  if (l.ma === 'DU_LIEU_DA_THAY_DOI') {
    thongBao.canhBao(t('donTu.thaoTac.doiDuoc'))
    cheDo.value = null
    emit('daXuLy')
  } else if (datLoi) datLoi(l.message)
  else thongBao.loi(l.message)
}

async function xacNhan(): Promise<void> {
  const c = cheDo.value
  if (!c) return
  if (CAU_HINH[c].batBuoc && !vanBan.value.trim()) {
    loi.value = t('thongBao.E7026')
    return
  }
  const { id, rowVersion } = props.don
  try {
    if (c === 'duyet') await thaoTac.duyetAsync(id, rowVersion, vanBan.value)
    else if (c === 'tuChoi') await thaoTac.tuChoiAsync(id, rowVersion, vanBan.value)
    else await thaoTac.huyAsync(id, rowVersion, vanBan.value)
    thongBao.thanhCong(t(c === 'duyet' ? 'thongBao.N7002' : c === 'tuChoi' ? 'thongBao.N7004' : 'thongBao.N7005'))
    cheDo.value = null
    emit('daXuLy')
  } catch (e) {
    xuLyLoi(e, (m) => (loi.value = m))
  }
}
</script>

<template>
  <div v-if="coNut" class="flex flex-wrap gap-2">
    <WinButton v-if="props.don.thaoTac.duyet" variant="accent" :size="props.size" :icon="Check" @click="mo('duyet')">
      {{ t('donTu.thaoTac.duyet') }}
    </WinButton>
    <WinButton v-if="props.don.thaoTac.tuChoi" :size="props.size" :icon="X" @click="mo('tuChoi')">{{ t('donTu.thaoTac.tuChoi') }}</WinButton>
    <WinButton v-if="props.don.thaoTac.doiThoiGian" :size="props.size" :icon="CalendarClock" @click="moDoiThoiGian = true">
      {{ t('donTu.thaoTac.doiThoiGian') }}
    </WinButton>
    <WinButton v-if="props.don.thaoTac.rutNgan" :size="props.size" :icon="Scissors" @click="moRutNgan = true">
      {{ t('donTu.thaoTac.rutNgan') }}
    </WinButton>
    <WinButton v-if="props.don.thaoTac.boSungGiayTo" :size="props.size" :icon="FileUp" @click="moBoSung = true">
      {{ t('donTu.thaoTac.boSung') }}
    </WinButton>
    <WinButton v-if="props.don.thaoTac.huy" variant="subtle" :size="props.size" :icon="Ban" @click="mo('huy')">
      {{ t('donTu.thaoTac.huy') }}
    </WinButton>
  </div>

  <WinDialog
    v-if="cauHinh" v-model:open="moHopThoai" :title="cauHinh.tieuDe()" :confirm-text="cauHinh.nhan()" :cancel-text="t('chung.dong')"
    :tone="cauHinh.nguyHiem ? 'danger' : 'default'" :loading="thaoTac.dangLuu.value" @confirm="xacNhan"
  >
    <div class="flex flex-col gap-3">
      <p v-if="cauHinh.thongDiep()" class="text-fg-muted">{{ cauHinh.thongDiep() }}</p>
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <WinTextArea
        v-model="vanBan" :label="cheDo === 'duyet' ? t('donTu.thaoTac.yKien') : t('donTu.thaoTac.lyDo')"
        :required="cauHinh.batBuoc" :maxlength="500" :rows="3"
      />
    </div>
  </WinDialog>
  <HopThoaiRutNgan v-if="moRutNgan" v-model:open="moRutNgan" :don="props.don" :xu-ly-loi="xuLyLoi" @da-xu-ly="emit('daXuLy')" />
  <HopThoaiBoSungGiayTo v-if="moBoSung" v-model:open="moBoSung" :don="props.don" :xu-ly-loi="xuLyLoi" @da-xu-ly="emit('daXuLy')" />
  <HopThoaiDoiThoiGian
    v-if="moDoiThoiGian" v-model:open="moDoiThoiGian" :don="props.don" :xu-ly-loi="xuLyLoi" @da-xu-ly="emit('daXuLy')"
  />
</template>
