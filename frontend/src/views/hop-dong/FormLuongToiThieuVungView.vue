<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { WinCard, WinComboBox, WinDatePicker, WinNumberBox, WinTextBox } from '@/components/ui'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useGhiCauHinhHopDong, useLuongToiThieuVung, useThongTinDonVi } from '@/composables/useCauHinhHopDong'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import type { VungLuongToiThieu } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import {
  formLuongToiThieuVungRong, formTuLuongToiThieuVung, inputLuongToiThieuVung, kiemTraLuongToiThieuVung,
  type FormLuongToiThieuVung, type TruongLuongToiThieuVung,
} from '@/utils/formCauHinhHopDong'
import { DS_VUNG } from '@/utils/hopDong'
import { chuanHoaLoi } from '@/utils/loi'

/** Trang thêm / sửa mức lương tối thiểu vùng (BR-36). Trùng (vùng, ngày hiệu lực) ⇒ E6032 gắn vào ô ngày. */
const props = defineProps<{ id?: number }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const laSua = computed(() => props.id !== undefined)
const veTruoc = { name: 'nhan-su.hop-dong.cau-hinh', query: { tab: 'luong-toi-thieu' } }

const { danhSach, loading, error } = useLuongToiThieuVung()
const { donVi, loading: dangTaiDonVi } = useThongTinDonVi(() => !laSua.value)
const banGhi = computed(() => danhSach.value.find((x) => x.id === props.id) ?? null)
const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormLuongToiThieuVung, TruongLuongToiThieuVung>(() => {
  if (laSua.value) return banGhi.value ? formTuLuongToiThieuVung(banGhi.value) : null
  return dangTaiDonVi.value ? null : formLuongToiThieuVungRong(donVi.value?.vung ?? 'I')
})
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiCauHinhHopDong()

const loiTai = computed(() => {
  if (error.value) return chuanHoaLoi(error.value).message
  return laSua.value && !loading.value && !banGhi.value ? t('thongBao.E0012') : ''
})
const dsVung = computed(() => DS_VUNG.map((v) => ({ value: v as VungLuongToiThieu, label: t(`hopDong.vung.${v}`) })))
const ten = (k: string) => t(`hopDong.luongToiThieu.truong.${k}`)
const loiChung = ref('')

async function luu(): Promise<void> {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraLuongToiThieuVung(f, ten)
  if (Object.keys(loiTruong.value).length) return
  try {
    const input = inputLuongToiThieuVung(f)
    if (laSua.value && banGhi.value) {
      await ghi.capNhatLuongToiThieuVungAsync({ ...input, id: banGhi.value.id, rowVersion: banGhi.value.rowVersion })
    } else await ghi.themLuongToiThieuVungAsync(input)
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N6018'))
    void router.push(veTruoc)
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.ma === 'LUONG_TOI_THIEU_VUNG_DA_TON_TAI') loiTruong.value = { ngayHieuLuc: { ma: 'E6032' } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang"
    :tieu-de="laSua ? t('hopDong.luongToiThieu.form.sua') : t('hopDong.luongToiThieu.form.tao')"
    :mo-ta="t('hopDong.luongToiThieu.form.moTa')" :ve-truoc="veTruoc" :nhan-quay-lai="t('hopDong.cauHinh.tieuDe')"
    :dang-tai="!form" :dang-luu="ghi.dangLuu.value" :loi-chung="loiChung" :loi-tai="loiTai"
    @luu="luu" @roi-trang="roiTrang"
  >
    <WinCard v-if="form">
      <div class="grid gap-4 sm:grid-cols-2">
        <WinComboBox v-model="form.vung" :options="dsVung" :label="ten('vung')" required />
        <WinDatePicker v-model="form.ngayHieuLuc" :label="ten('ngayHieuLuc')" :error="loi.ngayHieuLuc" required />
        <WinNumberBox
          v-model="form.mucThang" :label="ten('mucThang')" :error="loi.mucThang" :suffix="t('chung.donVi.tien')" :min="0" required
        />
        <WinNumberBox
          v-model="form.mucGio" :label="ten('mucGio')" :error="loi.mucGio" :suffix="t('chung.donVi.tien')" :min="0" required
        />
        <WinTextBox v-model="form.canCu" :label="ten('canCu')" :maxlength="200" class="sm:col-span-2" />
      </div>
    </WinCard>
    <template #tom-tat>
      <p class="text-sm text-fg-muted">{{ t('hopDong.luongToiThieu.form.moTa') }}</p>
    </template>
  </TrangFormCauHinh>
</template>
