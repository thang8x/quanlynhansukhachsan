<script setup lang="ts">
import { ref } from 'vue'
import { useForm } from 'vee-validate'
import { toTypedSchema } from '@vee-validate/zod'
import { z } from 'zod'
import { LogIn } from 'lucide-vue-next'
import { WinButton, WinCard, WinCheckbox, WinInfoBar, WinTextBox } from '@/components/ui'
import { useThongBaoStore } from '@/stores/useThongBaoStore'

/** Mẫu form vee-validate + zod (thông điệp tiếng Việt từ plugins/zod.ts). */
const schema = toTypedSchema(
  z.object({
    tenDangNhap: z.string().trim().min(1),
    matKhau: z.string().min(8),
    ghiNho: z.boolean(),
  }),
)

const { defineField, errors, handleSubmit, isSubmitting } = useForm({
  validationSchema: schema,
  initialValues: { tenDangNhap: '', matKhau: '', ghiNho: false },
})

const [tenDangNhap] = defineField('tenDangNhap')
const [matKhau] = defineField('matKhau')
const [ghiNho] = defineField('ghiNho')

const thongBao = useThongBaoStore()
const loiGui = ref('')

const gui = handleSubmit(async (giaTri) => {
  loiGui.value = ''
  await new Promise((xong) => window.setTimeout(xong, 800))
  if (giaTri.tenDangNhap === 'khoa') {
    loiGui.value = 'Tài khoản tạm khóa do đăng nhập sai nhiều lần.'
    return
  }
  thongBao.thanhCong('Gửi form thành công', `Xin chào ${giaTri.tenDangNhap}`)
})
</script>

<template>
  <WinCard title="Form & kiểm tra dữ liệu" subtitle="vee-validate + zod · nhập “khoa” để xem lỗi nghiệp vụ">
    <form class="flex max-w-sm flex-col gap-4" novalidate @submit.prevent="gui">
      <WinInfoBar v-if="loiGui" severity="error" :message="loiGui" closable @close="loiGui = ''" />
      <WinTextBox v-model="tenDangNhap" label="Tên đăng nhập" autocomplete="username" :error="errors.tenDangNhap" required />
      <WinTextBox v-model="matKhau" type="password" label="Mật khẩu" autocomplete="current-password" :error="errors.matKhau" required />
      <WinCheckbox v-model="ghiNho" label="Ghi nhớ đăng nhập" />
      <WinButton type="submit" variant="accent" :icon="LogIn" :loading="isSubmitting" block>Đăng nhập</WinButton>
    </form>
  </WinCard>
</template>
