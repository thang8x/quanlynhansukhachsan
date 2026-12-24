<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Lock } from 'lucide-vue-next'
import { RouterLink } from 'vue-router'
import PhuongTrinhLuong from './PhuongTrinhLuong.vue'
import ThoiHanHopDong from './ThoiHanHopDong.vue'
import type { HopDongChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgay, dinhDangPhanTram, dinhDangTien } from '@/utils/dinhDang'
import { giaTriPhuCap } from '@/utils/hopDong'

/** Nội dung HĐ chỉ đọc (05 §3.2): thời hạn & công việc, lương & phụ cấp (ẩn khi `anLuong` – BR-44), thông tin khác. */
const props = defineProps<{ hopDong: HopDongChiTietFieldsFragment; anLienKet?: boolean }>()
const { t } = useI18n()
const hd = computed(() => props.hopDong)
const tru = (s: string | null | undefined) => s || t('hopDong.chiTiet.khongCo')
</script>

<template>
  <div class="grid items-start gap-4 lg:grid-cols-2">
    <section class="win-layer flex flex-col gap-3 p-4">
      <h2 class="text-base font-semibold text-fg">{{ t('hopDong.chiTiet.nhom.thoiHan') }}</h2>
      <dl class="grid grid-cols-[minmax(8rem,auto)_1fr] gap-x-4 gap-y-2 text-sm">
        <dt class="text-fg-muted">{{ t('hopDong.truong.loai') }}</dt>
        <dd>{{ t(`hopDong.loai.${hd.loai}`) }}</dd>
        <dt class="text-fg-muted">{{ t('hopDong.tomTat.thoiHan') }}</dt>
        <dd><ThoiHanHopDong :hop-dong="hd" /></dd>
        <dt class="text-fg-muted">{{ t('hopDong.truong.ngayKy') }}</dt>
        <dd class="tabular-nums">{{ dinhDangNgay(hd.ngayKy) }}</dd>
        <dt class="text-fg-muted">{{ t('hopDong.truong.chucDanhId') }}</dt>
        <dd>{{ hd.chucDanh.ten }}</dd>
        <dt class="text-fg-muted">{{ t('hopDong.truong.boPhanId') }}</dt>
        <dd>{{ hd.boPhan.ten }}</dd>
        <dt class="text-fg-muted">{{ t('hopDong.truong.nhomLaoDong') }}</dt>
        <dd>{{ t(`chung.nhomLaoDong.${hd.nhomLaoDong}`) }}</dd>
        <template v-if="hd.loai === 'XAC_DINH_THOI_HAN'">
          <dt class="text-fg-muted">{{ t('hopDong.chiTiet.soLanXdth') }}</dt>
          <dd class="tabular-nums">{{ hd.soLanXacDinhThoiHanLienTiep }}</dd>
        </template>
        <dt class="text-fg-muted">{{ t('hopDong.truong.hopDongTruoc') }}</dt>
        <dd>
          <RouterLink
            v-if="hd.hopDongTruoc && !props.anLienKet" :to="{ name: 'nhan-su.hop-dong.chi-tiet', params: { id: hd.hopDongTruoc.id } }"
            class="font-mono text-accent hover:underline"
          >
            {{ hd.hopDongTruoc.soHopDong }}
          </RouterLink>
          <span v-else class="font-mono">{{ tru(hd.hopDongTruoc?.soHopDong) }}</span>
        </dd>
      </dl>
    </section>

    <section class="win-layer flex flex-col gap-3 p-4">
      <h2 class="text-base font-semibold text-fg">{{ t('hopDong.chiTiet.nhom.luong') }}</h2>
      <p v-if="hd.anLuong" class="flex items-center gap-2 text-sm text-fg-muted">
        <Lock :size="14" aria-hidden="true" />{{ t('hopDong.chiTiet.anLuong') }}
      </p>
      <template v-else>
        <p class="text-sm text-fg-muted">{{ t('hopDong.truong.hinhThucTraLuong') }}: {{ t(`hopDong.hinhThuc.${hd.hinhThucTraLuong}`) }}</p>
        <PhuongTrinhLuong :co-ban="hd.luongCoBan" :hieu-qua="hd.luongHieuQua" :thoa-thuan="hd.luongThoaThuan" />
        <dl class="grid grid-cols-[1fr_auto] gap-x-3 gap-y-1 text-sm">
          <template v-if="hd.loai === 'THU_VIEC'">
            <dt class="text-fg-muted">{{ t('hopDong.truong.tyLeLuongThuViec') }}</dt>
            <dd class="text-right tabular-nums">{{ dinhDangPhanTram(hd.tyLeLuongThuViec == null ? null : hd.tyLeLuongThuViec / 100) }}</dd>
            <dt class="text-fg-muted">{{ t('hopDong.truong.luongCoBanChinhThuc') }}</dt>
            <dd class="text-right tabular-nums">{{ dinhDangTien(hd.luongCoBanChinhThuc) }}</dd>
            <dt class="text-fg-muted">{{ t('hopDong.truong.luongHieuQuaChinhThuc') }}</dt>
            <dd class="text-right tabular-nums">{{ dinhDangTien(hd.luongHieuQuaChinhThuc) }}</dd>
            <dt class="text-fg-muted">{{ t('hopDong.truong.luongChinhThucDuKien') }}</dt>
            <dd class="text-right tabular-nums">{{ dinhDangTien(hd.luongChinhThucDuKien) }}</dd>
          </template>
          <dt class="text-fg-muted">{{ t('hopDong.truong.luongDongBaoHiem') }}</dt>
          <dd class="text-right tabular-nums">{{ dinhDangTien(hd.luongDongBaoHiem) }}</dd>
        </dl>
        <div v-if="hd.phuCap.length" class="flex flex-col gap-1 border-t border-stroke pt-2">
          <h3 class="text-sm font-semibold text-fg-muted">{{ t('hopDong.truong.phuCap') }}</h3>
          <dl class="grid grid-cols-[1fr_auto] gap-x-3 gap-y-1 text-sm">
            <template v-for="p in hd.phuCap" :key="p.loaiPhuCapId">
              <dt>{{ p.tenLoaiPhuCap }} <span v-if="p.tinhBaoHiem" class="text-xs text-fg-muted">({{ t('hopDong.lap.tinhBh') }})</span></dt>
              <dd class="text-right tabular-nums">{{ giaTriPhuCap(p, t) }}</dd>
            </template>
          </dl>
        </div>
      </template>
    </section>

    <section class="win-layer flex flex-col gap-3 p-4 lg:col-span-2">
      <h2 class="text-base font-semibold text-fg">{{ t('hopDong.chiTiet.nhom.khac') }}</h2>
      <dl class="grid gap-x-4 gap-y-2 text-sm sm:grid-cols-[minmax(8rem,auto)_1fr]">
        <dt class="text-fg-muted">{{ t('hopDong.truong.diaDiemLamViec') }}</dt>
        <dd>{{ tru(hd.diaDiemLamViec) }}</dd>
        <dt class="text-fg-muted">{{ t('hopDong.truong.thoiGioLamViec') }}</dt>
        <dd class="whitespace-pre-line">{{ tru(hd.thoiGioLamViec) }}</dd>
        <dt class="text-fg-muted">{{ t('hopDong.truong.nguonTao') }}</dt>
        <dd>{{ t(`hopDong.nguonTao.${hd.nguonTao}`) }}</dd>
        <template v-if="hd.nguoiDuyet">
          <dt class="text-fg-muted">{{ t('hopDong.truong.nguoiDuyet') }}</dt>
          <dd>{{ hd.nguoiDuyet }}<span v-if="hd.ngayDuyet" class="tabular-nums text-fg-muted"> – {{ dinhDangNgay(hd.ngayDuyet) }}</span></dd>
        </template>
        <dt class="text-fg-muted">{{ t('hopDong.truong.ghiChu') }}</dt>
        <dd class="whitespace-pre-line">{{ tru(hd.ghiChu) }}</dd>
      </dl>
    </section>
  </div>
</template>
