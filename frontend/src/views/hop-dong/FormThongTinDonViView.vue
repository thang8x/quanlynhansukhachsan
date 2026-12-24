<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { WinCard, WinComboBox, WinTextBox } from '@/components/ui'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useGhiCauHinhHopDong, useThongTinDonVi } from '@/composables/useCauHinhHopDong'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import type { VungLuongToiThieu } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import {
  formTuThongTinDonVi, inputThongTinDonVi, kiemTraThongTinDonVi, type FormThongTinDonVi, type TruongThongTinDonVi,
} from '@/utils/formCauHinhHopDong'
import { DS_VUNG } from '@/utils/hopDong'
import { chuanHoaLoi } from '@/utils/loi'

/** Trang sửa thông tin đơn vị (FR-DV-01) – một bản ghi duy nhất; dùng cho mẫu in (DonVi.*) và vùng lương tối thiểu. */
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const veTruoc = { name: 'nhan-su.hop-dong.cau-hinh', query: { tab: 'don-vi' } }

const { donVi, loading, error } = useThongTinDonVi()
const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormThongTinDonVi, TruongThongTinDonVi>(() =>
  (donVi.value ? formTuThongTinDonVi(donVi.value) : null))
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiCauHinhHopDong()

const loiTai = computed(() => (error.value ? chuanHoaLoi(error.value).message : ''))
const dsVung = computed(() => DS_VUNG.map((v) => ({ value: v as VungLuongToiThieu, label: t(`hopDong.vung.${v}`) })))
const ten = (k: string) => t(`hopDong.donVi.truong.${k}`)
const loiChung = ref('')

async function luu(): Promise<void> {
  const f = form.value
  if (!f || !donVi.value) return
  loiChung.value = ''
  loiTruong.value = kiemTraThongTinDonVi(f, ten)
  if (Object.keys(loiTruong.value).length) return
  try {
    await ghi.capNhatThongTinDonViAsync({ ...inputThongTinDonVi(f), rowVersion: donVi.value.rowVersion })
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N6016'))
    void router.push(veTruoc)
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="t('hopDong.donVi.form.sua')" :mo-ta="t('hopDong.donVi.form.moTa')"
    :ve-truoc="veTruoc" :nhan-quay-lai="t('hopDong.cauHinh.tieuDe')" :dang-tai="loading && !form"
    :dang-luu="ghi.dangLuu.value" :loi-chung="loiChung" :loi-tai="loiTai" @luu="luu" @roi-trang="roiTrang"
  >
    <template v-if="form">
      <WinCard :title="t('hopDong.donVi.nhom.phapNhan')">
        <div class="grid gap-4 sm:grid-cols-2">
          <WinTextBox
            v-model="form.tenPhapNhan" :label="ten('tenPhapNhan')" :error="loi.tenPhapNhan" :maxlength="300" required
            class="sm:col-span-2"
          />
          <WinTextBox v-model="form.tenVietTat" :label="ten('tenVietTat')" :maxlength="100" />
          <WinTextBox v-model="form.maSoThue" :label="ten('maSoThue')" :maxlength="20" inputmode="numeric" />
          <WinTextBox v-model="form.diaChi" :label="ten('diaChi')" :maxlength="500" class="sm:col-span-2" />
        </div>
      </WinCard>
      <WinCard :title="t('hopDong.donVi.nhom.lienHe')">
        <div class="grid gap-4 sm:grid-cols-2">
          <WinTextBox v-model="form.dienThoai" type="tel" :label="ten('dienThoai')" :maxlength="30" />
          <WinTextBox v-model="form.email" type="email" :label="ten('email')" :error="loi.email" :maxlength="150" />
          <WinTextBox v-model="form.soTaiKhoan" :label="ten('soTaiKhoan')" :maxlength="30" chi-so />
          <WinTextBox v-model="form.nganHang" :label="ten('nganHang')" :maxlength="200" />
        </div>
      </WinCard>
      <WinCard :title="t('hopDong.donVi.nhom.hopDong')">
        <div class="grid gap-4 sm:grid-cols-2">
          <WinComboBox v-model="form.vung" :options="dsVung" :label="ten('vung')" :hint="t('hopDong.donVi.goiY.vung')" required />
          <WinTextBox v-model="form.thoiGioLamViecBo" :label="ten('thoiGioLamViecBo')" :maxlength="300" />
          <WinTextBox v-model="form.thoiGioLamViecXoayCa" :label="ten('thoiGioLamViecXoayCa')" :maxlength="300" />
          <WinTextBox
            v-model="form.diaDiemLamViecMacDinh" :label="ten('diaDiemLamViecMacDinh')" :maxlength="300" class="sm:col-span-2"
          />
        </div>
      </WinCard>
    </template>
    <template #tom-tat>
      <p class="text-sm text-fg-muted">{{ t('hopDong.donVi.form.moTa') }}</p>
    </template>
  </TrangFormCauHinh>
</template>
