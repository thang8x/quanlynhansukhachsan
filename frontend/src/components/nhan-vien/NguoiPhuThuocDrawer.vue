<script setup lang="ts">
import { reactive, ref, watch } from 'vue'
import { WinButton, WinComboBox, WinDatePicker, WinDrawer, WinInfoBar, WinTextBox } from '@/components/ui'
import { useGhiNhanVien } from '@/composables/useGhiNhanVien'
import { useLuaChonDanhMuc } from '@/composables/useDanhMuc'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { NguoiPhuThuocFieldsFragment } from '@/graphql/generated/graphql'
import { DO_DAI } from '@/utils/formNhanVien'
import { loiBatBuoc } from '@/utils/kiemTraForm'
import { chuanHoaLoi } from '@/utils/loi'

/** Thêm / sửa người phụ thuộc giảm trừ gia cảnh (FR-NV-06). */
const props = defineProps<{ nhanVienId: number; nguoiPhuThuoc: NguoiPhuThuocFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })

const form = reactive({
  hoTen: '',
  quanHeId: null as number | null,
  ngaySinh: '',
  soCCCD: '',
  maSoThue: '',
  giamTruTuNgay: '',
  giamTruDenNgay: '',
})
type Truong = keyof typeof form
const loi = reactive<Partial<Record<Truong, string>>>({})
const loiChung = ref('')
const { luaChon: quanHe } = useLuaChonDanhMuc('QUAN_HE_GIA_DINH')
const { dangLuu, themNguoiPhuThuocAsync, capNhatNguoiPhuThuocAsync } = useGhiNhanVien()
const thongBao = useThongBaoStore()

watch(open, (mo) => {
  if (!mo) return
  const n = props.nguoiPhuThuoc
  Object.assign(form, {
    hoTen: n?.hoTen ?? '',
    quanHeId: n?.quanHeId ?? null,
    ngaySinh: n?.ngaySinh ?? '',
    soCCCD: n?.soCCCD ?? '',
    maSoThue: n?.maSoThue ?? '',
    giamTruTuNgay: n?.giamTruTuNgay ?? '',
    giamTruDenNgay: n?.giamTruDenNgay ?? '',
  })
  for (const k of Object.keys(loi) as Truong[]) delete loi[k]
  loiChung.value = ''
})

const rong = (v: string): string | null => (v.trim() ? v.trim().replace(/\s/g, '') : null)

function kiemTra(): boolean {
  for (const k of Object.keys(loi) as Truong[]) delete loi[k]
  loi.hoTen = loiBatBuoc(form.hoTen, DO_DAI.hoTen, 'họ tên')
  if (!form.quanHeId) loi.quanHeId = 'Vui lòng chọn quan hệ.'
  if (!form.giamTruTuNgay) loi.giamTruTuNgay = 'Vui lòng chọn ngày bắt đầu giảm trừ.'
  if (form.giamTruDenNgay && form.giamTruTuNgay && form.giamTruDenNgay < form.giamTruTuNgay)
    loi.giamTruDenNgay = 'Ngày kết thúc phải sau ngày bắt đầu.'
  const cccd = rong(form.soCCCD)
  if (cccd && !/^\d{12}$/.test(cccd)) loi.soCCCD = 'CCCD gồm 12 chữ số.'
  const mst = rong(form.maSoThue)
  if (mst && !/^(\d{10}|\d{12})$/.test(mst)) loi.maSoThue = 'Mã số thuế gồm 10 hoặc 12 chữ số.'
  return !Object.values(loi).some(Boolean)
}

async function luu(): Promise<void> {
  loiChung.value = ''
  if (!kiemTra() || form.quanHeId === null) return
  const duLieu = {
    hoTen: form.hoTen.trim(),
    quanHeId: form.quanHeId,
    ngaySinh: form.ngaySinh || null,
    soCCCD: rong(form.soCCCD),
    maSoThue: rong(form.maSoThue),
    giamTruTuNgay: form.giamTruTuNgay,
    giamTruDenNgay: form.giamTruDenNgay || null,
  }
  try {
    const n = props.nguoiPhuThuoc
    const kq = n
      ? await capNhatNguoiPhuThuocAsync({ ...duLieu, id: n.id, rowVersion: n.rowVersion })
      : await themNguoiPhuThuocAsync({ ...duLieu, nhanVienId: props.nhanVienId })
    thongBao.thanhCong(n ? 'Đã lưu người phụ thuộc' : 'Đã thêm người phụ thuộc', kq.hoTen)
    open.value = false
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.ma === 'KHOANG_NGAY_KHONG_HOP_LE') loi.giamTruDenNgay = l.message
    else loiChung.value = l.message
  }
}
</script>

<template>
  <WinDrawer
    v-model:open="open"
    :title="props.nguoiPhuThuoc ? 'Sửa người phụ thuộc' : 'Thêm người phụ thuộc'"
    :subtitle="props.nguoiPhuThuoc?.hoTen"
    :persistent="dangLuu"
  >
    <form id="form-npt" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinTextBox v-model="form.hoTen" label="Họ và tên" required :maxlength="DO_DAI.hoTen" :error="loi.hoTen" autocomplete="off" />
      <WinComboBox v-model="form.quanHeId" :options="quanHe" label="Quan hệ" required :error="loi.quanHeId" />
      <WinDatePicker v-model="form.ngaySinh" label="Ngày sinh" :error="loi.ngaySinh" />
      <WinTextBox v-model="form.soCCCD" label="Số CCCD" inputmode="numeric" :maxlength="14" :error="loi.soCCCD" />
      <WinTextBox v-model="form.maSoThue" label="Mã số thuế" inputmode="numeric" :maxlength="14" :error="loi.maSoThue" />
      <div class="grid gap-4 sm:grid-cols-2">
        <WinDatePicker v-model="form.giamTruTuNgay" label="Giảm trừ từ ngày" required :error="loi.giamTruTuNgay" />
        <WinDatePicker v-model="form.giamTruDenNgay" label="Đến ngày" :error="loi.giamTruDenNgay" hint="Bỏ trống = chưa kết thúc." />
      </div>
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">Hủy</WinButton>
      <WinButton variant="accent" type="submit" form="form-npt" :loading="dangLuu">Lưu</WinButton>
    </template>
  </WinDrawer>
</template>
