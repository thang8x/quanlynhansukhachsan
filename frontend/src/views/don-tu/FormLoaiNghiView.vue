<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { WinCard, WinCheckbox, WinComboBox, WinNumberBox, WinTextBox } from '@/components/ui'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useGhiCauHinhNghiPhep, useLoaiNghi } from '@/composables/useCauHinhNghiPhep'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import type { CachDemNgayNghi, DonViNghi, LoaiNghi, TraLuongNghi } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import {
  DS_CACH_DEM, DS_NHOM_NGHI, DS_TRA_LUONG, donViChoPhep, formLoaiNghiRong, formTuLoaiNghi, inputLoaiNghi, kiemTraLoaiNghi,
  quyTheoNhom, type FormLoaiNghi, type TruongLoaiNghi,
} from '@/utils/formNghiPhep'
import { chuanHoaLoi } from '@/utils/loi'

/** Trang thêm / sửa loại nghỉ (FR-NP-01). `id` có ⇒ sửa (mã, nhóm khóa). Trùng mã ⇒ E7001 gắn vào ô mã. */
const props = defineProps<{ id?: number }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const laSua = computed(() => props.id !== undefined)
const veTruoc = { name: 'don-tu.cau-hinh', query: { tab: 'loai-nghi' } }

const { danhSach, loading, error } = useLoaiNghi(true, laSua)
const banGhi = computed(() => danhSach.value.find((x) => x.id === props.id) ?? null)
const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormLoaiNghi, TruongLoaiNghi>(() =>
  laSua.value ? (banGhi.value ? formTuLoaiNghi(banGhi.value) : null) : formLoaiNghiRong())
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiCauHinhNghiPhep()

const loiTai = computed(() => {
  if (error.value) return chuanHoaLoi(error.value).message
  return laSua.value && !loading.value && !banGhi.value ? t('thongBao.E0012') : ''
})
const ten = (k: string) => t(`nghiPhep.loaiNghi.truong.${k}`)
const coTheTruQuy = computed(() => (form.value ? quyTheoNhom(form.value.nhom) !== null : false))
const dsNhom = computed(() => DS_NHOM_NGHI.map((v) => ({ value: v as LoaiNghi, label: t(`nghiPhep.nhom.${v}`) })))
const dsTraLuong = computed(() => DS_TRA_LUONG.map((v) => ({ value: v as TraLuongNghi, label: t(`nghiPhep.traLuong.${v}`) })))
const dsCachDem = computed(() => DS_CACH_DEM.map((v) => ({ value: v as CachDemNgayNghi, label: t(`nghiPhep.cachDem.${v}`) })))
const dsDonVi = computed(() => (form.value ? donViChoPhep(form.value.truQuy && coTheTruQuy.value, form.value.nhom) : [])
  .map((v) => ({ value: v as DonViNghi, label: t(`nghiPhep.donVi.${v}`) })))

// Đổi nhóm / bỏ trừ quỹ làm đơn vị "Giờ" không còn hợp lệ ⇒ về "Ngày".
watch(dsDonVi, (ds) => {
  if (form.value && !ds.some((d) => d.value === form.value?.donViToiThieu)) form.value.donViToiThieu = 'NGAY'
})

const loiChung = ref('')

async function luu(): Promise<void> {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraLoaiNghi(f, ten, laSua.value)
  if (Object.keys(loiTruong.value).length) return
  try {
    const input = inputLoaiNghi(f)
    if (laSua.value && banGhi.value) {
      const { ma: _ma, nhom: _nhom, ...sua } = input
      await ghi.capNhatLoaiNghiAsync({ ...sua, id: banGhi.value.id, rowVersion: banGhi.value.rowVersion })
    } else {
      await ghi.taoLoaiNghiAsync(input)
    }
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N7010', { ma: input.ma || banGhi.value?.ma || '' }))
    void router.push(veTruoc)
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.ma === 'LOAI_NGHI_DA_TON_TAI') loiTruong.value = { ma: { ma: 'E7001' } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="laSua ? t('nghiPhep.loaiNghi.form.sua') : t('nghiPhep.loaiNghi.form.tao')"
    :mo-ta="t('nghiPhep.loaiNghi.form.moTa')" :ve-truoc="veTruoc" :nhan-quay-lai="t('nghiPhep.cauHinh.tieuDe')"
    :dang-tai="laSua && loading && !form" :dang-luu="ghi.dangLuu.value" :loi-chung="loiChung" :loi-tai="loiTai"
    @luu="luu" @roi-trang="roiTrang"
  >
    <WinCard v-if="form">
      <div class="grid gap-4 sm:grid-cols-2">
        <WinTextBox
          v-model="form.ma" :label="ten('ma')" :hint="laSua ? t('nghiPhep.loaiNghi.goiY.maBatBien') : t('nghiPhep.loaiNghi.goiY.ma')"
          :error="loi.ma" :maxlength="30" :readonly="laSua" required
        />
        <WinTextBox v-model="form.ten" :label="ten('ten')" :error="loi.ten" :maxlength="100" required />
        <WinComboBox v-model="form.nhom" :options="dsNhom" :label="ten('nhom')" :disabled="laSua" required />
        <WinComboBox v-model="form.traLuong" :options="dsTraLuong" :label="ten('traLuong')" required />
        <WinComboBox
          v-model="form.donViToiThieu" :options="dsDonVi" :label="ten('donViToiThieu')" :error="loi.donViToiThieu" required
        />
        <WinComboBox v-model="form.cachDemNgay" :options="dsCachDem" :label="ten('cachDemNgay')" required />
        <WinNumberBox
          v-model="form.gioiHanNgay" :label="ten('gioiHanNgay')" :hint="t('nghiPhep.loaiNghi.goiY.gioiHanNgay')"
          :error="loi.gioiHanNgay" :decimals="1" :step="0.5" :suffix="t('chung.donVi.ngay')"
        />
        <WinNumberBox
          v-model="form.nguongCap2Ngay" :label="ten('nguongCap2Ngay')" :hint="t('nghiPhep.loaiNghi.goiY.nguongCap2Ngay')"
          :error="loi.nguongCap2Ngay" :decimals="1" :step="0.5" :suffix="t('chung.donVi.ngay')"
        />
        <WinNumberBox
          v-model="form.thuTu" :label="ten('thuTu')" :hint="t('nghiPhep.loaiNghi.goiY.thuTu')" :error="loi.thuTu" required
        />
        <div class="flex flex-col justify-center gap-3">
          <WinCheckbox v-model="form.truQuy" :label="ten('truQuy')" :disabled="!coTheTruQuy" />
          <WinCheckbox v-model="form.canGiayTo" :label="ten('canGiayTo')" />
        </div>
      </div>
    </WinCard>
    <template #tom-tat>
      <p class="text-sm text-fg-muted">{{ t('nghiPhep.loaiNghi.goiY.truQuy') }}</p>
      <p class="text-sm text-fg-muted">{{ t('nghiPhep.loaiNghi.tomTat') }}</p>
    </template>
  </TrangFormCauHinh>
</template>
