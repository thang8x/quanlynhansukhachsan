<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { WinCard, WinCheckbox, WinComboBox, WinDatePicker, WinInfoBar, WinTextBox } from '@/components/ui'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useGhiCauHinhHopDong, useNguoiKyDaiDien } from '@/composables/useCauHinhHopDong'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { sangLocalDate } from '@/utils/dinhDang'
import {
  formNguoiKyRong, formTuNguoiKy, inputNguoiKy, kiemTraNguoiKy, type FormNguoiKy, type TruongNguoiKy,
} from '@/utils/formCauHinhHopDong'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Trang thêm / sửa người ký đại diện (FR-KY-01, BR-41). Không phải đại diện theo pháp luật ⇒ bắt buộc số giấy
 * ủy quyền (E6029). Người hoạt động đầu tiên tự thành mặc định (backend).
 */
const props = defineProps<{ id?: number }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const laSua = computed(() => props.id !== undefined)
const veTruoc = { name: 'nhan-su.hop-dong.cau-hinh', query: { tab: 'nguoi-ky' } }

const { danhSach, loading, error } = useNguoiKyDaiDien(laSua)
const banGhi = computed(() => danhSach.value.find((x) => x.id === props.id) ?? null)
const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormNguoiKy, TruongNguoiKy>(() =>
  laSua.value ? (banGhi.value ? formTuNguoiKy(banGhi.value) : null) : formNguoiKyRong(sangLocalDate(new Date())))
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiCauHinhHopDong()

const { tuKhoa, luaChon } = useChonNhanVienLienKet()
/** Nhân viên đang liên kết có thể không nằm trong trang kết quả tìm kiếm ⇒ luôn giữ trong danh sách. */
const dsNhanVien = computed<LuaChon<number>[]>(() => {
  const nv = banGhi.value?.nhanVien
  if (!nv || luaChon.value.some((x) => x.value === nv.id)) return luaChon.value
  return [{ value: nv.id, label: `${nv.hoTen} (${nv.maNhanVien})` }, ...luaChon.value]
})

const loiTai = computed(() => {
  if (error.value) return chuanHoaLoi(error.value).message
  return laSua.value && !loading.value && !banGhi.value ? t('thongBao.E0012') : ''
})
const ten = (k: string) => t(`hopDong.nguoiKy.truong.${k}`)
const loiChung = ref('')

const MA_LOI_THEO_TRUONG: Partial<Record<string, [TruongNguoiKy, string]>> = {
  THIEU_GIAY_UY_QUYEN: ['soGiayUyQuyen', 'E6029'],
  KHOANG_NGAY_KHONG_HOP_LE: ['hieuLucDen', 'E0011'],
}

async function luu(): Promise<void> {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraNguoiKy(f, ten)
  if (Object.keys(loiTruong.value).length) return
  try {
    const input = inputNguoiKy(f)
    if (laSua.value && banGhi.value) await ghi.capNhatNguoiKyAsync({ ...input, id: banGhi.value.id, rowVersion: banGhi.value.rowVersion })
    else await ghi.taoNguoiKyAsync(input)
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N6014'))
    void router.push(veTruoc)
  } catch (e) {
    const l = chuanHoaLoi(e)
    const theoTruong = MA_LOI_THEO_TRUONG[l.ma]
    if (theoTruong) loiTruong.value = { [theoTruong[0]]: { ma: theoTruong[1] } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="laSua ? t('hopDong.nguoiKy.form.sua') : t('hopDong.nguoiKy.form.tao')"
    :mo-ta="t('hopDong.nguoiKy.form.moTa')" :ve-truoc="veTruoc" :nhan-quay-lai="t('hopDong.cauHinh.tieuDe')"
    :dang-tai="laSua && loading && !form" :dang-luu="ghi.dangLuu.value" :loi-chung="loiChung" :loi-tai="loiTai"
    @luu="luu" @roi-trang="roiTrang"
  >
    <template v-if="form">
      <WinCard :title="t('hopDong.nguoiKy.form.nhomThongTin')">
        <div class="grid gap-4 sm:grid-cols-2">
          <WinTextBox v-model="form.hoTen" :label="ten('hoTen')" :error="loi.hoTen" :maxlength="150" required />
          <WinTextBox v-model="form.chucVu" :label="ten('chucVu')" :error="loi.chucVu" :maxlength="150" required />
          <WinComboBox
            v-model="form.nhanVienId" :options="dsNhanVien" :label="ten('nhanVienId')" :hint="t('hopDong.nguoiKy.goiY.nhanVienId')"
            clearable class="sm:col-span-2" @tim-kiem="tuKhoa = $event"
          />
        </div>
      </WinCard>
      <WinCard :title="t('hopDong.nguoiKy.form.nhomCanCu')">
        <div class="grid gap-4 sm:grid-cols-2">
          <WinCheckbox v-model="form.laDaiDienPhapLuat" :label="ten('laDaiDienPhapLuat')" class="sm:col-span-2" />
          <template v-if="!form.laDaiDienPhapLuat">
            <WinTextBox
              v-model="form.soGiayUyQuyen" :label="ten('soGiayUyQuyen')" :error="loi.soGiayUyQuyen" :maxlength="100" required
            />
            <WinDatePicker v-model="form.ngayUyQuyen" :label="ten('ngayUyQuyen')" clearable />
          </template>
          <WinDatePicker v-model="form.hieuLucTu" :label="ten('hieuLucTu')" :error="loi.hieuLucTu" required />
          <WinDatePicker
            v-model="form.hieuLucDen" :label="ten('hieuLucDen')" :hint="t('hopDong.nguoiKy.goiY.hieuLucDen')"
            :error="loi.hieuLucDen" :min="form.hieuLucTu || undefined" clearable
          />
        </div>
      </WinCard>
    </template>
    <template #tom-tat>
      <WinInfoBar v-if="banGhi?.laMacDinh" severity="info" :message="t('hopDong.nguoiKy.goiY.laMacDinh')" />
      <p class="text-sm text-fg-muted">{{ t('hopDong.nguoiKy.goiY.tomTat') }}</p>
    </template>
  </TrangFormCauHinh>
</template>
