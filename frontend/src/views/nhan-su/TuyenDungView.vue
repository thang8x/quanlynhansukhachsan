<script setup lang="ts">
import { computed, defineAsyncComponent, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinTabs } from '@/components/ui'
import BangPhieuNhuCau from '@/components/tuyen-dung/BangPhieuNhuCau.vue'
import ChonNhomPhieu from '@/components/tuyen-dung/ChonNhomPhieu.vue'
import DeNghiChoDuyet from '@/components/tuyen-dung/DeNghiChoDuyet.vue'
import FormPhieuNhuCau from '@/components/tuyen-dung/FormPhieuNhuCau.vue'
import LichPhongVanCuaToi from '@/components/tuyen-dung/LichPhongVanCuaToi.vue'
import TabHoSoUngVien from '@/components/tuyen-dung/TabHoSoUngVien.vue'
import { useQuyen } from '@/composables/useQuyen'
import { useDanhSachPhieuNhuCau } from '@/composables/useTuyenDung'
import { useXacThucStore } from '@/stores/useXacThucStore'
import type { TheTab } from '@/types/ui'

/** Tuyển dụng (F2E.1 – 05 §3.8): Phiếu nhu cầu · Hồ sơ ứng viên · Lịch phỏng vấn của tôi · Báo cáo. Tab giữ trên URL (`?tab=`). */
// Báo cáo kéo theo ECharts (~600 KB) ⇒ chỉ tải khi mở tab Báo cáo.
const BaoCaoTuyenDung = defineAsyncComponent(() => import('@/components/tuyen-dung/BaoCaoTuyenDung.vue'))
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const { coQuyen } = useQuyen()
const xacThuc = useXacThucStore()

const coLichPhongVan = computed(() => !!xacThuc.nguoiDung?.nhanVienId)
const tabs = computed<TheTab[]>(() => [
  { key: 'phieu', label: t('tuyenDung.tab.phieu') },
  { key: 'ho-so', label: t('tuyenDung.tab.hoSo') },
  ...(coLichPhongVan.value ? [{ key: 'phong-van', label: t('tuyenDung.tab.phongVan') }] : []),
  { key: 'bao-cao', label: t('tuyenDung.tab.baoCao') },
])
const tab = ref(typeof route.query.tab === 'string' && tabs.value.some((x) => x.key === route.query.tab) ? route.query.tab : 'phieu')
watch(tab, (v) => void router.replace({ query: { ...route.query, tab: v } }))

const ds = useDanhSachPhieuNhuCau()
/** Người có việc chờ (HR thẩm định / GM duyệt / TBP bị trả lại) mở thẳng nhóm "cần tôi xử lý". */
const daChonNhom = ref(false)
watch(() => ds.soLuong.value.canToiXuLy, (so) => {
  if (!daChonNhom.value && so > 0) ds.nhom.value = 'canToiXuLy'
  daChonNhom.value = true
})
const duocTaoPhieu = computed(() => coQuyen('TUYEN_DUNG.DE_XUAT'))
const laGm = computed(() => coQuyen('TUYEN_DUNG.DUYET'))
const moForm = ref(false)
</script>

<template>
  <div class="flex flex-col gap-2">
    <p class="text-sm text-fg-muted">{{ t('tuyenDung.moTa') }}</p>
    <WinTabs v-model="tab" :tabs="tabs" :aria-label="t('tuyenDung.tieuDe')">
      <template #panel-phieu>
        <div class="flex flex-col gap-3">
          <ChonNhomPhieu v-model="ds.nhom.value" :so-luong="ds.soLuong.value" />
          <DeNghiChoDuyet v-if="laGm && ds.nhom.value === 'canToiXuLy'" />
          <BangPhieuNhuCau :ds="ds" :duoc-tao="duocTaoPhieu" @tao-moi="moForm = true" />
        </div>
      </template>
      <template #panel-ho-so><TabHoSoUngVien /></template>
      <template #panel-phong-van><LichPhongVanCuaToi /></template>
      <template #panel-bao-cao><BaoCaoTuyenDung /></template>
    </WinTabs>
  </div>
  <FormPhieuNhuCau v-model:open="moForm" :phieu="null" @da-luu="(id) => router.push({ name: 'nhan-su.tuyen-dung.phieu', params: { id } })" />
</template>
