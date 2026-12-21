<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ArrowLeft, ShieldAlert } from 'lucide-vue-next'
import { WinBadge, WinButton, WinEmptyState, WinInfoBar, WinSkeleton, WinTabs } from '@/components/ui'
import HanhTrinhUngVien from '@/components/tuyen-dung/HanhTrinhUngVien.vue'
import TabDeNghi from '@/components/tuyen-dung/TabDeNghi.vue'
import TabNhanViec from '@/components/tuyen-dung/TabNhanViec.vue'
import TabPhongVan from '@/components/tuyen-dung/TabPhongVan.vue'
import TabTepHoSo from '@/components/tuyen-dung/TabTepHoSo.vue'
import TabUngTuyen from '@/components/tuyen-dung/TabUngTuyen.vue'
import ThanhHanhDongHoSo from '@/components/tuyen-dung/ThanhHanhDongHoSo.vue'
import TimelineXuLy from '@/components/tuyen-dung/TimelineXuLy.vue'
import { useChiTietHoSo } from '@/composables/useHoSoTuyenDung'
import { useQuyen } from '@/composables/useQuyen'
import type { TheTab } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'
import { tienDoChang } from '@/utils/tuyenDung'

/**
 * Chi tiết hồ sơ ứng viên (F2E.3 – 05 §3.8). Đầu trang là hành trình ứng viên đầy đủ (ngày đến từng chặng + tiến độ con).
 * Người phỏng vấn (không có quyền tuyển dụng) chỉ thấy phần được phép – backend trả `thongTinNhanViec = null`.
 */
const props = defineProps<{ id: number }>()
const { t } = useI18n()
const router = useRouter()

const { hoSo, error } = useChiTietHoSo(() => props.id)
const loi = computed(() => (error.value ? chuanHoaLoi(error.value) : null))
const { coQuyen } = useQuyen()
const coXemTuyenDung = computed(() => coQuyen('TUYEN_DUNG.XEM'))
const laHr = computed(() => hoSo.value?.thongTinNhanViec !== null && hoSo.value !== null)
const duocSua = computed(() => !!hoSo.value?.hanhDongDuocPhep.includes('CAP_NHAT'))

const tab = ref('ung-tuyen')
const tabs = computed<TheTab[]>(() => {
  const h = hoSo.value
  return [
    { key: 'ung-tuyen', label: t('tuyenDung.hoSo.chiTiet.tab.ungTuyen') },
    ...(laHr.value ? [{ key: 'nhan-viec', label: t('tuyenDung.hoSo.chiTiet.tab.nhanViec'), badge: h?.truongConThieuDeTiepNhan.length || undefined }] : []),
    { key: 'phong-van', label: t('tuyenDung.hoSo.chiTiet.tab.phongVan'), badge: h?.phongVan.length || undefined },
    ...(laHr.value ? [{ key: 'de-nghi', label: t('tuyenDung.hoSo.chiTiet.tab.deNghi'), badge: h?.deNghi.length || undefined }] : []),
    { key: 'tep', label: t('tuyenDung.hoSo.chiTiet.tab.tep'), badge: h?.tep.length || undefined },
    { key: 'lich-su', label: t('tuyenDung.hoSo.chiTiet.tab.lichSu') },
  ]
})
const tienDo = computed(() => {
  const h = hoSo.value
  return h ? tienDoChang(h.trangThai, { phongVan: h.phongVan, deNghi: h.deNghi, soTruongThieu: h.truongConThieuDeTiepNhan.length }) : null
})
const macDinh = computed(() => ({ boPhanId: hoSo.value?.phieuNhuCau.boPhanId ?? 0, chucDanhId: hoSo.value?.phieuNhuCau.chucDanhId ?? 0 }))

