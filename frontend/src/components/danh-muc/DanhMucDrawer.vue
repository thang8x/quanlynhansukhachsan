<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import { WinButton, WinDrawer, WinInfoBar, WinNumberBox, WinTextBox } from '@/components/ui'
import { useLuuDanhMuc } from '@/composables/useDanhMuc'
import type { DanhMucFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/** Thêm / sửa một mục danh mục dùng chung (module-2/05 §3.5). `muc = null` → thêm mới. */
const props = defineProps<{ maLoai: string; tenLoai: string; muc: DanhMucFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })

const DO_DAI = { ma: 50, ten: 200, tenVietTat: 50, moTa: 500 } as const

const form = reactive({ ma: '', ten: '', tenVietTat: '', thuTu: '', moTa: '' })
const loiTruong = reactive<Partial<Record<keyof typeof form, string>>>({})
const loiChung = ref('')
const { dangLuu, taoAsync, capNhatAsync } = useLuuDanhMuc()
const thongBao = useThongBaoStore()

const laSua = computed(() => props.muc !== null)

watch(open, (mo) => {
  if (!mo) return
  const m = props.muc
  Object.assign(form, {
    ma: m?.ma ?? '',
    ten: m?.ten ?? '',
    tenVietTat: m?.tenVietTat ?? '',
    thuTu: m ? String(m.thuTu) : '',
    moTa: m?.moTa ?? '',
  })
  for (const k of Object.keys(loiTruong) as (keyof typeof form)[]) delete loiTruong[k]
  loiChung.value = ''
})

function kiemTra(): boolean {
  for (const k of Object.keys(loiTruong) as (keyof typeof form)[]) delete loiTruong[k]
  if (!form.ma.trim()) loiTruong.ma = 'Vui lòng nhập mã.'
  else if (form.ma.trim().length > DO_DAI.ma) loiTruong.ma = `Tối đa ${DO_DAI.ma} ký tự.`
  if (!form.ten.trim()) loiTruong.ten = 'Vui lòng nhập tên.'
  else if (form.ten.trim().length > DO_DAI.ten) loiTruong.ten = `Tối đa ${DO_DAI.ten} ký tự.`
  if (form.tenVietTat.length > DO_DAI.tenVietTat) loiTruong.tenVietTat = `Tối đa ${DO_DAI.tenVietTat} ký tự.`
  if (form.moTa.length > DO_DAI.moTa) loiTruong.moTa = `Tối đa ${DO_DAI.moTa} ký tự.`
  if (form.thuTu && !/^\d{1,6}$/.test(form.thuTu.trim())) loiTruong.thuTu = 'Thứ tự là số nguyên không âm.'
  return Object.keys(loiTruong).length === 0
}

const tuyChon = (s: string): string | null => s.trim() || null

async function luu(): Promise<void> {
  if (!kiemTra()) return
  loiChung.value = ''
  const thuTu = form.thuTu.trim() ? Number(form.thuTu) : null
  try {
    if (props.muc) {
      await capNhatAsync({
        id: props.muc.id,
        ma: form.ma.trim(),
        ten: form.ten.trim(),
        tenVietTat: tuyChon(form.tenVietTat),
        thuTu: thuTu ?? props.muc.thuTu,
        moTa: tuyChon(form.moTa),
        rowVersion: props.muc.rowVersion,
      })
      thongBao.thanhCong('Đã lưu thay đổi', form.ten.trim())
    } else {
      await taoAsync({
        maLoai: props.maLoai,
        ma: form.ma.trim(),
        ten: form.ten.trim(),
        tenVietTat: tuyChon(form.tenVietTat),
        thuTu,
        moTa: tuyChon(form.moTa),
      })
      thongBao.thanhCong('Đã thêm mục danh mục', form.ten.trim())
    }
    open.value = false
  } catch (e) {
    const loi = chuanHoaLoi(e)
    if (loi.ma === 'MA_DANH_MUC_DA_TON_TAI') loiTruong.ma = loi.message
    else loiChung.value = loi.message
  }
}
</script>

<template>
  <WinDrawer
    v-model:open="open"
    :title="laSua ? 'Sửa mục danh mục' : 'Thêm mục danh mục'"
    :subtitle="props.tenLoai"
    :persistent="dangLuu"
  >
    <form id="form-danh-muc" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinTextBox v-model="form.ma" label="Mã" required :error="loiTruong.ma" autocomplete="off" />
      <WinTextBox v-model="form.ten" label="Tên" required :error="loiTruong.ten" autocomplete="off" />
      <WinTextBox v-model="form.tenVietTat" label="Tên viết tắt" :error="loiTruong.tenVietTat" autocomplete="off" />
      <WinNumberBox
        v-model="form.thuTu"
        label="Thứ tự"
        spin
        :hint="laSua ? undefined : 'Bỏ trống để xếp cuối danh sách.'"
        :error="loiTruong.thuTu"
      />
      <WinTextBox v-model="form.moTa" label="Mô tả" :error="loiTruong.moTa" />
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">Hủy</WinButton>
      <WinButton variant="accent" type="submit" form="form-danh-muc" :loading="dangLuu">Lưu</WinButton>
    </template>
  </WinDrawer>
</template>
