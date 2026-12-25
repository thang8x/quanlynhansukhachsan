<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { WinButton, WinDrawer, WinInfoBar, WinSkeleton } from '@/components/ui'
import ThanhThaoTacPhieuOT from './ThanhThaoTacPhieuOT.vue'
import ThongTinPhieuOT from './ThongTinPhieuOT.vue'
import { useChiTietPhieuOT } from '@/composables/usePhieuOT'
import { chuanHoaLoi } from '@/utils/loi'

/** Drawer tóm tắt phiếu OT (module-4/05 §1) – danh sách, hộp duyệt, Đơn của tôi. Tự tải chi tiết theo `phieuId`. */
const props = defineProps<{ phieuId: number | null }>()
const emit = defineEmits<{ dong: [] }>()
const { t } = useI18n()
const router = useRouter()
const { phieu, loading, error, refetch } = useChiTietPhieuOT(() => props.phieuId ?? 0)
const mo = computed({ get: () => props.phieuId !== null, set: (v) => { if (!v) emit('dong') } })
const tieuDe = computed(() => (phieu.value ? phieu.value.nhanVien.hoTen : t('tangCa.danhSach.tieuDe')))
const phuDe = computed(() => (phieu.value ? `${phieu.value.nhanVien.maNhanVien} · ${phieu.value.nhanVien.tenBoPhan}` : undefined))
</script>

<template>
  <WinDrawer v-model:open="mo" :title="tieuDe" :subtitle="phuDe" width="640px">
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-else-if="loading && !phieu" class="h-64 w-full" />
    <WinInfoBar v-else-if="!phieu" severity="warning" :message="t('tangCa.chiTiet.khongTimThay')" />
    <ThongTinPhieuOT v-else :phieu="phieu" gon />
    <template #footer>
      <div class="flex w-full flex-wrap items-center gap-2">
        <ThanhThaoTacPhieuOT v-if="phieu" :phieu="phieu" size="sm" @da-xu-ly="refetch()" />
        <WinButton
          v-if="phieu" variant="accent" size="sm" class="ml-auto"
          @click="router.push({ name: 'don-tu.tang-ca.chi-tiet', params: { id: phieu.id } })"
        >
          {{ t('donTu.chiTiet.moChiTiet') }}
        </WinButton>
      </div>
    </template>
  </WinDrawer>
</template>
