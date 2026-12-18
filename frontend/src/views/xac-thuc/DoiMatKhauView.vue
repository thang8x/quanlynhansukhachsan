<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useForm } from 'vee-validate'
import { toTypedSchema } from '@vee-validate/zod'
import { z } from 'zod'
import { Check, Circle, KeyRound, LogOut } from 'lucide-vue-next'
import { WinButton, WinInfoBar, WinTextBox } from '@/components/ui'
import { useXacThucStore } from '@/stores/useXacThucStore'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'
import { QUY_TAC_MAT_KHAU, TRUONG_THEO_MA_LOI } from '@/utils/matKhau'
import { duongDanQuayLai } from '@/utils/quyen'
import { THONG_DIEP } from '@/utils/thongDiep'

/**
 * Đổi mật khẩu – 2 chế độ: BẮT BUỘC (token chưa có quyền, không có menu, chỉ đổi hoặc đăng xuất)
 * và TỰ NGUYỆN (từ flyout tài khoản, có nút Hủy). Checklist realtime dùng cùng quy tắc với validate khi gửi.
 */
const xacThuc = useXacThucStore()
const thongBao = useThongBaoStore()
const route = useRoute()
const router = useRouter()
const batBuoc = computed(() => xacThuc.batBuocDoiMatKhau)

const schema = z
  .object({ matKhauCu: z.string().min(1), matKhauMoi: z.string().min(1), nhapLai: z.string().min(1) })
  .superRefine((v, ctx) => {
    const viPham = QUY_TAC_MAT_KHAU.filter((q) => !q.dat(v.matKhauMoi, v.matKhauCu))
    if (viPham.length) ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['matKhauMoi'], message: `Chưa đạt: ${viPham.map((q) => q.nhan.toLowerCase()).join(', ')}.` })
    if (v.nhapLai !== v.matKhauMoi) ctx.addIssue({ code: z.ZodIssueCode.custom, path: ['nhapLai'], message: THONG_DIEP.nhapLaiKhongKhop })
  })

const { defineField, errors, handleSubmit, isSubmitting, values, setFieldError } = useForm({
  validationSchema: toTypedSchema(schema),
  initialValues: { matKhauCu: '', matKhauMoi: '', nhapLai: '' },
})
const [matKhauCu] = defineField('matKhauCu')
// Checklist đã phản hồi realtime ⇒ chỉ báo lỗi đỏ khi rời ô / gửi form, không báo trong lúc đang gõ.
const [matKhauMoi] = defineField('matKhauMoi', { validateOnModelUpdate: false })
const [nhapLai] = defineField('nhapLai', { validateOnModelUpdate: false })

const checklist = computed(() =>
  QUY_TAC_MAT_KHAU.map((q) => ({ ...q, ok: q.dat(values.matKhauMoi ?? '', values.matKhauCu ?? '') })),
)
const loiChung = ref('')

const gui = handleSubmit(async (v) => {
  loiChung.value = ''
  try {
    await xacThuc.doiMatKhau(v.matKhauCu, v.matKhauMoi)
    thongBao.thanhCong(THONG_DIEP.doiMatKhauThanhCong)
    await router.replace(duongDanQuayLai(route.query.quayLai))
  } catch (e) {
    const l = chuanHoaLoi(e)
    const truong = TRUONG_THEO_MA_LOI[l.ma]
    if (truong) setFieldError(truong, l.message)
    else loiChung.value = l.message
  }
})

function huy(): void {
  if (window.history.state?.back) router.back()
  else void router.replace({ name: 'tong-quan' })
}
</script>

<template>
  <main class="grid min-h-dvh place-items-center bg-mica p-4 sm:p-6">
    <form
      class="flex w-full max-w-[440px] flex-col gap-4 rounded-lg border-stroke bg-card p-4 sm:border sm:p-8 sm:shadow-flyout"
      novalidate
      @submit.prevent="gui"
    >
      <h1 class="text-2xl font-semibold">Đổi mật khẩu</h1>
      <WinInfoBar v-if="batBuoc" severity="warning" :message="THONG_DIEP.batBuocDoiMatKhau" />
      <div aria-live="polite">
        <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" closable @close="loiChung = ''" />
      </div>

      <WinTextBox v-model="matKhauCu" type="password" label="Mật khẩu hiện tại" autocomplete="current-password" :error="errors.matKhauCu" required />
      <div class="flex flex-col gap-2">
        <WinTextBox v-model="matKhauMoi" type="password" label="Mật khẩu mới" autocomplete="new-password" :error="errors.matKhauMoi" required />
        <ul class="grid grid-cols-1 gap-x-4 gap-y-1 text-xs sm:grid-cols-2" aria-label="Yêu cầu mật khẩu">
          <li v-for="q in checklist" :key="q.ma" class="flex items-center gap-1.5" :class="q.ok ? 'text-success-fg' : 'text-fg-muted'">
            <component :is="q.ok ? Check : Circle" :size="12" :stroke-width="q.ok ? 2.5 : 1.75" aria-hidden="true" />
            {{ q.nhan }}<span class="sr-only">{{ q.ok ? ': đạt' : ': chưa đạt' }}</span>
          </li>
        </ul>
      </div>
      <WinTextBox v-model="nhapLai" type="password" label="Nhập lại mật khẩu mới" autocomplete="new-password" :error="errors.nhapLai" required />

      <div class="mt-2 flex flex-wrap gap-2">
        <WinButton type="submit" variant="accent" :icon="KeyRound" :loading="isSubmitting">Đổi mật khẩu</WinButton>
        <WinButton v-if="batBuoc" :icon="LogOut" :disabled="isSubmitting" @click="xacThuc.dangXuat()">Đăng xuất</WinButton>
        <WinButton v-else :disabled="isSubmitting" @click="huy">Hủy</WinButton>
      </div>
    </form>
  </main>
</template>
