<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import { WinButton, WinDrawer, WinInfoBar } from '@/components/ui'
import TruongGiayToTaiChinh from './TruongGiayToTaiChinh.vue'
import TruongLienHeCongViec from './TruongLienHeCongViec.vue'
import TruongThongTinCaNhan from './TruongThongTinCaNhan.vue'
import { useGhiNhanVien } from '@/composables/useGhiNhanVien'
import { useQuocTichVietNam } from '@/composables/useDanhMuc'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { CapNhatNhanVienInput, NhanVienChiTietFieldsFragment } from '@/graphql/generated/graphql'
import {
  TRUONG_THEO_MA_LOI,
  formTrong,
  formTuChiTiet,
  kiemTraForm,
  sangBaoHiemThue,
  sangCongViec,
  sangDinhDanh,
  sangGiayTo,
  sangLienHe,
  sangNganHang,
  sangNhanThan,
  type FormNhanVien,
  type LoiForm,
  type TabHoSo,
} from '@/utils/formNhanVien'
import { sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Nhóm tab sửa cùng lúc trên chi tiết NV (05 §3.3) – mỗi nhóm một lần gọi `capNhatNhanVien`. */
export type NhomSua = 'caNhan' | 'giayTo' | 'lienHe' | 'congViec'
const TAB_THEO_NHOM: Readonly<Record<NhomSua, readonly TabHoSo[]>> = {
  caNhan: ['dinhDanh', 'nhanThan'],
  giayTo: ['giayTo', 'baoHiemThue', 'nganHang'],
  lienHe: ['lienHe'],
  congViec: ['congViec'],
}
const TIEU_DE: Readonly<Record<NhomSua, string>> = {
  caNhan: 'Sửa thông tin cá nhân',
  giayTo: 'Sửa giấy tờ, bảo hiểm & ngân hàng',
  lienHe: 'Sửa liên hệ',
  congViec: 'Sửa thông tin công việc',
}

const props = defineProps<{ nhanVien: NhanVienChiTietFieldsFragment; nhom: NhomSua }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ saved: [nv: NhanVienChiTietFieldsFragment]; taiLai: [] }>()

const form = ref<FormNhanVien>(formTrong())
const loi = reactive<LoiForm>({})
const loiChung = ref('')
const duLieuCu = ref(false)
const tabs = computed(() => TAB_THEO_NHOM[props.nhom])
const { id: vietNamId } = useQuocTichVietNam()
const { dangLuu, capNhatAsync } = useGhiNhanVien()
const thongBao = useThongBaoStore()

function xoaLoi(): void {
  for (const k of Object.keys(loi) as (keyof LoiForm)[]) delete loi[k]
  loiChung.value = ''
  duLieuCu.value = false
}

watch(open, (mo) => {
  if (!mo) return
  form.value = formTuChiTiet(props.nhanVien)
  xoaLoi()
})

function taoInput(): CapNhatNhanVienInput {
  const f = form.value
  const co = (t: TabHoSo) => tabs.value.includes(t)
  return {
    id: props.nhanVien.id,
    rowVersion: props.nhanVien.rowVersion,
    dinhDanh: co('dinhDanh') ? sangDinhDanh(f) : null,
    nhanThan: co('nhanThan') ? sangNhanThan(f) : null,
    giayTo: co('giayTo') ? sangGiayTo(f) : null,
    baoHiemThue: co('baoHiemThue') ? sangBaoHiemThue(f) : null,
    lienHe: co('lienHe') ? sangLienHe(f) : null,
    nganHang: co('nganHang') ? sangNganHang(f) : null,
    congViec: co('congViec') ? sangCongViec(f) : null,
  }
}

async function luu(): Promise<void> {
  xoaLoi()
  // Kiểm tra định danh luôn kèm ngày vào làm hiện tại (tuổi tối thiểu tính tại ngày vào làm).
  Object.assign(loi, kiemTraForm(form.value, tabs.value, { homNay: sangLocalDate(new Date()), quocTichVietNamId: vietNamId.value }))
  if (Object.values(loi).some(Boolean)) return
  try {
    const nv = await capNhatAsync(taoInput())
    thongBao.thanhCong('Đã lưu hồ sơ', nv.hoTen)
    emit('saved', nv)
    open.value = false
  } catch (e) {
    const l = chuanHoaLoi(e)
    const truong = TRUONG_THEO_MA_LOI[l.ma]
    if (truong) loi[truong] = l.message
    else loiChung.value = l.message
    duLieuCu.value = l.ma === 'DU_LIEU_DA_THAY_DOI'
  }
}

function taiLai(): void {
  emit('taiLai')
  open.value = false
}
</script>

<template>
  <WinDrawer v-model:open="open" :title="TIEU_DE[props.nhom]" :subtitle="`${props.nhanVien.maNhanVien} · ${props.nhanVien.hoTen}`" width="640px" :persistent="dangLuu">
    <form id="form-sua-ho-so" class="flex flex-col gap-6" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung">
        <WinButton v-if="duLieuCu" size="sm" @click="taiLai">Tải lại hồ sơ</WinButton>
      </WinInfoBar>
      <TruongThongTinCaNhan v-if="props.nhom === 'caNhan'" v-model:form="form" :tabs="tabs" :loi="loi" />
      <TruongGiayToTaiChinh v-else-if="props.nhom === 'giayTo'" v-model:form="form" :tabs="tabs" :loi="loi" />
      <TruongLienHeCongViec
        v-else
        v-model:form="form"
        :tabs="tabs"
        :loi="loi"
        :nhan-vien-id="props.nhanVien.id"
        :khoa-cong-viec="!props.nhanVien.duocSuaTruongCongViec"
      />
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">Hủy</WinButton>
      <WinButton variant="accent" type="submit" form="form-sua-ho-so" :loading="dangLuu">Lưu</WinButton>
    </template>
  </WinDrawer>
</template>
