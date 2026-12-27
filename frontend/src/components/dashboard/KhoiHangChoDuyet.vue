<script setup lang="ts">
import { computed } from 'vue'
import { useQuery } from '@vue/apollo-composable'
import { RouterLink, type RouteLocationRaw } from 'vue-router'
import { Inbox, PartyPopper } from 'lucide-vue-next'
import { WinBadge, WinEmptyState } from '@/components/ui'
import { DashboardHangChoQuery } from '@/graphql/dashboard'
import type { LoaiYeuCauDuyet } from '@/graphql/generated/graphql'
import { useTrangThaiKhoi } from '@/composables/useKhoiDashboard'
import { kyTuNgay } from '@/utils/bangCong'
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
  HOP_DONG: 'Hợp đồng chờ duyệt',
  PHU_LUC_HOP_DONG: 'Phụ lục chờ duyệt',
}

/**
 * "Cần tôi duyệt" (có quyền duyệt) hoặc "Đơn của tôi" (chỉ có quyền tạo đơn).
 * Backend trả null khi người xem không có cả hai ⇒ khối ẩn (VD: Admin, Kế toán).
 */
const { result, loading, error, refetch } = useQuery(DashboardHangChoQuery, null, { errorPolicy: 'all' })
const hangCho = computed(() => result.value?.tongQuanDashboard.hangChoDuyet)
const theoLoai = computed(() => hangCho.value?.theoLoai ?? [])
const trangThai = useTrangThaiKhoi(loading, error, hangCho)
/** Đã tải xong và backend trả null ⇒ không render. */
const an = computed(() => trangThai.value === 'san-sang' && !hangCho.value)
const danhSach = computed(() => hangCho.value?.danhSach.map((muc) => ({
  muc,
  lienKet: muc.loai === 'BANG_CONG' ? lienKetBangCong(muc.ngayGui) : taoLienKet(muc.id, muc.loai),
})) ?? [])

const laDonCuaToi = computed(() => hangCho.value?.cheDo === 'DON_CUA_TOI')
const tieuDe = computed(() => {
  const goc = laDonCuaToi.value ? 'Đơn của tôi' : 'Hàng chờ duyệt'
  return hangCho.value?.daTrienKhai && hangCho.value.tongSo ? `${goc} (${hangCho.value.tongSo})` : goc
})

/** Mục bảng công: `id` = kỳ lương, `ngayGui` = ngày cuối kỳ ⇒ mở bảng công đúng kỳ. */
function lienKetBangCong(ngayGui: string): RouteLocationRaw | null {
  const ky = kyTuNgay(ngayGui)
  return ky ? { name: 'cham-cong.bang-cong', query: { nam: String(ky.nam), thang: String(ky.thang) } } : null
}

function taoLienKet(id: number, loai: LoaiYeuCauDuyet): RouteLocationRaw | null {
  switch (loai) {
    case 'QUYET_DINH_CHO_KY':
      return { name: 'nhan-su.quyet-dinh.chi-tiet', params: { id } }
    case 'PHIEU_NHU_CAU_CHO_THAM_DINH':
    case 'PHIEU_NHU_CAU_CHO_DUYET':
      return { name: 'nhan-su.tuyen-dung.phieu', params: { id } }
    case 'HOP_DONG':
      return { name: 'nhan-su.hop-dong.chi-tiet', params: { id } }
    case 'PHU_LUC_HOP_DONG':
      return { name: 'nhan-su.hop-dong.phu-luc.chi-tiet', params: { id } }
    case 'DE_NGHI_TUYEN_DUNG_CHO_DUYET':
      return { name: 'nhan-su.tuyen-dung.ho-so', params: { id } }
    case 'NGHI_PHEP':
      return { name: 'don-tu.nghi-phep.chi-tiet', params: { id } }
    case 'TANG_CA':
      return { name: 'don-tu.tang-ca.chi-tiet', params: { id } }
    case 'DOI_CA':
      return { name: 'don-tu.duyet', query: { loai: 'doi-ca' } }
    default:
      return null
  }
}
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
      v-if="!danhSach.length"
      compact
      :icon="PartyPopper"
      :title="laDonCuaToi ? 'Bạn chưa có đơn nào đang chờ duyệt' : 'Không có yêu cầu nào chờ bạn duyệt'"
    />
    <div v-else class="flex flex-col gap-3">
      <div class="flex flex-wrap gap-1.5">
        <WinBadge v-for="t in theoLoai" :key="t.loai" variant="accent" size="sm">
          {{ TEN_LOAI[t.loai] }} {{ t.soLuong }}
        </WinBadge>
      </div>
      <ul class="flex flex-col divide-y divide-stroke">
        <li v-for="m in danhSach" :key="`${m.muc.loai}-${m.muc.id}`" class="flex items-center gap-3 py-2 text-sm">
          <div class="min-w-0 flex-1">
            <RouterLink
              v-if="m.lienKet"
              :to="m.lienKet"
              class="truncate rounded-sm font-semibold text-accent hover:underline focus-visible:outline focus-visible:outline-2 focus-visible:outline-accent"
            >
              {{ m.muc.tieuDe }}
            </RouterLink>
            <p v-else class="truncate font-semibold">{{ m.muc.tieuDe }}</p>
            <p class="truncate text-xs text-fg-muted">
              {{ TEN_LOAI[m.muc.loai] }} · {{ m.muc.nguoiGui }} · {{ dinhDangNgayGio(m.muc.ngayGui) }}
            </p>
          </div>
          <span v-if="m.muc.hanDuyet" class="shrink-0 text-xs text-fg-muted">Hạn {{ dinhDangNgay(m.muc.hanDuyet) }}</span>
          <WinBadge size="sm">{{ m.muc.trangThai }}</WinBadge>
        </li>
      </ul>
    </div>
  </KhungKhoi>
</template>
