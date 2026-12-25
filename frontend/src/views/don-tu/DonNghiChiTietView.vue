<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ArrowLeft } from 'lucide-vue-next'
import { WinButton, WinCard, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import BadgeTrangThaiDon from '@/components/don-tu/don/BadgeTrangThaiDon.vue'
import ThanhThaoTacDon from '@/components/don-tu/don/ThanhThaoTacDon.vue'
import ThongTinDon from '@/components/don-tu/don/ThongTinDon.vue'
import { useChiTietDonNghi } from '@/composables/useDonNghi'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Chi tiết đơn nghỉ (F4C.2 – module-4/05 §2 `don-tu.nghi-phep.chi-tiet`). Backend trả null khi ngoài phạm vi
 * (người gửi / người lập luôn xem được). Thanh thao tác theo `thaoTac`.
 */
const props = defineProps<{ id: number }>()
const { t } = useI18n()
const router = useRouter()
const { don, loading, error, refetch } = useChiTietDonNghi(() => props.id)
</script>

<template>
  <div class="flex max-w-4xl flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="router.back()">{{ t('donTu.chiTiet.quayLai') }}</WinButton>
    </div>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-else-if="loading && !don" class="h-80 w-full" />
    <WinEmptyState v-else-if="!don" :title="t('donTu.chiTiet.khongTimThay')" />
    <template v-else>
      <header class="flex flex-wrap items-center gap-3">
        <div class="flex flex-col gap-1">
          <h1 class="flex items-center gap-3 text-2xl font-semibold text-fg">
            {{ t('donTu.chiTiet.tieuDe', { id: don.id }) }}
            <BadgeTrangThaiDon :trang-thai="don.trangThai" size="md" />
          </h1>
          <p class="text-sm text-fg-muted">{{ don.nhanVien.hoTen }} · {{ don.nhanVien.maNhanVien }} · {{ don.nhanVien.tenBoPhan }}</p>
        </div>
        <div class="ml-auto"><ThanhThaoTacDon :don="don" @da-xu-ly="refetch()" /></div>
      </header>
      <WinCard>
        <ThongTinDon :don="don" />
      </WinCard>
    </template>
  </div>
</template>
