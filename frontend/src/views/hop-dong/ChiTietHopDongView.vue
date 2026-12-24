<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { RouterLink, useRouter } from 'vue-router'
import { ArrowLeft, ShieldAlert, UserRound } from 'lucide-vue-next'
import { WinButton, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import BadgeTrangThaiHopDong from '@/components/hop-dong/BadgeTrangThaiHopDong.vue'
import LichSuXuLyHopDong from '@/components/hop-dong/LichSuXuLyHopDong.vue'
import ThanhHanhDongHopDong from '@/components/hop-dong/ThanhHanhDongHopDong.vue'
import TheThongTinHopDong from '@/components/hop-dong/TheThongTinHopDong.vue'
import TienTrinhHopDong from '@/components/hop-dong/TienTrinhHopDong.vue'
import BanInHopDong from '@/components/hop-dong/in-van-ban/BanInHopDong.vue'
import DanhSachPhuLuc from '@/components/hop-dong/phu-luc/DanhSachPhuLuc.vue'
import DongThoiGianLuong from '@/components/hop-dong/phu-luc/DongThoiGianLuong.vue'
import { useChiTietHopDong } from '@/composables/useHopDong'
import { useLichSuInHopDong } from '@/composables/useInVanBan'
import { usePhuLucCuaHopDong } from '@/composables/usePhuLuc'
import { useQuyen } from '@/composables/useQuyen'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Chi tiết hợp đồng (F3B.3 – 05 §3.2): tiến trình, thanh hành động theo quy trình duyệt, nội dung, lịch sử. */
const props = defineProps<{ id: number }>()
const { t } = useI18n()
const router = useRouter()
const { hopDong, loading, error } = useChiTietHopDong(() => props.id)
const loi = computed(() => (error.value ? chuanHoaLoi(error.value) : null))
const khongXemDuoc = computed(() => loi.value?.ma === 'KHONG_DU_QUYEN' || loi.value?.ma === 'KHONG_TIM_THAY')
// Bản in (3C): backend trả rỗng khi không có quyền xem lương (Q-IN-04) – chỉ hiện khi xem được lương.
const { coQuyen } = useQuyen()
const coBanIn = computed(() => !!hopDong.value && !hopDong.value.anLuong && hopDong.value.trangThai !== 'NHAP' && hopDong.value.trangThai !== 'CHO_DUYET')
const banIn = useLichSuInHopDong(() => props.id, coBanIn)
// Phụ lục + dòng thời gian lương (3D): HĐ thử việc không có phụ lục (E6040); lập khi HĐ đã ký / hiệu lực.
const coPhuLuc = computed(() => !!hopDong.value && hopDong.value.loai !== 'THU_VIEC' && !['NHAP', 'CHO_DUYET', 'DA_HUY'].includes(hopDong.value.trangThai))
const phuLuc = usePhuLucCuaHopDong(() => props.id, coPhuLuc)
const duocLapPhuLuc = computed(() => coQuyen('HOP_DONG.QUAN_LY') && ['HIEU_LUC', 'DA_KY'].includes(hopDong.value?.trangThai ?? ''))
const coDongThoiGian = computed(() => !!hopDong.value && !hopDong.value.anLuong && ['HIEU_LUC', 'HET_HAN', 'CHAM_DUT'].includes(hopDong.value.trangThai))

function quayLai(): void {
  if (window.history.state?.back) router.back()
  else void router.push({ name: 'nhan-su.hop-dong' })
}
</script>

<template>
  <div class="flex flex-col gap-4">
    <div>
      <WinButton variant="subtle" size="sm" :icon="ArrowLeft" @click="quayLai">{{ t('hopDong.lap.quayLai') }}</WinButton>
    </div>

    <WinEmptyState v-if="khongXemDuoc && loi" :icon="ShieldAlert" :title="t('hopDong.chiTiet.khongTimThay')" :description="loi.message" />
    <WinInfoBar v-else-if="loi && !hopDong" severity="error" :title="t('hopDong.chiTiet.loiTai')" :message="loi.message" />
    <WinSkeleton v-else-if="!hopDong && loading" class="h-40 w-full" />

    <template v-else-if="hopDong">
      <header class="win-layer flex flex-col gap-4 p-4">
        <div class="flex flex-wrap items-center gap-2">
          <h1 class="font-mono text-2xl font-semibold text-fg">{{ hopDong.soHopDong }}</h1>
          <BadgeTrangThaiHopDong :trang-thai="hopDong.trangThai" />
          <span class="text-sm text-fg-muted">{{ t(`hopDong.loai.${hopDong.loai}`) }}</span>
        </div>
        <p class="text-sm text-fg-muted">
          <RouterLink
            :to="{ name: 'nhan-su.nhan-vien.chi-tiet', params: { id: hopDong.nhanVien.id } }"
            class="inline-flex items-center gap-1 text-accent hover:underline"
          >
            <UserRound :size="14" aria-hidden="true" />{{ hopDong.nhanVien.hoTen }}
          </RouterLink>
          · <span class="font-mono">{{ hopDong.nhanVien.maNhanVien }}</span> · {{ hopDong.nhanVien.tenBoPhan }}
        </p>
        <TienTrinhHopDong :trang-thai="hopDong.trangThai" :lich-su="hopDong.lichSuXuLy" class="max-w-3xl py-1" />
        <ThanhHanhDongHopDong :hop-dong="hopDong" />
      </header>

      <WinInfoBar
        v-if="hopDong.trangThai === 'NHAP' && hopDong.lyDoTraLai" severity="warning"
        :title="t('hopDong.chiTiet.biTraLai')" :message="hopDong.lyDoTraLai"
      />
      <WinInfoBar v-if="hopDong.trangThai === 'DA_HUY'" severity="error" :title="t('hopDong.chiTiet.daHuy')" :message="hopDong.lyDoHuy ?? ''" />
      <WinInfoBar
        v-if="hopDong.trangThai === 'CHAM_DUT' && hopDong.ngayChamDut" severity="info"
        :title="t('phuLuc.chamDut.daChamDut', { ngay: dinhDangNgay(hopDong.ngayChamDut) })"
        :message="[hopDong.lyDoChamDutLoai ? t(`phuLuc.lyDoChamDut.${hopDong.lyDoChamDutLoai}`) : '', hopDong.lyDoChamDut ?? ''].filter(Boolean).join(' – ')"
      >
        <RouterLink
          v-if="hopDong.quyetDinhChamDutId && coQuyen('QUYET_DINH.XEM')"
          :to="{ name: 'nhan-su.quyet-dinh.chi-tiet', params: { id: hopDong.quyetDinhChamDutId } }" class="text-accent hover:underline"
        >
          {{ t('phuLuc.chamDut.theoQd') }}
        </RouterLink>
      </WinInfoBar>

      <div class="grid items-start gap-4 xl:grid-cols-[minmax(0,1fr)_22rem]">
        <div class="flex min-w-0 flex-col gap-4">
          <TheThongTinHopDong :hop-dong="hopDong" />
          <DongThoiGianLuong v-if="coDongThoiGian" :nhan-vien-id="hopDong.nhanVien.id" :hop-dong="hopDong" />
        </div>
        <div class="flex flex-col gap-4">
          <DanhSachPhuLuc
            v-if="coPhuLuc" :hop-dong-id="hopDong.id" :danh-sach="phuLuc.danhSach.value" :loading="phuLuc.loading.value"
            :duoc-lap="duocLapPhuLuc"
          />
          <BanInHopDong
            v-if="coBanIn" :danh-sach="banIn.danhSach.value" :loading="banIn.loading.value" :cho-tai="coQuyen('HOP_DONG.QUAN_LY')"
          />
          <LichSuXuLyHopDong :lich-su="hopDong.lichSuXuLy" />
        </div>
      </div>
    </template>
  </div>
</template>
