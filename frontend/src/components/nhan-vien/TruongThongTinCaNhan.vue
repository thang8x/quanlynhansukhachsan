<script setup lang="ts">
import { computed } from 'vue'
import { WinComboBox, WinDatePicker, WinTextBox } from '@/components/ui'
import { NHAN_GIOI_TINH, NHAN_HON_NHAN, luaChonTu } from '@/composables/useNhanVien'
import { useLuaChonDanhMuc, useQuocTichVietNam } from '@/composables/useDanhMuc'
import { useTinhThanh } from '@/composables/useTinhThanh'
import { DO_DAI, type FormNhanVien, type LoiForm, type TabHoSo } from '@/utils/formNhanVien'

/** Trường tab Định danh + Nhân thân (05 §3.3). Nơi sinh / quê quán cho chọn cả tên tỉnh cũ (PRD §11.2 #12). */
const props = defineProps<{ tabs: readonly TabHoSo[]; loi: LoiForm }>()
const form = defineModel<FormNhanVien>('form', { required: true })

const { id: vietNamId, luaChon: quocTich } = useQuocTichVietNam()
const { luaChon: danToc } = useLuaChonDanhMuc('DAN_TOC')
const { luaChon: tonGiao } = useLuaChonDanhMuc('TON_GIAO')
const { luaChon: trinhDo } = useLuaChonDanhMuc('TRINH_DO_HOC_VAN')
const { luaChon: tinhThanh } = useTinhThanh(true)

const co = (t: TabHoSo) => props.tabs.includes(t)
const laVN = computed(() => vietNamId.value !== null && (form.value.quocTichId ?? vietNamId.value) === vietNamId.value)
</script>

<template>
  <fieldset v-if="co('dinhDanh')" class="grid gap-4 sm:grid-cols-2">
    <legend class="mb-2 text-sm font-semibold text-fg">Định danh</legend>
    <WinTextBox
      v-model="form.hoTen"
      label="Họ và tên"
      required
      :maxlength="DO_DAI.hoTen"
      :error="props.loi.hoTen"
      hint="Hệ thống tự chuẩn hóa viết hoa chữ cái đầu."
      class="sm:col-span-2"
      autocomplete="off"
    />
    <WinComboBox v-model="form.gioiTinh" :options="luaChonTu(NHAN_GIOI_TINH)" label="Giới tính" required :error="props.loi.gioiTinh" />
    <WinDatePicker v-model="form.ngaySinh" label="Ngày sinh" required :error="props.loi.ngaySinh" />
  </fieldset>

  <fieldset v-if="co('nhanThan')" class="grid gap-4 sm:grid-cols-2">
    <legend class="mb-2 text-sm font-semibold text-fg">Nhân thân</legend>
    <WinComboBox
      v-model="form.quocTichId"
      :options="quocTich"
      label="Quốc tịch"
      placeholder="Việt Nam"
      clearable
      hint="Bỏ trống = Việt Nam."
      :error="props.loi.quocTichId"
    />
    <WinComboBox v-model="form.danTocId" :options="danToc" label="Dân tộc" :required="laVN" clearable :error="props.loi.danTocId" />
    <WinComboBox v-model="form.tonGiaoId" :options="tonGiao" label="Tôn giáo" clearable :error="props.loi.tonGiaoId" />
    <WinComboBox v-model="form.trinhDoHocVanId" :options="trinhDo" label="Trình độ học vấn" clearable :error="props.loi.trinhDoHocVanId" />
    <WinComboBox
      v-model="form.tinhTrangHonNhan"
      :options="luaChonTu(NHAN_HON_NHAN)"
      label="Tình trạng hôn nhân"
      clearable
      :error="props.loi.tinhTrangHonNhan"
    />
    <span class="hidden sm:block" />
    <WinComboBox
      v-model="form.noiSinhTinhThanhId"
      :options="tinhThanh"
      label="Nơi sinh (tỉnh/thành)"
      :required="laVN"
      clearable
      :error="props.loi.noiSinhTinhThanhId"
      hint="Có thể chọn tên tỉnh cũ trước sáp nhập."
    />
    <WinTextBox
      v-model="form.noiSinhChiTiet"
      label="Nơi sinh chi tiết"
      :required="!laVN"
      :maxlength="DO_DAI.chiTiet"
      :error="props.loi.noiSinhChiTiet"
      :hint="laVN ? 'Xã/phường, huyện (không bắt buộc).' : 'Bắt buộc với người nước ngoài.'"
    />
    <WinComboBox v-model="form.queQuanTinhThanhId" :options="tinhThanh" label="Quê quán (tỉnh/thành)" clearable :error="props.loi.queQuanTinhThanhId" />
    <WinTextBox v-model="form.queQuanChiTiet" label="Quê quán chi tiết" :maxlength="DO_DAI.chiTiet" :error="props.loi.queQuanChiTiet" />
  </fieldset>
</template>
