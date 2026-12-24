<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinTabs } from '@/components/ui'
import BangHopDong from '@/components/hop-dong/BangHopDong.vue'
import TomTatHopDongDrawer from '@/components/hop-dong/TomTatHopDongDrawer.vue'
import { useDanhSachHopDong } from '@/composables/useHopDong'
import { useQuyen } from '@/composables/useQuyen'
import type { HopDongFieldsFragment } from '@/graphql/generated/graphql'
import type { TheTab } from '@/types/ui'
import { DS_TAB_HOP_DONG, TAB_TRUOC_KY, type TabHopDong } from '@/utils/hopDong'

/**
 * Danh sách hợp đồng (F3B.1 – 05 §3.1). Tab trạng thái kèm số đếm; bấm dòng ⇒ drawer tóm tắt (D11).
 * Người xem theo bộ phận không thấy HĐ nháp / chờ duyệt (Q6) ⇒ ẩn hai tab đó.
 */
const { t } = useI18n()
const router = useRouter()
const route = useRoute()
const { coQuyen, phamVi } = useQuyen()
const duocTao = computed(() => coQuyen('HOP_DONG.QUAN_LY'))
const xemTruocKy = computed(() => phamVi('HOP_DONG.XEM') === 'TOAN_KHACH_SAN')

const ds = useDanhSachHopDong()
// Link "Xem tất cả" từ khối cảnh báo Dashboard (3E): `?tab=sap-het-han`.
if (typeof route.query.tab === 'string' && (DS_TAB_HOP_DONG as readonly string[]).includes(route.query.tab)) {
  ds.tab.value = route.query.tab as TabHopDong
}
const tabHienTai = computed({ get: () => ds.tab.value as string, set: (v: string) => (ds.tab.value = v as TabHopDong) })
const nhanTab = (tab: TabHopDong) => {
  if (tab === 'tat-ca') return t('hopDong.danhSach.tab.tatCa')
  if (tab === 'sap-het-han') return t('hopDong.danhSach.tab.sapHetHan')
  if (tab === 'da-ket-thuc') return t('hopDong.danhSach.tab.daKetThuc')
  return t(`hopDong.trangThai.${tab}`)
}
const tabs = computed<TheTab[]>(() =>
  DS_TAB_HOP_DONG.filter((tab) => xemTruocKy.value || !TAB_TRUOC_KY.includes(tab))
    .map((tab) => ({ key: tab, label: nhanTab(tab), badge: ds.soTab(tab) })),
)

const moTomTat = ref(false)
const dangChon = ref<number | null>(null)
function chon(hd: HopDongFieldsFragment): void {
  dangChon.value = hd.id
  moTomTat.value = true
}
</script>

<template>
  <div class="flex flex-col gap-2">
    <p class="text-sm text-fg-muted">{{ t('hopDong.danhSach.moTa') }}</p>
    <WinTabs v-model="tabHienTai" :tabs="tabs" :aria-label="t('hopDong.lap.quayLai')">
      <template v-for="tab in tabs" :key="tab.key" #[`panel-${tab.key}`]>
        <BangHopDong :ds="ds" :duoc-tao="duocTao" :la-tab-sap-het-han="tab.key === 'sap-het-han'" @tao-moi="router.push({ name: 'nhan-su.hop-dong.tao' })" @chon="chon" />
      </template>
    </WinTabs>
  </div>
  <TomTatHopDongDrawer v-model:open="moTomTat" :hop-dong-id="dangChon" />
</template>
