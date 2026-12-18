<script setup lang="ts">
import { ref } from 'vue'
import { ListTree, MapPin } from 'lucide-vue-next'
import { WinTabs } from '@/components/ui'
import BangDanhMuc from '@/components/danh-muc/BangDanhMuc.vue'
import BangTinhThanh from '@/components/danh-muc/BangTinhThanh.vue'
import type { TheTab } from '@/types/ui'

/** Danh mục dùng chung & tỉnh thành (FR-M2 đợt 2A – module-2/05 §3.5). Quyền `DANH_MUC.QUAN_LY`. */
const TABS: TheTab[] = [
  { key: 'danh-muc', label: 'Danh mục chung', icon: ListTree },
  { key: 'tinh-thanh', label: 'Tỉnh thành', icon: MapPin },
]
const tab = ref('danh-muc')
</script>

<template>
  <WinTabs v-model="tab" :tabs="TABS" aria-label="Nhóm danh mục" giu-noi-dung>
    <template #panel-danh-muc><BangDanhMuc /></template>
    <template #panel-tinh-thanh><BangTinhThanh /></template>
  </WinTabs>
</template>
