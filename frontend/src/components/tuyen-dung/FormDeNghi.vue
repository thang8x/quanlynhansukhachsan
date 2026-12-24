<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinComboBox, WinDatePicker, WinDrawer, WinInfoBar, WinTextArea, WinNumberBox } from '@/components/ui'
import { useQuyTrinhTuyenDung } from '@/composables/useQuyTrinhTuyenDung'
import { useCapBac, useCayBoPhan, useChucDanh } from '@/composables/useToChuc'
import type { DeNghiFieldsFragment, LoaiHinhLamViec, NhomLaoDong } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { luaChonBoPhan } from '@/utils/cayBoPhan'
import { sangLocalDate } from '@/utils/dinhDang'
import { kiemTraDeNghi, THU_VIEC_TOI_DA, thongTinDeNghi, type FormDeNghi, type TruongDeNghi } from '@/utils/formHoSoTuyenDung'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Lập / sửa đề nghị tuyển dụng (F2E.4 – FR-TD-08). Mặc định công việc theo phiếu. Vượt khung lương / lương dự kiến
 * ⇒ backend đánh dấu cần GM duyệt khi gửi (BR-23).
 */
const props = defineProps<{ hoSoId: number; deNghi: DeNghiFieldsFragment | null; macDinh: { boPhanId: number; chucDanhId: number } }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { dangLuu, taoDeNghiAsync, suaDeNghiAsync } = useQuyTrinhTuyenDung()
const homNay = sangLocalDate(new Date())

const rong = (): FormDeNghi => ({
  boPhanId: props.macDinh.boPhanId, chucDanhId: props.macDinh.chucDanhId, capBacId: null, loaiHinhLamViec: 'TOAN_THOI_GIAN',
  nhomLaoDong: null, luongThuViec: '', luongChinhThuc: '', soNgayThuViec: '', ngayVaoLamDuKien: '', hanPhanHoi: '', ghiChu: '',
})
const form = ref<FormDeNghi>(rong())
const loiTruong = ref<LoiTruong<TruongDeNghi>>({})
const loiChung = ref('')

const { danhSach: boPhan } = useCayBoPhan(true)
const { danhSach: chucDanh } = useChucDanh(() => form.value.boPhanId, true)
const { danhSach: capBac } = useCapBac()
const luaChonBp = computed(() => luaChonBoPhan(boPhan.value))
const luaChonCd = computed<LuaChon<number>[]>(() => chucDanh.value.map((c) => ({ value: c.id, label: c.ten, moTa: c.ma })))
const luaChonCb = computed<LuaChon<number>[]>(() => capBac.value.map((c) => ({ value: c.id, label: t('chung.capBac', { bac: c.bac, ten: c.ten }) })))
const luaChonNhom = computed<LuaChon<NhomLaoDong>[]>(() => (['XOAY_CA', 'BO'] as const).map((n) => ({ value: n, label: t(`chung.nhomLaoDong.${n}`) })))
const luaChonLoaiHinh = computed<LuaChon<LoaiHinhLamViec>[]>(() =>
  (['TOAN_THOI_GIAN', 'BAN_THOI_GIAN', 'THOI_VU'] as const).map((l) => ({ value: l, label: t(`tuyenDung.enum.loaiHinh.${l}`) })))
/** Thử việc tối đa theo trình độ của chức danh đã chọn (BLLĐ 2019 Điều 25). */
const thuViecToiDa = computed(() => {
  const cd = chucDanh.value.find((c) => c.id === form.value.chucDanhId)
  return cd ? THU_VIEC_TOI_DA[cd.trinhDoYeuCau] ?? null : null
})
const loi = computed(() => {
  const kq: Partial<Record<TruongDeNghi, string>> = {}
  for (const [k, v] of Object.entries(loiTruong.value)) if (v) kq[k as TruongDeNghi] = t(`thongBao.${v.ma}` as never, v.thamSo ?? {})
  return kq
})

