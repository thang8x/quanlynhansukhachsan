<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinComboBox, WinDrawer, WinInfoBar, WinNumberBox, WinTextArea } from '@/components/ui'
import { useDanhSachKyLuong, useGhiBienDongLuong } from '@/composables/useBienDongLuong'
import { useKhoanLuong } from '@/composables/useCauHinhLuong'
import { useHienThiLuong } from '@/composables/useHienThiLuong'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import type { BienDongLuongFieldsFragment, KyLuongLuongFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import {
  DO_DAI_GHI_CHU, KHOAN_CAN_KY_GOC, formBienDongRong, kiemTraBienDong, sangInputBienDong, type FormBienDong, type TruongBienDong,
} from '@/utils/formLuong'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Drawer thêm / sửa biến động lương (FR-BD-01, module-6/05 §3.4). Chỉ khoản nhập tay đang dùng;
 * kỳ gốc (truy thu / truy lĩnh) chọn trong các kỳ đã khóa trước kỳ hiện tại.
 */
const props = defineProps<{ ky: KyLuongLuongFieldsFragment; banGhi: BienDongLuongFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiBienDongLuong()
const { tenKhoan } = useHienThiLuong()
const nhanVien = useChonNhanVienLienKet()
const khoan = useKhoanLuong(false)
const kyDaKhoa = useDanhSachKyLuong(null, 'DA_KHOA')

const form = ref<FormBienDong>(formBienDongRong())
const loiTruong = ref<LoiTruong<TruongBienDong>>({})
const loiChung = ref('')
watch(open, (v) => {
  if (!v) return
  const x = props.banGhi
  form.value = x
    ? { nhanVienId: x.nhanVienId, khoanLuongId: x.khoanLuongId, soTien: String(x.soTien), kyGocId: x.kyGocId, ghiChu: x.ghiChu ?? '' }
    : formBienDongRong()
  loiTruong.value = {}
  loiChung.value = ''
}, { immediate: true })

const nvOptions = computed<LuaChon<number>[]>(() => {
  const x = props.banGhi
  const ds = nhanVien.luaChon.value
  return x && !ds.some((o) => o.value === x.nhanVienId)
    ? [{ value: x.nhanVienId, label: `${x.hoTen} (${x.maNhanVien})`, moTa: x.tenBoPhan ?? undefined }, ...ds]
    : ds
})
const khoanOptions = computed<LuaChon<number>[]>(() => khoan.danhSach.value
  .filter((k) => k.nhapTay && k.dangHoatDong)
  .map((k) => ({ value: k.id, label: tenKhoan(k.ma, k.ten), moTa: `${k.ma} · ${t(`luong.loaiKhoan.${k.loai}`)}` })))
const maKhoan = computed(() => khoan.danhSach.value.find((k) => k.id === form.value.khoanLuongId)?.ma ?? null)
const canKyGoc = computed(() => maKhoan.value !== null && KHOAN_CAN_KY_GOC.includes(maKhoan.value))
const kyGocOptions = computed<LuaChon<number>[]>(() => kyDaKhoa.danhSach.value
  .filter((k) => k.denNgay < props.ky.tuNgay)
  .map((k) => ({ value: k.id, label: `${String(k.thang).padStart(2, '0')}/${k.nam}` })))

const ten = (k: string) => t(`luong.bienDong.truong.${k}`)
const nhan = (k: string) => t(`luong.bienDong.nhan.${k}`)
const loi = (k: TruongBienDong) => {
  const x = loiTruong.value[k]
  return x ? t(`thongBao.${x.ma}` as never, x.thamSo ?? {}) : undefined
}
/** Lỗi backend gắn về đúng ô. */
const TRUONG_THEO_MA: Record<string, TruongBienDong> = {
  E9012: 'khoanLuongId', E9013: 'kyGocId', E9014: 'soTien', E9015: 'nhanVienId', E9018: 'nhanVienId', E9019: 'khoanLuongId',
}

async function luu(): Promise<void> {
  loiChung.value = ''
  loiTruong.value = kiemTraBienDong(form.value, maKhoan.value, ten)
  if (Object.keys(loiTruong.value).length) return
  try {
    const sua = props.banGhi ? { id: props.banGhi.id, rowVersion: props.banGhi.rowVersion } : undefined
    await ghi.nhapAsync(sangInputBienDong(form.value, props.ky.id, maKhoan.value, sua))
    thongBao.thanhCong(t('thongBao.N9013'))
    open.value = false
  } catch (e) {
    const l = chuanHoaLoi(e)
    const truong = l.maThongBao ? TRUONG_THEO_MA[l.maThongBao] : undefined
    if (truong) loiTruong.value = { [truong]: { ma: l.maThongBao! } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <WinDrawer
    v-model:open="open" :persistent="ghi.dangLuu.value"
    :title="banGhi ? t('luong.bienDong.sua') : t('luong.bienDong.them')"
    :subtitle="t('luong.danhSach.ky', { thang: String(ky.thang).padStart(2, '0'), nam: ky.nam })"
  >
    <form class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinComboBox
        v-model="form.nhanVienId" :options="nvOptions" :label="nhan('nhanVien')" :error="loi('nhanVienId')" required
        @tim-kiem="nhanVien.tuKhoa.value = $event"
      />
      <WinComboBox
        v-model="form.khoanLuongId" :options="khoanOptions" :label="nhan('khoan')" :error="loi('khoanLuongId')"
        :hint="t('luong.bienDong.goiYKhoan')" required
      />
      <WinNumberBox v-model="form.soTien" :label="nhan('soTien')" :error="loi('soTien')" :suffix="t('chung.donVi.tien')" required />
      <WinComboBox
        v-if="canKyGoc" v-model="form.kyGocId" :options="kyGocOptions" :label="nhan('kyGoc')" :error="loi('kyGocId')"
        :hint="t('luong.bienDong.goiYKyGoc')" required
      />
      <WinTextArea v-model="form.ghiChu" :label="nhan('ghiChu')" :error="loi('ghiChu')" :maxlength="DO_DAI_GHI_CHU" :rows="3" />
    </form>
    <template #footer>
      <WinButton :disabled="ghi.dangLuu.value" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :loading="ghi.dangLuu.value" @click="luu">{{ t('chung.luu') }}</WinButton>
    </template>
  </WinDrawer>
</template>
