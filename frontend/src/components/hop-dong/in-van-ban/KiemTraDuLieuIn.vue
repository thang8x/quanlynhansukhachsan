<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { RouterLink } from 'vue-router'
import { CircleAlert, CircleCheck, ExternalLink } from 'lucide-vue-next'
import { WinCard, WinSkeleton } from '@/components/ui'

/**
 * Khung "Kiểm tra dữ liệu" của trang in (05 §3.5): mã trường bắt buộc còn thiếu theo mẫu + người ký đang chọn.
 * Thiếu dữ liệu NV ⇒ mở hồ sơ NV ở tab mới (giữ ngữ cảnh trang in); thiếu dữ liệu đơn vị ⇒ trang sửa thông tin đơn vị.
 */
const props = defineProps<{ truongThieu: readonly string[]; nhanVienId: number; loading?: boolean }>()
const { t } = useI18n()

const thieuNhanVien = computed(() => props.truongThieu.some((m) => m.startsWith('NLD.')))
const thieuDonVi = computed(() => props.truongThieu.some((m) => m.startsWith('DonVi.')))
</script>

<template>
  <WinCard :title="t('vanBan.in.kiemTra')" padding="sm">
    <WinSkeleton v-if="props.loading" class="h-10 w-full" />
    <p v-else-if="props.truongThieu.length === 0" class="flex items-center gap-2 px-1 py-1 text-sm text-success-fg">
      <CircleCheck :size="18" aria-hidden="true" />{{ t('vanBan.in.duDuLieu') }}
    </p>
    <div v-else class="flex flex-col gap-2 px-1 py-1 text-sm">
      <p class="flex items-center gap-2 font-medium text-danger-fg">
        <CircleAlert :size="18" aria-hidden="true" />{{ t('vanBan.in.thieu') }}
      </p>
      <ul class="flex flex-wrap gap-1.5">
        <li v-for="m in props.truongThieu" :key="m" class="rounded bg-danger-bg px-1.5 py-0.5 font-mono text-xs text-danger-fg">{{ m }}</li>
      </ul>
      <div class="flex flex-col gap-1">
        <RouterLink
          v-if="thieuNhanVien" :to="{ name: 'nhan-su.nhan-vien.chi-tiet', params: { id: props.nhanVienId } }" target="_blank"
          class="inline-flex items-center gap-1 text-accent hover:underline"
        >
          {{ t('vanBan.in.boSungHoSo') }}<ExternalLink :size="13" aria-hidden="true" />
        </RouterLink>
        <RouterLink
          v-if="thieuDonVi" :to="{ name: 'nhan-su.hop-dong.cau-hinh.don-vi.sua' }" target="_blank"
          class="inline-flex items-center gap-1 text-accent hover:underline"
        >
          {{ t('vanBan.in.boSungDonVi') }}<ExternalLink :size="13" aria-hidden="true" />
        </RouterLink>
      </div>
    </div>
  </WinCard>
</template>
