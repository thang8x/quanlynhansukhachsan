<script setup lang="ts">
import { reactive, ref, watch } from 'vue'
import { WinButton, WinDrawer, WinInfoBar, WinTextBox } from '@/components/ui'
import { useGhiNhanVien } from '@/composables/useGhiNhanVien'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { NhanVienChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { DO_DAI, formTuChiTiet, kiemTraForm, sangLienHe, type LoiForm } from '@/utils/formNhanVien'
import { sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** NV tự cập nhật đúng 5 trường liên hệ (BR-13, FR-CN-02); thông tin khác đề nghị phòng Nhân sự sửa. */
const props = defineProps<{ hoSo: NhanVienChiTietFieldsFragment }>()
const open = defineModel<boolean>('open', { required: true })

const form = reactive({ soDienThoai: '', email: '', diaChiTamTru: '', lienHeKhanCapTen: '', lienHeKhanCapSdt: '' })
const loi = reactive<LoiForm>({})
const loiChung = ref('')
const { dangLuu, capNhatHoSoCuaToiAsync } = useGhiNhanVien()
const thongBao = useThongBaoStore()

function xoaLoi(): void {
  for (const k of Object.keys(loi) as (keyof LoiForm)[]) delete loi[k]
  loiChung.value = ''
}

watch(open, (mo) => {
  if (!mo) return
  const f = formTuChiTiet(props.hoSo)
  Object.assign(form, {
    soDienThoai: f.soDienThoai,
    email: f.email,
    diaChiTamTru: f.diaChiTamTru,
    lienHeKhanCapTen: f.lienHeKhanCapTen,
    lienHeKhanCapSdt: f.lienHeKhanCapSdt,
  })
  xoaLoi()
})

async function luu(): Promise<void> {
  xoaLoi()
  const f = { ...formTuChiTiet(props.hoSo), ...form }
  Object.assign(loi, kiemTraForm(f, ['lienHe'], { homNay: sangLocalDate(new Date()), quocTichVietNamId: null }))
  if (Object.values(loi).some(Boolean)) return
  const lh = sangLienHe(f)
  try {
    await capNhatHoSoCuaToiAsync({
      soDienThoai: lh.soDienThoai,
      email: lh.email,
      diaChiTamTru: lh.diaChiTamTru,
      lienHeKhanCapTen: lh.lienHeKhanCapTen,
      lienHeKhanCapSdt: lh.lienHeKhanCapSdt,
      rowVersion: props.hoSo.rowVersion,
    })
    thongBao.thanhCong('Đã cập nhật thông tin liên hệ')
    open.value = false
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDrawer v-model:open="open" title="Cập nhật thông tin liên hệ" :persistent="dangLuu">
    <form id="form-lien-he-cua-toi" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinTextBox v-model="form.soDienThoai" label="Số điện thoại" type="tel" required :error="loi.soDienThoai" autocomplete="tel" />
      <WinTextBox v-model="form.email" label="Email" type="email" :maxlength="DO_DAI.email" :error="loi.email" autocomplete="email" />
      <WinTextBox v-model="form.diaChiTamTru" label="Địa chỉ tạm trú" :maxlength="DO_DAI.diaChi" :error="loi.diaChiTamTru" />
      <WinTextBox v-model="form.lienHeKhanCapTen" label="Người liên hệ khẩn cấp" :maxlength="DO_DAI.hoTen" :error="loi.lienHeKhanCapTen" />
      <WinTextBox v-model="form.lienHeKhanCapSdt" label="SĐT khẩn cấp" type="tel" :error="loi.lienHeKhanCapSdt" />
      <p class="text-xs text-fg-muted">Thông tin khác (giấy tờ, ngân hàng, công việc…) vui lòng đề nghị phòng Nhân sự cập nhật.</p>
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">Hủy</WinButton>
      <WinButton variant="accent" type="submit" form="form-lien-he-cua-toi" :loading="dangLuu">Lưu</WinButton>
    </template>
  </WinDrawer>
</template>
