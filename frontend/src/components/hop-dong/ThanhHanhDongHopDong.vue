<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import {
  Ban, CheckCheck, CornerUpLeft, FileSignature, Pencil, Power, Printer, RefreshCcw, Send, Trash2, Undo2, XCircle,
} from 'lucide-vue-next'
import { WinButton, WinDialog } from '@/components/ui'
import DialogLyDoHopDong from './DialogLyDoHopDong.vue'
import DialogXacNhanKy from './in-van-ban/DialogXacNhanKy.vue'
import { useGhiHopDong } from '@/composables/useHopDong'
import { useInKyHopDong } from '@/composables/useInVanBan'
import { useQuyen } from '@/composables/useQuyen'
import type { HopDongChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Thanh hành động chi tiết HĐ (05 §3.2) – nút theo `hanhDongDuocPhep` backend tính từ quyền + trạng thái.
 * Sửa = trang riêng (D11); xác nhận / lý do = WinDialog. "Tái ký" khi HĐ đang hiệu lực và có quyền lập.
 */
type LoaiLyDo = 'duyet' | 'traLai' | 'thuHoi' | 'huy'
const props = defineProps<{ hopDong: HopDongChiTietFieldsFragment }>()
const { t } = useI18n()
const router = useRouter()
const { coQuyen } = useQuyen()
const ghi = useGhiHopDong()
const inKy = useInKyHopDong()
const thongBao = useThongBaoStore()

const duoc = computed(() => new Set(props.hopDong.hanhDongDuocPhep))
const so = computed(() => ({ so: props.hopDong.soHopDong }))
const duocTaiKy = computed(() => props.hopDong.trangThai === 'HIEU_LUC' && coQuyen('HOP_DONG.QUAN_LY'))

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
const hd = () => props.hopDong
const trinh = () => chay(() => ghi.trinhDuyetAsync(hd().id, hd().rowVersion), 'N6002')
const xoa = () => chay(() => ghi.xoaAsync(hd().id, hd().rowVersion), 'N6021', () => void router.push({ name: 'nhan-su.hop-dong' }))
const kichHoat = () => chay(() => inKy.kichHoatAsync(hd().id, hd().rowVersion), 'N6022')

/** Cấu hình hộp thoại lý do theo hành động (mã Q / N theo 05 §6). */
const cauHinhLyDo = computed(() => {
  const c = {
    duyet: { cauHoi: 'Q6002', nhan: 'yKien', nut: 'duyet', batBuoc: false, tone: 'default', xong: 'N6003' },
    traLai: { cauHoi: 'Q6002', nhan: 'lyDoTraLai', nut: 'traLai', batBuoc: true, tone: 'default', xong: 'N6004' },
    thuHoi: { cauHoi: 'Q6003', nhan: 'lyDoThuHoi', nut: 'thuHoi', batBuoc: true, tone: 'default', xong: 'N6005' },
    huy: { cauHoi: 'Q6005', nhan: 'lyDoHuy', nut: 'huy', batBuoc: true, tone: 'danger', xong: 'N6006' },
  }[loaiLyDo.value]
  return {
    ...c,
    tone: c.tone as 'default' | 'danger',
    cauHoi: loaiLyDo.value === 'traLai' ? '' : t(`thongBao.${c.cauHoi}` as never, so.value),
    nhanO: c.nhan === 'yKien' ? t('hopDong.truong.yKien') : t(`hopDong.dialog.${c.nhan}`),
    nutXacNhan: t(`hopDong.hanhDong.${c.nut}`),
  }
})
function moHopThoai(loai: LoaiLyDo): void {
  loaiLyDo.value = loai
  moLyDo.value = true
}
async function thucHienLyDo(noiDung: string): Promise<void> {
  const { id, rowVersion } = props.hopDong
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
      @click="router.push({ name: 'nhan-su.hop-dong.in', params: { id: props.hopDong.id } })"
    >
      {{ t('vanBan.in.nut') }}
    </WinButton>
    <WinButton v-if="duoc.has('XAC_NHAN_DA_KY')" variant="accent" :icon="FileSignature" @click="moKy = true">{{ t('vanBan.ky.nut') }}</WinButton>
    <WinButton v-if="duoc.has('KICH_HOAT')" variant="accent" :icon="Power" @click="moKichHoat = true">{{ t('vanBan.kichHoat.nut') }}</WinButton>
    <WinButton
      v-if="duoc.has('CAP_NHAT')" :icon="Pencil"
      @click="router.push({ name: 'nhan-su.hop-dong.sua', params: { id: props.hopDong.id } })"
    >
      {{ t('hopDong.hanhDong.sua') }}
    </WinButton>
    <WinButton
      v-if="duocTaiKy" :icon="RefreshCcw"
      @click="router.push({ name: 'nhan-su.hop-dong.tao', query: { nhanVienId: props.hopDong.nhanVien.id, hopDongTruocId: props.hopDong.id } })"
    >
      {{ t('hopDong.hanhDong.taiKy') }}
    </WinButton>
    <WinButton v-if="duoc.has('THU_HOI')" variant="subtle" :icon="Undo2" @click="moHopThoai('thuHoi')">{{ t('hopDong.hanhDong.thuHoi') }}</WinButton>
    <WinButton v-if="duoc.has('CAP_NHAT')" variant="subtle" :icon="Trash2" @click="moXoa = true">{{ t('hopDong.hanhDong.xoa') }}</WinButton>
    <WinButton
      v-if="duoc.has('CHAM_DUT')" variant="subtle" :icon="XCircle"
      @click="router.push({ name: 'nhan-su.hop-dong.cham-dut', params: { id: props.hopDong.id } })"
    >
      {{ t('phuLuc.chamDut.nut') }}
    </WinButton>
    <WinButton v-if="duoc.has('HUY')" variant="subtle" :icon="Ban" @click="moHopThoai('huy')">{{ t('hopDong.hanhDong.huy') }}</WinButton>
  </div>

  <WinDialog
    v-model:open="moTrinh" :title="t('hopDong.hanhDong.trinhDuyet')" :message="t('thongBao.Q6001', so)"
    :confirm-text="t('hopDong.hanhDong.trinhDuyet')" :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value" @confirm="trinh"
  />
  <WinDialog
    v-model:open="moXoa" :title="t('hopDong.hanhDong.xoa')" :message="t('thongBao.Q6007', so)" tone="danger"
    :confirm-text="t('hopDong.hanhDong.xoa')" :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value" @confirm="xoa"
  />
  <WinDialog
    v-model:open="moKichHoat" :title="t('vanBan.kichHoat.nut')"
    :message="t('thongBao.Q6013', { so: props.hopDong.soHopDong, ngay: dinhDangNgay(props.hopDong.ngayHieuLuc) })"
    :confirm-text="t('vanBan.kichHoat.nut')" :cancel-text="t('chung.huy')" :loading="inKy.dangLuu.value" @confirm="kichHoat"
  />
  <DialogXacNhanKy v-if="duoc.has('XAC_NHAN_DA_KY')" v-model:open="moKy" :hop-dong="props.hopDong" />
  <DialogLyDoHopDong
    v-model:open="moLyDo" :tieu-de="cauHinhLyDo.nutXacNhan" :cau-hoi="cauHinhLyDo.cauHoi" :nhan-o="cauHinhLyDo.nhanO"
    :nut-xac-nhan="cauHinhLyDo.nutXacNhan" :bat-buoc="cauHinhLyDo.batBuoc" :tone="cauHinhLyDo.tone"
    :goi-y="cauHinhLyDo.batBuoc ? undefined : t('hopDong.dialog.yKienGoiY')" :thuc-hien="thucHienLyDo"
  />
</template>
