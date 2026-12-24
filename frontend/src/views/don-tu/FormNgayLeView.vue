<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinCard, WinComboBox, WinDatePicker, WinInfoBar, WinTextBox } from '@/components/ui'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useGhiCauHinhNghiPhep, useNgayLe } from '@/composables/useCauHinhNghiPhep'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import type { LoaiNgayLe } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay } from '@/utils/dinhDang'
import {
  DS_LOAI_NGAY_LE, formNgayLeRong, formTuNgayLe, kiemTraNgayLe, thuCuaNgay, type FormNgayLe, type TruongNgayLe,
} from '@/utils/formNghiPhep'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Trang thêm / sửa ngày lễ (FR-CH-01). Sửa chỉ đổi tên, loại (đổi ngày = xóa rồi thêm). Trùng ngày ⇒ E7019 ở ô ngày;
 * kỳ đã chốt ⇒ E7005. Lưu xong có W7008 (lễ theo luật rơi T7 / CN) ⇒ hiện cảnh báo kèm ngày gợi ý.
 */
const props = defineProps<{ id?: number }>()
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const laSua = computed(() => props.id !== undefined)
const namQuery = Number(route.query.nam)
const nam = Number.isInteger(namQuery) && namQuery >= 2000 ? namQuery : new Date().getFullYear()
const veTruoc = { name: 'don-tu.cau-hinh', query: { tab: 'ngay-le', nam: String(nam) } }

const { danhSach, loading, error } = useNgayLe(nam, laSua)
const banGhi = computed(() => danhSach.value.find((x) => x.id === props.id) ?? null)
const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormNgayLe, TruongNgayLe>(() =>
  laSua.value ? (banGhi.value ? formTuNgayLe(banGhi.value) : null) : formNgayLeRong())
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiCauHinhNghiPhep()

const loiTai = computed(() => {
  if (error.value) return chuanHoaLoi(error.value).message
  return laSua.value && !loading.value && !banGhi.value ? t('thongBao.E0012') : ''
})
const ten = (k: string) => t(`nghiPhep.ngayLe.truong.${k}`)
const dsLoai = computed(() => DS_LOAI_NGAY_LE.map((v) => ({ value: v as LoaiNgayLe, label: t(`nghiPhep.loaiNgayLe.${v}`) })))
const thu = computed(() => (form.value?.ngay ? t(`nghiPhep.thu.${thuCuaNgay(form.value.ngay)}`) : ''))
const loiChung = ref('')

async function luu(): Promise<void> {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraNgayLe(f, ten)
  if (Object.keys(loiTruong.value).length) return
  try {
    const kq = laSua.value && banGhi.value
      ? await ghi.capNhatNgayLeAsync({ id: banGhi.value.id, rowVersion: banGhi.value.rowVersion, ten: f.ten.trim(), loai: f.loai })
      : await ghi.taoNgayLeAsync({ ngay: f.ngay, ten: f.ten.trim(), loai: f.loai })
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N7011', { ngay: dinhDangNgay(f.ngay) }))
    const goiY = kq.ngayLe.goiYNgayNghiBu
    if (kq.canhBao.includes('W7008') && goiY) thongBao.canhBao(t('thongBao.W7008', { ngay: dinhDangNgay(goiY) }))
    void router.push(veTruoc)
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.ma === 'NGAY_LE_DA_TON_TAI') loiTruong.value = { ngay: { ma: 'E7019' } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="laSua ? t('nghiPhep.ngayLe.form.sua') : t('nghiPhep.ngayLe.form.tao')"
    :mo-ta="t('nghiPhep.ngayLe.form.moTa')" :ve-truoc="veTruoc" :nhan-quay-lai="t('nghiPhep.cauHinh.tieuDe')"
    :dang-tai="laSua && loading && !form" :dang-luu="ghi.dangLuu.value" :loi-chung="loiChung" :loi-tai="loiTai"
    @luu="luu" @roi-trang="roiTrang"
  >
    <WinCard v-if="form">
      <div class="grid gap-4 sm:grid-cols-2">
        <WinDatePicker
          v-if="!laSua" v-model="form.ngay" :label="ten('ngay')" :hint="thu" :error="loi.ngay" required
        />
        <WinTextBox
          v-else :model-value="`${thu} ${dinhDangNgay(form.ngay)}`" :label="ten('ngay')" :hint="t('nghiPhep.ngayLe.goiY.ngaySua')" readonly
        />
        <WinComboBox v-model="form.loai" :options="dsLoai" :label="ten('loai')" :hint="t('nghiPhep.ngayLe.goiY.loai')" required />
        <WinTextBox v-model="form.ten" :label="ten('ten')" :error="loi.ten" :maxlength="200" required class="sm:col-span-2" />
      </div>
    </WinCard>
    <template #tom-tat>
      <WinInfoBar
        v-if="form?.loai === 'THEO_LUAT' && form.ngay && thuCuaNgay(form.ngay) % 6 === 0" severity="warning"
        :message="t('nghiPhep.ngayLe.tomTat')"
      />
      <p v-else class="text-sm text-fg-muted">{{ t('nghiPhep.ngayLe.tomTat') }}</p>
    </template>
  </TrangFormCauHinh>
</template>
