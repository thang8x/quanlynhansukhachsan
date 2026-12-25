<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ArrowLeft } from 'lucide-vue-next'
import { WinButton, WinCard, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import BadgeTrangThaiPhieu from '@/components/don-tu/tang-ca/BadgeTrangThaiPhieu.vue'
import ThanhThaoTacPhieuOT from '@/components/don-tu/tang-ca/ThanhThaoTacPhieuOT.vue'
import ThongTinPhieuOT from '@/components/don-tu/tang-ca/ThongTinPhieuOT.vue'
import { useChiTietPhieuOT } from '@/composables/usePhieuOT'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Chi tiết phiếu tăng ca (F4D.2 – module-4/05 §3.5): bảng phân đoạn, lịch sử, thanh thao tác (duyệt / từ chối / hủy /
 * xác nhận giờ theo `thaoTac`). Backend trả null khi ngoài phạm vi (NV và người lập luôn xem được).
 */
const props = defineProps<{ id: number }>()
const { t } = useI18n()
const router = useRouter()
const { phieu, loading, error, refetch } = useChiTietPhieuOT(() => props.id)
</script>

<template>
  <div class="flex max-w-4xl flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="router.back()">{{ t('donTu.chiTiet.quayLai') }}</WinButton>
    </div>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-else-if="loading && !phieu" class="h-80 w-full" />
    <WinEmptyState v-else-if="!phieu" :title="t('tangCa.chiTiet.khongTimThay')" />
    <template v-else>
      <header class="flex flex-wrap items-center gap-3">
        <div class="flex flex-col gap-1">
          <h1 class="flex items-center gap-3 text-2xl font-semibold text-fg">
            {{ t('tangCa.chiTiet.tieuDe', { id: phieu.id }) }}
            <BadgeTrangThaiPhieu :trang-thai="phieu.trangThai" :da-xac-nhan-gio="phieu.daXacNhanGio" size="md" />
          </h1>
          <p class="text-sm text-fg-muted">{{ phieu.nhanVien.hoTen }} · {{ phieu.nhanVien.maNhanVien }} · {{ phieu.nhanVien.tenBoPhan }}</p>
        </div>
        <div class="ml-auto"><ThanhThaoTacPhieuOT :phieu="phieu" @da-xu-ly="refetch()" /></div>
      </header>
      <WinCard>
        <ThongTinPhieuOT :phieu="phieu" />
      </WinCard>
    </template>
  </div>
</template>
