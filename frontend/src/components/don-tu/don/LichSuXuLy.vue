<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import type { HanhDongDuyet, TrangThaiDon } from '@/graphql/generated/graphql'
import { dinhDangNgayGio } from '@/utils/dinhDang'

/** Dòng thời gian lịch sử xử lý một đơn / phiếu (mới nhất trên cùng) – dùng chung đơn nghỉ và phiếu OT. */
interface DongLichSu {
  id: number
  hanhDong: HanhDongDuyet
  trangThaiSau: TrangThaiDon
  thoiDiem: string
  ghiChu?: string | null
  nguoiThucHien?: string | null
}
const props = defineProps<{ lichSu: readonly DongLichSu[] }>()
const { t } = useI18n()
const ds = computed(() => [...props.lichSu].sort((a, b) => b.thoiDiem.localeCompare(a.thoiDiem)))
</script>

<template>
  <section :aria-label="t('donTu.chiTiet.lichSu')">
    <h3 class="mb-2 text-sm font-semibold text-fg">{{ t('donTu.chiTiet.lichSu') }}</h3>
    <ol class="flex flex-col gap-3 border-l border-stroke pl-4">
      <li v-for="ls in ds" :key="ls.id" class="relative text-sm">
        <span class="absolute -left-[1.3rem] top-1.5 size-2 rounded-full bg-accent" aria-hidden="true" />
        <p class="text-fg">
          <span class="font-semibold">{{ t(`donTu.hanhDong.${ls.hanhDong}`) }}</span>
          <span v-if="ls.nguoiThucHien" class="text-fg-muted"> · {{ ls.nguoiThucHien }}</span>
        </p>
        <p class="text-xs tabular-nums text-fg-muted">
          {{ dinhDangNgayGio(ls.thoiDiem) }} · {{ t(`donTu.trangThai.${ls.trangThaiSau}`) }}
        </p>
        <p v-if="ls.ghiChu" class="mt-0.5 whitespace-pre-line text-fg-muted">{{ ls.ghiChu }}</p>
      </li>
    </ol>
  </section>
</template>
