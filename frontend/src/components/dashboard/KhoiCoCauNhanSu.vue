<script setup lang="ts">
import { computed } from 'vue'
import { useQuery } from '@vue/apollo-composable'
import { ChartBar } from 'lucide-vue-next'
import { WinCard } from '@/components/ui'
import { DashboardKpiQuery } from '@/graphql/dashboard'
import { dinhDangSo } from '@/utils/dinhDang'

/** Cơ cấu nhân sự – thanh ngang CSS thuần. Chỉ hiện khi KPI đã triển khai (từ M2). */
const { result } = useQuery(DashboardKpiQuery, null, { errorPolicy: 'all' })
const kpi = computed(() => result.value?.tongQuanDashboard.kpiNhanSu)

const nhom = computed(() => {
  const k = kpi.value
  if (!k?.daTrienKhai) return []
  return [
    { tieuDe: 'Theo bộ phận', ds: k.theoBoPhan },
    { tieuDe: 'Theo nhóm lao động', ds: k.theoNhomLaoDong },
  ].map((n) => ({ ...n, max: Math.max(1, ...n.ds.map((x) => x.soLuong)) }))
})
</script>

<template>
  <WinCard v-if="nhom.length" title="Cơ cấu nhân sự" :icon="ChartBar" class="h-full">
    <div class="flex flex-col gap-5">
      <section v-for="n in nhom" :key="n.tieuDe">
        <h3 class="mb-2 text-xs font-semibold text-fg-muted">{{ n.tieuDe }}</h3>
        <ul class="flex flex-col gap-1.5">
          <li v-for="x in n.ds" :key="x.ten" class="grid grid-cols-[8rem_1fr_3rem] items-center gap-2 text-sm">
            <span class="truncate" :title="x.ten">{{ x.ten }}</span>
            <span class="h-2 rounded-full bg-subtle">
              <span class="block h-full rounded-full bg-accent" :style="{ width: `${(x.soLuong / n.max) * 100}%` }" />
            </span>
            <span class="text-right tabular-nums">{{ dinhDangSo(x.soLuong) }}</span>
          </li>
        </ul>
      </section>
    </div>
  </WinCard>
</template>
