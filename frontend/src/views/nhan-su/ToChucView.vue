<script setup lang="ts">
import { computed, ref } from 'vue'
import { Award, BadgeCheck, Briefcase, Network, Plus } from 'lucide-vue-next'
import { WinButton, WinTabs } from '@/components/ui'
import TabBoPhan from '@/components/to-chuc/TabBoPhan.vue'
import TabCapBac from '@/components/to-chuc/TabCapBac.vue'
import TabChucDanh from '@/components/to-chuc/TabChucDanh.vue'
import TabChucVu from '@/components/to-chuc/TabChucVu.vue'
import { useQuyen } from '@/composables/useQuyen'
import type { TheTab } from '@/types/ui'

/** Tổ chức: bộ phận, chức danh, cấp bậc, chức vụ (đợt 2A – module-2/05 §3.1). Quyền xem `TO_CHUC.XEM`. */
const TABS: TheTab[] = [
  { key: 'bo-phan', label: 'Bộ phận', icon: Network },
  { key: 'chuc-danh', label: 'Chức danh', icon: Briefcase },
  { key: 'cap-bac', label: 'Cấp bậc', icon: Award },
  { key: 'chuc-vu', label: 'Chức vụ', icon: BadgeCheck },
]
const tab = ref('bo-phan')

const { coQuyen } = useQuyen()
const quanLy = computed(() => coQuyen('TO_CHUC.QUAN_LY'))
const tabBoPhan = ref<InstanceType<typeof TabBoPhan> | null>(null)
</script>

<template>
  <div class="relative">
    <WinButton
      v-if="quanLy && tab === 'bo-phan'"
      variant="accent"
      :icon="Plus"
      class="absolute right-0 top-0 z-10"
      @click="tabBoPhan?.themBoPhan()"
    >
      Bộ phận
    </WinButton>
    <WinTabs v-model="tab" :tabs="TABS" aria-label="Thành phần tổ chức" giu-noi-dung>
      <template #panel-bo-phan><TabBoPhan ref="tabBoPhan" /></template>
      <template #panel-chuc-danh><TabChucDanh /></template>
      <template #panel-cap-bac><TabCapBac /></template>
      <template #panel-chuc-vu><TabChucVu /></template>
    </WinTabs>
  </div>
</template>
