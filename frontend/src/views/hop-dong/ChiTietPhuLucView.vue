<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { RouterLink, useRouter } from 'vue-router'
import { ArrowLeft, FileText, ShieldAlert, UserRound } from 'lucide-vue-next'
import { WinButton, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import BadgeTrangThaiHopDong from '@/components/hop-dong/BadgeTrangThaiHopDong.vue'
import LichSuXuLyHopDong from '@/components/hop-dong/LichSuXuLyHopDong.vue'
import TienTrinhHopDong from '@/components/hop-dong/TienTrinhHopDong.vue'
import BanInHopDong from '@/components/hop-dong/in-van-ban/BanInHopDong.vue'
import BangDieuChinhPhuLuc from '@/components/hop-dong/phu-luc/BangDieuChinhPhuLuc.vue'
import ThanhHanhDongPhuLuc from '@/components/hop-dong/phu-luc/ThanhHanhDongPhuLuc.vue'
import { useChiTietPhuLuc, useLichSuInPhuLuc } from '@/composables/usePhuLuc'
import { useQuyen } from '@/composables/useQuyen'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Chi tiết phụ lục (05 §3.11): tiến trình, thanh hành động, bảng điều chỉnh cũ → mới, bản in, lịch sử. */
const props = defineProps<{ id: number }>()
const { t } = useI18n()
const router = useRouter()
const { coQuyen } = useQuyen()
const { phuLuc, loading, error } = useChiTietPhuLuc(() => props.id)
const loi = computed(() => (error.value ? chuanHoaLoi(error.value) : null))
const khongXemDuoc = computed(() => loi.value?.ma === 'KHONG_DU_QUYEN' || loi.value?.ma === 'KHONG_TIM_THAY')
const coBanIn = computed(() => !!phuLuc.value && !phuLuc.value.anLuong && !['NHAP', 'CHO_DUYET'].includes(phuLuc.value.trangThai))
const banIn = useLichSuInPhuLuc(() => props.id, coBanIn)
const hd = computed(() => phuLuc.value?.hopDong ?? null)

function quayLai(): void {
  if (window.history.state?.back) router.back()
  else if (hd.value) void router.push({ name: 'nhan-su.hop-dong.chi-tiet', params: { id: hd.value.id } })
  else void router.push({ name: 'nhan-su.hop-dong' })
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="quayLai">{{ t('phuLuc.lap.quayLai') }}</WinButton>
    </div>

    <WinEmptyState v-if="khongXemDuoc && loi" :icon="ShieldAlert" :title="t('phuLuc.chiTiet.khongTimThay')" :description="loi.message" />
    <WinInfoBar v-else-if="loi && !phuLuc" severity="error" :title="t('phuLuc.chiTiet.loiTai')" :message="loi.message" />
    <WinSkeleton v-else-if="!phuLuc && loading" class="h-40 w-full" />

    <template v-else-if="phuLuc">
      <header class="win-layer flex flex-col gap-4 p-4">
        <div class="flex flex-wrap items-center gap-2">
          <h1 class="font-mono text-2xl font-semibold text-fg">{{ phuLuc.soPhuLuc }}</h1>
          <BadgeTrangThaiHopDong :trang-thai="phuLuc.trangThai" />
          <span class="text-sm text-fg-muted">{{ t('phuLuc.danhSach.hieuLuc', { ngay: dinhDangNgay(phuLuc.ngayHieuLuc) }) }}</span>
        </div>
        <p v-if="hd" class="flex flex-wrap items-center gap-x-2 text-sm text-fg-muted">
          <RouterLink
            :to="{ name: 'nhan-su.hop-dong.chi-tiet', params: { id: hd.id } }"
            class="inline-flex items-center gap-1 text-accent hover:underline"
          >
            <FileText :size="14" aria-hidden="true" /><span class="font-mono">{{ hd.soHopDong }}</span>
          </RouterLink>
          <span aria-hidden="true">·</span>
          <RouterLink
            :to="{ name: 'nhan-su.nhan-vien.chi-tiet', params: { id: hd.nhanVien.id } }"
            class="inline-flex items-center gap-1 text-accent hover:underline"
          >
            <UserRound :size="14" aria-hidden="true" />{{ hd.nhanVien.hoTen }}
          </RouterLink>
          <span class="font-mono">{{ hd.nhanVien.maNhanVien }}</span>
          <span>{{ hd.nhanVien.tenBoPhan }}</span>
        </p>
        <TienTrinhHopDong :trang-thai="phuLuc.trangThai" :lich-su="phuLuc.lichSuXuLy" class="max-w-3xl py-1" />
        <ThanhHanhDongPhuLuc :phu-luc="phuLuc" />
      </header>

      <WinInfoBar
        v-if="phuLuc.trangThai === 'NHAP' && phuLuc.lyDoTraLai" severity="warning"
        :title="t('phuLuc.chiTiet.biTraLai')" :message="phuLuc.lyDoTraLai"
      />
      <WinInfoBar v-if="phuLuc.trangThai === 'DA_HUY'" severity="error" :title="t('phuLuc.chiTiet.daHuy')" :message="phuLuc.lyDoHuy ?? ''" />
      <WinInfoBar v-if="phuLuc.quyetDinhId" severity="info" :message="t('phuLuc.chiTiet.theoQd')">
        <RouterLink
          v-if="coQuyen('QUYET_DINH.XEM')" :to="{ name: 'nhan-su.quyet-dinh.chi-tiet', params: { id: phuLuc.quyetDinhId } }"
          class="text-accent hover:underline"
        >
          {{ t('phuLuc.chiTiet.moQd') }}
        </RouterLink>
      </WinInfoBar>

      <div class="grid items-start gap-4 xl:grid-cols-[minmax(0,1fr)_22rem]">
        <div class="flex flex-col gap-4">
          <WinInfoBar v-if="phuLuc.anLuong" severity="info" :message="t('phuLuc.chiTiet.anLuong')" />
          <BangDieuChinhPhuLuc v-else :phu-luc="phuLuc" />
          <section v-if="phuLuc.noiDung" class="win-layer p-4">
            <h2 class="mb-2 text-sm font-semibold text-fg">{{ t('phuLuc.lap.nhom.noiDung') }}</h2>
            <p class="whitespace-pre-line text-sm text-fg">{{ phuLuc.noiDung }}</p>
          </section>
        </div>
        <div class="flex flex-col gap-4">
          <BanInHopDong
            v-if="coBanIn" :danh-sach="banIn.danhSach.value" :loading="banIn.loading.value" :cho-tai="coQuyen('HOP_DONG.QUAN_LY')"
          />
          <LichSuXuLyHopDong :lich-su="phuLuc.lichSuXuLy" />
        </div>
      </div>
    </template>
  </div>
</template>
