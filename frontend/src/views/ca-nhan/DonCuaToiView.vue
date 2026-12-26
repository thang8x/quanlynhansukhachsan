<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { Clock, FilePlus, Wallet } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinCursorPager, WinEmptyState, WinInfoBar, WinSkeleton, WinTabs } from '@/components/ui'
import BangDonNghi from '@/components/don-tu/don/BangDonNghi.vue'
import DrawerDon from '@/components/don-tu/don/DrawerDon.vue'
import BangPhieuOT from '@/components/don-tu/tang-ca/BangPhieuOT.vue'
import DrawerPhieuOT from '@/components/don-tu/tang-ca/DrawerPhieuOT.vue'
import LichNghiPhep from '@/components/don-tu/lich-nghi/LichNghiPhep.vue'
import BangButToan from '@/components/don-tu/so-du/BangButToan.vue'
import BangNguonNghiBu from '@/components/don-tu/so-du/BangNguonNghiBu.vue'
import DanhSachDoiCaCuaToi from '@/components/ca-lich/doi-ca/DanhSachDoiCaCuaToi.vue'
import DanhSachGiaiTrinhCuaToi from '@/components/cham-cong/DanhSachGiaiTrinhCuaToi.vue'
import TheSoDu from '@/components/don-tu/so-du/TheSoDu.vue'
import { KICH_THUOC_TRANG_DON, useDonCuaToi } from '@/composables/useDonNghi'
import { KICH_THUOC_TRANG_OT, usePhieuOTCuaToi } from '@/composables/usePhieuOT'
import { useQuyen } from '@/composables/useQuyen'
import { useSoDuCuaToi } from '@/composables/useSoDuNghi'
import { useXacThucStore } from '@/stores/useXacThucStore'
import type { LuaChon, TheTab } from '@/types/ui'
import { sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * "Đơn của tôi" (module-4/05 §3.1): thẻ số dư trên cùng; tab *Đơn nghỉ* (4C), *Lịch* (4C – chỉ hàng của mình),
 * *Tăng ca* (4D), *Đổi ca* (M5 – 5B), *Giải trình* (5C), *Số dư & sổ bút toán* (4B). Tab giữ trong `?tab=`.
 */
type Tab = 'nghi-phep' | 'tang-ca' | 'doi-ca' | 'giai-trinh' | 'lich' | 'so-du'
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const xacThuc = useXacThucStore()
const { coQuyen } = useQuyen()
const homNay = sangLocalDate(new Date())
const namHienTai = Number(homNay.slice(0, 4))
const nam = ref<number>(namHienTai)
const { soDu, loading, error } = useSoDuCuaToi(nam)
const don = useDonCuaToi(nam)
const phieu = usePhieuOTCuaToi(nam)
const nhanVienId = computed(() => xacThuc.nguoiDung?.nhanVienId ?? 0)
const donChon = ref<number | null>(null)
const phieuChon = ref<number | null>(null)

const luaChonNam = computed<LuaChon<number>[]>(() =>
  [namHienTai + 1, namHienTai, namHienTai - 1].map((n) => ({ value: n, label: t('soDu.danhSach.namGiaTri', { nam: n }) })))
const namChon = computed({ get: () => nam.value, set: (v) => (nam.value = v ?? namHienTai) })

const tabs = computed<TheTab[]>(() => [
  { key: 'nghi-phep', label: t('donTu.cuaToi.tabDon'), badge: don.tongSo.value || undefined },
  { key: 'tang-ca', label: t('tangCa.cuaToi.tab'), badge: phieu.tongSo.value || undefined },
  { key: 'doi-ca', label: t('lich.doiCa.tab') },
  { key: 'giai-trinh', label: t('chamCong.giaiTrinh.tab') },
  { key: 'lich', label: t('donTu.cuaToi.tabLich') },
  { key: 'so-du', label: t('soDu.cuaToi.tabSoDu') },
])
const tab = computed<Tab>({
  get: () => (['nghi-phep', 'tang-ca', 'doi-ca', 'giai-trinh', 'lich', 'so-du'] as const).find((k) => k === route.query.tab) ?? 'nghi-phep',
  set: (v) => { void router.replace({ query: { tab: v } }) },
})
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex flex-wrap items-center gap-3">
      <p class="max-w-3xl text-sm text-fg-muted">{{ t('soDu.cuaToi.moTa') }}</p>
      <div v-if="coQuyen('DON.TAO')" class="ml-auto flex gap-2">
        <WinButton :icon="Clock" @click="router.push({ name: 'ca-nhan.don.tang-ca.tao' })">{{ t('tangCa.cuaToi.dangKy') }}</WinButton>
        <WinButton variant="accent" :icon="FilePlus" @click="router.push({ name: 'ca-nhan.don.nghi-phep.tao' })">
          {{ t('donTu.cuaToi.guiDon') }}
        </WinButton>
      </div>
    </header>

    <div class="flex items-center gap-2">
      <WinComboBox v-model="namChon" :options="luaChonNam" :aria-label="t('soDu.danhSach.nam')" class="w-40" />
    </div>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-else-if="loading && !soDu" class="h-40 w-full" />
    <WinEmptyState v-else-if="!soDu" :icon="Wallet" :title="t('soDu.dashboard.chuaTrienKhai')" compact />
    <TheSoDu v-else :so-du="soDu" :hom-nay="homNay" />

    <WinTabs v-model="tab" :tabs="tabs" :aria-label="t('donTu.cuaToi.tabDon')">
      <template #panel-nghi-phep>
        <div class="flex flex-col gap-3 pt-3">
          <BangDonNghi
            :rows="don.danhSach.value" :loading="don.loading.value && don.danhSach.value.length === 0" :hien-nhan-vien="false"
            :caption="t('donTu.cuaToi.tabDon')" :empty-title="t('donTu.cuaToi.rong')" :empty-description="t('donTu.cuaToi.rongMoTa')"
            @row-click="donChon = $event.id"
          />
          <WinInfoBar v-if="don.error.value" severity="error" :message="chuanHoaLoi(don.error.value).message" />
          <WinCursorPager
            :trang="don.trang.value" :kich-thuoc="KICH_THUOC_TRANG_DON" :so-dong="don.danhSach.value.length"
            :tong-so="don.tongSo.value" :co-trang-sau="don.coTrangSau.value" :loading="don.loading.value"
            :don-vi="t('donTu.danhSach.donVi')" @trang-sau="don.trangSau" @trang-truoc="don.trangTruoc"
          />
        </div>
      </template>
      <template #panel-tang-ca>
        <div class="flex flex-col gap-3 pt-3">
          <BangPhieuOT
            :rows="phieu.danhSach.value" :loading="phieu.loading.value && phieu.danhSach.value.length === 0" :hien-nhan-vien="false"
            :caption="t('tangCa.cuaToi.tab')" :empty-title="t('tangCa.cuaToi.rong')" :empty-description="t('tangCa.cuaToi.rongMoTa')"
            @row-click="phieuChon = $event.id"
          />
          <WinInfoBar v-if="phieu.error.value" severity="error" :message="chuanHoaLoi(phieu.error.value).message" />
          <WinCursorPager
            :trang="phieu.trang.value" :kich-thuoc="KICH_THUOC_TRANG_OT" :so-dong="phieu.danhSach.value.length"
            :tong-so="phieu.tongSo.value" :co-trang-sau="phieu.coTrangSau.value" :loading="phieu.loading.value"
            :don-vi="t('tangCa.danhSach.donVi')" @trang-sau="phieu.trangSau" @trang-truoc="phieu.trangTruoc"
          />
        </div>
      </template>
      <template #panel-lich>
        <div class="pt-3"><LichNghiPhep chi-cua-toi /></div>
      </template>
      <template #panel-doi-ca>
        <div class="pt-3"><DanhSachDoiCaCuaToi /></div>
      </template>
      <template #panel-giai-trinh>
        <div class="pt-3"><DanhSachGiaiTrinhCuaToi /></div>
      </template>
      <template #panel-so-du>
        <div class="flex flex-col gap-4 pt-3">
          <BangNguonNghiBu v-if="soDu" :so-du="soDu" @xem-phieu="phieuChon = $event" />
          <BangButToan v-if="nhanVienId > 0" :nhan-vien-id="nhanVienId" :nam-hien-tai="namHienTai" />
        </div>
      </template>
    </WinTabs>
    <DrawerDon :don-id="donChon" @dong="donChon = null" />
    <DrawerPhieuOT :phieu-id="phieuChon" @dong="phieuChon = null" />
  </div>
</template>
