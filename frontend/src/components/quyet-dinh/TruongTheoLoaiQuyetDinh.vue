<script setup lang="ts">
import { computed, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinCheckbox, WinComboBox, WinNumberBox } from '@/components/ui'
import { useLuaChonDanhMuc } from '@/composables/useDanhMuc'
import { useNhiemKyChucVu } from '@/composables/useQuyetDinh'
import { useCapBac, useCayBoPhan, useChucDanh, useChucVu } from '@/composables/useToChuc'
import type { NhomLaoDong } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { luaChonBoPhan } from '@/utils/cayBoPhan'
import { nhomTruong, type FormQuyetDinh, type TruongLoi } from '@/utils/formQuyetDinh'

/**
 * Trường riêng theo loại quyết định. Miễn nhiệm chọn từ nhiệm kỳ đang mở của NV (KHONG_GIU_CHUC_VU);
 * bổ nhiệm chọn chức vụ + bộ phận bất kỳ (BR-15 kiểm ở backend).
 */
const props = defineProps<{ loi: Partial<Record<TruongLoi, string>> }>()
const form = defineModel<FormQuyetDinh>('form', { required: true })
const { t } = useI18n()

const nhom = computed(() => nhomTruong(form.value.loai))
const { danhSach: boPhan } = useCayBoPhan(true)
const { danhSach: chucDanh } = useChucDanh(() => form.value.boPhanMoiId, true)
const { danhSach: capBac } = useCapBac()
const { danhSach: chucVu } = useChucVu()
const { luaChon: luaChonLyDo } = useLuaChonDanhMuc('LY_DO_NGHI_VIEC')
const { danhSach: nhiemKy } = useNhiemKyChucVu(() => form.value.nhanVienId ?? 0)

const luaChonBp = computed(() => luaChonBoPhan(boPhan.value))
const luaChonCd = computed<LuaChon<number>[]>(() => chucDanh.value.map((c) => ({ value: c.id, label: c.ten, moTa: c.ma })))
const luaChonCb = computed<LuaChon<number>[]>(() =>
  capBac.value.map((c) => ({ value: c.id, label: t('chung.capBac', { bac: c.bac, ten: c.ten }) })),
)
const luaChonNhom = computed<LuaChon<NhomLaoDong>[]>(() =>
  (['BO', 'XOAY_CA'] as const).map((n) => ({ value: n, label: t(`chung.nhomLaoDong.${n}`) })),
)
const luaChonCv = computed<LuaChon<number>[]>(() =>
  chucVu.value.filter((c) => c.dangHoatDong || c.id === form.value.chucVuId).map((c) => ({ value: c.id, label: c.ten, moTa: c.ma })),
)

/** Miễn nhiệm: một lựa chọn = (chức vụ, bộ phận) của nhiệm kỳ đang mở; khóa "chucVuId:boPhanId". */
const nhiemKyMo = computed(() => nhiemKy.value.filter((n) => n.dangMo))
const luaChonNhiemKy = computed<LuaChon<string>[]>(() =>
  nhiemKyMo.value.map((n) => ({
    value: `${n.chucVuId}:${n.boPhanId}`,
    label: n.tenChucVu,
    moTa: n.laKiemNhiem ? `${n.tenBoPhan} · ${t('quyetDinh.nhiemKy.kiemNhiem')}` : n.tenBoPhan,
  })),
)
const nhiemKyChon = computed<string | null>({
  get: () => (form.value.chucVuId && form.value.boPhanChucVuId ? `${form.value.chucVuId}:${form.value.boPhanChucVuId}` : null),
  set: (v) => {
    const [cv, bp] = v ? v.split(':').map(Number) : [null, null]
    form.value.chucVuId = cv ?? null
    form.value.boPhanChucVuId = bp ?? null
  },
})

// BR-06: đổi bộ phận ⇒ bỏ chức danh không còn thuộc bộ phận mới.
watch(chucDanh, (ds) => {
  const id = form.value.chucDanhMoiId
  if (id !== null && ds.length > 0 && !ds.some((c) => c.id === id)) form.value.chucDanhMoiId = null
})
</script>

<template>
  <template v-if="nhom === 'congTac'">
    <WinComboBox
      v-model="form.boPhanMoiId" :options="luaChonBp" :label="t('quyetDinh.truong.boPhanMoi')" required
      :error="props.loi.boPhanMoiId"
    />
    <WinComboBox
      v-model="form.chucDanhMoiId" :options="luaChonCd" :label="t('quyetDinh.truong.chucDanhMoi')" required
      :disabled="form.boPhanMoiId === null" :error="props.loi.chucDanhMoiId"
    />
    <div class="grid gap-4 sm:grid-cols-2">
      <WinComboBox
        v-model="form.capBacMoiId" :options="luaChonCb" :label="t('quyetDinh.truong.capBacMoi')"
        :placeholder="t('quyetDinh.truong.giuNguyen')" clearable
      />
      <WinComboBox
        v-model="form.nhomLaoDongMoi" :options="luaChonNhom" :label="t('quyetDinh.truong.nhomLaoDongMoi')"
        :placeholder="t('quyetDinh.truong.giuNguyen')" clearable
      />
    </div>
  </template>

  <template v-else-if="form.loai === 'MIEN_NHIEM'">
    <WinComboBox
      v-model="nhiemKyChon" :options="luaChonNhiemKy" :label="t('quyetDinh.truong.chucVuDangGiu')" required
      :disabled="form.nhanVienId === null" :empty-text="t('quyetDinh.nhiemKy.rong')"
      :error="props.loi.chucVuId ?? props.loi.boPhanChucVuId"
    />
  </template>

  <template v-else-if="nhom === 'chucVu'">
    <WinComboBox v-model="form.chucVuId" :options="luaChonCv" :label="t('quyetDinh.truong.chucVu')" required :error="props.loi.chucVuId" />
    <WinComboBox
      v-model="form.boPhanChucVuId" :options="luaChonBp" :label="t('quyetDinh.truong.boPhanChucVu')" required
      :error="props.loi.boPhanChucVuId"
    />
    <WinCheckbox v-model="form.laKiemNhiem" :label="t('quyetDinh.truong.laKiemNhiem')" />
  </template>

  <template v-else-if="nhom === 'thoiViec'">
    <WinComboBox
      v-model="form.lyDoNghiViecId" :options="luaChonLyDo" :label="t('quyetDinh.truong.lyDoNghiViec')" required
      :error="props.loi.lyDoNghiViecId"
    />
  </template>

  <template v-else-if="nhom === 'tien'">
    <WinNumberBox
      v-model="form.soTien" :label="t('quyetDinh.truong.soTien')" :suffix="t('chung.donVi.tien')" :hint="t('quyetDinh.goiY.soTien')"
      :error="props.loi.soTien"
    />
  </template>
</template>
