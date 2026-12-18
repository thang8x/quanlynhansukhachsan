<script setup lang="ts">
import { reactive, ref, watch } from 'vue'
import { WinButton, WinComboBox, WinDatePicker, WinDrawer, WinInfoBar, WinTextBox } from '@/components/ui'
import { NHAN_LOAI_CHUNG_CHI, luaChonTu } from '@/composables/useNhanVien'
import { useGhiNhanVien } from '@/composables/useGhiNhanVien'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { ChungChiFieldsFragment, LoaiChungChi } from '@/graphql/generated/graphql'
import { DO_DAI } from '@/utils/formNhanVien'
import { loiBatBuoc } from '@/utils/kiemTraForm'
import { chuanHoaLoi } from '@/utils/loi'

/** Thêm / sửa chứng chỉ (FR-NV-08) – ngày hết hạn dùng cho cảnh báo trên Dashboard. */
const props = defineProps<{ nhanVienId: number; chungChi: ChungChiFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })

const form = reactive({ loai: null as LoaiChungChi | null, ten: '', soHieu: '', noiCap: '', ngayCap: '', ngayHetHan: '' })
type Truong = keyof typeof form
const loi = reactive<Partial<Record<Truong, string>>>({})
const loiChung = ref('')
const { dangLuu, themChungChiAsync, capNhatChungChiAsync } = useGhiNhanVien()
const thongBao = useThongBaoStore()

watch(open, (mo) => {
  if (!mo) return
  const c = props.chungChi
  Object.assign(form, {
    loai: c?.loai ?? null,
    ten: c?.ten ?? '',
    soHieu: c?.soHieu ?? '',
    noiCap: c?.noiCap ?? '',
    ngayCap: c?.ngayCap ?? '',
    ngayHetHan: c?.ngayHetHan ?? '',
  })
  for (const k of Object.keys(loi) as Truong[]) delete loi[k]
  loiChung.value = ''
})

const n = (v: string): string | null => (v.trim() ? v.trim() : null)

async function luu(): Promise<void> {
  for (const k of Object.keys(loi) as Truong[]) delete loi[k]
  loiChung.value = ''
  if (!form.loai) loi.loai = 'Vui lòng chọn loại chứng chỉ.'
  loi.ten = loiBatBuoc(form.ten, DO_DAI.chiTiet, 'tên chứng chỉ')
  if (!form.ngayCap) loi.ngayCap = 'Vui lòng chọn ngày cấp.'
  if (form.ngayHetHan && form.ngayCap && form.ngayHetHan < form.ngayCap) loi.ngayHetHan = 'Ngày hết hạn không được trước ngày cấp.'
  if (Object.values(loi).some(Boolean) || !form.loai) return

  const duLieu = {
    loai: form.loai,
    ten: form.ten.trim(),
    soHieu: n(form.soHieu),
    noiCap: n(form.noiCap),
    ngayCap: form.ngayCap,
    ngayHetHan: form.ngayHetHan || null,
  }
  try {
    const c = props.chungChi
    const kq = c
      ? await capNhatChungChiAsync({ ...duLieu, id: c.id, rowVersion: c.rowVersion })
      : await themChungChiAsync({ ...duLieu, nhanVienId: props.nhanVienId })
    thongBao.thanhCong(c ? 'Đã lưu chứng chỉ' : 'Đã thêm chứng chỉ', kq.ten)
    open.value = false
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.ma === 'KHOANG_NGAY_KHONG_HOP_LE') loi.ngayHetHan = l.message
    else loiChung.value = l.message
  }
}
</script>

<template>
  <WinDrawer
    v-model:open="open"
    :title="props.chungChi ? 'Sửa chứng chỉ' : 'Thêm chứng chỉ'"
    :subtitle="props.chungChi?.ten"
    :persistent="dangLuu"
  >
    <form id="form-chung-chi" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinComboBox v-model="form.loai" :options="luaChonTu(NHAN_LOAI_CHUNG_CHI)" label="Loại" required :error="loi.loai" />
      <WinTextBox v-model="form.ten" label="Tên chứng chỉ" required :maxlength="DO_DAI.chiTiet" :error="loi.ten" />
      <WinTextBox v-model="form.soHieu" label="Số hiệu" :maxlength="50" :error="loi.soHieu" />
      <WinTextBox v-model="form.noiCap" label="Nơi cấp" :maxlength="DO_DAI.chiTiet" :error="loi.noiCap" />
      <div class="grid gap-4 sm:grid-cols-2">
        <WinDatePicker v-model="form.ngayCap" label="Ngày cấp" required :error="loi.ngayCap" />
        <WinDatePicker v-model="form.ngayHetHan" label="Ngày hết hạn" :error="loi.ngayHetHan" hint="Bỏ trống = không thời hạn." />
      </div>
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">Hủy</WinButton>
      <WinButton variant="accent" type="submit" form="form-chung-chi" :loading="dangLuu">Lưu</WinButton>
    </template>
  </WinDrawer>
</template>
