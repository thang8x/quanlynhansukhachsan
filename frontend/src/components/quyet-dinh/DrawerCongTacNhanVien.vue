<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinDatePicker, WinDrawer, WinInfoBar, WinTextBox } from '@/components/ui'
import TruongTheoLoaiQuyetDinh from './TruongTheoLoaiQuyetDinh.vue'
import { useGhiQuyetDinh } from '@/composables/useQuyetDinh'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import {
  DO_DAI_QD, formRong, kiemTraForm,
  type FormQuyetDinh, type GiaTriKhoiTaoQuyetDinh, type LoiFormQuyetDinh, type TruongLoi,
} from '@/utils/formQuyetDinh'
import { chuanHoaLoi } from '@/utils/loi'

type NhanVienTomTat = NonNullable<GiaTriKhoiTaoQuyetDinh['nhanVien']>

/**
 * Điều chuyển / cho nghỉ việc từ hồ sơ NV (F2D.2) – gọi `dieuChuyenNhanVien` / `choNghiViec`, tạo QĐ nháp.
 * Hồ sơ chỉ đổi khi QĐ được ký và áp dụng (W4004).
 */
const props = defineProps<{ nhanVien: NhanVienTomTat; cheDo: 'dieu-chuyen' | 'nghi-viec' }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ daTao: [id: number] }>()
const { t } = useI18n()
const { dangLuu, dieuChuyenAsync, choNghiViecAsync } = useGhiQuyetDinh()
const thongBao = useThongBaoStore()

const laNghiViec = computed(() => props.cheDo === 'nghi-viec')
const form = ref<FormQuyetDinh>(formRong())
const loiTruong = ref<LoiFormQuyetDinh>({})
const loiChung = ref('')
const loi = computed(() => {
  const kq: Partial<Record<TruongLoi, string>> = {}
  for (const [k, v] of Object.entries(loiTruong.value)) if (v) kq[k as TruongLoi] = t(`thongBao.${v.ma}` as never, v.thamSo ?? {})
  return kq
})

watch(open, (mo) => {
  if (!mo) return
  form.value = { ...formRong(), loai: laNghiViec.value ? 'THOI_VIEC' : 'DIEU_CHUYEN', nhanVienId: props.nhanVien.id }
  loiTruong.value = {}
  loiChung.value = ''
})

const rong = (s: string) => (s.trim() ? s.trim() : null)

async function luu(): Promise<void> {
  loiChung.value = ''
  loiTruong.value = kiemTraForm(form.value, (truong) => t(`quyetDinh.truong.${truong}` as never))
  if (Object.keys(loiTruong.value).length > 0) return
  const f = form.value
  try {
    const kq = laNghiViec.value
      ? await choNghiViecAsync({
        nhanVienId: props.nhanVien.id,
        ngayNghiViec: f.ngayHieuLuc,
        lyDoNghiViecId: f.lyDoNghiViecId as number,
        ghiChu: rong(f.noiDung),
        soQuyetDinh: rong(f.soQuyetDinh),
      })
      : await dieuChuyenAsync({
        nhanVienId: props.nhanVien.id,
        boPhanMoiId: f.boPhanMoiId as number,
        chucDanhMoiId: f.chucDanhMoiId as number,
        capBacMoiId: f.capBacMoiId,
        nhomLaoDongMoi: f.nhomLaoDongMoi,
        ngayHieuLuc: f.ngayHieuLuc,
        soQuyetDinh: rong(f.soQuyetDinh),
        noiDung: rong(f.noiDung),
      })
    thongBao.thanhCong(t('thongBao.N4001'))
    open.value = false
    emit('daTao', kq.id)
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDrawer
    v-model:open="open"
    :title="t(laNghiViec ? 'quyetDinh.form.choNghiViec' : 'quyetDinh.form.dieuChuyen')"
    :subtitle="`${props.nhanVien.hoTen} (${props.nhanVien.maNhanVien}) · ${props.nhanVien.tenBoPhan}`"
    :persistent="dangLuu"
  >
    <form id="form-cong-tac-nv" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar severity="info" :message="t(laNghiViec ? 'quyetDinh.form.moTaNghiViec' : 'quyetDinh.form.moTaDieuChuyen')" />
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <TruongTheoLoaiQuyetDinh v-model:form="form" :loi="loi" />
      <WinDatePicker
        v-model="form.ngayHieuLuc" required :error="loi.ngayHieuLuc"
        :label="t(laNghiViec ? 'quyetDinh.truong.ngayNghiViec' : 'quyetDinh.truong.ngayHieuLuc')"
        :hint="laNghiViec ? t('quyetDinh.goiY.ngayNghiViec') : undefined"
      />
      <WinTextBox
        v-model="form.soQuyetDinh" :label="t('quyetDinh.truong.soQuyetDinh')" :maxlength="DO_DAI_QD.soQuyetDinh"
        :hint="t('quyetDinh.goiY.soQuyetDinh')"
      />
      <WinTextBox
        v-model="form.noiDung" :label="t(laNghiViec ? 'quyetDinh.truong.ghiChu' : 'quyetDinh.truong.noiDung')"
        :maxlength="DO_DAI_QD.noiDung"
      />
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" type="submit" form="form-cong-tac-nv" :loading="dangLuu">{{ t('chung.luu') }}</WinButton>
    </template>
  </WinDrawer>
</template>
