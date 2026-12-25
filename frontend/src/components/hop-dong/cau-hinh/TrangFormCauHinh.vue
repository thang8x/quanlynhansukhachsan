<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { useRouter, type RouteLocationRaw } from 'vue-router'
import { ArrowLeft, Save } from 'lucide-vue-next'
import { WinButton, WinDialog, WinInfoBar, WinSkeleton } from '@/components/ui'

/**
 * Khung trang thêm / sửa cấu hình hợp đồng (D11 – khuôn `FormHoSoView`): form bên trái, khung "Trước khi lưu"
 * dính bên phải (slot `tom-tat` + nút lưu), hộp thoại hỏi khi rời trang còn thay đổi (Q5007).
 */
const props = defineProps<{
  tieuDe: string
  moTa: string
  veTruoc: RouteLocationRaw
  nhanQuayLai: string
  dangTai: boolean
  dangLuu: boolean
  loiChung: string
  /** Lỗi tải / không có quyền – thay toàn bộ nội dung. */
  loiTai?: string
  /** Nhãn nút lưu (mặc định "Lưu") và khóa nút khi dữ liệu chưa hợp lệ – VD gửi đơn nghỉ khi xem trước còn lỗi. */
  nhanLuu?: string
  khoaLuu?: boolean
}>()
const moRoiTrang = defineModel<boolean>('moRoiTrang', { required: true })
const emit = defineEmits<{ luu: []; roiTrang: [] }>()
const { t } = useI18n()
const router = useRouter()
const FORM_ID = 'form-cau-hinh-hop-dong'
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="router.push(props.veTruoc)">{{ props.nhanQuayLai }}</WinButton>
    </div>
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ props.tieuDe }}</h1>
      <p class="text-sm text-fg-muted">{{ props.moTa }}</p>
    </header>

    <WinInfoBar v-if="props.loiTai" severity="error" :message="props.loiTai" />
    <WinSkeleton v-else-if="props.dangTai" class="h-64 w-full" />
    <div v-else class="grid items-start gap-4 lg:grid-cols-[minmax(0,1fr)_20rem]">
      <form :id="FORM_ID" class="flex min-w-0 flex-col gap-4" novalidate @submit.prevent="emit('luu')">
        <WinInfoBar v-if="props.loiChung" severity="error" :message="props.loiChung" />
        <slot />
      </form>
      <aside class="flex flex-col gap-4 lg:sticky lg:top-4">
        <section class="win-layer flex flex-col gap-2 p-4" :aria-label="t('hopDong.form.truocKhiLuu')">
          <h2 class="text-sm font-semibold text-fg-muted">{{ t('hopDong.form.truocKhiLuu') }}</h2>
          <slot name="tom-tat" />
        </section>
        <section class="win-layer flex gap-2 p-4 max-lg:sticky max-lg:bottom-0 max-lg:z-10 max-lg:rounded-b-none max-lg:shadow-flyout">
          <WinButton variant="accent" type="submit" :form="FORM_ID" :icon="Save" :loading="props.dangLuu" :disabled="props.khoaLuu" class="flex-1">
            {{ props.nhanLuu ?? t('chung.luu') }}
          </WinButton>
          <WinButton :disabled="props.dangLuu" @click="router.push(props.veTruoc)">{{ t('chung.huy') }}</WinButton>
        </section>
      </aside>
    </div>
  </div>

  <WinDialog
    v-model:open="moRoiTrang" :title="t('hopDong.form.roiTrang')" :message="t('thongBao.Q5007')" tone="danger"
    :confirm-text="t('hopDong.form.boThayDoi')" :cancel-text="t('hopDong.form.oLai')" @confirm="emit('roiTrang')"
  />
</template>
