<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useQuery } from '@vue/apollo-composable'
import { IdCard } from 'lucide-vue-next'
import { DashboardKpiQuery } from '@/graphql/dashboard'
import { useTrangThaiKhoi } from '@/composables/useKhoiDashboard'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import KhungKhoi from './KhungKhoi.vue'

/**
 * Thẻ cá nhân thay cho KPI khi phạm vi là cá nhân. Đợt 4B: số dư phép / nghỉ bù lấy từ sổ số dư thật,
 * thêm dòng giờ nghỉ bù sắp hết hạn; bấm số dư mở "Đơn của tôi" tab Số dư.
 */
const { t } = useI18n()
const { result, loading, error, refetch } = useQuery(DashboardKpiQuery, null, { errorPolicy: 'all' })
const the = computed(() => result.value?.tongQuanDashboard.theCaNhan)
const trangThai = useTrangThaiKhoi(loading, error, the)
const soDuCuaToi = { name: 'ca-nhan.don', query: { tab: 'so-du' } }
const so = (v: number | null | undefined, khoa: 'ngay' | 'gio') => (v == null ? '—' : `${dinhDangSo(v)} ${t(`chung.donVi.${khoa}`)}`)

const dong = computed(() => {
  const x = the.value
  if (!x) return []
  return [
    { nhan: t('soDu.dashboard.boPhan'), giaTri: x.boPhan ?? '—' },
    { nhan: t('soDu.dashboard.chucDanh'), giaTri: x.chucDanh ?? '—' },
    { nhan: t('soDu.dashboard.ngayVaoLam'), giaTri: dinhDangNgay(x.ngayVaoLam) },
  ]
})
</script>

<template>
  <KhungKhoi
    :tieu-de="t('soDu.dashboard.tieuDe')" :icon="IdCard" :trang-thai="trangThai"
    :thong-diep-chua-trien-khai="t('soDu.dashboard.chuaTrienKhai')" @thu-lai="refetch()"
  >
    <dl v-if="the" class="grid grid-cols-2 gap-x-6 gap-y-3 text-sm md:grid-cols-5">
      <div v-for="d in dong" :key="d.nhan">
        <dt class="text-xs text-fg-muted">{{ d.nhan }}</dt>
        <dd class="font-semibold">{{ d.giaTri }}</dd>
      </div>
      <div>
        <dt class="text-xs text-fg-muted">{{ t('soDu.dashboard.phepCon') }}</dt>
        <dd><RouterLink :to="soDuCuaToi" class="font-semibold tabular-nums text-accent hover:underline">{{ so(the.soNgayPhepConLai, 'ngay') }}</RouterLink></dd>
      </div>
      <div>
        <dt class="text-xs text-fg-muted">{{ t('soDu.dashboard.nghiBuCon') }}</dt>
        <dd><RouterLink :to="soDuCuaToi" class="font-semibold tabular-nums text-accent hover:underline">{{ so(the.soGioNghiBuConLai, 'gio') }}</RouterLink></dd>
        <dd v-if="(the.soGioNghiBuSapHetHan ?? 0) > 0" class="text-xs font-semibold tabular-nums text-warning-fg">
          {{ t('soDu.dashboard.sapHetHan', { n: dinhDangSo(the.soGioNghiBuSapHetHan) }) }}
        </dd>
      </div>
    </dl>
  </KhungKhoi>
</template>
