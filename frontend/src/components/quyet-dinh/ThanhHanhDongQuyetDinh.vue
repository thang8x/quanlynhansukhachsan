<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Ban, CheckCheck, FileDown, FileUp, Pencil, Signature } from 'lucide-vue-next'
import { WinButton, WinDialog } from '@/components/ui'
import DialogHuyQuyetDinh from './DialogHuyQuyetDinh.vue'
import DialogKyQuyetDinh from './DialogKyQuyetDinh.vue'
import FormQuyetDinh from './FormQuyetDinh.vue'
import { useQuyen } from '@/composables/useQuyen'
import { useGhiQuyetDinh } from '@/composables/useQuyetDinh'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import type { QuyetDinhFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Thanh hành động chi tiết quyết định – nút theo `hanhDongDuocPhep` do backend tính (quyền + trạng thái + ngày hiệu lực).
 * Bản scan: tải lên khi có QUYET_DINH.QUAN_LY và quyết định chưa hủy; xem khi đã có.
 */
const props = defineProps<{ quyetDinh: QuyetDinhFieldsFragment }>()
const { t } = useI18n()
const { coQuyen } = useQuyen()
const { dangLuu, apDungAsync, taiLenBanScanAsync } = useGhiQuyetDinh()
const thongBao = useThongBaoStore()

const duoc = computed(() => new Set(props.quyetDinh.hanhDongDuocPhep))
const duocTaiScan = computed(() => coQuyen('QUYET_DINH.QUAN_LY') && props.quyetDinh.trangThai !== 'DA_HUY')

const moSua = ref(false)
const moKy = ref(false)
const moHuy = ref(false)
const moApDung = ref(false)

async function apDung(): Promise<void> {
  try {
    await apDungAsync(props.quyetDinh.id, props.quyetDinh.rowVersion)
    thongBao.thanhCong(t('thongBao.N4004'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    moApDung.value = false
  }
}

const oChonTep = ref<HTMLInputElement | null>(null)
const dangTaiScan = ref(false)
async function chonScan(e: Event): Promise<void> {
  const input = e.target as HTMLInputElement
  const tep = input.files?.[0]
  input.value = ''
  if (!tep) return
  dangTaiScan.value = true
  try {
    await taiLenBanScanAsync(props.quyetDinh.id, tep)
    thongBao.thanhCong(t('thongBao.N4006'))
  } catch (loi) {
    thongBao.loi(chuanHoaLoi(loi).message)
  } finally {
    dangTaiScan.value = false
  }
}

async function xemScan(): Promise<void> {
  const qd = props.quyetDinh
  if (!qd.banScanUrl) return
  try {
    await taiXuongTep(qd.banScanUrl, qd.tenFileBanScan ?? `${qd.soQuyetDinh ?? qd.id}.pdf`)
  } catch (loi) {
    thongBao.loi(chuanHoaLoi(loi).message)
  }
}
</script>

<template>
  <div class="flex flex-wrap items-center gap-2">
    <WinButton v-if="duoc.has('KY')" variant="accent" :icon="Signature" @click="moKy = true">{{ t('quyetDinh.hanhDong.ky') }}</WinButton>
    <WinButton v-if="duoc.has('AP_DUNG')" variant="accent" :icon="CheckCheck" @click="moApDung = true">
      {{ t('quyetDinh.hanhDong.apDung') }}
    </WinButton>
    <WinButton v-if="duoc.has('CAP_NHAT')" :icon="Pencil" @click="moSua = true">{{ t('quyetDinh.hanhDong.sua') }}</WinButton>
    <WinButton v-if="props.quyetDinh.banScanUrl" :icon="FileDown" @click="xemScan">{{ t('quyetDinh.hanhDong.xemBanScan') }}</WinButton>
    <template v-if="duocTaiScan">
      <WinButton :icon="FileUp" :loading="dangTaiScan" @click="oChonTep?.click()">{{ t('quyetDinh.hanhDong.taiBanScan') }}</WinButton>
      <input ref="oChonTep" type="file" accept=".pdf,.jpg,.jpeg,.png" class="hidden" @change="chonScan" />
    </template>
    <WinButton v-if="duoc.has('HUY')" variant="subtle" :icon="Ban" @click="moHuy = true">{{ t('quyetDinh.hanhDong.huy') }}</WinButton>
  </div>

  <FormQuyetDinh v-model:open="moSua" :quyet-dinh="props.quyetDinh" />
  <DialogKyQuyetDinh v-model:open="moKy" :quyet-dinh="props.quyetDinh" />
  <DialogHuyQuyetDinh v-model:open="moHuy" :quyet-dinh="props.quyetDinh" />
  <WinDialog
    v-model:open="moApDung"
    :title="t('quyetDinh.hanhDong.apDung')"
    :message="t(props.quyetDinh.loai === 'THOI_VIEC' ? 'thongBao.Q4003' : 'thongBao.Q4001')"
    :confirm-text="t('quyetDinh.hanhDong.apDung')"
    :cancel-text="t('chung.huy')"
    :tone="props.quyetDinh.loai === 'THOI_VIEC' ? 'danger' : 'default'"
    :loading="dangLuu"
    @confirm="apDung"
  />
</template>
