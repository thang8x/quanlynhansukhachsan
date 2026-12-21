<script setup lang="ts">
import { computed } from 'vue'
import { useQuery } from '@vue/apollo-composable'
import { Inbox, PartyPopper } from 'lucide-vue-next'
import { WinBadge, WinEmptyState } from '@/components/ui'
import { DashboardHangChoQuery } from '@/graphql/dashboard'
import type { LoaiYeuCauDuyet } from '@/graphql/generated/graphql'
import { useTrangThaiKhoi } from '@/composables/useKhoiDashboard'
import { dinhDangNgay, dinhDangNgayGio } from '@/utils/dinhDang'
import KhungKhoi from './KhungKhoi.vue'

const TEN_LOAI: Readonly<Record<LoaiYeuCauDuyet, string>> = {
  NGHI_PHEP: 'Nghỉ phép',
  TANG_CA: 'Tăng ca',
  DOI_CA: 'Đổi ca',
  GIAI_TRINH_CHAM_CONG: 'Giải trình công',
  BANG_CONG: 'Bảng công',
  BANG_LUONG: 'Bảng lương',
  QUYET_DINH_CHO_KY: 'Quyết định chờ ký',
  PHIEU_NHU_CAU_CHO_THAM_DINH: 'Phiếu nhu cầu chờ thẩm định',
  PHIEU_NHU_CAU_CHO_DUYET: 'Phiếu nhu cầu chờ duyệt',
  DE_NGHI_TUYEN_DUNG_CHO_DUYET: 'Đề nghị tuyển dụng chờ duyệt',
}

/**
 * "Cần tôi duyệt" (có quyền duyệt) hoặc "Đơn của tôi" (chỉ có quyền tạo đơn).
 * Backend trả null khi người xem không có cả hai ⇒ khối ẩn (VD: Admin, Kế toán).
 */
const { result, loading, error, refetch } = useQuery(DashboardHangChoQuery, null, { errorPolicy: 'all' })
const hangCho = computed(() => result.value?.tongQuanDashboard.hangChoDuyet)
const trangThai = useTrangThaiKhoi(loading, error, hangCho)
/** Đã tải xong và backend trả null ⇒ không render. */
const an = computed(() => trangThai.value === 'san-sang' && !hangCho.value)

const laDonCuaToi = computed(() => hangCho.value?.cheDo === 'DON_CUA_TOI')
const tieuDe = computed(() => {
  const goc = laDonCuaToi.value ? 'Đơn của tôi' : 'Hàng chờ duyệt'
  return hangCho.value?.daTrienKhai && hangCho.value.tongSo ? `${goc} (${hangCho.value.tongSo})` : goc
})
</script>

<template>
  <KhungKhoi
    v-if="!an"
    :tieu-de="tieuDe"
    :icon="Inbox"
    :trang-thai="trangThai"
    thong-diep-chua-trien-khai="Dữ liệu sẽ có khi triển khai phân hệ Đơn từ & chấm công (M4)."
    @thu-lai="refetch()"
  >
    <WinEmptyState
      v-if="!hangCho?.danhSach.length"
      compact
      :icon="PartyPopper"
      :title="laDonCuaToi ? 'Bạn chưa có đơn nào đang chờ duyệt' : 'Không có yêu cầu nào chờ bạn duyệt'"
    />
    <div v-else class="flex flex-col gap-3">
      <div class="flex flex-wrap gap-1.5">
        <WinBadge v-for="t in hangCho.theoLoai" :key="t.loai" variant="accent" size="sm">
          {{ TEN_LOAI[t.loai] }} {{ t.soLuong }}
        </WinBadge>
      </div>
      <ul class="flex flex-col divide-y divide-stroke">
        <li v-for="m in hangCho.danhSach" :key="`${m.loai}-${m.id}`" class="flex items-center gap-3 py-2 text-sm">
          <div class="min-w-0 flex-1">
            <p class="truncate font-semibold">{{ m.tieuDe }}</p>
            <p class="truncate text-xs text-fg-muted">
              {{ TEN_LOAI[m.loai] }} · {{ m.nguoiGui }} · {{ dinhDangNgayGio(m.ngayGui) }}
            </p>
          </div>
          <span v-if="m.hanDuyet" class="shrink-0 text-xs text-fg-muted">Hạn {{ dinhDangNgay(m.hanDuyet) }}</span>
          <WinBadge size="sm">{{ m.trangThai }}</WinBadge>
        </li>
      </ul>
    </div>
  </KhungKhoi>
</template>
