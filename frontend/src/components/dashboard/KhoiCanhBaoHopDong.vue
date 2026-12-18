<script setup lang="ts">
import { computed } from 'vue'
import { useQuery } from '@vue/apollo-composable'
import { PartyPopper, TriangleAlert } from 'lucide-vue-next'
import { WinBadge, WinEmptyState } from '@/components/ui'
import { DashboardCanhBaoQuery } from '@/graphql/dashboard'
import type { LoaiCanhBao, MucDoCanhBao } from '@/graphql/generated/graphql'
import { useTrangThaiKhoi } from '@/composables/useKhoiDashboard'
import type { StatusVariant } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import KhungKhoi from './KhungKhoi.vue'

const SO_DONG_TOI_DA = 5
const TEN_LOAI: Readonly<Record<LoaiCanhBao, string>> = {
  HOP_DONG_SAP_HET_HAN: 'Hợp đồng',
  HOP_DONG_QUA_HAN: 'Hợp đồng',
  THU_VIEC_SAP_KET_THUC: 'Thử việc',
  CHUNG_CHI_SAP_HET_HAN: 'Chứng chỉ',
}
const MUC_DO: Readonly<Record<MucDoCanhBao, { nhan: string; bienThe: StatusVariant }>> = {
  SAP_HET_HAN: { nhan: 'Sắp hết hạn', bienThe: 'warning' },
  DA_HET_HAN: { nhan: 'Đã hết hạn', bienThe: 'danger' },
}

const { result, loading, error, refetch } = useQuery(DashboardCanhBaoQuery, null, { errorPolicy: 'all' })
const canhBao = computed(() => result.value?.tongQuanDashboard.canhBaoHopDong)
const trangThai = useTrangThaiKhoi(loading, error, canhBao)
const danhSach = computed(() => canhBao.value?.danhSach.slice(0, SO_DONG_TOI_DA) ?? [])
const tieuDe = computed(() =>
  canhBao.value?.daTrienKhai && canhBao.value.danhSach.length
    ? `Cảnh báo hết hạn (${canhBao.value.danhSach.length})`
    : 'Cảnh báo hết hạn',
)
</script>

<template>
  <KhungKhoi
    :tieu-de="tieuDe"
    :icon="TriangleAlert"
    :trang-thai="trangThai"
    thong-diep-chua-trien-khai="Dữ liệu sẽ có khi triển khai phân hệ Hợp đồng lao động (M3)."
    @thu-lai="refetch()"
  >
    <WinEmptyState
      v-if="!danhSach.length"
      compact
      :icon="PartyPopper"
      :title="`Không có hợp đồng, chứng chỉ nào hết hạn trong ${canhBao?.soNgayCanhBao ?? 30} ngày tới`"
    />
    <ul v-else class="flex flex-col divide-y divide-stroke">
      <li v-for="m in danhSach" :key="`${m.loai}-${m.nhanVienId}-${m.ngayHetHan}`" class="flex items-center gap-3 py-2 text-sm">
        <WinBadge :variant="MUC_DO[m.mucDo].bienThe" size="sm">{{ MUC_DO[m.mucDo].nhan }}</WinBadge>
        <div class="min-w-0 flex-1">
          <p class="truncate font-semibold">{{ m.hoTen }}<span v-if="m.boPhan" class="font-normal text-fg-muted"> · {{ m.boPhan }}</span></p>
          <p class="truncate text-xs text-fg-muted">{{ TEN_LOAI[m.loai] }} · {{ m.noiDung }}</p>
        </div>
        <span class="shrink-0 text-xs tabular-nums text-fg-muted">{{ dinhDangNgay(m.ngayHetHan) }}</span>
      </li>
    </ul>
  </KhungKhoi>
</template>
