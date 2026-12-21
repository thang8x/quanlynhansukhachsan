<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ArrowLeft, ShieldAlert, UserRound } from 'lucide-vue-next'
import { WinBadge, WinButton, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import GoiYGanVaiTro from '@/components/quyet-dinh/GoiYGanVaiTro.vue'
import ThanhHanhDongQuyetDinh from '@/components/quyet-dinh/ThanhHanhDongQuyetDinh.vue'
import TheThongTinQuyetDinh from '@/components/quyet-dinh/TheThongTinQuyetDinh.vue'
import { MAU_TRANG_THAI_QD, useChiTietQuyetDinh } from '@/composables/useQuyetDinh'
import { dinhDangNgay, sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Chi tiết quyết định (F2D.1/F2D.3 – module-2/05 §3.6). Phạm vi xem do backend kiểm (KHONG_DU_QUYEN). */
const props = defineProps<{ id: number }>()
const { t } = useI18n()
const router = useRouter()

const { quyetDinh, loading, error, refetch } = useChiTietQuyetDinh(() => props.id)
const loi = computed(() => (error.value ? chuanHoaLoi(error.value) : null))

const tieuDe = computed(() => {
  const qd = quyetDinh.value
  return qd?.soQuyetDinh ? t('quyetDinh.chiTiet.tieuDe', { so: qd.soQuyetDinh }) : t('quyetDinh.chiTiet.nhap')
})
/** Đã ký nhưng chưa đến ngày hiệu lực ⇒ job tự áp dụng vào ngày đó (W4001). */
const choHieuLuc = computed(() => {
  const qd = quyetDinh.value
  return qd?.trangThai === 'DA_KY' && qd.ngayHieuLuc > sangLocalDate(new Date())
})

function quayLai(): void {
  if (window.history.state?.back) router.back()
  else void router.push({ name: 'nhan-su.quyet-dinh' })
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="quayLai">{{ t('quyetDinh.chiTiet.quayLai') }}</WinButton>
    </div>

    <WinEmptyState v-if="loi?.ma === 'KHONG_DU_QUYEN'" :icon="ShieldAlert" :title="t('quyetDinh.chiTiet.khongTimThay')" :description="loi.message" />
    <WinInfoBar v-else-if="loi && !quyetDinh" severity="error" :title="t('quyetDinh.chiTiet.loiTai')" :message="loi.message" />

    <template v-else-if="!quyetDinh">
      <WinSkeleton v-if="loading" class="h-28 w-full" />
      <WinEmptyState v-else :title="t('quyetDinh.chiTiet.khongTimThay')" :description="t('thongBao.E4001')" />
    </template>

    <template v-else>
      <header class="win-layer flex flex-col gap-3 p-4">
        <div class="flex flex-wrap items-center gap-2">
          <h1 class="text-2xl font-semibold text-fg">{{ tieuDe }}</h1>
          <WinBadge variant="accent">{{ t(`quyetDinh.loai.${quyetDinh.loai}`) }}</WinBadge>
          <WinBadge :variant="MAU_TRANG_THAI_QD[quyetDinh.trangThai]" dot>{{ t(`quyetDinh.trangThai.${quyetDinh.trangThai}`) }}</WinBadge>
        </div>
        <p class="text-sm text-fg-muted">
          <RouterLink
            :to="{ name: 'nhan-su.nhan-vien.chi-tiet', params: { id: quyetDinh.nhanVien.id } }"
            class="inline-flex items-center gap-1 text-accent hover:underline"
          >
            <UserRound :size="14" aria-hidden="true" />{{ quyetDinh.nhanVien.hoTen }}
          </RouterLink>
          · <span class="font-mono">{{ quyetDinh.nhanVien.maNhanVien }}</span> · {{ quyetDinh.nhanVien.tenBoPhan }}
        </p>
        <ThanhHanhDongQuyetDinh :quyet-dinh="quyetDinh" />
      </header>

      <WinInfoBar v-if="choHieuLuc" severity="warning" :message="t('thongBao.W4001', { ngay: dinhDangNgay(quyetDinh.ngayHieuLuc) })" />
      <WinInfoBar
        v-if="quyetDinh.trangThai === 'DA_KY' && quyetDinh.loiApDung"
        severity="warning"
        :message="t('thongBao.W4002', { loi: quyetDinh.loiApDung })"
      />
      <WinInfoBar v-if="quyetDinh.trangThai === 'DA_HUY'" severity="error" :title="t('quyetDinh.chiTiet.daHuy')" :message="quyetDinh.lyDoHuy ?? ''" />
      <GoiYGanVaiTro v-if="quyetDinh.goiYGanVaiTro" :goi-y="quyetDinh.goiYGanVaiTro" @da-gan="refetch()" />

      <TheThongTinQuyetDinh :quyet-dinh="quyetDinh" />
    </template>
  </div>
</template>
