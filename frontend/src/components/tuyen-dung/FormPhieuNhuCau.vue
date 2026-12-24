<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinComboBox, WinDatePicker, WinDrawer, WinInfoBar, WinTextArea, WinNumberBox, WinTextBox } from '@/components/ui'
import { useLuaChonDanhMuc } from '@/composables/useDanhMuc'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import { useCapBac, useCayBoPhan, useChucDanh } from '@/composables/useToChuc'
import { useGhiPhieuNhuCau } from '@/composables/useTuyenDung'
import type { LoaiHinhLamViec, LyDoTuyenDung, NhomLaoDong, PhieuNhuCauFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { luaChonBoPhan } from '@/utils/cayBoPhan'
import { sangLocalDate } from '@/utils/dinhDang'
import { DO_DAI_PHIEU, formPhieuRong, formTuPhieu, kiemTraPhieu, sangInputPhieu, type FormPhieuNhuCau, type LoiTruong, type TruongPhieu } from '@/utils/formPhieuNhuCau'
import { chuanHoaLoi } from '@/utils/loi'

/** Lập / sửa phiếu nhu cầu (F2E.1 – 01 §5.2). `phieu` ≠ null ⇒ sửa (chỉ khi nháp). Phạm vi bộ phận do backend kiểm. */
const props = defineProps<{ phieu: PhieuNhuCauFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ daLuu: [id: number] }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { dangLuu, taoAsync, capNhatAsync } = useGhiPhieuNhuCau()

const form = ref<FormPhieuNhuCau>(formPhieuRong())
const loiTruong = ref<LoiTruong<TruongPhieu>>({})
const loiChung = ref('')
const homNay = sangLocalDate(new Date())

const { danhSach: boPhan } = useCayBoPhan(true)
const { danhSach: chucDanh } = useChucDanh(() => form.value.boPhanId, true)
const { danhSach: capBac } = useCapBac()
const { luaChon: luaChonTrinhDo } = useLuaChonDanhMuc('TRINH_DO_HOC_VAN')
const { tuKhoa: tuKhoaNv, luaChon: luaChonNv } = useChonNhanVienLienKet()

const luaChonBp = computed(() => luaChonBoPhan(boPhan.value))
const luaChonCd = computed<LuaChon<number>[]>(() => chucDanh.value.map((c) => ({ value: c.id, label: c.ten, moTa: c.ma })))
const luaChonCb = computed<LuaChon<number>[]>(() => capBac.value.map((c) => ({ value: c.id, label: t('chung.capBac', { bac: c.bac, ten: c.ten }) })))
const luaChonNhom = computed<LuaChon<NhomLaoDong>[]>(() => (['XOAY_CA', 'BO'] as const).map((n) => ({ value: n, label: t(`chung.nhomLaoDong.${n}`) })))
const luaChonLyDo = computed<LuaChon<LyDoTuyenDung>[]>(() =>
  (['BO_SUNG_NHAN_LUC', 'THAY_THE', 'VI_TRI_MOI', 'THOI_VU'] as const).map((l) => ({ value: l, label: t(`tuyenDung.enum.lyDo.${l}`) })))
const luaChonLoaiHinh = computed<LuaChon<LoaiHinhLamViec>[]>(() =>
  (['TOAN_THOI_GIAN', 'BAN_THOI_GIAN', 'THOI_VU'] as const).map((l) => ({ value: l, label: t(`tuyenDung.enum.loaiHinh.${l}`) })))

const loi = computed(() => {
  const kq: Partial<Record<TruongPhieu, string>> = {}
  for (const [k, v] of Object.entries(loiTruong.value)) if (v) kq[k as TruongPhieu] = t(`thongBao.${v.ma}` as never, v.thamSo ?? {})
  return kq
})

watch(open, (mo) => {
  if (!mo) return
  loiTruong.value = {}
  loiChung.value = ''
  form.value = props.phieu ? formTuPhieu(props.phieu) : formPhieuRong()
})

/** Đổi bộ phận: chức danh cũ có thể không còn thuộc; gợi ý nhóm lao động mặc định của bộ phận (05 §5.2). */
function doiBoPhan(id: number | null): void {
  if (id === form.value.boPhanId) return
  form.value.boPhanId = id
  form.value.chucDanhId = null
  const bp = boPhan.value.find((b) => b.id === id)
  if (bp) form.value.nhomLaoDong = bp.nhomLaoDongMacDinh
}

async function luu(): Promise<void> {
  loiChung.value = ''
  loiTruong.value = kiemTraPhieu(form.value, (k) => t(`tuyenDung.phieu.truong.${k}` as never), props.phieu?.ngayLap ?? homNay)
  if (Object.keys(loiTruong.value).length > 0) return
  try {
    const p = props.phieu
    const kq = p ? await capNhatAsync(p.id, p.rowVersion, sangInputPhieu(form.value)) : await taoAsync(sangInputPhieu(form.value))
    thongBao.thanhCong(p ? t('thongBao.N5002') : t('thongBao.N5001', { so: kq.soPhieu }))
    open.value = false
    emit('daLuu', kq.id)
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDrawer
    v-model:open="open" width="720px" :persistent="dangLuu"
    :title="t(props.phieu ? 'tuyenDung.phieu.form.sua' : 'tuyenDung.phieu.form.tao')" :subtitle="props.phieu?.soPhieu"
  >
    <form id="form-phieu-nhu-cau" class="flex flex-col gap-6" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <fieldset class="flex flex-col gap-4">
        <legend class="mb-3 text-base font-semibold text-fg">{{ t('tuyenDung.phieu.form.nhomViTri') }}</legend>
        <div class="grid gap-4 sm:grid-cols-2">
          <WinComboBox
            :model-value="form.boPhanId" :options="luaChonBp" :label="t('tuyenDung.phieu.truong.boPhanId')" required
            :error="loi.boPhanId" @update:model-value="doiBoPhan"
          />
          <WinComboBox
            v-model="form.chucDanhId" :options="luaChonCd" :label="t('tuyenDung.phieu.truong.chucDanhId')" required
            :disabled="!form.boPhanId" :error="loi.chucDanhId"
          />
          <WinComboBox v-model="form.capBacId" :options="luaChonCb" :label="t('tuyenDung.phieu.truong.capBacId')" clearable />
          <WinNumberBox v-model="form.soLuong" :min="1" spin :label="t('tuyenDung.phieu.truong.soLuong')" required :error="loi.soLuong" />
          <WinComboBox v-model="form.loaiHinhLamViec" :options="luaChonLoaiHinh" :label="t('tuyenDung.phieu.truong.loaiHinhLamViec')" required />
          <WinComboBox
            v-model="form.nhomLaoDong" :options="luaChonNhom" :label="t('tuyenDung.phieu.truong.nhomLaoDong')" required
            :hint="t('tuyenDung.phieu.goiY.nhomLaoDong')" :error="loi.nhomLaoDong"
          />
          <WinComboBox v-model="form.lyDo" :options="luaChonLyDo" :label="t('tuyenDung.phieu.truong.lyDo')" required :error="loi.lyDo" />
          <WinComboBox
            v-if="form.lyDo === 'THAY_THE'" v-model="form.nhanVienThayTheId" :options="luaChonNv"
            :label="t('tuyenDung.phieu.truong.nhanVienThayTheId')" required :error="loi.nhanVienThayTheId" @tim-kiem="tuKhoaNv = $event"
          />
        </div>
        <div v-if="form.lyDo === 'THOI_VU'" class="grid gap-4 sm:grid-cols-2">
          <WinDatePicker v-model="form.thoiVuTuNgay" :label="t('tuyenDung.phieu.truong.thoiVuTuNgay')" required :error="loi.thoiVu" />
          <WinDatePicker v-model="form.thoiVuDenNgay" :label="t('tuyenDung.phieu.truong.thoiVuDenNgay')" required :min="form.thoiVuTuNgay || undefined" />
        </div>
        <div class="grid gap-4 sm:grid-cols-2">
          <WinDatePicker v-model="form.ngayCanCo" :label="t('tuyenDung.phieu.truong.ngayCanCo')" required :min="homNay" :error="loi.ngayCanCo" />
        </div>
      </fieldset>

      <fieldset class="flex flex-col gap-4">
        <legend class="mb-3 text-base font-semibold text-fg">{{ t('tuyenDung.phieu.form.nhomYeuCau') }}</legend>
        <WinTextArea
          v-model="form.moTaCongViec" :label="t('tuyenDung.phieu.truong.moTaCongViec')" required :rows="5"
          :maxlength="DO_DAI_PHIEU.moTa" :error="loi.moTaCongViec"
        />
        <div class="grid gap-4 sm:grid-cols-2">
          <WinComboBox v-model="form.trinhDoToiThieuId" :options="luaChonTrinhDo" :label="t('tuyenDung.phieu.truong.trinhDoToiThieuId')" clearable />
          <WinTextBox v-model="form.yeuCauNgoaiNgu" :label="t('tuyenDung.phieu.truong.yeuCauNgoaiNgu')" :maxlength="DO_DAI_PHIEU.yeuCau" />
          <WinTextBox v-model="form.yeuCauKinhNghiem" :label="t('tuyenDung.phieu.truong.yeuCauKinhNghiem')" :maxlength="DO_DAI_PHIEU.yeuCau" />
          <WinTextBox v-model="form.yeuCauChungChi" :label="t('tuyenDung.phieu.truong.yeuCauChungChi')" :maxlength="DO_DAI_PHIEU.yeuCau" />
          <WinNumberBox
            v-model="form.luongDuKienTu" :suffix="t('chung.donVi.tien')" :label="t('tuyenDung.phieu.truong.luongDuKienTu')"
            :hint="t('tuyenDung.phieu.goiY.luong')" :error="loi.luongDuKien"
          />
          <WinNumberBox v-model="form.luongDuKienDen" :suffix="t('chung.donVi.tien')" :label="t('tuyenDung.phieu.truong.luongDuKienDen')" />
        </div>
      </fieldset>
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" type="submit" form="form-phieu-nhu-cau" :loading="dangLuu">{{ t('chung.luu') }}</WinButton>
    </template>
  </WinDrawer>
</template>
