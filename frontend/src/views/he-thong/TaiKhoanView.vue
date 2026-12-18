<script setup lang="ts">
import { ref } from 'vue'
import { History, UserCog } from 'lucide-vue-next'
import { WinTabs } from '@/components/ui'
import BangNhatKyDangNhap, { type TaiKhoanLoc } from '@/components/tai-khoan/BangNhatKyDangNhap.vue'
import BangTaiKhoan from '@/components/tai-khoan/BangTaiKhoan.vue'
import type { TaiKhoanFieldsFragment } from '@/graphql/generated/graphql'
import type { TheTab } from '@/types/ui'

/** Tài khoản người dùng & nhật ký đăng nhập (F2C.1 – module-2/05 §3.7). Quyền `TAI_KHOAN.XEM`. */
const TABS: TheTab[] = [
  { key: 'tai-khoan', label: 'Tài khoản', icon: UserCog },
  { key: 'nhat-ky', label: 'Nhật ký đăng nhập', icon: History },
]
const tab = ref('tai-khoan')
const locNhatKy = ref<TaiKhoanLoc | null>(null)

function xemNhatKy(tk: TaiKhoanFieldsFragment): void {
  locNhatKy.value = { id: tk.id, tenDangNhap: tk.tenDangNhap }
  tab.value = 'nhat-ky'
}
</script>

<template>
  <WinTabs v-model="tab" :tabs="TABS" aria-label="Tài khoản người dùng" giu-noi-dung>
    <template #panel-tai-khoan><BangTaiKhoan @xem-nhat-ky="xemNhatKy" /></template>
    <template #panel-nhat-ky><BangNhatKyDangNhap v-model:tai-khoan="locNhatKy" /></template>
  </WinTabs>
</template>
