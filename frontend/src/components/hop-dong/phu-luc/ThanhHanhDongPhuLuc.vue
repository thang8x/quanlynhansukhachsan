<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Ban, CheckCheck, CornerUpLeft, FileSignature, Pencil, Power, Printer, Send, Trash2, Undo2 } from 'lucide-vue-next'
import { WinButton, WinDialog } from '@/components/ui'
import DialogLyDoHopDong from '../DialogLyDoHopDong.vue'
import DialogXacNhanKyPhuLuc from './DialogXacNhanKyPhuLuc.vue'
import { useGhiPhuLuc } from '@/composables/usePhuLuc'
import type { PhuLucChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Thanh hành động chi tiết phụ lục – nút theo `hanhDongDuocPhep` (backend đã loại THU_HOI với phụ lục sinh từ QĐ,
 * IN_TRINH_KY ngoài "Chờ ký", KICH_HOAT trước ngày hiệu lực). Quy trình như HĐ (05 §3.11).
 */
type LoaiLyDo = 'duyet' | 'traLai' | 'thuHoi' | 'huy'
const props = defineProps<{ phuLuc: PhuLucChiTietFieldsFragment }>()
const { t } = useI18n()
const router = useRouter()
const ghi = useGhiPhuLuc()
const thongBao = useThongBaoStore()

const duoc = computed(() => new Set(props.phuLuc.hanhDongDuocPhep))
const so = computed(() => ({ so: props.phuLuc.soPhuLuc }))
const moTrinh = ref(false)
const moXoa = ref(false)
const moLyDo = ref(false)
const moKy = ref(false)
const moKichHoat = ref(false)
const loaiLyDo = ref<LoaiLyDo>('traLai')

async function chay(viec: () => Promise<unknown>, maThanhCong: string, sau?: () => void): Promise<void> {
  try {
    await viec()
    thongBao.thanhCong(t(`thongBao.${maThanhCong}` as never, so.value))
    sau?.()
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    moTrinh.value = false
    moXoa.value = false
    moKichHoat.value = false
  }
}
const pl = () => props.phuLuc
const veHopDong = () => void router.push(pl().hopDong ? { name: 'nhan-su.hop-dong.chi-tiet', params: { id: pl().hopDong?.id } } : { name: 'nhan-su.hop-dong' })
const trinh = () => chay(() => ghi.trinhDuyetAsync(pl().id, pl().rowVersion), 'N6024')
const xoa = () => chay(() => ghi.xoaAsync(pl().id, pl().rowVersion), 'N6030', veHopDong)
const kichHoat = () => chay(() => ghi.kichHoatAsync(pl().id, pl().rowVersion), 'N6029')

/** Mã Q / N theo 05 §6 (Q6019, Q6020 bổ sung khi triển khai 3D). */
const cauHinhLyDo = computed(() => {
  const c = {
    duyet: { cauHoi: 'Q6019', nhan: 'yKien', nut: 'duyet', batBuoc: false, xong: 'N6025' },
    traLai: { cauHoi: '', nhan: 'lyDoTraLai', nut: 'traLai', batBuoc: true, xong: 'N6026' },
    thuHoi: { cauHoi: 'Q6020', nhan: 'lyDoThuHoi', nut: 'thuHoi', batBuoc: true, xong: 'N6027' },
    huy: { cauHoi: 'Q6016', nhan: 'lyDoHuy', nut: 'huy', batBuoc: true, xong: 'N6028' },
  }[loaiLyDo.value]
  const nutXacNhan = loaiLyDo.value === 'huy' ? t('phuLuc.hanhDong.huy') : t(`hopDong.hanhDong.${c.nut}`)
  return {
    ...c,
    tone: (loaiLyDo.value === 'huy' ? 'danger' : 'default') as 'default' | 'danger',
    cauHoi: c.cauHoi ? t(`thongBao.${c.cauHoi}` as never, so.value) : '',
    nhanO: c.nhan === 'yKien' ? t('hopDong.truong.yKien') : t(`hopDong.dialog.${c.nhan}`),
    nutXacNhan,
  }
})
function moHopThoai(loai: LoaiLyDo): void {
  loaiLyDo.value = loai
  moLyDo.value = true
}
async function thucHienLyDo(noiDung: string): Promise<void> {
  const { id, rowVersion } = props.phuLuc
  const viec = {
    duyet: () => ghi.duyetAsync(id, rowVersion, noiDung || null),
    traLai: () => ghi.traLaiAsync(id, rowVersion, noiDung),
    thuHoi: () => ghi.thuHoiAsync(id, rowVersion, noiDung),
    huy: () => ghi.huyAsync(id, rowVersion, noiDung),
  }[loaiLyDo.value]
  await viec()
  thongBao.thanhCong(t(`thongBao.${cauHinhLyDo.value.xong}` as never, so.value))
}
</script>

<template>
  <div class="flex flex-wrap items-center gap-2">
    <WinButton v-if="duoc.has('DUYET')" variant="accent" :icon="CheckCheck" @click="moHopThoai('duyet')">{{ t('hopDong.hanhDong.duyet') }}</WinButton>
    <WinButton v-if="duoc.has('TRA_LAI')" :icon="CornerUpLeft" @click="moHopThoai('traLai')">{{ t('hopDong.hanhDong.traLai') }}</WinButton>
    <WinButton v-if="duoc.has('TRINH_DUYET')" variant="accent" :icon="Send" @click="moTrinh = true">{{ t('hopDong.hanhDong.trinhDuyet') }}</WinButton>
    <WinButton
      v-if="duoc.has('IN_TRINH_KY')" :variant="duoc.has('XAC_NHAN_DA_KY') ? 'standard' : 'accent'" :icon="Printer"
      @click="router.push({ name: 'nhan-su.hop-dong.phu-luc.in', params: { id: props.phuLuc.id } })"
    >
      {{ t('vanBan.in.nut') }}
    </WinButton>
    <WinButton v-if="duoc.has('XAC_NHAN_DA_KY')" variant="accent" :icon="FileSignature" @click="moKy = true">{{ t('vanBan.ky.nut') }}</WinButton>
    <WinButton v-if="duoc.has('KICH_HOAT')" variant="accent" :icon="Power" @click="moKichHoat = true">{{ t('vanBan.kichHoat.nut') }}</WinButton>
    <WinButton
      v-if="duoc.has('CAP_NHAT')" :icon="Pencil"
      @click="router.push({ name: 'nhan-su.hop-dong.phu-luc.sua', params: { id: props.phuLuc.id } })"
    >
      {{ t('phuLuc.hanhDong.sua') }}
    </WinButton>
    <WinButton v-if="duoc.has('THU_HOI')" variant="subtle" :icon="Undo2" @click="moHopThoai('thuHoi')">{{ t('hopDong.hanhDong.thuHoi') }}</WinButton>
    <WinButton v-if="duoc.has('CAP_NHAT')" variant="subtle" :icon="Trash2" @click="moXoa = true">{{ t('phuLuc.hanhDong.xoa') }}</WinButton>
    <WinButton v-if="duoc.has('HUY')" variant="subtle" :icon="Ban" @click="moHopThoai('huy')">{{ t('phuLuc.hanhDong.huy') }}</WinButton>
  </div>

  <WinDialog
    v-model:open="moTrinh" :title="t('hopDong.hanhDong.trinhDuyet')" :message="t('thongBao.Q6015', so)"
    :confirm-text="t('hopDong.hanhDong.trinhDuyet')" :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value" @confirm="trinh"
  />
  <WinDialog
    v-model:open="moXoa" :title="t('phuLuc.hanhDong.xoa')" :message="t('thongBao.Q6017', so)" tone="danger"
    :confirm-text="t('phuLuc.hanhDong.xoa')" :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value" @confirm="xoa"
  />
  <WinDialog
    v-model:open="moKichHoat" :title="t('vanBan.kichHoat.nut')"
    :message="t('thongBao.Q6018', { so: props.phuLuc.soPhuLuc, ngay: dinhDangNgay(props.phuLuc.ngayHieuLuc) })"
    :confirm-text="t('vanBan.kichHoat.nut')" :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value" @confirm="kichHoat"
  />
  <DialogXacNhanKyPhuLuc v-if="duoc.has('XAC_NHAN_DA_KY')" v-model:open="moKy" :phu-luc="props.phuLuc" />
  <DialogLyDoHopDong
    v-model:open="moLyDo" :tieu-de="cauHinhLyDo.nutXacNhan" :cau-hoi="cauHinhLyDo.cauHoi" :nhan-o="cauHinhLyDo.nhanO"
    :nut-xac-nhan="cauHinhLyDo.nutXacNhan" :bat-buoc="cauHinhLyDo.batBuoc" :tone="cauHinhLyDo.tone"
    :goi-y="cauHinhLyDo.batBuoc ? undefined : t('hopDong.dialog.yKienGoiY')" :thuc-hien="thucHienLyDo"
  />
</template>
