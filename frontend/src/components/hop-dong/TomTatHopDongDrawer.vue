<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { ExternalLink, Lock } from 'lucide-vue-next'
import { WinButton, WinDrawer, WinInfoBar, WinSkeleton } from '@/components/ui'
import BadgeTrangThaiHopDong from './BadgeTrangThaiHopDong.vue'
import PhuongTrinhLuong from './PhuongTrinhLuong.vue'
import ThoiHanHopDong from './ThoiHanHopDong.vue'
import TienTrinhHopDong from './TienTrinhHopDong.vue'
import { useChiTietHopDong } from '@/composables/useHopDong'
import { giaTriPhuCap } from '@/utils/hopDong'
import { chuanHoaLoi } from '@/utils/loi'

/** Tóm tắt HĐ chỉ đọc (D11 – drawer tóm tắt, 05 §3.1). Thao tác thực hiện ở trang chi tiết. */
const props = defineProps<{ hopDongId: number | null }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const router = useRouter()
const { hopDong, error } = useChiTietHopDong(() => (open.value ? (props.hopDongId ?? 0) : 0))
const loi = computed(() => (error.value ? chuanHoaLoi(error.value).message : ''))

function moChiTiet(): void {
  if (!props.hopDongId) return
  open.value = false
  void router.push({ name: 'nhan-su.hop-dong.chi-tiet', params: { id: props.hopDongId } })
}
</script>

<template>
  <WinDrawer v-model:open="open" :title="hopDong?.soHopDong ?? ''" :subtitle="hopDong?.nhanVien.hoTen" width="520px">
    <WinInfoBar v-if="loi && !hopDong" severity="error" :message="loi" />
    <WinSkeleton v-else-if="!hopDong" class="h-64 w-full" />
    <div v-else class="flex flex-col gap-5">
      <div class="flex flex-wrap items-center gap-2">
        <BadgeTrangThaiHopDong :trang-thai="hopDong.trangThai" />
        <span class="text-sm text-fg-muted">{{ t(`hopDong.loai.${hopDong.loai}`) }} · {{ hopDong.nhanVien.tenBoPhan }}</span>
      </div>
      <TienTrinhHopDong :trang-thai="hopDong.trangThai" :lich-su="hopDong.lichSuXuLy" gon />
      <WinInfoBar v-if="hopDong.lyDoTraLai && hopDong.trangThai === 'NHAP'" severity="warning" :title="t('hopDong.chiTiet.biTraLai')" :message="hopDong.lyDoTraLai" />

      <section class="flex flex-col gap-1">
        <h3 class="text-sm font-semibold text-fg-muted">{{ t('hopDong.tomTat.thoiHan') }}</h3>
        <ThoiHanHopDong :hop-dong="hopDong" />
        <p class="text-sm text-fg-muted">{{ hopDong.chucDanh.ten }} – {{ hopDong.boPhan.ten }}</p>
      </section>

      <section class="flex flex-col gap-2">
        <h3 class="text-sm font-semibold text-fg-muted">{{ t('hopDong.chiTiet.nhom.luong') }}</h3>
        <p v-if="hopDong.anLuong" class="flex items-center gap-2 text-sm text-fg-muted">
          <Lock :size="14" aria-hidden="true" />{{ t('hopDong.chiTiet.anLuong') }}
        </p>
        <template v-else>
          <PhuongTrinhLuong :co-ban="hopDong.luongCoBan" :hieu-qua="hopDong.luongHieuQua" :thoa-thuan="hopDong.luongThoaThuan" />
          <dl v-if="hopDong.phuCap.length" class="grid grid-cols-[1fr_auto] gap-x-3 gap-y-1 text-sm">
            <template v-for="p in hopDong.phuCap" :key="p.loaiPhuCapId">
              <dt class="text-fg-muted">{{ p.tenLoaiPhuCap }}</dt>
              <dd class="text-right tabular-nums">{{ giaTriPhuCap(p, t) }}</dd>
            </template>
          </dl>
        </template>
      </section>

      <WinButton variant="accent" :icon="ExternalLink" @click="moChiTiet">{{ t('hopDong.tomTat.xemChiTiet') }}</WinButton>
    </div>
  </WinDrawer>
</template>
