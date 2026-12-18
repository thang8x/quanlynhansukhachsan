<script setup lang="ts">
import { computed } from 'vue'
import { useQuery } from '@vue/apollo-composable'
import { Users } from 'lucide-vue-next'
import { WinSkeleton } from '@/components/ui'
import { DashboardKpiQuery } from '@/graphql/dashboard'
import { useTrangThaiKhoi } from '@/composables/useKhoiDashboard'
import { dinhDangPhanTram, dinhDangSo } from '@/utils/dinhDang'
import KhungKhoi from './KhungKhoi.vue'

/** KPI nhân sự (phạm vi ≥ bộ phận). Dùng chung query với Thẻ cá nhân & Cơ cấu – Apollo gộp request. */
const { result, loading, error, refetch } = useQuery(DashboardKpiQuery, null, { errorPolicy: 'all' })
const kpi = computed(() => result.value?.tongQuanDashboard.kpiNhanSu)
const trangThai = useTrangThaiKhoi(loading, error, kpi)

const the = computed(() => {
  const k = kpi.value
  if (!k) return []
  return [
    { nhan: 'Đang làm việc', giaTri: dinhDangSo(k.tongNhanVienDangLam) },
    { nhan: 'Mới trong tháng', giaTri: dinhDangSo(k.nhanVienMoiTrongThang) },
    { nhan: 'Nghỉ việc trong tháng', giaTri: dinhDangSo(k.nghiViecTrongThang), phu: dinhDangPhanTram(k.tyLeNghiViec) },
    { nhan: 'Đang thử việc', giaTri: dinhDangSo(k.dangThuViec) },
  ]
})
</script>

<template>
  <KhungKhoi
    tieu-de="Nhân sự"
    :icon="Users"
    :trang-thai="trangThai"
    thong-diep-chua-trien-khai="Số liệu sẽ có khi triển khai phân hệ Hồ sơ nhân sự (M2)."
    @thu-lai="refetch()"
  >
    <template #skeleton>
      <div class="grid grid-cols-2 gap-3 xl:grid-cols-4">
        <WinSkeleton v-for="i in 4" :key="i" shape="rect" height="72px" />
      </div>
    </template>
    <div class="grid grid-cols-2 gap-3 xl:grid-cols-4">
      <div v-for="t in the" :key="t.nhan" class="rounded-md border border-stroke bg-subtle p-3">
        <p class="text-xs text-fg-muted">{{ t.nhan }}</p>
        <p class="mt-1 text-2xl font-semibold tabular-nums">
          {{ t.giaTri }}<span v-if="t.phu" class="ml-1 text-sm font-normal text-fg-muted">· {{ t.phu }}</span>
        </p>
      </div>
    </div>
  </KhungKhoi>
</template>
