<script setup lang="ts">
import { computed, nextTick, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useForm } from 'vee-validate'
import { toTypedSchema } from '@vee-validate/zod'
import { z } from 'zod'
import { useQuery } from '@vue/apollo-composable'
import { LogIn, TriangleAlert } from 'lucide-vue-next'
import { WinButton, WinCheckbox, WinInfoBar, WinTextBox } from '@/components/ui'
import { PhienBanHeThongQuery } from '@/graphql/heThong'
import { useXacThucStore } from '@/stores/useXacThucStore'
import { kiemTraCapsLock } from '@/utils/kiemTraCapsLock'
import { chuanHoaLoi } from '@/utils/loi'
import { duongDanQuayLai } from '@/utils/quyen'
import { THONG_DIEP } from '@/utils/thongDiep'

const TEN_KHACH_SAN = import.meta.env.VITE_TEN_KHACH_SAN || 'Hotel HR'
const xacThuc = useXacThucStore()
const route = useRoute()
const router = useRouter()

const { defineField, errors, handleSubmit, isSubmitting, values, setFieldValue } = useForm({
  validationSchema: toTypedSchema(
    z.object({ tenDangNhap: z.string().trim().min(1), matKhau: z.string().min(1), ghiNho: z.boolean() }),
  ),
  initialValues: { tenDangNhap: '', matKhau: '', ghiNho: false },
})
const [tenDangNhap] = defineField('tenDangNhap')
const [matKhau] = defineField('matKhau')
const [ghiNho] = defineField('ghiNho')

const loi = ref('')
const capsLock = ref(false)
const rung = ref(false)
const oTenDangNhap = ref<InstanceType<typeof WinTextBox> | null>(null)
const oMatKhau = ref<InstanceType<typeof WinTextBox> | null>(null)
onMounted(() => oTenDangNhap.value?.focus())
const thieuTruong = computed(() => !values.tenDangNhap?.trim() || !values.matKhau)

const { result: phienBan } = useQuery(PhienBanHeThongQuery, null, { fetchPolicy: 'cache-first' })

function kiemCapsLock(e: KeyboardEvent): void {
  capsLock.value = kiemTraCapsLock(e)
}

const gui = handleSubmit(async (giaTri) => {
  loi.value = ''
  try {
    await xacThuc.dangNhap(giaTri.tenDangNhap.trim(), giaTri.matKhau, giaTri.ghiNho)
    await router.replace(duongDanQuayLai(route.query.quayLai))
  } catch (e) {
    const l = chuanHoaLoi(e)
    loi.value = l.message
    if (l.ma === 'DANG_NHAP_THAT_BAI') {
      setFieldValue('matKhau', '')
      rung.value = true
      window.setTimeout(() => (rung.value = false), 200)
      await nextTick()
      oMatKhau.value?.focus()
    }
  }
})
</script>

<template>
  <main class="grid min-h-dvh place-items-center bg-mica p-4 sm:p-6">
    <div class="flex w-full max-w-[400px] flex-col items-center gap-4">
      <div
        class="w-full rounded-lg border-stroke bg-card p-4 sm:border sm:p-8 sm:shadow-flyout"
        :class="{ 'the-rung': rung }"
      >
        <div class="mb-6 flex items-center gap-3">
          <img src="/favicon.svg" alt="" class="size-10" />
          <div class="min-w-0">
            <p class="truncate text-base font-semibold">{{ TEN_KHACH_SAN }}</p>
            <p class="text-xs text-fg-muted">Hệ thống Quản lý Nhân sự</p>
          </div>
        </div>

        <form class="flex flex-col gap-4" novalidate @submit.prevent="gui">
          <h1 class="text-xl font-semibold">Đăng nhập</h1>
          <div aria-live="polite">
            <WinInfoBar v-if="loi" severity="error" :message="loi" closable @close="loi = ''" />
          </div>
          <WinTextBox
            ref="oTenDangNhap"
            v-model="tenDangNhap"
            label="Tên đăng nhập"
            autocomplete="username"
            :error="errors.tenDangNhap"
            required
          />
          <div @keydown="kiemCapsLock" @keyup="kiemCapsLock">
            <WinTextBox
              ref="oMatKhau"
              v-model="matKhau"
              type="password"
              label="Mật khẩu"
              autocomplete="current-password"
              :error="errors.matKhau"
              required
            />
            <p v-if="capsLock" class="mt-1 flex items-center gap-1 text-xs text-warning-fg" role="status">
              <TriangleAlert :size="12" :stroke-width="1.75" aria-hidden="true" /> {{ THONG_DIEP.capsLock }}
            </p>
          </div>
          <div>
            <WinCheckbox v-model="ghiNho" label="Ghi nhớ đăng nhập" />
            <p class="ml-7 text-xs text-fg-muted">{{ THONG_DIEP.ghiNhoGoiY }}</p>
          </div>
          <WinButton type="submit" variant="accent" size="lg" :icon="LogIn" :loading="isSubmitting" :disabled="thieuTruong" block>
            {{ isSubmitting ? 'Đang đăng nhập…' : 'Đăng nhập' }}
          </WinButton>
          <p class="text-center text-xs text-fg-muted">{{ THONG_DIEP.quenMatKhau }}</p>
        </form>
      </div>

      <p v-if="phienBan" class="text-xs text-fg-subtle">
        {{ phienBan.phienBanHeThong.tenUngDung }} · v{{ phienBan.phienBanHeThong.phienBan }} ·
        {{ phienBan.phienBanHeThong.moiTruong }}
      </p>
    </div>
  </main>
</template>

<style scoped>
.the-rung {
  animation: rung 200ms ease-in-out;
}
@media (prefers-reduced-motion: reduce) {
  .the-rung {
    animation: none;
  }
}
@keyframes rung {
  0%,
  100% {
    transform: translateX(0);
  }
  25% {
    transform: translateX(-6px);
  }
  75% {
    transform: translateX(6px);
  }
}
</style>
