<script setup lang="ts">
import { computed } from 'vue'
import { useQuery } from '@vue/apollo-composable'
import { IdCard } from 'lucide-vue-next'
import { DashboardKpiQuery } from '@/graphql/dashboard'
import { useTrangThaiKhoi } from '@/composables/useKhoiDashboard'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import KhungKhoi from './KhungKhoi.vue'

/** Thẻ cá nhân thay cho KPI khi phạm vi là cá nhân. */
const { result, loading, error, refetch } = useQuery(DashboardKpiQuery, null, { errorPolicy: 'all' })
const the = computed(() => result.value?.tongQuanDashboard.theCaNhan)
const trangThai = useTrangThaiKhoi(loading, error, the)

const dong = computed(() => {
  const t = the.value
  if (!t) return []
  return [
    { nhan: 'Bộ phận', giaTri: t.boPhan ?? '—' },
    { nhan: 'Chức danh', giaTri: t.chucDanh ?? '—' },
    { nhan: 'Ngày vào làm', giaTri: dinhDangNgay(t.ngayVaoLam) },
    { nhan: 'Phép còn lại', giaTri: t.soNgayPhepConLai == null ? '—' : `${dinhDangSo(t.soNgayPhepConLai)} ngày` },
    { nhan: 'Nghỉ bù còn lại', giaTri: t.soGioNghiBuConLai == null ? '—' : `${dinhDangSo(t.soGioNghiBuConLai)} giờ` },
  ]
})
</script>

<template>
  <KhungKhoi
    tieu-de="Thông tin của tôi"
    :icon="IdCard"
    :trang-thai="trangThai"
    thong-diep-chua-trien-khai="Thông tin sẽ có khi tài khoản được liên kết hồ sơ nhân viên (M2) và có dữ liệu phép (M4)."
    @thu-lai="refetch()"
  >
    <dl class="grid grid-cols-2 gap-x-6 gap-y-3 text-sm md:grid-cols-5">
      <div v-for="d in dong" :key="d.nhan">
        <dt class="text-xs text-fg-muted">{{ d.nhan }}</dt>
        <dd class="font-semibold">{{ d.giaTri }}</dd>
      </div>
    </dl>
  </KhungKhoi>
</template>
