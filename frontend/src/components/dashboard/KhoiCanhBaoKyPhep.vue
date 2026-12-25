<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useQuery } from '@vue/apollo-composable'
import { CalendarClock } from 'lucide-vue-next'
import { WinButton, WinInfoBar } from '@/components/ui'
import { DashboardCanhBaoKyPhepQuery } from '@/graphql/dashboard'
import { dinhDangNgay } from '@/utils/dinhDang'

/**
 * Cảnh báo W7010 cho HR (đợt 4B – module-4/04 §8): kỳ phép năm quá hạn tồn mà chưa chốt tồn. Backend trả null
 * khi thiếu `PHEP.QUAN_LY`, mảng rỗng khi không có gì ⇒ không hiện khối. Lỗi tải ⇒ im lặng (khối phụ).
 */
const { t } = useI18n()
const { result } = useQuery(DashboardCanhBaoKyPhepQuery, null, { errorPolicy: 'all', fetchPolicy: 'cache-and-network' })
const ds = computed(() => result.value?.tongQuanDashboard.canhBaoKyPhep ?? [])
</script>

<template>
  <section v-if="ds.length" class="lg:col-span-2" :aria-label="t('soDu.dashboard.kyPhepTieuDe')">
    <WinInfoBar severity="warning" :title="t('soDu.dashboard.kyPhepTieuDe')">
      <ul class="mt-1 flex flex-col gap-0.5 text-sm">
        <li v-for="c in ds" :key="c.nam" class="flex items-center gap-2">
          <CalendarClock class="size-4 shrink-0" :stroke-width="1.75" aria-hidden="true" />
          {{ t(`thongBao.${c.ma}`, { nam: c.nam, ngay: dinhDangNgay(c.hanTon) }) }}
        </li>
      </ul>
      <WinButton size="sm" class="mt-2" @click="$router.push({ name: 'don-tu.cau-hinh', query: { tab: 'ky-phep' } })">
        {{ t('soDu.dashboard.moKyPhep') }}
      </WinButton>
    </WinInfoBar>
  </section>
</template>
