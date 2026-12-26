<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinComboBox, WinTabs } from '@/components/ui'
import HopDuyetDonNghi from '@/components/don-tu/don/HopDuyetDonNghi.vue'
import HopDuyetPhieuOT from '@/components/don-tu/tang-ca/HopDuyetPhieuOT.vue'
import HopDuyetDoiCa from '@/components/ca-lich/doi-ca/HopDuyetDoiCa.vue'
import HopDuyetGiaiTrinh from '@/components/cham-cong/HopDuyetGiaiTrinh.vue'
import { useDonChoDuyet } from '@/composables/useDonNghi'
import { usePhieuOTChoDuyet } from '@/composables/usePhieuOT'
import { useDoiCaChoDuyet } from '@/composables/useLichLamViec'
import { useGiaiTrinhChoDuyet } from '@/composables/useChamCong'
import { useCayBoPhan } from '@/composables/useToChuc'
import type { LuaChon, TheTab } from '@/types/ui'

/**
 * Hộp duyệt (F4C.2 / F4D.2 – module-4/05 §3.3; M5 5B thêm tab *Đổi ca*, 5C tab *Giải trình*): tab theo loại (`?loai=`), số lượng trên tab.
 * Bộ lọc bộ phận dùng chung hai tab. Mỗi tab tự xử lý chọn nhiều, duyệt nhiều và drawer.
 */
type Loai = 'nghi-phep' | 'tang-ca' | 'doi-ca' | 'giai-trinh'
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const don = useDonChoDuyet()
const phieu = usePhieuOTChoDuyet(don.boPhanId)
const doiCa = useDoiCaChoDuyet(don.boPhanId)
const giaiTrinh = useGiaiTrinhChoDuyet(don.boPhanId)
const { danhSach: dsBoPhan } = useCayBoPhan()
const luaChonBoPhan = computed<LuaChon<number>[]>(() => dsBoPhan.value.map((b) => ({ value: b.id, label: b.ten, moTa: b.ma })))

const tabs = computed<TheTab[]>(() => [
  { key: 'nghi-phep', label: t('donTu.duyet.tab.nghiPhep'), badge: don.tongSo.value || undefined },
  { key: 'tang-ca', label: t('donTu.duyet.tab.tangCa'), badge: phieu.tongSo.value || undefined },
  { key: 'doi-ca', label: t('donTu.duyet.tab.doiCa'), badge: doiCa.tongSo.value || undefined },
  { key: 'giai-trinh', label: t('chamCong.giaiTrinh.tab'), badge: giaiTrinh.tongSo.value || undefined },
])
const loai = computed<Loai>({
  get: () => (['nghi-phep', 'tang-ca', 'doi-ca', 'giai-trinh'] as const).find((k) => k === route.query.loai) ?? 'nghi-phep',
  set: (v) => { void router.replace({ query: { loai: v } }) },
})
</script>

<template>
  <div class="flex flex-col gap-4">
    <header class="flex max-w-3xl flex-col gap-1">
      <h1 class="text-2xl font-semibold text-fg">{{ t('donTu.duyet.tieuDe') }}</h1>
      <p class="text-sm text-fg-muted">{{ t('donTu.duyet.moTa') }}</p>
    </header>

    <WinTabs v-model="loai" :tabs="tabs" :aria-label="t('donTu.duyet.tieuDe')">
      <template #panel-nghi-phep>
        <HopDuyetDonNghi :ds="don" :lua-chon-bo-phan="luaChonBoPhan" />
      </template>
      <template #panel-tang-ca>
        <HopDuyetPhieuOT :ds="phieu">
          <template #loc>
            <WinComboBox
              v-model="don.boPhanId.value" :options="luaChonBoPhan" :placeholder="t('donTu.danhSach.locBoPhan')"
              :aria-label="t('donTu.danhSach.locBoPhan')" clearable class="w-48"
            />
          </template>
        </HopDuyetPhieuOT>
      </template>
      <template #panel-doi-ca>
        <HopDuyetDoiCa :ds="doiCa">
          <template #loc>
            <WinComboBox
              v-model="don.boPhanId.value" :options="luaChonBoPhan" :placeholder="t('donTu.danhSach.locBoPhan')"
              :aria-label="t('donTu.danhSach.locBoPhan')" clearable class="w-48"
            />
          </template>
        </HopDuyetDoiCa>
      </template>
      <template #panel-giai-trinh>
        <HopDuyetGiaiTrinh :ds="giaiTrinh">
          <template #loc>
            <WinComboBox
              v-model="don.boPhanId.value" :options="luaChonBoPhan" :placeholder="t('donTu.danhSach.locBoPhan')"
              :aria-label="t('donTu.danhSach.locBoPhan')" clearable class="w-48"
            />
          </template>
        </HopDuyetGiaiTrinh>
      </template>
    </WinTabs>
  </div>
</template>
