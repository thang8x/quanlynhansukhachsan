<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { WinButton, WinDrawer, WinInfoBar, WinSkeleton } from '@/components/ui'
import ThanhThaoTacDon from './ThanhThaoTacDon.vue'
import ThongTinDon from './ThongTinDon.vue'
import { useChiTietDonNghi } from '@/composables/useDonNghi'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Drawer tóm tắt đơn (module-4/05 §1, §5 `DrawerDon`) – dùng ở danh sách, hộp duyệt, Đơn của tôi và lịch nghỉ phép.
 * Tự tải chi tiết theo `donId`; thao tác theo `thaoTac`, có nút "Mở chi tiết".
 */
const props = defineProps<{ donId: number | null }>()
const emit = defineEmits<{ dong: [] }>()
const { t } = useI18n()
const router = useRouter()
const { don, loading, error, refetch } = useChiTietDonNghi(() => props.donId ?? 0)
const mo = computed({ get: () => props.donId !== null, set: (v) => { if (!v) emit('dong') } })
const tieuDe = computed(() => (don.value ? don.value.nhanVien.hoTen : t('donTu.danhSach.tieuDe')))
const phuDe = computed(() => (don.value ? `${don.value.nhanVien.maNhanVien} · ${don.value.nhanVien.tenBoPhan}` : undefined))
</script>

<template>
  <WinDrawer v-model:open="mo" :title="tieuDe" :subtitle="phuDe" width="640px">
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-else-if="loading && !don" class="h-64 w-full" />
    <WinInfoBar v-else-if="!don" severity="warning" :message="t('donTu.chiTiet.khongTimThay')" />
    <ThongTinDon v-else :don="don" gon />
    <template #footer>
      <div class="flex w-full flex-wrap items-center gap-2">
        <ThanhThaoTacDon v-if="don" :don="don" size="sm" @da-xu-ly="refetch()" />
        <WinButton
          v-if="don" variant="accent" size="sm" class="ml-auto"
          @click="router.push({ name: 'don-tu.nghi-phep.chi-tiet', params: { id: don.id } })"
        >
          {{ t('donTu.chiTiet.moChiTiet') }}
        </WinButton>
      </div>
    </template>
  </WinDrawer>
</template>
