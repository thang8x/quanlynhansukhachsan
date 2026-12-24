<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinCard, WinComboBox, WinDatePicker, WinTextBox } from '@/components/ui'
import { useQuocTichVietNam } from '@/composables/useDanhMuc'
import { useTinhThanh } from '@/composables/useTinhThanh'
import type { GioiTinh } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import type { FormHoSo, TruongHoSo } from '@/utils/formHoSoTuyenDung'

/** Khối "Thông tin ứng viên": nhân thân + liên hệ. Nơi sinh chọn được cả tên tỉnh cũ trước sắp xếp 2025. */
const props = defineProps<{ loi: Partial<Record<TruongHoSo, string>>; homNay: string }>()
const form = defineModel<FormHoSo>('form', { required: true })
const { t } = useI18n()
const { luaChon: luaChonQuocTich } = useQuocTichVietNam()
const { luaChon: luaChonTinh } = useTinhThanh(true)
const luaChonGioiTinh = computed<LuaChon<GioiTinh>[]>(() => (['NAM', 'NU', 'KHAC'] as const).map((g) => ({ value: g, label: t(`tuyenDung.enum.gioiTinh.${g}`) })))
const tr = (k: string) => t(`tuyenDung.hoSo.truong.${k}`)
</script>

<template>
  <WinCard :title="t('tuyenDung.hoSo.form.nhomCaNhan')">
    <div class="grid gap-4 sm:grid-cols-6">
      <WinTextBox v-model="form.hoTen" :label="tr('hoTen')" required :maxlength="150" :error="props.loi.hoTen" class="sm:col-span-4" />
      <WinComboBox v-model="form.gioiTinh" :options="luaChonGioiTinh" :label="tr('gioiTinh')" clearable class="sm:col-span-2" />
      <WinDatePicker v-model="form.ngaySinh" :label="tr('ngaySinh')" required :max="props.homNay" :error="props.loi.ngaySinh" class="sm:col-span-2" />
      <WinComboBox v-model="form.noiSinhTinhThanhId" :options="luaChonTinh" :label="tr('noiSinhTinhThanhId')" clearable class="sm:col-span-2" />
      <WinComboBox v-model="form.quocTichId" :options="luaChonQuocTich" :label="tr('quocTichId')" clearable class="sm:col-span-2" />
      <WinTextBox v-model="form.soDienThoai" type="tel" :label="tr('soDienThoai')" required :error="props.loi.soDienThoai" class="sm:col-span-2" />
      <WinTextBox v-model="form.email" type="email" :label="tr('email')" :maxlength="256" :error="props.loi.email" class="sm:col-span-2" />
      <WinTextBox v-model="form.soCCCD" chi-so :label="tr('soCCCD')" :maxlength="12" :error="props.loi.soCCCD" class="sm:col-span-2" />
      <WinTextBox v-model="form.diaChiLienHe" :label="tr('diaChiLienHe')" :maxlength="500" class="sm:col-span-6" />
    </div>
  </WinCard>
</template>