function quayLai(): void {
  if (window.history.state?.back) router.back()
  else void router.push({ name: 'nhan-su.tuyen-dung', query: { tab: 'ho-so' } })
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div><WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="quayLai">{{ t('tuyenDung.hoSo.chiTiet.quayLai') }}</WinButton></div>

    <WinEmptyState v-if="loi?.ma === 'KHONG_DU_QUYEN'" :icon="ShieldAlert" :title="t('tuyenDung.hoSo.chiTiet.khongTimThay')" :description="loi.message" />
    <WinInfoBar v-else-if="loi && !hoSo" severity="error" :title="t('tuyenDung.hoSo.chiTiet.loiTai')" :message="loi.message" />
    <WinSkeleton v-else-if="!hoSo" class="h-48 w-full" />

    <template v-else>
      <header class="win-layer flex flex-col gap-5 p-5">
        <div class="flex flex-wrap items-start justify-between gap-3">
          <div class="flex min-w-0 flex-col gap-1">
            <p class="font-mono text-sm text-fg-muted">{{ hoSo.maHoSo }}</p>
            <h1 class="text-2xl font-semibold text-fg">{{ hoSo.hoTen }}</h1>
            <p class="text-sm text-fg-muted">
              <RouterLink v-if="coXemTuyenDung" :to="{ name: 'nhan-su.tuyen-dung.phieu', params: { id: hoSo.phieuNhuCau.id } }" class="text-accent hover:underline">
                {{ hoSo.phieuNhuCau.chucDanh.ten }}, {{ hoSo.phieuNhuCau.boPhan.ten }}
              </RouterLink>
              <template v-else>{{ hoSo.phieuNhuCau.chucDanh.ten }}, {{ hoSo.phieuNhuCau.boPhan.ten }}</template>
            </p>
          </div>
          <WinBadge :variant="hoSo.trangThai === 'KHONG_TUYEN' ? 'danger' : hoSo.trangThai === 'DA_TIEP_NHAN' ? 'success' : 'accent'" dot>
            {{ t(`tuyenDung.enum.trangThaiHoSo.${hoSo.trangThai}`) }}
          </WinBadge>
        </div>
        <HanhTrinhUngVien bien-the="day-du" :trang-thai="hoSo.trangThai" :lich-su="hoSo.lichSu" :tien-do="tienDo" />
        <ThanhHanhDongHoSo v-if="laHr" :ho-so="hoSo" />
      </header>

      <WinInfoBar v-if="hoSo.daAnDanh" severity="info" :message="t('thongBao.W5007')" />
      <WinInfoBar v-else-if="hoSo.trangThai === 'DA_TIEP_NHAN'" severity="info" :message="t('thongBao.W5005')" />
      <WinInfoBar v-if="hoSo.trangThai === 'KHONG_TUYEN' && hoSo.lyDoKhongTuyen" severity="warning" :title="hoSo.lyDoKhongTuyen.ten" :message="hoSo.ghiChuKetQua ?? ''" />

      <WinTabs v-model="tab" :tabs="tabs" :aria-label="hoSo.hoTen">
        <template #panel-ung-tuyen><TabUngTuyen :ho-so="hoSo" /></template>
        <template #panel-nhan-viec><TabNhanViec :ho-so="hoSo" /></template>
        <template #panel-phong-van>
          <TabPhongVan :ho-so-id="hoSo.id" :phong-van="hoSo.phongVan" :duoc-dat-lich="hoSo.hanhDongDuocPhep.includes('DAT_LICH_PHONG_VAN')" :duoc-quan-ly="laHr" />
        </template>
        <template #panel-de-nghi>
          <TabDeNghi :ho-so-id="hoSo.id" :de-nghi="hoSo.deNghi" :duoc-lap="hoSo.hanhDongDuocPhep.includes('TAO_DE_NGHI')" :mac-dinh="macDinh" />
        </template>
        <template #panel-tep><TabTepHoSo :ho-so-id="hoSo.id" :tep="hoSo.tep" :duoc-sua="duocSua" /></template>
        <template #panel-lich-su><div class="win-layer p-5"><TimelineXuLy :lich-su="hoSo.lichSu" /></div></template>
      </WinTabs>
    </template>
  </div>
</template>
