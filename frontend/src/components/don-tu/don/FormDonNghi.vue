<script setup lang="ts">
import { computed, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinComboBox, WinDatePicker, WinFileUpload, WinNumberBox, WinTextArea } from '@/components/ui'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import type { BuoiNghi, LoaiNghiPhepFieldsFragment } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { buoiChoPhep, chuanHoaBuoi, type FormDonNghi, type TruongDonNghi } from '@/utils/formDonNghi'

/**
 * Các ô của form đơn nghỉ (module-4/05 §3.2): NV (đơn hộ), loại, ngày + buổi theo đơn vị, số giờ (nghỉ bù), lý do, giấy tờ.
 * Buổi tự chỉnh về giá trị hợp lệ khi đổi loại / ngày. Xem trước do trang cha đảm nhận.
 */
const props = defineProps<{
  dsLoai: LoaiNghiPhepFieldsFragment[]
  donHo: boolean
  loi: Partial<Record<TruongDonNghi, string>>
  hoiTo: boolean
}>()
const form = defineModel<FormDonNghi>('form', { required: true })
const tep = defineModel<File[]>('tep', { default: () => [] })
const { t } = useI18n()
const ten = (k: TruongDonNghi | 'taiLieu') => t(`donTu.truong.${k}`)

const { tuKhoa, luaChon: luaChonNv } = useChonNhanVienLienKet()
const loai = computed(() => props.dsLoai.find((l) => l.id === form.value.loaiNghiPhepId) ?? null)
const donVi = computed(() => loai.value?.donViToiThieu ?? null)
const luaChonLoai = computed<LuaChon<number>[]>(() =>
  props.dsLoai.map((l) => ({ value: l.id, label: l.ten, moTa: t(`nghiPhep.nhom.${l.nhom}`) })))
const motNgay = computed(() => form.value.tuNgay !== '' && form.value.tuNgay === form.value.denNgay)
const luaChonBuoi = (dau: boolean) => computed<LuaChon<BuoiNghi>[]>(() =>
  buoiChoPhep(donVi.value, motNgay.value, dau).map((b) => ({ value: b, label: t(`donTu.buoi.${b}`) })))
const buoiDau = luaChonBuoi(true)
const buoiCuoi = luaChonBuoi(false)
const moTaLoai = computed(() => {
  if (!loai.value) return undefined
  const quy = loai.value.quyTru ? t('donTu.form.truQuy', { quy: t(`soDu.quy.${loai.value.quyTru}`) }) : t('donTu.form.khongTruQuy')
  return `${t('donTu.form.donVi', { donVi: t(`nghiPhep.donVi.${loai.value.donViToiThieu}`) })} · ${quy}`
})

watch(() => [form.value.loaiNghiPhepId, form.value.tuNgay, form.value.denNgay, form.value.buoiBatDau] as const, () => {
  const f = form.value
  if (f.tuNgay && (!f.denNgay || f.denNgay < f.tuNgay)) f.denNgay = f.tuNgay
  Object.assign(f, chuanHoaBuoi(f, donVi.value))
  if (donVi.value !== 'GIO') f.soGio = ''
})

const loaiNhanVien = (v: number | null) => (form.value.nhanVienId = v)
</script>

<template>
  <div class="grid gap-4 sm:grid-cols-2">
    <WinComboBox
      v-if="props.donHo" :model-value="form.nhanVienId" :options="luaChonNv" :label="ten('nhanVienId')"
      :placeholder="t('donTu.form.timNhanVien')" :error="props.loi.nhanVienId" required class="sm:col-span-2"
      @update:model-value="loaiNhanVien" @tim-kiem="tuKhoa = $event"
    />
    <WinComboBox
      v-model="form.loaiNghiPhepId" :options="luaChonLoai" :label="ten('loaiNghiPhepId')" :hint="moTaLoai"
      :error="props.loi.loaiNghiPhepId" required class="sm:col-span-2"
    />
    <div class="flex gap-2">
      <WinDatePicker v-model="form.tuNgay" :label="ten('tuNgay')" :error="props.loi.tuNgay" required class="min-w-0 flex-1" />
      <WinComboBox
        v-if="donVi === 'NUA_NGAY'" v-model="form.buoiBatDau" :options="buoiDau" :label="ten('buoiBatDau')" class="w-32"
      />
    </div>
    <div class="flex gap-2">
      <WinDatePicker
        v-model="form.denNgay" :label="ten('denNgay')" :min="form.tuNgay || undefined" :error="props.loi.denNgay" required
        class="min-w-0 flex-1"
      />
      <WinComboBox
        v-if="donVi === 'NUA_NGAY'" v-model="form.buoiKetThuc" :options="buoiCuoi" :label="ten('buoiKetThuc')"
        :disabled="motNgay" class="w-32"
      />
    </div>
    <WinNumberBox
      v-if="donVi === 'GIO'" v-model="form.soGio" :decimals="1" :min="0.5" :step="0.5" :label="ten('soGio')"
      :suffix="t('chung.donVi.gio')" :error="props.loi.soGio" required
    />
    <WinTextArea
      v-model="form.lyDo" :label="ten('lyDo')" :maxlength="500" :required="props.hoiTo"
      :hint="props.hoiTo ? t('donTu.form.goiYLyDoHoiTo') : undefined" :error="props.loi.lyDo" class="sm:col-span-2"
    />
    <WinFileUpload
      v-model="tep" :label="ten('taiLieu')" :duoi-cho-phep="['pdf', 'jpg', 'jpeg', 'png']" :dungLuongToiDaMB="10"
      :hint="loai?.canGiayTo ? t('donTu.form.canGiayTo') : t('donTu.form.goiYGiayTo')" class="sm:col-span-2"
    />
  </div>
</template>
