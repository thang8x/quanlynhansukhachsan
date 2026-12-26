<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { FilePen, PencilLine } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDrawer, WinInfoBar, WinSkeleton } from '@/components/ui'
import HopThoaiGioVaoRa from './HopThoaiGioVaoRa.vue'
import { useChiTietNgayCong, useGhiChamCong, useThaoTacGiaiTrinh } from '@/composables/useChamCong'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { BIEN_THE_TRANG_THAI, gioTheoNgayCong } from '@/utils/chamCong'
import { dinhDangNgay, dinhDangNgayGio, dinhDangSo } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Drawer ngày công (module-5/05 §3.7): tổng hợp, log quét thẻ theo nguồn, cảnh báo, giải trình gần nhất.
 * Nút "Nhập tay" (`thaoTac.nhapTay`) / "Giải trình" (`thaoTac.giaiTrinh`) do backend quyết định.
 */
const props = defineProps<{ id: number }>()
const mo = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { ngayCong: nc, loading, error } = useChiTietNgayCong(() => (mo.value ? props.id : 0))
const ghi = useGhiChamCong()
const giaiTrinh = useThaoTacGiaiTrinh()
const moNhapTay = ref(false)
const moGiaiTrinh = ref(false)

/** Giờ địa phương, kèm "+1" khi khác ngày công. */
const gio = (iso: string | null | undefined, ngay: string): string => gioTheoNgayCong(iso, ngay, t('chamCong.homSau'))
const hienTai = computed(() => (nc.value
  ? t('chamCong.giaiTrinh.hienTai', { vao: gio(nc.value.gioVaoThucTe, nc.value.ngay), ra: gio(nc.value.gioRaThucTe, nc.value.ngay) })
  : ''))
const tongHop = computed(() => (nc.value
  ? [
      [t('chamCong.chiTiet.gioLam'), dinhDangSo(nc.value.gioLamThucTe)],
      [t('chamCong.chiTiet.gioDem'), dinhDangSo(nc.value.gioDem)],
      [t('chamCong.chiTiet.muonSom'), `${nc.value.phutDiMuon} / ${nc.value.phutVeSom}`],
      [t('chamCong.chiTiet.soCong'), dinhDangSo(nc.value.soCong)],
      [t('chamCong.chiTiet.soCongNghi'), dinhDangSo(nc.value.soCongNghi)],
      [t('chamCong.chiTiet.otPhatSinh'), dinhDangSo(nc.value.gioOTPhatSinh)],
      [t('chamCong.chiTiet.otCongNhan'), dinhDangSo(nc.value.gioOTCongNhan)],
    ]
  : []))

async function nhapTayAsync(gioVao: string | null, gioRa: string | null, lyDo: string): Promise<void> {
  if (!nc.value) return
  await ghi.nhapTayAsync(nc.value.nhanVienId, nc.value.ngay, gioVao, gioRa, lyDo)
  thongBao.thanhCong(t('thongBao.N8014'))
}
async function giaiTrinhAsync(gioVao: string | null, gioRa: string | null, lyDo: string): Promise<void> {
  if (!nc.value) return
  await giaiTrinh.guiAsync(nc.value.id, gioVao, gioRa, lyDo)
  thongBao.thanhCong(t('thongBao.N8013', { ngay: dinhDangNgay(nc.value.ngay) }))
}
</script>

