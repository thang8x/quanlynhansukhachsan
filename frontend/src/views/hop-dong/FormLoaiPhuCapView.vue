<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { WinCard, WinCheckbox, WinComboBox, WinNumberBox, WinTextBox } from '@/components/ui'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useGhiCauHinhHopDong, useLoaiPhuCap } from '@/composables/useCauHinhHopDong'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import type { CachTinhPhuCap, CoSoTinhPhuCap, DonViTinhPhuCap } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import {
  formLoaiPhuCapRong, formTuLoaiPhuCap, inputLoaiPhuCap, kiemTraLoaiPhuCap, type FormLoaiPhuCap, type TruongLoaiPhuCap,
} from '@/utils/formCauHinhHopDong'
import { DS_CACH_TINH_PHU_CAP, DS_CO_SO_TINH_PHU_CAP, DS_DON_VI_TINH_PHU_CAP } from '@/utils/hopDong'
import { chuanHoaLoi } from '@/utils/loi'

/** Trang thêm / sửa loại phụ cấp (FR-PC-01/03). `id` có ⇒ sửa. Trùng mã ⇒ E6001 gắn vào ô mã. */
const props = defineProps<{ id?: number }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const laSua = computed(() => props.id !== undefined)
const veTruoc = { name: 'nhan-su.hop-dong.cau-hinh', query: { tab: 'phu-cap' } }

const { danhSach, loading, error } = useLoaiPhuCap(null, laSua)
const banGhi = computed(() => danhSach.value.find((x) => x.id === props.id) ?? null)
const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormLoaiPhuCap, TruongLoaiPhuCap>(() =>
  laSua.value ? (banGhi.value ? formTuLoaiPhuCap(banGhi.value) : null) : formLoaiPhuCapRong())
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiCauHinhHopDong()

const loiTai = computed(() => {
  if (error.value) return chuanHoaLoi(error.value).message
  return laSua.value && !loading.value && !banGhi.value ? t('thongBao.E0012') : ''
})
const dsCachTinh = computed(() => DS_CACH_TINH_PHU_CAP.map((v) => ({ value: v as CachTinhPhuCap, label: t(`hopDong.cachTinh.${v}`) })))
const dsDonViTinh = computed(() =>
  DS_DON_VI_TINH_PHU_CAP.map((v) => ({ value: v as DonViTinhPhuCap, label: t(`hopDong.donViTinh.${v}`) })))
const dsCoSoTinh = computed(() =>
  DS_CO_SO_TINH_PHU_CAP.map((v) => ({ value: v as CoSoTinhPhuCap, label: t(`hopDong.coSoTinh.${v}`) })))
const ten = (k: string) => t(`hopDong.phuCap.truong.${k}`)
const loiChung = ref('')

async function luu(): Promise<void> {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraLoaiPhuCap(f, ten)
  if (Object.keys(loiTruong.value).length) return
  try {
    const input = inputLoaiPhuCap(f)
    if (laSua.value && banGhi.value) await ghi.capNhatLoaiPhuCapAsync({ ...input, id: banGhi.value.id, rowVersion: banGhi.value.rowVersion })
    else await ghi.taoLoaiPhuCapAsync(input)
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N6015'))
    void router.push(veTruoc)
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.ma === 'MA_PHU_CAP_DA_TON_TAI') loiTruong.value = { ma: { ma: 'E6001' } }
    else if (l.ma === 'LOAI_PHU_CAP_DA_SU_DUNG') loiChung.value = t('thongBao.E6038')
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="laSua ? t('hopDong.phuCap.form.sua') : t('hopDong.phuCap.form.tao')"
    :mo-ta="t('hopDong.phuCap.form.moTa')" :ve-truoc="veTruoc" :nhan-quay-lai="t('hopDong.cauHinh.tieuDe')"
    :dang-tai="laSua && loading && !form" :dang-luu="ghi.dangLuu.value" :loi-chung="loiChung" :loi-tai="loiTai"
    @luu="luu" @roi-trang="roiTrang"
  >
    <WinCard v-if="form">
      <div class="grid gap-4 sm:grid-cols-2">
        <WinTextBox
          v-model="form.ma" :label="ten('ma')" :hint="t('hopDong.phuCap.goiY.ma')" :error="loi.ma" :maxlength="20" required
        />
        <WinTextBox v-model="form.ten" :label="ten('ten')" :error="loi.ten" :maxlength="200" required />
        <WinComboBox
          v-model="form.donViTinh" :options="dsDonViTinh" :label="ten('donViTinh')" :hint="t('hopDong.phuCap.goiY.donViTinh')"
          required
        />
        <WinComboBox v-if="form.donViTinh === 'TY_LE'" v-model="form.coSoTinh" :options="dsCoSoTinh" :label="ten('coSoTinh')" required />
        <WinComboBox
          v-model="form.cachTinh" :options="dsCachTinh" :label="ten('cachTinh')" :hint="t('hopDong.phuCap.goiY.cachTinh')" required
        />
        <WinNumberBox
          v-model="form.mucMienThue" :label="ten('mucMienThue')" :hint="t('hopDong.phuCap.goiY.mucMienThue')"
          :error="loi.mucMienThue" :suffix="t('chung.donVi.tien')" :min="0"
        />
        <WinCheckbox v-model="form.chiuThue" :label="ten('chiuThue')" />
        <WinCheckbox v-model="form.tinhBaoHiem" :label="ten('tinhBaoHiem')" />
      </div>
    </WinCard>
    <template #tom-tat>
      <p class="text-sm text-fg-muted">{{ t('hopDong.phuCap.goiY.tomTat') }}</p>
    </template>
  </TrangFormCauHinh>
</template>
