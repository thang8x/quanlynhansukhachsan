<script setup lang="ts">
import { computed } from 'vue'
import { useQuery } from '@vue/apollo-composable'
import { RefreshCw, Server } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCard, WinInfoBar, WinSkeleton } from '@/components/ui'
import { PhienBanHeThongQuery } from '@/graphql/heThong'
import type { StatusVariant } from '@/types/ui'
import { dinhDangNgayGio } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

const { result, loading, error, refetch } = useQuery(PhienBanHeThongQuery, null, { fetchPolicy: 'network-only' })
const thongTin = computed(() => result.value?.phienBanHeThong ?? null)

const BADGE_MOI_TRUONG: Readonly<Record<string, StatusVariant>> = { Production: 'success', Development: 'warning', Staging: 'info' }
const bienTheMoiTruong = computed<StatusVariant>(() => BADGE_MOI_TRUONG[thongTin.value?.moiTruong ?? ''] ?? 'neutral')
</script>

<template>
  <WinCard title="Máy chủ" :icon="Server">
    <template #actions>
      <WinButton variant="subtle" icon-only :icon="RefreshCw" aria-label="Tải lại" :loading="loading" @click="refetch()" />
    </template>
    <WinInfoBar v-if="error && !thongTin" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-else-if="!thongTin" :lines="4" />
    <dl v-else class="grid grid-cols-[max-content_1fr] gap-x-8 gap-y-3 text-sm">
      <dt class="text-fg-muted">Ứng dụng</dt>
      <dd class="font-semibold">{{ thongTin.tenUngDung }}</dd>
      <dt class="text-fg-muted">Phiên bản</dt>
      <dd>{{ thongTin.phienBan }}</dd>
      <dt class="text-fg-muted">Môi trường</dt>
      <dd><WinBadge :variant="bienTheMoiTruong">{{ thongTin.moiTruong }}</WinBadge></dd>
      <dt class="text-fg-muted">Giờ máy chủ</dt>
      <dd>{{ dinhDangNgayGio(thongTin.thoiGianMayChu) }}</dd>
    </dl>
  </WinCard>
</template>
