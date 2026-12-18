<script setup lang="ts">
import { WinCheckbox, WinComboBox, WinDatePicker, WinTextBox } from '@/components/ui'
import { NHAN_CU_TRU, luaChonTu } from '@/composables/useNhanVien'
import { useLuaChonDanhMuc } from '@/composables/useDanhMuc'
import { DO_DAI, type FormNhanVien, type LoiForm, type TabHoSo } from '@/utils/formNhanVien'

/** Trường tab Giấy tờ, Bảo hiểm – thuế, Ngân hàng (thông tin nhạy cảm – D4). */
const props = defineProps<{ tabs: readonly TabHoSo[]; loi: LoiForm }>()
const form = defineModel<FormNhanVien>('form', { required: true })

const { luaChon: nganHang } = useLuaChonDanhMuc('NGAN_HANG')
const co = (t: TabHoSo) => props.tabs.includes(t)
</script>

<template>
  <fieldset v-if="co('giayTo')" class="grid gap-4 sm:grid-cols-2">
    <legend class="mb-2 text-sm font-semibold text-fg">Giấy tờ</legend>
    <WinTextBox
      v-model="form.soCCCD"
      label="Số CCCD"
      inputmode="numeric"
      :maxlength="14"
      :error="props.loi.soCCCD"
      hint="12 chữ số. Bắt buộc với công dân Việt Nam."
      autocomplete="off"
    />
    <WinDatePicker v-model="form.ngayCapCCCD" label="Ngày cấp" :error="props.loi.ngayCapCCCD" />
    <WinTextBox v-model="form.noiCapCCCD" label="Nơi cấp" :maxlength="DO_DAI.chiTiet" :error="props.loi.noiCapCCCD" class="sm:col-span-2" />
    <WinTextBox
      v-model="form.maSoThue"
      label="Mã số thuế cá nhân"
      inputmode="numeric"
      :maxlength="14"
      :error="props.loi.maSoThue"
      hint="10 hoặc 12 chữ số."
      autocomplete="off"
    />
  </fieldset>

  <fieldset v-if="co('baoHiemThue')" class="grid gap-4 sm:grid-cols-2">
    <legend class="mb-2 text-sm font-semibold text-fg">Bảo hiểm – thuế</legend>
    <WinTextBox v-model="form.maSoBHXH" label="Mã số BHXH" inputmode="numeric" :maxlength="12" :error="props.loi.maSoBHXH" hint="10 chữ số." />
    <WinDatePicker v-model="form.ngayThamGiaBHXH" label="Ngày tham gia BHXH" :error="props.loi.ngayThamGiaBHXH" />
    <WinTextBox v-model="form.noiKCBMa" label="Mã nơi KCB ban đầu" :maxlength="DO_DAI.noiKcbMa" :error="props.loi.noiKCBMa" />
    <WinTextBox v-model="form.noiKCBTen" label="Tên nơi KCB ban đầu" :maxlength="DO_DAI.chiTiet" :error="props.loi.noiKCBTen" />
    <WinComboBox
      v-model="form.tinhTrangCuTru"
      :options="luaChonTu(NHAN_CU_TRU)"
      label="Tình trạng cư trú (thuế TNCN)"
      required
      :error="props.loi.tinhTrangCuTru"
    />
    <div class="flex items-end pb-1.5">
      <WinCheckbox v-model="form.laDoanVienCongDoan" label="Đoàn viên công đoàn" />
    </div>
  </fieldset>

  <fieldset v-if="co('nganHang')" class="grid gap-4 sm:grid-cols-2">
    <legend class="mb-2 text-sm font-semibold text-fg">Ngân hàng</legend>
    <WinComboBox v-model="form.nganHangId" :options="nganHang" label="Ngân hàng" clearable :error="props.loi.nganHangId" />
    <WinTextBox v-model="form.chiNhanhNganHang" label="Chi nhánh" :maxlength="DO_DAI.chiTiet" :error="props.loi.chiNhanhNganHang" />
    <WinTextBox
      v-model="form.soTaiKhoan"
      label="Số tài khoản"
      inputmode="numeric"
      :maxlength="DO_DAI.soTaiKhoan"
      :error="props.loi.soTaiKhoan"
      autocomplete="off"
    />
    <WinTextBox
      v-model="form.chuTaiKhoan"
      label="Chủ tài khoản"
      :maxlength="DO_DAI.hoTen"
      :error="props.loi.chuTaiKhoan"
      hint="Bỏ trống = họ tên không dấu, viết hoa."
    />
  </fieldset>
</template>
