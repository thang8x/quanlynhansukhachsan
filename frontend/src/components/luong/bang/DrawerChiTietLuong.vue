<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinDrawer, WinEmptyState, WinInfoBar, WinSkeleton } from '@/components/ui'
import BangKhoanLuong from '@/components/luong/bang/BangKhoanLuong.vue'
import DanhSachCanhBaoLuong from '@/components/luong/bang/DanhSachCanhBaoLuong.vue'
import { useChiTietBangLuong } from '@/composables/useBangLuong'
import { tachKhoan } from '@/utils/bangLuong'
import { dinhDangNgay, dinhDangSo, dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Drawer "Chi tiết lương" một dòng (module-6/05 §3.3): cảnh báo → thông tin HĐ → công → đoạn lương (khi > 1) →
 * thu nhập / khấu trừ → thuế → thực lĩnh (CHI_RIENG tách lương / SVC) → tham số áp dụng (gập).
 */
const props = defineProps<{ dongId: number | null }>()
const mo = defineModel<boolean>('open', { required: true })
const { t, te } = useI18n()

const { chiTiet, loading, error } = useChiTietBangLuong(() => (mo.value ? props.dongId : null))
const khoan = computed(() => tachKhoan(chiTiet.value?.khoan ?? []))

const thongTin = computed(() => {
  const c = chiTiet.value
  if (!c) return []
  return [
    ['hopDong', c.hopDongSo], ['hinhThuc', t(`hopDong.hinhThuc.${c.hinhThucTraLuong}`)],
    ['luongCoBan', dinhDangTien(c.luongCoBan)], ['luongHieuQua', dinhDangTien(c.luongHieuQua)],
    ['heSoHieuQua', dinhDangSo(c.heSoHieuQua)], ['luongBH', dinhDangTien(c.luongDongBaoHiem)],
    ['donGiaNgay', dinhDangTien(c.donGiaNgay)], ['donGiaGio', dinhDangTien(c.donGiaGio)],
  ] as const
})
const cong = computed(() => {
  const c = chiTiet.value
  if (!c) return []
  return [
    ['congChuan', c.dong.congChuan], ['congHuongLuong', c.dong.congHuongLuong], ['congThucTe', c.cong.congThucTe],
    ['phep', c.cong.phep], ['nghiBu', c.cong.nghiBu], ['le', c.cong.le], ['viecRieng', c.cong.viecRieng],
    ['khongLuong', c.cong.khongLuong], ['omThaiSan', c.cong.omThaiSan], ['gioDem', c.cong.gioDem],
    ['gioOT150', c.cong.gioOT150], ['gioOT200', c.cong.gioOT200], ['gioOT300', c.cong.gioOT300], ['gioOTDem', c.cong.gioOTDem],
  ] as const
})
const thue = computed(() => {
  const c = chiTiet.value
  if (!c) return []
  return [
    ['chiuThue', dinhDangTien(c.thuNhapChiuThue)], ['mienThue', dinhDangTien(c.thuNhapMienThue)],
    ['soNpt', dinhDangSo(c.soNguoiPhuThuoc)], ['tinhThue', dinhDangTien(c.thuNhapTinhThue)], ['thue', dinhDangTien(c.dong.thueTNCN)],
  ] as const
})
function tenThamSo(ma: string): string {
  if (te(`luong.thamSoTen.${ma}`)) return t(`luong.thamSoTen.${ma}`)
  if (te(`bangLuong.thamSoRieng.${ma}`)) return t(`bangLuong.thamSoRieng.${ma}`)
  return ma
}
</script>

<template>
  <WinDrawer
    v-model:open="mo" :title="chiTiet?.dong.hoTen ?? t('bangLuong.chiTiet.tieuDe')"
    :subtitle="chiTiet ? `${chiTiet.dong.maNhanVien} · ${chiTiet.dong.tenBoPhan}` : undefined" width="560px"
  >
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinSkeleton v-if="loading && !chiTiet" shape="text" :lines="8" />
    <WinEmptyState v-else-if="!chiTiet" compact :title="t('bangLuong.chiTiet.khongTai')" />
    <div v-else class="flex flex-col gap-5">
      <DanhSachCanhBaoLuong v-if="chiTiet.canhBao.length" :ds="chiTiet.canhBao" />

      <section class="flex flex-col gap-1.5">
        <h3 class="text-sm font-semibold text-fg">{{ t('bangLuong.chiTiet.nhom.thongTin') }}</h3>
        <dl class="grid grid-cols-2 gap-x-6 gap-y-1 text-sm">
          <div v-for="[k, v] in thongTin" :key="k" class="flex justify-between gap-2">
            <dt class="text-fg-muted">{{ t(`bangLuong.chiTiet.${k}`) }}</dt><dd class="text-right tabular-nums text-fg">{{ v }}</dd>
          </div>
        </dl>
      </section>

      <section class="flex flex-col gap-1.5">
        <h3 class="text-sm font-semibold text-fg">{{ t('bangLuong.chiTiet.nhom.cong') }}</h3>
        <dl class="grid grid-cols-2 gap-x-6 gap-y-1 text-sm">
          <div v-for="[k, v] in cong" :key="k" class="flex justify-between gap-2">
            <dt class="text-fg-muted">{{ t(`bangLuong.chiTiet.cong.${k}`) }}</dt><dd class="tabular-nums text-fg">{{ dinhDangSo(v) }}</dd>
          </div>
        </dl>
      </section>

      <section v-if="chiTiet.doanLuong.length > 1" class="flex flex-col gap-1.5">
        <h3 class="text-sm font-semibold text-fg">{{ t('bangLuong.chiTiet.nhom.doanLuong') }}</h3>
        <table class="w-full text-sm">
          <thead>
            <tr class="border-b border-stroke text-xs text-fg-muted">
              <th scope="col" class="py-1.5 text-left font-medium">{{ t('bangLuong.chiTiet.doan.khoang') }}</th>
              <th scope="col" class="py-1.5 text-right font-medium">{{ t('bangLuong.chiTiet.doan.luongCoBan') }}</th>
              <th scope="col" class="py-1.5 text-right font-medium">{{ t('bangLuong.chiTiet.doan.luongHieuQua') }}</th>
              <th scope="col" class="py-1.5 text-right font-medium">{{ t('bangLuong.chiTiet.doan.congHuongLuong') }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="d in chiTiet.doanLuong" :key="d.tuNgay" class="border-b border-stroke last:border-0">
              <td class="py-1.5 tabular-nums">{{ dinhDangNgay(d.tuNgay) }} – {{ dinhDangNgay(d.denNgay) }}</td>
              <td class="py-1.5 text-right tabular-nums">{{ dinhDangTien(d.luongCoBan) }}</td>
              <td class="py-1.5 text-right tabular-nums">{{ dinhDangTien(d.luongHieuQua) }}</td>
              <td class="py-1.5 text-right tabular-nums">{{ dinhDangSo(d.congHuongLuong) }}</td>
            </tr>
          </tbody>
        </table>
      </section>

      <BangKhoanLuong :tieu-de="t('bangLuong.chiTiet.nhom.thuNhap')" :ds="khoan.thuNhap" :tong="khoan.tongThuNhap" />
      <BangKhoanLuong :tieu-de="t('bangLuong.chiTiet.nhom.khauTru')" :ds="khoan.khauTru" :tong="khoan.tongKhauTru" am />

      <section class="flex flex-col gap-1.5">
        <h3 class="text-sm font-semibold text-fg">{{ t('bangLuong.chiTiet.nhom.thue') }}</h3>
        <dl class="flex flex-col gap-1 text-sm">
          <div v-for="[k, v] in thue" :key="k" class="flex justify-between gap-2">
            <dt class="text-fg-muted">{{ t(`bangLuong.chiTiet.thue.${k}`) }}</dt><dd class="tabular-nums text-fg">{{ v }}</dd>
          </div>
        </dl>
      </section>

      <section class="rounded-lg border border-stroke bg-subtle px-4 py-3">
        <div class="flex items-baseline justify-between gap-3">
          <span class="text-sm font-semibold text-fg">{{ t('bangLuong.chiTiet.thucLinh') }}</span>
          <span class="text-2xl font-semibold tabular-nums tracking-tight text-fg">{{ dinhDangTien(chiTiet.dong.thucLinh) }}</span>
        </div>
        <dl v-if="chiTiet.dong.tienSVCChiRieng > 0" class="mt-2 flex flex-col gap-1 border-t border-stroke pt-2 text-sm">
          <div class="flex justify-between"><dt class="text-fg-muted">{{ t('bangLuong.chiTiet.ckLuong') }}</dt><dd class="tabular-nums">{{ dinhDangTien(chiTiet.dong.thucLinhLuong) }}</dd></div>
          <div class="flex justify-between"><dt class="text-fg-muted">{{ t('bangLuong.chiTiet.ckSvc') }}</dt><dd class="tabular-nums">{{ dinhDangTien(chiTiet.dong.tienSVCChiRieng) }}</dd></div>
        </dl>
      </section>

      <details v-if="chiTiet.thamSoApDung.length" class="group rounded-md border border-stroke px-3 py-2 text-sm">
        <summary class="cursor-default font-semibold text-fg">{{ t('bangLuong.chiTiet.nhom.thamSo') }}</summary>
        <dl class="mt-2 flex flex-col gap-1">
          <div v-for="p in chiTiet.thamSoApDung" :key="p.ma" class="flex justify-between gap-3">
            <dt class="text-fg-muted">{{ tenThamSo(p.ma) }}</dt><dd class="text-right tabular-nums text-fg">{{ p.giaTri }}</dd>
          </div>
        </dl>
      </details>
    </div>
  </WinDrawer>
</template>
