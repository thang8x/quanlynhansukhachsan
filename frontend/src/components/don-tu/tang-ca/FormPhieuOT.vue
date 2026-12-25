<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { X } from 'lucide-vue-next'
import { WinCheckbox, WinComboBox, WinDatePicker, WinTextArea, WinTimePicker } from '@/components/ui'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import type { HinhThucBuOt } from '@/graphql/generated/graphql'
import { congNgay } from '@/utils/donNghi'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import { quaDem, SO_NV_TOI_DA, soGioKhoang, themNhanVien, type FormPhieuOT, type TruongPhieuOT } from '@/utils/formPhieuOT'

/**
 * Các ô của phiếu tăng ca (module-4/05 §3.4): nhiều NV (thẻ có nút bỏ, tối đa 50), ngày OT, giờ từ – đến (qua đêm khi
 * giờ đến ≤ giờ từ), hình thức bù, "làm lễ trong ca", lý do. `caNhan` ⇒ ẩn chọn NV (NV tự đăng ký cho mình).
 * `tenNhanVien` lưu tên đã chọn để khối xem trước hiển thị.
 */
const props = defineProps<{ caNhan: boolean; loi: Partial<Record<TruongPhieuOT, string>> }>()
const form = defineModel<FormPhieuOT>('form', { required: true })
const tenNhanVien = defineModel<Record<number, string>>('tenNhanVien', { default: () => ({}) })
const { t } = useI18n()
const ten = (k: TruongPhieuOT | 'hinhThucBu' | 'laLamLeTrongCa') => t(`tangCa.truong.${k}`)
const { tuKhoa, luaChon } = useChonNhanVienLienKet()
const conLai = computed(() => luaChon.value.filter((o) => !form.value.nhanVienIds.includes(o.value)))
const daDay = computed(() => form.value.nhanVienIds.length >= SO_NV_TOI_DA)
const HINH_THUC: HinhThucBuOt[] = ['TRA_TIEN', 'NGHI_BU']

const goiYGio = computed(() => {
  const f = form.value
  const n = soGioKhoang(f.gioBatDau, f.gioKetThuc)
  if (!n) return undefined
  const dai = t('tangCa.form.doDai', { n: dinhDangSo(n) })
  return quaDem(f.gioBatDau, f.gioKetThuc) && f.ngayOT
    ? `${t('tangCa.form.quaDem', { ngay: dinhDangNgay(congNgay(f.ngayOT, 1)) })} · ${dai}`
    : dai
})

function chonNhanVien(id: number | null): void {
  if (id == null) return
  const o = luaChon.value.find((x) => x.value === id)
  if (o) tenNhanVien.value = { ...tenNhanVien.value, [id]: o.label }
  form.value.nhanVienIds = themNhanVien(form.value.nhanVienIds, id)
  tuKhoa.value = ''
}
function boNhanVien(id: number): void {
  form.value.nhanVienIds = form.value.nhanVienIds.filter((x) => x !== id)
}
</script>

<template>
  <div class="grid gap-4 sm:grid-cols-3">
    <div v-if="!props.caNhan" class="flex flex-col gap-2 sm:col-span-3">
      <WinComboBox
        :model-value="null" :options="conLai" :label="ten('nhanVienIds')" :placeholder="t('tangCa.form.timNhanVien')"
        :hint="daDay ? t('tangCa.form.toiDa', { n: SO_NV_TOI_DA }) : t('tangCa.form.daChon', { n: form.nhanVienIds.length })"
        :error="props.loi.nhanVienIds" :disabled="daDay" required @update:model-value="chonNhanVien" @tim-kiem="tuKhoa = $event"
      />
      <ul v-if="form.nhanVienIds.length" class="flex flex-wrap gap-1.5" :aria-label="ten('nhanVienIds')">
        <li
          v-for="id in form.nhanVienIds" :key="id"
          class="inline-flex h-7 items-center gap-1 rounded-md border border-stroke bg-control pl-2.5 pr-1 text-sm text-fg"
        >
          {{ tenNhanVien[id] ?? `#${id}` }}
          <button
            type="button" class="grid size-5 place-items-center rounded text-fg-muted hover:bg-subtle-hover hover:text-fg focus-visible:outline-2 focus-visible:outline-accent"
            :aria-label="t('tangCa.form.boNhanVien', { nv: tenNhanVien[id] ?? `#${id}` })" @click="boNhanVien(id)"
          >
            <X :size="14" :stroke-width="1.75" aria-hidden="true" />
          </button>
        </li>
      </ul>
    </div>

    <WinDatePicker v-model="form.ngayOT" :label="ten('ngayOT')" :error="props.loi.ngayOT" required />
    <WinTimePicker v-model="form.gioBatDau" :label="ten('gioBatDau')" :error="props.loi.gioBatDau" required />
    <WinTimePicker
      v-model="form.gioKetThuc" :label="ten('gioKetThuc')" :hint="props.loi.gioKetThuc ? undefined : goiYGio"
      :error="props.loi.gioKetThuc" required
    />

    <fieldset class="flex flex-col gap-1.5 sm:col-span-2">
      <legend class="mb-1.5 text-sm text-fg">{{ ten('hinhThucBu') }}</legend>
      <div class="flex flex-wrap gap-5">
        <label v-for="h in HINH_THUC" :key="h" class="inline-flex cursor-pointer items-center gap-2 text-sm text-fg">
          <input v-model="form.hinhThucBu" type="radio" name="hinh-thuc-bu" :value="h" class="size-4 accent-accent" />
          {{ t(`tangCa.hinhThucBu.${h}`) }}
        </label>
      </div>
    </fieldset>
    <div class="flex flex-col gap-1">
      <WinCheckbox v-model="form.laLamLeTrongCa" :label="ten('laLamLeTrongCa')" />
      <p class="text-xs text-fg-muted">{{ t('tangCa.form.goiYLeTrongCa') }}</p>
    </div>

    <WinTextArea v-model="form.lyDo" :label="ten('lyDo')" :maxlength="500" :rows="2" :error="props.loi.lyDo" class="sm:col-span-3" />
  </div>
</template>
