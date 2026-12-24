<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { CheckCircle2, Download, Printer } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCard, WinSkeleton } from '@/components/ui'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import type { LichSuInFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgayGio } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Danh sách bản in trình ký của HĐ (05 §3.4 "Bản in"): lần in, mẫu (phiên bản), người ký, mã tra cứu, người in,
 * đánh dấu bản đã ký / hết hiệu lực. Tải lại qua `/tep/van-ban-in/{id}` – backend chỉ cho `HOP_DONG.QUAN_LY` (Q-IN-04).
 */
const props = defineProps<{ danhSach: readonly LichSuInFieldsFragment[]; loading?: boolean; choTai?: boolean }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()

async function tai(x: LichSuInFieldsFragment): Promise<void> {
  try {
    await taiXuongTep(x.duongDanTai, x.tenFile)
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <WinCard :title="t('vanBan.banIn.tieuDe')" :icon="Printer" padding="sm">
    <WinSkeleton v-if="props.loading && props.danhSach.length === 0" class="h-16 w-full" />
    <p v-else-if="props.danhSach.length === 0" class="px-1 py-2 text-sm text-fg-muted">{{ t('vanBan.banIn.rong') }}</p>
    <ol v-else class="flex flex-col divide-y divide-stroke">
      <li v-for="x in props.danhSach" :key="x.id" class="flex items-start gap-3 px-1 py-2.5" :class="{ 'opacity-60': !x.conHieuLuc }">
        <div class="min-w-0 flex-1">
          <div class="flex flex-wrap items-center gap-1.5">
            <span class="font-semibold text-fg">{{ t('vanBan.banIn.lan', { n: x.lanIn }) }}</span>
            <span class="font-mono text-xs text-fg-muted">{{ x.maTraCuu }}</span>
            <WinBadge v-if="x.daXacNhanKy" variant="success" size="sm" :icon="CheckCircle2">{{ t('vanBan.banIn.daKy') }}</WinBadge>
            <WinBadge v-else-if="!x.conHieuLuc" variant="neutral" size="sm">{{ t('vanBan.banIn.hetHieuLuc') }}</WinBadge>
          </div>
          <p class="truncate text-xs text-fg-muted">{{ t('vanBan.banIn.mau', { ten: x.tenMau, pb: x.phienBanMau }) }}</p>
          <p class="truncate text-xs text-fg-muted">
            {{ t('vanBan.banIn.nguoiKy', { ten: x.tenNguoiKy, chucVu: x.chucVuNguoiKy }) }} · {{ dinhDangNgayGio(x.ngayTao) }}
            <template v-if="x.nguoiIn"> · {{ x.nguoiIn }}</template>
          </p>
        </div>
        <WinButton
          v-if="props.choTai" variant="subtle" size="sm" icon-only :icon="Download"
          :aria-label="t('vanBan.banIn.taiLai')" :title="t('vanBan.banIn.taiLai')" @click="tai(x)"
        />
      </li>
    </ol>
  </WinCard>
</template>
