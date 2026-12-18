<script setup lang="ts">
import { computed } from 'vue'
import { Zap } from 'lucide-vue-next'
import { WinCard } from '@/components/ui'
import { TAT_CA_MUC } from '@/config/menu'
import { useQuyen } from '@/composables/useQuyen'

/** Lối tắt lấy từ registry menu (`loiTat`), chỉ mục đã sẵn sàng và đủ quyền. Rỗng ⇒ không render. */
const { thoaMan } = useQuyen()
const loiTat = computed(() => TAT_CA_MUC.filter((m) => m.loiTat && m.trangThai === 'san-sang' && thoaMan(m.dieuKien)))
</script>

<template>
  <WinCard v-if="loiTat.length" title="Lối tắt" :icon="Zap" class="h-full">
    <div class="grid grid-cols-2 gap-2 sm:grid-cols-3">
      <RouterLink
        v-for="m in loiTat"
        :key="m.ma"
        :to="{ name: m.routeName }"
        class="flex flex-col items-start gap-2 rounded-md border border-stroke bg-subtle p-3 text-sm transition-colors duration-150 hover:bg-subtle-hover"
      >
        <component :is="m.icon" :size="20" :stroke-width="1.75" class="text-accent" aria-hidden="true" />
        {{ m.ten }}
      </RouterLink>
    </div>
  </WinCard>
</template>
