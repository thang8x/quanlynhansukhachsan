<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinCheckbox, WinComboBox, WinDrawer, WinInfoBar, WinNumberBox, WinTextBox } from '@/components/ui'
import { useGhiCauHinhLuong } from '@/composables/useCauHinhLuong'
import { useHienThiLuong } from '@/composables/useHienThiLuong'
import type { KhoanLuongFieldsFragment, LoaiKhoanLuong } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import {
  formKhoanLuongRong, formTuKhoanLuong, inputSuaKhoanLuong, inputTaoKhoanLuong, kiemTraKhoanLuong,
  type FormKhoanLuong, type TruongKhoanLuong,
} from '@/utils/formLuong'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'
import { chuanHoaLoi } from '@/utils/loi'

/** Drawer thêm / sửa khoản lương (FR-CH-01). `banGhi` null ⇒ thêm. Khoản hệ thống chỉ đổi tên + thứ tự (E9002). */
const props = defineProps<{ banGhi: KhoanLuongFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiCauHinhLuong()
const { tenKhoan } = useHienThiLuong()

const form = ref<FormKhoanLuong>(formKhoanLuongRong())
const loiTruong = ref<LoiTruong<TruongKhoanLuong>>({})
const loiChung = ref('')
watch(open, (v) => {
  if (!v) return
  form.value = props.banGhi ? formTuKhoanLuong(props.banGhi) : formKhoanLuongRong()
  loiTruong.value = {}
  loiChung.value = ''
}, { immediate: true })

const laSua = computed(() => props.banGhi !== null)
const heThong = computed(() => props.banGhi?.laHeThong === true)
const khauTru = computed(() => form.value.loai === 'KHAU_TRU')
const loaiOptions = computed<LuaChon<LoaiKhoanLuong>[]>(() =>
  (['THU_NHAP', 'KHAU_TRU'] as const).map((v) => ({ value: v, label: t(`luong.loaiKhoan.${v}`) })))
const loai = computed<LoaiKhoanLuong | null>({
  get: () => form.value.loai,
  set: (v) => { if (v) form.value.loai = v },
})

const nhan = (k: string) => t(`luong.cauHinh.khoan.nhan.${k}`)
const ten = (k: string) => t(`luong.cauHinh.khoan.truong.${k}`)
const loi = (k: TruongKhoanLuong) => {
  const x = loiTruong.value[k]
  return x ? t(`thongBao.${x.ma}` as never, x.thamSo ?? {}) : undefined
}
const tieuDe = computed(() => (props.banGhi
  ? `${t('luong.cauHinh.khoan.sua')} – ${tenKhoan(props.banGhi.ma, props.banGhi.ten)}`
  : t('luong.cauHinh.khoan.them')))

async function luu(): Promise<void> {
  loiChung.value = ''
  loiTruong.value = kiemTraKhoanLuong(form.value, laSua.value, ten)
  if (Object.keys(loiTruong.value).length) return
  try {
    const kq = props.banGhi
      ? await ghi.suaKhoanAsync(inputSuaKhoanLuong(form.value, props.banGhi))
      : await ghi.taoKhoanAsync(inputTaoKhoanLuong(form.value))
    thongBao.thanhCong(t('thongBao.N9010', { ten: tenKhoan(kq.ma, kq.ten) }))
    open.value = false
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.maThongBao === 'E9001') loiTruong.value = { ma: { ma: 'E9001' } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <WinDrawer v-model:open="open" :title="tieuDe" :persistent="ghi.dangLuu.value">
    <form class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinInfoBar v-if="heThong" severity="info" :message="t('luong.cauHinh.khoan.khoaHeThong')" />
      <div class="grid gap-4 sm:grid-cols-2">
        <WinTextBox
          v-model="form.ma" :label="nhan('ma')" :error="loi('ma')" :hint="t('luong.cauHinh.khoan.goiYMa')" :maxlength="30"
          :readonly="laSua" required
        />
        <WinComboBox v-model="loai" :options="loaiOptions" :label="nhan('loai')" :disabled="laSua" required />
        <WinTextBox v-model="form.ten" :label="nhan('ten')" :error="loi('ten')" :maxlength="200" required class="sm:col-span-2" />
        <WinNumberBox
          v-model="form.thuTuHienThi" :label="nhan('thuTuHienThi')" :error="loi('thuTuHienThi')" :min="0" :max="9999" spin
        />
      </div>
      <div class="flex flex-col gap-2">
        <WinCheckbox
          v-if="!khauTru" v-model="form.chiuThue" :label="nhan('chiuThue')" :disabled="heThong"
        />
        <p v-else class="text-sm text-fg-muted">{{ t('luong.cauHinh.khoan.khauTruKhongThue') }}</p>
        <WinCheckbox v-model="form.tinhBaoHiem" :label="nhan('tinhBaoHiem')" :disabled="heThong" />
        <WinCheckbox v-if="laSua" v-model="form.dangHoatDong" :label="nhan('dangHoatDong')" :disabled="heThong" />
      </div>
    </form>
    <template #footer>
      <WinButton :disabled="ghi.dangLuu.value" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :loading="ghi.dangLuu.value" @click="luu">{{ t('chung.luu') }}</WinButton>
    </template>
  </WinDrawer>
</template>
