<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import { WinButton, WinCheckbox, WinComboBox, WinDatePicker, WinDrawer, WinInfoBar, WinTextBox } from '@/components/ui'
import { useLuuTinhThanh } from '@/composables/useTinhThanh'
import type { TinhThanhFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Sửa một tỉnh thành. Đơn vị hết hiệu lực bắt buộc chỉ ra đơn vị sáp nhập vào
 * (BR – `TINH_THANH_THIEU_DON_VI_SAP_NHAP`); chỉ chọn được đơn vị đang hiệu lực, không phải chính nó.
 */
const props = defineProps<{ tinhThanh: TinhThanhFieldsFragment | null; tatCa: readonly TinhThanhFieldsFragment[] }>()
const open = defineModel<boolean>('open', { required: true })

const DO_DAI = { ma: 5, ten: 100 } as const

const form = reactive({ ma: '', ten: '', conHieuLuc: true, ngayHetHieuLuc: '', sapNhapVaoId: null as number | null })
const loiTruong = reactive<{ ma?: string; ten?: string; ngayHetHieuLuc?: string; sapNhapVaoId?: string }>({})
const loiChung = ref('')
const { dangLuu, capNhatAsync } = useLuuTinhThanh()
const thongBao = useThongBaoStore()

const luaChonSapNhap = computed<LuaChon<number>[]>(() =>
  props.tatCa
    .filter((t) => t.conHieuLuc && t.id !== props.tinhThanh?.id)
    .map((t) => ({ value: t.id, label: t.ten, moTa: `Mã ${t.ma}` })),
)

function xoaLoi(): void {
  for (const k of Object.keys(loiTruong) as (keyof typeof loiTruong)[]) delete loiTruong[k]
  loiChung.value = ''
}

watch(open, (mo) => {
  const t = props.tinhThanh
  if (!mo || !t) return
  Object.assign(form, {
    ma: t.ma,
    ten: t.ten,
    conHieuLuc: t.conHieuLuc,
    ngayHetHieuLuc: t.ngayHetHieuLuc ?? '',
    sapNhapVaoId: t.sapNhapVao?.id ?? null,
  })
  xoaLoi()
})

function kiemTra(): boolean {
  xoaLoi()
  const ma = form.ma.trim()
  if (!ma) loiTruong.ma = 'Vui lòng nhập mã.'
  else if (ma.length > DO_DAI.ma) loiTruong.ma = `Tối đa ${DO_DAI.ma} ký tự.`
  if (!form.ten.trim()) loiTruong.ten = 'Vui lòng nhập tên.'
  else if (form.ten.trim().length > DO_DAI.ten) loiTruong.ten = `Tối đa ${DO_DAI.ten} ký tự.`
  if (!form.conHieuLuc) {
    if (!form.ngayHetHieuLuc) loiTruong.ngayHetHieuLuc = 'Vui lòng nhập ngày hết hiệu lực.'
    if (form.sapNhapVaoId == null) loiTruong.sapNhapVaoId = 'Vui lòng chọn đơn vị sáp nhập vào.'
  }
  return Object.keys(loiTruong).length === 0
}

async function luu(): Promise<void> {
  const t = props.tinhThanh
  if (!t || !kiemTra()) return
  try {
    await capNhatAsync({
      id: t.id,
      ma: form.ma.trim(),
      ten: form.ten.trim(),
      conHieuLuc: form.conHieuLuc,
      ngayHetHieuLuc: form.conHieuLuc ? null : form.ngayHetHieuLuc,
      sapNhapVaoId: form.conHieuLuc ? null : form.sapNhapVaoId,
      rowVersion: t.rowVersion,
    })
    thongBao.thanhCong('Đã lưu tỉnh thành', form.ten.trim())
    open.value = false
  } catch (e) {
    const loi = chuanHoaLoi(e)
    if (loi.ma === 'MA_TINH_THANH_DA_TON_TAI') loiTruong.ma = loi.message
    else if (loi.ma === 'TINH_THANH_THIEU_DON_VI_SAP_NHAP') loiTruong.sapNhapVaoId = loi.message
    else loiChung.value = loi.message
  }
}
</script>

<template>
  <WinDrawer v-model:open="open" title="Sửa tỉnh thành" :subtitle="props.tinhThanh?.ten" :persistent="dangLuu">
    <form id="form-tinh-thanh" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinTextBox v-model="form.ma" label="Mã" required :error="loiTruong.ma" hint="Theo QĐ 19/2025/QĐ-TTg." autocomplete="off" />
      <WinTextBox v-model="form.ten" label="Tên" required :error="loiTruong.ten" autocomplete="off" />
      <WinCheckbox v-model="form.conHieuLuc" label="Đang hiệu lực" />
      <template v-if="!form.conHieuLuc">
        <WinDatePicker v-model="form.ngayHetHieuLuc" label="Ngày hết hiệu lực" required :error="loiTruong.ngayHetHieuLuc" />
        <WinComboBox
          v-model="form.sapNhapVaoId"
          :options="luaChonSapNhap"
          label="Sáp nhập vào"
          required
          :error="loiTruong.sapNhapVaoId"
          placeholder="Chọn tỉnh thành hiện hành…"
        />
      </template>
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">Hủy</WinButton>
      <WinButton variant="accent" type="submit" form="form-tinh-thanh" :loading="dangLuu">Lưu</WinButton>
    </template>
  </WinDrawer>
</template>
