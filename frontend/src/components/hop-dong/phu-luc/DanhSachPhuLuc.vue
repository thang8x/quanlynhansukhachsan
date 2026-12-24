<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { RouterLink, useRouter } from 'vue-router'
import { FilePlus2, Files, Gavel } from 'lucide-vue-next'
import { WinButton, WinCard, WinSkeleton } from '@/components/ui'
import BadgeTrangThaiHopDong from '../BadgeTrangThaiHopDong.vue'
import type { PhuLucFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgay, dinhDangTien } from '@/utils/dinhDang'

/**
 * Khung "Phụ lục" trên chi tiết HĐ (05 §3.11): số, ngày hiệu lực, trạng thái, lương CB mới (khi xem được lương);
 * phụ lục từ QĐ có biểu tượng búa. "Lập phụ lục" hiện khi người dùng quản lý được và HĐ nhận phụ lục.
 */
const props = defineProps<{
  hopDongId: number
  danhSach: readonly PhuLucFieldsFragment[]
  loading?: boolean
  duocLap?: boolean
}>()
const { t } = useI18n()
const router = useRouter()
</script>

<template>
  <WinCard :title="t('phuLuc.danhSach.tieuDe')" :icon="Files" padding="sm">
    <template v-if="props.duocLap" #actions>
      <WinButton
        size="sm" :icon="FilePlus2"
        @click="router.push({ name: 'nhan-su.hop-dong.phu-luc.tao', params: { id: props.hopDongId } })"
      >
        {{ t('phuLuc.danhSach.lap') }}
      </WinButton>
    </template>
    <WinSkeleton v-if="props.loading && props.danhSach.length === 0" class="h-12 w-full" />
    <p v-else-if="props.danhSach.length === 0" class="px-1 py-2 text-sm text-fg-muted">{{ t('phuLuc.danhSach.rong') }}</p>
    <ol v-else class="flex flex-col divide-y divide-stroke">
      <li v-for="pl in props.danhSach" :key="pl.id" class="flex items-center gap-3 px-1 py-2.5">
        <div class="min-w-0 flex-1">
          <div class="flex flex-wrap items-center gap-1.5">
            <RouterLink
              :to="{ name: 'nhan-su.hop-dong.phu-luc.chi-tiet', params: { id: pl.id } }"
              class="font-mono text-sm font-semibold text-accent hover:underline"
            >
              {{ pl.soPhuLuc }}
            </RouterLink>
            <BadgeTrangThaiHopDong :trang-thai="pl.trangThai" size="sm" />
            <Gavel
              v-if="pl.nguonTao === 'QUYET_DINH'" :size="14" class="text-fg-muted"
              :aria-label="t('phuLuc.danhSach.theoQd')" :title="t('phuLuc.danhSach.theoQd')"
            />
          </div>
          <p class="truncate text-xs text-fg-muted">
            {{ t('phuLuc.danhSach.hieuLuc', { ngay: dinhDangNgay(pl.ngayHieuLuc) }) }}<template v-if="pl.noiDung"> · {{ pl.noiDung }}</template>
          </p>
        </div>
        <span v-if="!pl.anLuong && pl.luongCoBanMoi != null" class="shrink-0 text-sm tabular-nums text-fg">
          {{ dinhDangTien(pl.luongCoBanMoi) }}
        </span>
      </li>
    </ol>
  </WinCard>
</template>
