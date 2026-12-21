<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ArrowLeft, ShieldAlert } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCard, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import BangHoSo from '@/components/tuyen-dung/BangHoSo.vue'
import FormHoSo from '@/components/tuyen-dung/FormHoSo.vue'
import GheTuyenDung from '@/components/tuyen-dung/GheTuyenDung.vue'
import ThanhHanhDongPhieu from '@/components/tuyen-dung/ThanhHanhDongPhieu.vue'
import TheThamDinhPhieu from '@/components/tuyen-dung/TheThamDinhPhieu.vue'
import TimelineXuLy from '@/components/tuyen-dung/TimelineXuLy.vue'
import { useDanhSachHoSo } from '@/composables/useHoSoTuyenDung'
import { useChiTietPhieuNhuCau } from '@/composables/useTuyenDung'
import { dinhDangNgay, dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'
import { MAU_TRANG_THAI_PHIEU } from '@/utils/tuyenDung'

/** Chi tiết phiếu nhu cầu (F2E.1 – 05 §3.8). Phạm vi xem do backend kiểm (KHONG_DU_QUYEN). */
const props = defineProps<{ id: number }>()
const { t } = useI18n()
const router = useRouter()

const { phieu, error } = useChiTietPhieuNhuCau(() => props.id)
const loi = computed(() => (error.value ? chuanHoaLoi(error.value) : null))
const { danhSach: hoSo, loading: dangTaiHoSo } = useDanhSachHoSo(() => props.id, '', () => !!phieu.value)
const moThemHoSo = ref(false)

/** Phiếu nháp vừa bị trả lại ⇒ nhắc ý kiến người trả lại (W5004). */
const lanTraLai = computed(() => {
  const p = phieu.value
  if (!p || p.trangThai !== 'NHAP') return null
  const cuoi = [...p.lichSu].reverse().find((l) => l.hanhDong !== 'CAP_NHAT')
  return cuoi?.hanhDong === 'TRA_LAI' ? cuoi : null
})
const yeuCau = computed(() => {
  const p = phieu.value
  if (!p) return []
  const luong = p.luongDuKienTu != null || p.luongDuKienDen != null
    ? `${p.luongDuKienTu != null ? dinhDangTien(p.luongDuKienTu) : '…'} – ${p.luongDuKienDen != null ? dinhDangTien(p.luongDuKienDen) : '…'}`
    : null
  return [
    ['trinhDoToiThieuId', p.trinhDoToiThieu?.ten], ['yeuCauKinhNghiem', p.yeuCauKinhNghiem], ['yeuCauNgoaiNgu', p.yeuCauNgoaiNgu],
    ['yeuCauChungChi', p.yeuCauChungChi], ['luongDuKien', luong], ['capBacId', p.capBac ? t('chung.capBac', { bac: p.capBac.bac, ten: p.capBac.ten }) : null],
    ['nhanVienThayTheId', p.nhanVienThayThe ? `${p.nhanVienThayThe.hoTen} (${p.nhanVienThayThe.maNhanVien})` : null],
    ['thoiVu', p.thoiVuTuNgay ? `${dinhDangNgay(p.thoiVuTuNgay)} – ${dinhDangNgay(p.thoiVuDenNgay)}` : null],
  ].filter((x): x is [string, string] => !!x[1])
})

function quayLai(): void {
  if (window.history.state?.back) router.back()
  else void router.push({ name: 'nhan-su.tuyen-dung' })
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div><WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="quayLai">{{ t('tuyenDung.phieu.chiTiet.quayLai') }}</WinButton></div>

    <WinEmptyState v-if="loi?.ma === 'KHONG_DU_QUYEN'" :icon="ShieldAlert" :title="t('tuyenDung.phieu.chiTiet.khongTimThay')" :description="loi.message" />
    <WinInfoBar v-else-if="loi && !phieu" severity="error" :title="t('tuyenDung.phieu.chiTiet.loiTai')" :message="loi.message" />
    <WinSkeleton v-else-if="!phieu" class="h-40 w-full" />

    <template v-else>
      <header class="win-layer flex flex-col gap-4 p-5">
        <div class="flex flex-wrap items-start justify-between gap-4">
          <div class="flex min-w-0 flex-col gap-1">
            <p class="font-mono text-sm text-fg-muted">{{ phieu.soPhieu }}</p>
            <h1 class="text-2xl font-semibold text-fg">{{ phieu.chucDanh.ten }}</h1>
            <p class="text-sm text-fg-muted">
              {{ phieu.boPhan.ten }}, {{ t(`tuyenDung.enum.lyDo.${phieu.lyDo}`) }} – {{ t('tuyenDung.phieu.truong.ngayCanCo') }}
              <span class="tabular-nums text-fg">{{ dinhDangNgay(phieu.ngayCanCo) }}</span>
            </p>
          </div>
          <div class="flex flex-col items-end gap-2">
            <WinBadge :variant="MAU_TRANG_THAI_PHIEU[phieu.trangThai]" dot>{{ t(`tuyenDung.enum.trangThaiPhieu.${phieu.trangThai}`) }}</WinBadge>
            <GheTuyenDung :so-luong="phieu.soLuong" :so-da-tiep-nhan="phieu.soDaTiepNhan" :so-nhan-vien="phieu.tienDo.soNhanViec" />
          </div>
        </div>
        <ThanhHanhDongPhieu :phieu="phieu" :so-ho-so-dang-mo="phieu.tienDo.soHoSoDangMo" @them-ho-so="moThemHoSo = true" />
      </header>

      <WinInfoBar v-if="lanTraLai" severity="warning" :message="t('thongBao.W5004', { yKien: lanTraLai.yKien ?? '' })" />

      <div class="grid gap-4 lg:grid-cols-[1.6fr_1fr]">
        <WinCard :title="t('tuyenDung.phieu.chiTiet.yeuCau')">
          <p class="max-w-prose whitespace-pre-line text-sm leading-6 text-fg">{{ phieu.moTaCongViec }}</p>
          <dl v-if="yeuCau.length" class="mt-4 grid gap-x-6 gap-y-3 border-t border-stroke pt-4 sm:grid-cols-2">
            <div v-for="[k, v] in yeuCau" :key="k">
              <dt class="text-xs text-fg-muted">{{ t(`tuyenDung.phieu.truong.${k}`) }}</dt>
              <dd class="text-sm text-fg">{{ v }}</dd>
            </div>
          </dl>
          <p class="mt-4 text-xs text-fg-subtle">
            {{ t('tuyenDung.phieu.truong.nguoiDeXuat') }}: {{ phieu.nguoiDeXuat }}, {{ dinhDangNgay(phieu.ngayLap) }}
          </p>
        </WinCard>
        <TheThamDinhPhieu :phieu="phieu" />
      </div>

      <section class="flex flex-col gap-2">
        <h2 class="text-base font-semibold text-fg">{{ t('tuyenDung.phieu.chiTiet.hoSo') }}</h2>
        <BangHoSo :ds="hoSo" :loading="dangTaiHoSo" />
      </section>

      <WinCard :title="t('tuyenDung.phieu.chiTiet.lichSu')"><TimelineXuLy :lich-su="phieu.lichSu" /></WinCard>
    </template>
  </div>
  <FormHoSo v-model:open="moThemHoSo" :ho-so="null" :phieu-mac-dinh="props.id" />
</template>
