<script setup lang="ts">
import { computed } from 'vue'
import { useQuery } from '@vue/apollo-composable'
import { Building2, User, Users } from 'lucide-vue-next'
import { WinBadge } from '@/components/ui'
import KhoiCanhBaoHopDong from '@/components/dashboard/KhoiCanhBaoHopDong.vue'
import KhoiCanhBaoKyPhep from '@/components/dashboard/KhoiCanhBaoKyPhep.vue'
import KhoiCoCauNhanSu from '@/components/dashboard/KhoiCoCauNhanSu.vue'
import KhoiHangChoDuyet from '@/components/dashboard/KhoiHangChoDuyet.vue'
import KhoiKpiNhanSu from '@/components/dashboard/KhoiKpiNhanSu.vue'
import KhoiLoiTat from '@/components/dashboard/KhoiLoiTat.vue'
import KhoiTheCaNhan from '@/components/dashboard/KhoiTheCaNhan.vue'
import { DashboardPhamViQuery } from '@/graphql/dashboard'
import type { PhamViDuLieu } from '@/graphql/generated/graphql'
import { loiChao } from '@/composables/useKhoiDashboard'
import { useQuyen } from '@/composables/useQuyen'
import { useXacThucStore } from '@/stores/useXacThucStore'
import { dinhDangNgay } from '@/utils/dinhDang'
import { TEN_PHAM_VI } from '@/utils/quyen'

/**
 * Tổng quan (PRD §2.3): lời chào + chip phạm vi; mỗi khối tự truy vấn (lỗi khối nào chỉ khối đó báo lỗi).
 * Phạm vi lấy từ quyền DASHBOARD.XEM trong token ⇒ biết trước khối KPI hay Thẻ cá nhân, không nháy giao diện.
 */
const xacThuc = useXacThucStore()
const { phamVi } = useQuyen()
const { result } = useQuery(DashboardPhamViQuery, null, { errorPolicy: 'all' })

const phamViXem = computed<PhamViDuLieu>(
  () => result.value?.tongQuanDashboard.phamVi ?? phamVi('DASHBOARD.XEM') ?? 'CA_NHAN',
)
const laCaNhan = computed(() => phamViXem.value === 'CA_NHAN')

const homNay = new Date()
const thu = new Intl.DateTimeFormat('vi-VN', { weekday: 'long' }).format(homNay)
const tieuDePhu = `${loiChao(homNay.getHours())}, ${xacThuc.nguoiDung?.hoTen ?? ''}`

const chip = computed(() => {
  const ten = TEN_PHAM_VI[phamViXem.value]
  if (phamViXem.value === 'BO_PHAN') return { icon: Users, nhan: `${ten}: ${xacThuc.nguoiDung?.tenBoPhan ?? 'của bạn'}` }
  return { icon: phamViXem.value === 'TOAN_KHACH_SAN' ? Building2 : User, nhan: ten }
})
</script>

<template>
  <header class="flex flex-col gap-1">
    <h1 class="text-2xl font-semibold">Tổng quan</h1>
    <p class="text-base">{{ tieuDePhu }}</p>
    <p class="flex flex-wrap items-center gap-2 text-sm text-fg-muted">
      <span class="first-letter:uppercase">{{ thu }}, {{ dinhDangNgay(homNay) }}</span>
      <WinBadge variant="accent" :icon="chip.icon">{{ chip.nhan }}</WinBadge>
    </p>
  </header>

  <div class="grid grid-cols-1 gap-4 lg:grid-cols-2">
    <KhoiTheCaNhan v-if="laCaNhan" class="lg:col-span-2" />
    <KhoiKpiNhanSu v-else class="lg:col-span-2" />
    <KhoiCanhBaoKyPhep v-if="!laCaNhan" />
    <KhoiCanhBaoHopDong />
    <!-- Trưởng bộ phận trên mobile: việc cần làm lên đầu -->
    <KhoiHangChoDuyet :class="{ 'order-first lg:order-none': phamViXem === 'BO_PHAN' }" />
    <KhoiCoCauNhanSu />
    <KhoiLoiTat />
  </div>
</template>
