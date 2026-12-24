<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { useQuery } from '@vue/apollo-composable'
import { FilePlus2, PartyPopper, TriangleAlert } from 'lucide-vue-next'
import { WinBadge, WinButton, WinEmptyState } from '@/components/ui'
import TomTatHopDongDrawer from '@/components/hop-dong/TomTatHopDongDrawer.vue'
import { DashboardCanhBaoQuery } from '@/graphql/dashboard'
import type { DashboardCanhBaoQuery as KetQua, MucDoCanhBao } from '@/graphql/generated/graphql'
import { useTrangThaiKhoi } from '@/composables/useKhoiDashboard'
import { useQuyen } from '@/composables/useQuyen'
import type { StatusVariant } from '@/types/ui'
import { dinhDangNgay, sangLocalDate } from '@/utils/dinhDang'
import { nhanHanCanhBao } from '@/utils/hopDong'
import KhungKhoi from './KhungKhoi.vue'

type Muc = NonNullable<KetQua['tongQuanDashboard']['canhBaoHopDong']>['danhSach'][number]

/**
 * Khối "Cảnh báo hết hạn" (3E – PRD §4.4 v0.11, 05 §3.10): HĐ sắp hết hạn / thử việc sắp kết thúc / quá hạn và
 * chứng chỉ. Mục có `hopDongId` ⇒ bấm mở tóm tắt HĐ; "Lập HĐ" (HOP_DONG.QUAN_LY) mở form lập HĐ kế tiếp.
 */
const SO_DONG_TOI_DA = 5
const BIEN_THE: Readonly<Record<MucDoCanhBao, StatusVariant>> = { SAP_HET_HAN: 'warning', DA_HET_HAN: 'danger' }

const { t } = useI18n()
const router = useRouter()
const { coQuyen } = useQuyen()
const duocLap = computed(() => coQuyen('HOP_DONG.QUAN_LY'))
const xemDanhSach = computed(() => coQuyen('HOP_DONG.XEM', 'BO_PHAN'))

const { result, loading, error, refetch } = useQuery(DashboardCanhBaoQuery, null, { errorPolicy: 'all' })
const canhBao = computed(() => result.value?.tongQuanDashboard.canhBaoHopDong)
const trangThai = useTrangThaiKhoi(loading, error, canhBao)
const danhSach = computed(() => canhBao.value?.danhSach.slice(0, SO_DONG_TOI_DA) ?? [])
const tieuDe = computed(() =>
  canhBao.value?.daTrienKhai && canhBao.value.danhSach.length
    ? t('dashboard.canhBao.tieuDeSo', { n: canhBao.value.danhSach.length })
    : t('dashboard.canhBao.tieuDe'),
)
const homNay = sangLocalDate(new Date())
const nhanHan = (m: Muc) => {
  const h = nhanHanCanhBao(m.ngayHetHan, homNay)
  return t(`dashboard.canhBao.${h.khoa}`, { n: h.n })
}

const moTomTat = ref(false)
const dangChon = ref<number | null>(null)
function chon(m: Muc): void {
  if (!m.hopDongId || !xemDanhSach.value) return
  dangChon.value = m.hopDongId
  moTomTat.value = true
}
function lapHopDong(m: Muc): void {
  if (!m.hopDongId) return
  void router.push({ name: 'nhan-su.hop-dong.tao', query: { nhanVienId: m.nhanVienId, hopDongTruocId: m.hopDongId } })
}
</script>

<template>
  <KhungKhoi
    :tieu-de="tieuDe"
    :icon="TriangleAlert"
    :trang-thai="trangThai"
    :thong-diep-chua-trien-khai="t('dashboard.canhBao.chuaTrienKhai')"
    @thu-lai="refetch()"
  >
    <template v-if="xemDanhSach" #actions>
      <RouterLink
        :to="{ name: 'nhan-su.hop-dong', query: { tab: 'sap-het-han' } }"
        class="text-sm text-accent hover:underline focus-visible:outline-2 focus-visible:outline-accent"
      >
        {{ t('dashboard.canhBao.xemTatCa') }}
      </RouterLink>
    </template>
    <WinEmptyState
      v-if="!danhSach.length"
      compact
      :icon="PartyPopper"
      :title="t('dashboard.canhBao.rong', { n: canhBao?.soNgayCanhBao ?? 30 })"
    />
    <ul v-else class="flex flex-col divide-y divide-stroke">
      <li v-for="m in danhSach" :key="`${m.loai}-${m.nhanVienId}-${m.hopDongId ?? m.noiDung}`" class="flex items-center gap-3 py-2 text-sm">
        <WinBadge :variant="BIEN_THE[m.mucDo]" size="sm">{{ t(`dashboard.canhBao.mucDo.${m.mucDo}`) }}</WinBadge>
        <component
          :is="m.hopDongId && xemDanhSach ? 'button' : 'div'"
          :type="m.hopDongId && xemDanhSach ? 'button' : undefined"
          class="min-w-0 flex-1 rounded text-left"
          :class="m.hopDongId && xemDanhSach ? 'hover:bg-subtle focus-visible:outline-2 focus-visible:outline-accent' : ''"
          @click="chon(m)"
        >
          <p class="truncate font-semibold">{{ m.hoTen }}<span v-if="m.boPhan" class="font-normal text-fg-muted"> · {{ m.boPhan }}</span></p>
          <p class="truncate text-xs text-fg-muted">{{ t(`dashboard.canhBao.loai.${m.loai}`) }} · {{ m.noiDung }}</p>
        </component>
        <span class="flex shrink-0 flex-col items-end text-xs tabular-nums">
          <span class="text-fg-muted">{{ dinhDangNgay(m.ngayHetHan) }}</span>
          <span :class="m.mucDo === 'DA_HET_HAN' ? 'text-danger-fg' : 'text-warning-fg'">{{ nhanHan(m) }}</span>
        </span>
        <WinButton
          v-if="duocLap && m.hopDongId" size="sm" :icon="FilePlus2"
          :aria-label="t('dashboard.canhBao.lapHopDongCho', { ten: m.hoTen })"
          @click="lapHopDong(m)"
        >
          {{ t('dashboard.canhBao.lapHopDong') }}
        </WinButton>
      </li>
    </ul>
  </KhungKhoi>
  <TomTatHopDongDrawer v-model:open="moTomTat" :hop-dong-id="dangChon" />
</template>
