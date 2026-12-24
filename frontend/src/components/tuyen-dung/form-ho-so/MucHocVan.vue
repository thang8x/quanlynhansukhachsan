<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { WinCard, WinComboBox, WinTextArea, WinTextBox } from '@/components/ui'
import DanhSachChungChiUngVien from '../DanhSachChungChiUngVien.vue'
import { useLuaChonDanhMuc } from '@/composables/useDanhMuc'
import type { FormHoSo, TruongHoSo } from '@/utils/formHoSoTuyenDung'

/** Khối "Học vấn & kinh nghiệm" + chứng chỉ khai báo (chuyển sang hồ sơ NV khi tiếp nhận). */
const props = defineProps<{ loi: Partial<Record<TruongHoSo, string>> }>()
const form = defineModel<FormHoSo>('form', { required: true })
const { t } = useI18n()
const { luaChon: luaChonTrinhDo } = useLuaChonDanhMuc('TRINH_DO_HOC_VAN')
const tr = (k: string) => t(`tuyenDung.hoSo.truong.${k}`)
</script>

<template>
  <WinCard :title="t('tuyenDung.hoSo.form.nhomHocVan')">
    <div class="flex flex-col gap-4">
      <div class="grid gap-4 sm:grid-cols-3">
        <WinComboBox v-model="form.trinhDoHocVanId" :options="luaChonTrinhDo" :label="tr('trinhDoHocVanId')" clearable />
        <WinTextBox v-model="form.chuyenNganh" :label="tr('chuyenNganh')" :maxlength="200" />
        <WinTextBox v-model="form.ngoaiNgu" :label="tr('ngoaiNgu')" :maxlength="500" />
      </div>
      <WinTextArea v-model="form.kinhNghiem" :label="tr('kinhNghiem')" :rows="4" :maxlength="2000" />
      <div class="border-t border-stroke pt-4">
        <DanhSachChungChiUngVien v-model="form.chungChi" :loi="props.loi.chungChi" />
      </div>
    </div>
  </WinCard>
</template>