watch(open, (mo) => {
  if (!mo) return
  loiTruong.value = {}
  loiChung.value = ''
  const d = props.deNghi
  form.value = d
    ? {
        boPhanId: d.boPhanId, chucDanhId: d.chucDanhId, capBacId: d.capBacId ?? null, loaiHinhLamViec: d.loaiHinhLamViec,
        nhomLaoDong: d.nhomLaoDong, luongThuViec: String(d.luongThuViec), luongChinhThuc: String(d.luongChinhThuc),
        soNgayThuViec: String(d.soNgayThuViec), ngayVaoLamDuKien: d.ngayVaoLamDuKien, hanPhanHoi: d.hanPhanHoi, ghiChu: d.ghiChu ?? '',
      }
    : rong()
  if (!d) form.value.nhomLaoDong = boPhan.value.find((b) => b.id === form.value.boPhanId)?.nhomLaoDongMacDinh ?? null
})

async function luu(): Promise<void> {
  loiChung.value = ''
  loiTruong.value = kiemTraDeNghi(form.value, (k) => t(`tuyenDung.deNghi.truong.${k}` as never), homNay, thuViecToiDa.value)
  if (Object.keys(loiTruong.value).length > 0) return
  try {
    if (props.deNghi) await suaDeNghiAsync(props.deNghi, thongTinDeNghi(form.value))
    else await taoDeNghiAsync({ ...thongTinDeNghi(form.value), hoSoTuyenDungId: props.hoSoId })
    thongBao.thanhCong(t('thongBao.N5014'))
    open.value = false
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDrawer v-model:open="open" width="720px" :persistent="dangLuu" :title="t(props.deNghi ? 'tuyenDung.deNghi.form.sua' : 'tuyenDung.deNghi.form.tao')">
    <form id="form-de-nghi" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <div class="grid gap-4 sm:grid-cols-2">
        <WinComboBox
          :model-value="form.boPhanId" :options="luaChonBp" :label="t('tuyenDung.deNghi.truong.boPhanId')" required :error="loi.boPhanId"
          @update:model-value="(v) => { form.boPhanId = v; form.chucDanhId = null }"
        />
        <WinComboBox v-model="form.chucDanhId" :options="luaChonCd" :label="t('tuyenDung.deNghi.truong.chucDanhId')" required :error="loi.chucDanhId" />
        <WinComboBox v-model="form.capBacId" :options="luaChonCb" :label="t('tuyenDung.deNghi.truong.capBacId')" clearable />
        <WinComboBox v-model="form.loaiHinhLamViec" :options="luaChonLoaiHinh" :label="t('tuyenDung.deNghi.truong.loaiHinhLamViec')" required />
        <WinComboBox v-model="form.nhomLaoDong" :options="luaChonNhom" :label="t('tuyenDung.deNghi.truong.nhomLaoDong')" required :error="loi.nhomLaoDong" />
        <WinNumberBox
          v-model="form.soNgayThuViec" :min="0" spin :suffix="t('chung.donVi.ngay')" :label="t('tuyenDung.deNghi.truong.soNgayThuViec')" required
          :hint="thuViecToiDa !== null ? t('tuyenDung.deNghi.goiY.soNgayThuViec', { so: thuViecToiDa }) : undefined" :error="loi.soNgayThuViec"
        />
        <WinNumberBox v-model="form.luongChinhThuc" :suffix="t('chung.donVi.tien')" :label="t('tuyenDung.deNghi.truong.luongChinhThuc')" required :error="loi.luongChinhThuc" />
        <WinNumberBox
          v-model="form.luongThuViec" :suffix="t('chung.donVi.tien')" :label="t('tuyenDung.deNghi.truong.luongThuViec')" required
          :hint="t('tuyenDung.deNghi.goiY.luongThuViec')" :error="loi.luongThuViec"
        />
        <WinDatePicker v-model="form.ngayVaoLamDuKien" :label="t('tuyenDung.deNghi.truong.ngayVaoLamDuKien')" required :min="homNay" :error="loi.ngayVaoLamDuKien" />
        <WinDatePicker v-model="form.hanPhanHoi" :label="t('tuyenDung.deNghi.truong.hanPhanHoi')" required :min="homNay" :error="loi.hanPhanHoi" />
      </div>
      <WinTextArea v-model="form.ghiChu" :label="t('tuyenDung.deNghi.truong.ghiChu')" :rows="2" :maxlength="1000" />
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" type="submit" form="form-de-nghi" :loading="dangLuu">{{ t('chung.luu') }}</WinButton>
    </template>
  </WinDrawer>
</template>
