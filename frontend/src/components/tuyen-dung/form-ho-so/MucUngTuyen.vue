<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { WinCard, WinComboBox, WinDatePicker, WinNumberBox } from '@/components/ui'
import { useLuaChonDanhMuc } from '@/composables/useDanhMuc'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import type { LuaChon } from '@/types/ui'
import type { FormHoSo, TruongHoSo } from '@/utils/formHoSoTuyenDung'

/** Khối "Ứng tuyển": phiếu (cố định khi sửa), nguồn, người giới thiệu (khi giới thiệu nội bộ), ngày nộp, mong muốn. */
const props = defineProps<{ loi: Partial<Record<TruongHoSo, string>>; luaChonPhieu: LuaChon<number>[]; khoaPhieu: boolean; laGioiThieu: boolean; homNay: string }>()
const form = defineModel<FormHoSo>('form', { required: true })
const { t } = useI18n()
const { luaChon: luaChonNguon } = useLuaChonDanhMuc('NGUON_TUYEN_DUNG')
const { tuKhoa, luaChon: luaChonNv } = useChonNhanVienLienKet()
const tr = (k: string) => t(`tuyenDung.hoSo.truong.${k}`)
</script>

<template>
  <WinCard :title="t('tuyenDung.hoSo.form.nhomUngTuyen')">
    <div class="grid gap-4 sm:grid-cols-2">
      <WinComboBox
        v-model="form.phieuNhuCauTuyenDungId" :options="props.luaChonPhieu" :label="tr('phieuNhuCauTuyenDungId')" required
        :disabled="props.khoaPhieu" :error="props.loi.phieuNhuCauTuyenDungId" class="sm:col-span-2"
      />
      <WinComboBox v-model="form.nguonUngTuyenId" :options="luaChonNguon" :label="tr('nguonUngTuyenId')" required :error="props.loi.nguonUngTuyenId" />
      <WinComboBox
        v-if="props.laGioiThieu" v-model="form.nguoiGioiThieuId" :options="luaChonNv" :label="tr('nguoiGioiThieuId')" required
        :error="props.loi.nguoiGioiThieuId" @tim-kiem="tuKhoa = $event"
      />
      <WinDatePicker v-model="form.ngayNop" :label="tr('ngayNop')" required :max="props.homNay" :error="props.loi.ngayNop" />
      <WinNumberBox v-model="form.luongMongMuon" :suffix="t('chung.donVi.tien')" :label="tr('luongMongMuon')" :error="props.loi.luongMongMuon" />
      <WinDatePicker v-model="form.ngayCoTheDiLam" :label="tr('ngayCoTheDiLam')" clearable />
    </div>
  </WinCard>
</template>