<template>
  <WinDrawer v-model:open="mo" :title="nc ? t('chamCong.chiTiet.tieuDe', { ngay: dinhDangNgay(nc.ngay) }) : ''" :subtitle="nc ? `${nc.maNhanVien} · ${nc.hoTen}` : ''" width="560px">
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-if="loading && !nc" :lines="6" />
    <div v-else-if="nc" class="flex flex-col gap-5">
      <div class="flex flex-wrap items-center gap-2">
        <WinBadge :variant="BIEN_THE_TRANG_THAI[nc.trangThai]" dot>{{ t(`chamCong.trangThai.${nc.trangThai}`) }}</WinBadge>
        <span class="text-sm text-fg-muted">{{ t('chamCong.chiTiet.ca', { ma: nc.maCa, gio: nc.gioCa }) }}</span>
        <WinBadge v-if="nc.laNhapTay" variant="brass" size="sm">{{ t('chamCong.daNhapTay') }}</WinBadge>
      </div>
      <p class="text-lg font-semibold tabular-nums text-fg">{{ hienTai }}</p>
      <WinInfoBar v-for="cb in nc.canhBao" :key="cb" severity="warning" :message="t(`thongBao.${cb}`)" />
      <p v-if="nc.lyDoDieuChinh" class="text-sm text-fg-muted">{{ t('chamCong.chiTiet.dieuChinh', { lyDo: nc.lyDoDieuChinh }) }}</p>

      <dl class="grid grid-cols-2 gap-x-6 gap-y-2 rounded-lg border border-stroke bg-subtle p-4 text-sm">
        <template v-for="[nhan, giaTri] in tongHop" :key="nhan">
          <dt class="text-fg-muted">{{ nhan }}</dt>
          <dd class="text-right font-medium tabular-nums text-fg">{{ giaTri }}</dd>
        </template>
      </dl>

      <section class="flex flex-col gap-2">
        <h3 class="text-sm font-semibold text-fg">{{ t('chamCong.chiTiet.log') }}</h3>
        <p v-if="!nc.log.length" class="text-sm text-fg-muted">{{ t('chamCong.chiTiet.khongLog') }}</p>
        <ul v-else class="divide-y divide-stroke rounded-lg border border-stroke">
          <li v-for="l in nc.log" :key="l.id" class="flex items-start gap-3 px-3 py-2 text-sm">
            <span class="w-24 font-medium tabular-nums text-fg">{{ gio(l.thoiDiem, nc.ngay) }}</span>
            <WinBadge size="sm" :variant="l.nguon === 'NHAP_TAY' || l.nguon === 'GIAI_TRINH' ? 'brass' : 'neutral'">
              {{ t(`chamCong.nguon.${l.nguon}`) }}
            </WinBadge>
            <span class="min-w-0 flex-1 truncate text-fg-muted" :title="l.lyDo ?? ''">{{ l.lyDo }}</span>
          </li>
        </ul>
      </section>

      <section v-if="nc.giaiTrinh" class="flex flex-col gap-1 text-sm">
        <h3 class="font-semibold text-fg">{{ t('chamCong.chiTiet.giaiTrinh') }}</h3>
        <p class="text-fg-muted">
          {{ t(`donTu.trangThai.${nc.giaiTrinh.trangThai}`) }} ·
          <span class="tabular-nums">{{ t('chamCong.giaiTrinh.deNghi', { vao: gio(nc.giaiTrinh.gioVaoDeNghi, nc.ngay), ra: gio(nc.giaiTrinh.gioRaDeNghi, nc.ngay) }) }}</span>
          · {{ nc.giaiTrinh.lyDo }}
        </p>
      </section>
      <p class="text-xs text-fg-muted">{{ t('chamCong.chiTiet.thoiDiemTinh', { t: dinhDangNgayGio(nc.thoiDiemTinh) }) }}</p>
    </div>

    <template v-if="nc && (nc.thaoTac.nhapTay || nc.thaoTac.giaiTrinh)" #footer>
      <WinButton v-if="nc.thaoTac.giaiTrinh" :icon="FilePen" @click="moGiaiTrinh = true">{{ t('chamCong.cuaToi.giaiTrinh') }}</WinButton>
      <WinButton v-if="nc.thaoTac.nhapTay" variant="accent" :icon="PencilLine" @click="moNhapTay = true">{{ t('chamCong.nut.nhapTay') }}</WinButton>
    </template>
  </WinDrawer>

  <HopThoaiGioVaoRa
    v-if="nc" v-model:open="moNhapTay" :ngay="nc.ngay" :tieu-de="t('chamCong.nhapTay.tieuDe')"
    :mo-ta="t('chamCong.nhapTay.moTa', { nv: nc.hoTen, ngay: dinhDangNgay(nc.ngay), ca: nc.maCa })" :ghi-chu="hienTai"
    :nhan-vao="t('chamCong.nhapTay.gioVao')" :nhan-ra="t('chamCong.nhapTay.gioRa')" :nhan-luu="t('chamCong.nhapTay.luu')"
    :dang-luu="ghi.dangLuu.value" :luu-async="nhapTayAsync"
  />
  <HopThoaiGioVaoRa
    v-if="nc" v-model:open="moGiaiTrinh" :ngay="nc.ngay" :tieu-de="t('chamCong.giaiTrinh.tieuDe')"
    :mo-ta="t('chamCong.giaiTrinh.moTa', { ngay: dinhDangNgay(nc.ngay), ca: nc.maCa })" :ghi-chu="hienTai"
    :nhan-vao="t('chamCong.giaiTrinh.gioVao')" :nhan-ra="t('chamCong.giaiTrinh.gioRa')" :nhan-luu="t('chamCong.giaiTrinh.gui')"
    :dang-luu="giaiTrinh.dangLuu.value" :luu-async="giaiTrinhAsync"
  />
</template>
