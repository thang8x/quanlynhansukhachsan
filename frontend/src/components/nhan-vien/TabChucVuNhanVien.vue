<script setup lang="ts">
import { ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ShieldAlert, Stamp } from 'lucide-vue-next'
import { WinBadge, WinButton, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import FormQuyetDinh from '@/components/quyet-dinh/FormQuyetDinh.vue'
import { useNhiemKyChucVu } from '@/composables/useQuyetDinh'
import { dinhDangNgay } from '@/utils/dinhDang'
import type { GiaTriKhoiTaoQuyetDinh } from '@/utils/formQuyetDinh'
import { chuanHoaLoi } from '@/utils/loi'

type NhanVienTomTat = NonNullable<GiaTriKhoiTaoQuyetDinh['nhanVien']>

/** Tab "Chức vụ" hồ sơ NV (F2D.2): nhiệm kỳ đang giữ / đã kết thúc, liên kết QĐ bổ nhiệm – miễn nhiệm. */
const props = defineProps<{ nhanVien: NhanVienTomTat; duocLapQd: boolean }>()
const { t } = useI18n()
const router = useRouter()
const { danhSach, loading, error } = useNhiemKyChucVu(() => props.nhanVien.id)

const moForm = ref(false)
const khoiTao = ref<GiaTriKhoiTaoQuyetDinh | null>(null)
function lap(loai: 'BO_NHIEM' | 'MIEN_NHIEM'): void {
  khoiTao.value = { loai, nhanVienId: props.nhanVien.id, nhanVien: props.nhanVien }
  moForm.value = true
}
function daLuu(id: number): void {
  void router.push({ name: 'nhan-su.quyet-dinh.chi-tiet', params: { id } })
}
</script>

<template>
  <div class="win-layer flex flex-col gap-3 p-4">
    <div v-if="props.duocLapQd" class="flex justify-end">
      <WinButton size="sm" :icon="Stamp" @click="lap('BO_NHIEM')">{{ t('quyetDinh.nhiemKy.lapBoNhiem') }}</WinButton>
    </div>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <div v-else-if="loading && danhSach.length === 0" class="flex flex-col gap-3">
      <WinSkeleton v-for="i in 2" :key="i" class="h-14 w-full" />
    </div>
    <WinEmptyState v-else-if="danhSach.length === 0" :icon="ShieldAlert" :title="t('quyetDinh.nhiemKy.rong')" compact />
    <ul v-else class="divide-y divide-stroke">
      <li v-for="nk in danhSach" :key="nk.id" class="flex flex-wrap items-start justify-between gap-2 py-3">
        <div class="min-w-0">
          <p class="flex flex-wrap items-center gap-2 text-sm font-semibold text-fg">
            {{ nk.tenChucVu }}
            <span class="font-normal text-fg-muted">· {{ nk.tenBoPhan }}</span>
            <WinBadge v-if="nk.laKiemNhiem" variant="info" size="sm">{{ t('quyetDinh.nhiemKy.kiemNhiem') }}</WinBadge>
          </p>
          <p class="mt-0.5 text-xs text-fg-muted">
            {{ nk.denNgay
              ? t('quyetDinh.nhiemKy.khoang', { tu: dinhDangNgay(nk.tuNgay), den: dinhDangNgay(nk.denNgay) })
              : t('quyetDinh.nhiemKy.tuNgay', { ngay: dinhDangNgay(nk.tuNgay) }) }}
          </p>
          <p class="mt-0.5 flex flex-wrap gap-x-3 text-xs">
            <RouterLink
              v-if="nk.quyetDinhBoNhiemId"
              :to="{ name: 'nhan-su.quyet-dinh.chi-tiet', params: { id: nk.quyetDinhBoNhiemId } }"
              class="text-accent hover:underline"
            >
              {{ t('quyetDinh.nhiemKy.boNhiem', { so: nk.soQuyetDinhBoNhiem ?? '' }) }}
            </RouterLink>
            <RouterLink
              v-if="nk.quyetDinhMienNhiemId"
              :to="{ name: 'nhan-su.quyet-dinh.chi-tiet', params: { id: nk.quyetDinhMienNhiemId } }"
              class="text-accent hover:underline"
            >
              {{ t('quyetDinh.nhiemKy.mienNhiem', { so: nk.soQuyetDinhMienNhiem ?? '' }) }}
            </RouterLink>
          </p>
        </div>
        <div class="flex items-center gap-2">
          <WinButton v-if="nk.dangMo && props.duocLapQd" size="sm" variant="subtle" @click="lap('MIEN_NHIEM')">
            {{ t('quyetDinh.loai.MIEN_NHIEM') }}
          </WinButton>
          <WinBadge :variant="nk.dangMo ? 'success' : 'neutral'" dot>
            {{ t(nk.dangMo ? 'quyetDinh.nhiemKy.dangGiu' : 'quyetDinh.nhiemKy.daKetThuc') }}
          </WinBadge>
        </div>
      </li>
    </ul>
  </div>
  <FormQuyetDinh v-model:open="moForm" :quyet-dinh="null" :khoi-tao="khoiTao" @da-luu="daLuu" />
</template>
