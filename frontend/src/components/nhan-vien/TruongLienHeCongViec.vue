<script setup lang="ts">
import { computed, watch } from 'vue'
import { useQuery } from '@vue/apollo-composable'
import { WinComboBox, WinDatePicker, WinInfoBar, WinTextBox } from '@/components/ui'
import { NHAN_LOAI_HINH, luaChonTu } from '@/composables/useNhanVien'
import { NHAN_NHOM_LAO_DONG, useCapBac, useCayBoPhan, useChucDanh } from '@/composables/useToChuc'
import { DanhSachNhanVienQuery } from '@/graphql/nhanVien'
import { luaChonBoPhan } from '@/utils/cayBoPhan'
import { DO_DAI, type FormNhanVien, type LoiForm, type TabHoSo } from '@/utils/formNhanVien'
import type { LuaChon } from '@/types/ui'

/**
 * Trường tab Liên hệ + Công việc. `khoaCongViec`: NV đã có lịch sử công tác ⇒ bộ phận/chức danh/cấp bậc/nhóm
 * chỉ đổi qua quyết định (BR-09) – vẫn sửa được ngày vào làm, loại hình, quản lý trực tiếp.
 */
const props = defineProps<{ tabs: readonly TabHoSo[]; loi: LoiForm; khoaCongViec?: boolean; nhanVienId?: number | null }>()
const form = defineModel<FormNhanVien>('form', { required: true })

const co = (t: TabHoSo) => props.tabs.includes(t)
const { danhSach: boPhan } = useCayBoPhan(true)
const { danhSach: chucDanh } = useChucDanh(() => form.value.boPhanId, true)
const { danhSach: capBac } = useCapBac()

const luaChonBp = computed(() => luaChonBoPhan(boPhan.value))
const luaChonCd = computed<LuaChon<number>[]>(() => chucDanh.value.map((c) => ({ value: c.id, label: c.ten, moTa: c.ma })))
const luaChonCb = computed<LuaChon<number>[]>(() => capBac.value.map((c) => ({ value: c.id, label: `Bậc ${c.bac} – ${c.ten}` })))

// Quản lý trực tiếp: NV đang làm trong cùng bộ phận (gồm bộ phận con), trừ chính NV.
const { result: dsQuanLy } = useQuery(
  DanhSachNhanVienQuery,
  () => ({
    first: 100,
    boPhanId: form.value.boPhanId,
    where: { trangThai: { in: ['THU_VIEC' as const, 'CHINH_THUC' as const] } },
  }),
  () => ({ enabled: co('congViec') && form.value.boPhanId !== null }),
)
const luaChonQl = computed<LuaChon<number>[]>(() =>
  (dsQuanLy.value?.danhSachNhanVien?.nodes ?? [])
    .filter((n) => n.id !== props.nhanVienId)
    .map((n) => ({ value: n.id, label: n.hoTen, moTa: `${n.maNhanVien} · ${n.chucDanh.ten}` })),
)

// Đổi bộ phận ⇒ chức danh cũ có thể không còn thuộc bộ phận (BR-06) – bỏ chọn khi không có trong danh sách mới.
watch(chucDanh, (ds) => {
  if (props.khoaCongViec) return
  if (form.value.chucDanhId !== null && ds.length > 0 && !ds.some((c) => c.id === form.value.chucDanhId)) form.value.chucDanhId = null
})
</script>

<template>
  <fieldset v-if="co('lienHe')" class="grid gap-4 sm:grid-cols-2">
    <legend class="mb-2 text-sm font-semibold text-fg">Liên hệ</legend>
    <WinTextBox v-model="form.soDienThoai" label="Số điện thoại" type="tel" required :error="props.loi.soDienThoai" autocomplete="off" />
    <WinTextBox v-model="form.email" label="Email" type="email" :maxlength="DO_DAI.email" :error="props.loi.email" autocomplete="off" />
    <WinTextBox v-model="form.diaChiThuongTru" label="Địa chỉ thường trú" :maxlength="DO_DAI.diaChi" :error="props.loi.diaChiThuongTru" class="sm:col-span-2" />
    <WinTextBox v-model="form.diaChiTamTru" label="Địa chỉ tạm trú" :maxlength="DO_DAI.diaChi" :error="props.loi.diaChiTamTru" class="sm:col-span-2" />
    <WinTextBox v-model="form.lienHeKhanCapTen" label="Người liên hệ khẩn cấp" :maxlength="DO_DAI.hoTen" :error="props.loi.lienHeKhanCapTen" />
    <WinTextBox v-model="form.lienHeKhanCapSdt" label="SĐT khẩn cấp" type="tel" :error="props.loi.lienHeKhanCapSdt" />
  </fieldset>

  <fieldset v-if="co('congViec')" class="grid gap-4 sm:grid-cols-2">
    <legend class="mb-2 text-sm font-semibold text-fg">Công việc</legend>
    <WinInfoBar
      v-if="props.khoaCongViec"
      severity="info"
      class="sm:col-span-2"
      message="Nhân viên đã có lịch sử công tác: đổi bộ phận, chức danh, cấp bậc, nhóm lao động phải lập quyết định điều chuyển."
    />
    <WinComboBox
      v-model="form.boPhanId"
      :options="luaChonBp"
      label="Bộ phận"
      required
      :disabled="props.khoaCongViec"
      :error="props.loi.boPhanId"
      class="sm:col-span-2"
    />
    <WinComboBox v-model="form.chucDanhId" :options="luaChonCd" label="Chức danh" required :disabled="props.khoaCongViec" :error="props.loi.chucDanhId" />
    <WinComboBox v-model="form.capBacId" :options="luaChonCb" label="Cấp bậc" clearable :disabled="props.khoaCongViec" :error="props.loi.capBacId" />
    <WinComboBox
      v-model="form.nhomLaoDong"
      :options="luaChonTu(NHAN_NHOM_LAO_DONG)"
      label="Nhóm lao động"
      placeholder="Theo bộ phận"
      clearable
      :disabled="props.khoaCongViec"
      :error="props.loi.nhomLaoDong"
      hint="Bỏ trống = mặc định của bộ phận."
    />
    <WinComboBox v-model="form.loaiHinhLamViec" :options="luaChonTu(NHAN_LOAI_HINH)" label="Loại hình làm việc" required :error="props.loi.loaiHinhLamViec" />
    <WinDatePicker v-model="form.ngayVaoLam" label="Ngày vào làm" required :error="props.loi.ngayVaoLam" />
    <WinComboBox
      v-model="form.quanLyTrucTiepId"
      :options="luaChonQl"
      label="Quản lý trực tiếp"
      clearable
      :disabled="form.boPhanId === null"
      :error="props.loi.quanLyTrucTiepId"
    />
  </fieldset>
</template>
