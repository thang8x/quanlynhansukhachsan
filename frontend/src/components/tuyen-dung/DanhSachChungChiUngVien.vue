<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Plus, Trash2 } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinDatePicker, WinTextBox } from '@/components/ui'
import type { LoaiChungChi } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import type { DongChungChi } from '@/utils/formHoSoTuyenDung'

/** Chứng chỉ ứng viên khai báo (thay cả tập khi lưu) – chuyển sang hồ sơ NV khi tiếp nhận. */
const props = defineProps<{ loi?: string }>()
const ds = defineModel<DongChungChi[]>({ required: true })
const { t } = useI18n()

const luaChonLoai = computed<LuaChon<LoaiChungChi>[]>(() =>
  (['NGOAI_NGU', 'NGHIEP_VU', 'ATTP', 'KHAM_SUC_KHOE', 'PCCC', 'KHAC'] as const).map((l) => ({ value: l, label: t(`tuyenDung.enum.loaiChungChi.${l}`) })))

const them = () => ds.value.push({ loai: 'NGHIEP_VU', ten: '', ngayCap: '', ngayHetHan: '' })
const xoa = (i: number) => ds.value.splice(i, 1)
</script>

<template>
  <div class="flex flex-col gap-2">
    <div class="flex items-center justify-between">
      <span class="text-sm text-fg">{{ t('tuyenDung.hoSo.truong.chungChi') }}</span>
      <WinButton size="sm" variant="subtle" :icon="Plus" @click="them">{{ t('tuyenDung.hoSo.form.themChungChi') }}</WinButton>
    </div>
    <div v-for="(c, i) in ds" :key="i" class="grid items-end gap-2 rounded-lg border border-stroke bg-subtle p-3 sm:grid-cols-[1fr_1.4fr_1fr_1fr_auto]">
      <WinComboBox v-model="c.loai" :options="luaChonLoai" :label="t('tuyenDung.hoSo.truong.loaiChungChi')" />
      <WinTextBox v-model="c.ten" :label="t('tuyenDung.hoSo.truong.tenChungChi')" required :maxlength="200" />
      <WinDatePicker v-model="c.ngayCap" :label="t('tuyenDung.hoSo.truong.ngayCap')" required />
      <WinDatePicker v-model="c.ngayHetHan" :label="t('tuyenDung.hoSo.truong.ngayHetHan')" clearable :min="c.ngayCap || undefined" />
      <WinButton variant="subtle" icon-only :icon="Trash2" :aria-label="t('tuyenDung.hoSo.form.xoaChungChi')" @click="xoa(i)" />
    </div>
    <p v-if="props.loi" class="text-xs text-danger-fg" role="alert">{{ props.loi }}</p>
  </div>
</template>
