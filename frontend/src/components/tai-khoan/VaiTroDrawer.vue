<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import { WinButton, WinComboBox, WinDrawer, WinInfoBar, WinTextBox } from '@/components/ui'
import { useGhiVaiTro } from '@/composables/useVaiTro'
import type { NhomGiaoDien, VaiTroFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/** Thêm / sửa vai trò. Vai trò hệ thống chỉ sửa tên hiển thị & mô tả. */
const props = defineProps<{ vaiTro: VaiTroFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ daLuu: [vaiTro: VaiTroFieldsFragment] }>()

const MAU_MA = /^[A-Za-z][A-Za-z0-9_]{1,49}$/
const LUA_CHON_NHOM: LuaChon<NhomGiaoDien>[] = [
  { value: 'NHAN_VIEN', label: 'Nhân viên', moTa: 'Giao diện tự phục vụ' },
  { value: 'QUAN_LY', label: 'Quản lý', moTa: 'Giao diện quản lý bộ phận / nghiệp vụ' },
  { value: 'QUAN_TRI', label: 'Quản trị', moTa: 'Giao diện quản trị hệ thống' },
]

const form = reactive({ ma: '', tenHienThi: '', moTa: '', nhomGiaoDien: 'NHAN_VIEN' as NhomGiaoDien | null })
const loiTruong = reactive<Partial<Record<'ma' | 'tenHienThi' | 'moTa' | 'nhomGiaoDien', string>>>({})
const loiChung = ref('')
const { dangLuu, taoAsync, capNhatAsync } = useGhiVaiTro()
const thongBao = useThongBaoStore()

const laSua = computed(() => props.vaiTro !== null)
const laHeThong = computed(() => props.vaiTro?.laHeThong ?? false)

watch(open, (mo) => {
  if (!mo) return
  const v = props.vaiTro
  Object.assign(form, { ma: v?.ma ?? '', tenHienThi: v?.tenHienThi ?? '', moTa: v?.moTa ?? '', nhomGiaoDien: v?.nhomGiaoDien ?? 'NHAN_VIEN' })
  for (const k of Object.keys(loiTruong) as (keyof typeof loiTruong)[]) delete loiTruong[k]
  loiChung.value = ''
})

function kiemTra(): boolean {
  for (const k of Object.keys(loiTruong) as (keyof typeof loiTruong)[]) delete loiTruong[k]
  if (!laSua.value && !MAU_MA.test(form.ma.trim())) loiTruong.ma = '2–50 ký tự, bắt đầu bằng chữ; chỉ chữ không dấu, số, gạch dưới.'
  if (!form.tenHienThi.trim()) loiTruong.tenHienThi = 'Vui lòng nhập tên hiển thị.'
  else if (form.tenHienThi.trim().length > 100) loiTruong.tenHienThi = 'Tối đa 100 ký tự.'
  if (form.moTa.length > 500) loiTruong.moTa = 'Tối đa 500 ký tự.'
  if (!form.nhomGiaoDien) loiTruong.nhomGiaoDien = 'Chọn nhóm giao diện.'
  return Object.keys(loiTruong).length === 0
}

async function luu(): Promise<void> {
  if (!kiemTra() || !form.nhomGiaoDien) return
  loiChung.value = ''
  const moTa = form.moTa.trim() || null
  try {
    const v = props.vaiTro
    const kq = v
      ? await capNhatAsync({ id: v.id, tenHienThi: form.tenHienThi.trim(), moTa, nhomGiaoDien: form.nhomGiaoDien, rowVersion: v.rowVersion })
      : await taoAsync({ ma: form.ma.trim(), tenHienThi: form.tenHienThi.trim(), moTa, nhomGiaoDien: form.nhomGiaoDien })
    thongBao.thanhCong(v ? 'Đã lưu vai trò' : 'Đã tạo vai trò', kq.tenHienThi)
    emit('daLuu', kq)
    open.value = false
  } catch (e) {
    const loi = chuanHoaLoi(e)
    if (loi.ma === 'MA_VAI_TRO_DA_TON_TAI') loiTruong.ma = loi.message
    else loiChung.value = loi.message
  }
}
</script>

<template>
  <WinDrawer v-model:open="open" :title="laSua ? 'Sửa vai trò' : 'Thêm vai trò'" :subtitle="props.vaiTro?.ma" :persistent="dangLuu">
    <form id="form-vai-tro" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinInfoBar v-if="laHeThong" severity="info" message="Vai trò hệ thống: chỉ sửa được tên hiển thị và mô tả." />
      <WinTextBox v-if="!laSua" v-model="form.ma" label="Mã vai trò" required autocomplete="off" :error="loiTruong.ma" hint="Không đổi được sau khi tạo. VD: LeTan, GiamSatBuong." />
      <WinTextBox v-model="form.tenHienThi" label="Tên hiển thị" required :error="loiTruong.tenHienThi" />
      <WinComboBox
        v-model="form.nhomGiaoDien"
        :options="LUA_CHON_NHOM"
        label="Nhóm giao diện"
        required
        :disabled="laHeThong"
        :error="loiTruong.nhomGiaoDien"
        hint="Quyết định bố cục menu người dùng thấy sau khi đăng nhập."
      />
      <WinTextBox v-model="form.moTa" label="Mô tả" :error="loiTruong.moTa" />
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">Hủy</WinButton>
      <WinButton variant="accent" type="submit" form="form-vai-tro" :loading="dangLuu">Lưu</WinButton>
    </template>
  </WinDrawer>
</template>
