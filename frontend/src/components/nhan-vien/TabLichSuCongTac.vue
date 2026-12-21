<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { History } from 'lucide-vue-next'
import { WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import { NHAN_LOAI_THAY_DOI, useLichSuCongTac } from '@/composables/useNhanVien'
import { NHAN_NHOM_LAO_DONG } from '@/composables/useToChuc'
import type { NhomLaoDong } from '@/graphql/generated/graphql'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Dòng thời gian lịch sử công tác (FR-NV-10) – chỉ đọc; dữ liệu sinh khi áp dụng quyết định (đợt 2D). */
const props = defineProps<{ nhanVienId: number }>()
const { danhSach, loading, error } = useLichSuCongTac(() => props.nhanVienId)
const { t } = useI18n()

const nhom = (v: NhomLaoDong | null | undefined) => (v ? NHAN_NHOM_LAO_DONG[v] : null)
function thayDoi(cu: string | null | undefined, moi: string | null | undefined): string | null {
  if (!cu && !moi) return null
  if (cu === moi) return moi ?? null
  return `${cu ?? '—'} → ${moi ?? '—'}`
}
</script>

<template>
  <div class="win-layer p-4">
    <WinInfoBar v-if="error" severity="error" title="Không tải được lịch sử" :message="chuanHoaLoi(error).message" />
    <div v-else-if="loading && danhSach.length === 0" class="flex flex-col gap-3">
      <WinSkeleton v-for="i in 3" :key="i" class="h-14 w-full" />
    </div>
    <WinEmptyState
      v-else-if="danhSach.length === 0"
      :icon="History"
      title="Chưa có lịch sử công tác"
      description="Lịch sử được ghi khi áp dụng quyết định tiếp nhận, điều chuyển, bổ nhiệm hoặc nghỉ việc."
      compact
    />
    <ol v-else class="relative ml-2 border-l border-stroke">
      <li v-for="ls in danhSach" :key="ls.id" class="relative pb-5 pl-5 last:pb-0">
        <span class="absolute -left-[5px] top-1.5 size-2.5 rounded-full bg-accent" aria-hidden="true" />
        <p class="text-sm font-semibold text-fg">
          {{ NHAN_LOAI_THAY_DOI[ls.loaiThayDoi] }}
          <span class="font-normal text-fg-muted">· {{ dinhDangNgay(ls.ngayHieuLuc) }}</span>
          <template v-if="ls.quyetDinhId">
            ·
            <RouterLink
              :to="{ name: 'nhan-su.quyet-dinh.chi-tiet', params: { id: ls.quyetDinhId } }"
              class="font-normal text-accent hover:underline"
            >
              {{ t('quyetDinh.lichSu.theoQuyetDinh', { so: ls.soQuyetDinh ?? ls.quyetDinhId }) }}
            </RouterLink>
          </template>
          <span v-else-if="ls.soQuyetDinh" class="font-normal text-fg-muted"> · {{ t('quyetDinh.lichSu.theoQuyetDinh', { so: ls.soQuyetDinh }) }}</span>
        </p>
        <ul class="mt-1 space-y-0.5 text-sm text-fg-muted">
          <li v-if="thayDoi(ls.boPhanCu, ls.boPhanMoi)">Bộ phận: {{ thayDoi(ls.boPhanCu, ls.boPhanMoi) }}</li>
          <li v-if="thayDoi(ls.chucDanhCu, ls.chucDanhMoi)">Chức danh: {{ thayDoi(ls.chucDanhCu, ls.chucDanhMoi) }}</li>
          <li v-if="thayDoi(ls.capBacCu, ls.capBacMoi)">Cấp bậc: {{ thayDoi(ls.capBacCu, ls.capBacMoi) }}</li>
          <li v-if="thayDoi(nhom(ls.nhomLaoDongCu), nhom(ls.nhomLaoDongMoi))">
            Nhóm lao động: {{ thayDoi(nhom(ls.nhomLaoDongCu), nhom(ls.nhomLaoDongMoi)) }}
          </li>
          <li v-if="ls.ghiChu" class="italic">{{ ls.ghiChu }}</li>
        </ul>
      </li>
    </ol>
  </div>
</template>
