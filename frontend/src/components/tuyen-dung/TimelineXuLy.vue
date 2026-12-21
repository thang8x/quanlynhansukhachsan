<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { WinEmptyState } from '@/components/ui'
import type { HanhDongTuyenDung } from '@/graphql/generated/graphql'
import { dinhDangNgayGio } from '@/utils/dinhDang'

/** Lịch sử xử lý phiếu / hồ sơ (BR-20) – dòng thời gian dọc, mới nhất ở dưới cùng như thứ tự diễn ra. */
const props = defineProps<{
  lichSu: readonly {
    id: number
    hanhDong: HanhDongTuyenDung
    nguoiThucHien?: string | null
    thoiDiem: string
    yKien?: string | null
    deNghiTuyenDungId?: number | null
  }[]
}>()
const { t } = useI18n()

/** Hành động "nặng" (dừng / từ chối) tô đỏ; hoàn tất tô xanh; còn lại trung tính. */
const mau = (h: HanhDongTuyenDung) =>
  ['TU_CHOI', 'HUY', 'TRA_LAI', 'HUY_TIEP_NHAN', 'AN_DANH'].includes(h) ? 'bg-danger-fg'
    : ['DUYET', 'TIEP_NHAN', 'GHI_NHAN_PHAN_HOI', 'THAM_DINH_DAT'].includes(h) ? 'bg-success-fg' : 'bg-accent'
</script>

<template>
  <WinEmptyState v-if="props.lichSu.length === 0" compact :title="t('tuyenDung.lichSu.rong')" />
  <ol v-else class="relative flex flex-col gap-4 pl-5 before:absolute before:inset-y-1 before:left-[5px] before:w-px before:bg-stroke-strong">
    <li v-for="ls in props.lichSu" :key="ls.id" class="relative">
      <span class="absolute -left-5 top-1.5 size-[11px] rounded-full ring-2 ring-card" :class="mau(ls.hanhDong)" aria-hidden="true" />
      <p class="text-sm text-fg">
        <span class="font-semibold">{{ t(`tuyenDung.enum.hanhDong.${ls.hanhDong}`) }}</span>
        <span v-if="ls.deNghiTuyenDungId" class="text-fg-muted"> ({{ t('tuyenDung.lichSu.deNghi') }})</span>
      </p>
      <p class="text-xs text-fg-muted">
        {{ ls.nguoiThucHien ?? t('tuyenDung.lichSu.heThong') }}, <span class="tabular-nums">{{ dinhDangNgayGio(ls.thoiDiem) }}</span>
      </p>
      <p v-if="ls.yKien" class="mt-1 rounded bg-subtle px-2.5 py-1.5 text-sm text-fg">{{ ls.yKien }}</p>
    </li>
  </ol>
</template>
