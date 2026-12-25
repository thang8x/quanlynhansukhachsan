<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import BadgeTrangThaiPhieu from './BadgeTrangThaiPhieu.vue'
import BangPhanDoanOT from './BangPhanDoanOT.vue'
import LichSuXuLy from '@/components/don-tu/don/LichSuXuLy.vue'
import { WinInfoBar } from '@/components/ui'
import { useMoTaDon } from '@/composables/useMoTaDon'
import type { PhieuOtChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgayGio, dinhDangSo } from '@/utils/dinhDang'
import { khoangGio } from '@/utils/phieuOT'

/**
 * Nội dung phiếu OT (drawer & trang chi tiết – module-4/05 §3.5): thông tin, giờ thực tế / công nhận, phân đoạn,
 * dòng nghỉ bù dự kiến (quy đổi ở 4E), lịch sử xử lý. `gon` ⇒ chỉ dải phân đoạn, không bảng.
 */
const props = defineProps<{ phieu: PhieuOtChiTietFieldsFragment; gon?: boolean }>()
const { t } = useI18n()
const { ngayCoThu } = useMoTaDon()
const p = computed(() => props.phieu)
const gio = computed(() => p.value.gioCongNhan ?? p.value.soGio)
</script>

<template>
  <div class="flex flex-col gap-5">
    <section :aria-label="t('tangCa.chiTiet.thongTin')">
      <dl class="grid grid-cols-[9rem_minmax(0,1fr)] gap-x-4 gap-y-2 text-sm">
        <dt class="text-fg-muted">{{ t('tangCa.danhSach.cot.trangThai') }}</dt>
        <dd><BadgeTrangThaiPhieu :trang-thai="p.trangThai" :da-xac-nhan-gio="p.daXacNhanGio" /></dd>
        <dt class="text-fg-muted">{{ t('tangCa.truong.ngayOT') }}</dt>
        <dd class="text-fg">{{ ngayCoThu(p.ngayOT) }}</dd>
        <dt class="text-fg-muted">{{ t('tangCa.chiTiet.khoangDuyet') }}</dt>
        <dd class="tabular-nums text-fg">{{ khoangGio(p.thoiDiemBatDau, p.thoiDiemKetThuc) }} · {{ t('donTu.donViSo.gio', { n: dinhDangSo(p.soGio) }) }}</dd>
        <template v-if="p.daXacNhanGio && p.thoiDiemBatDauThucTe && p.thoiDiemKetThucThucTe">
          <dt class="text-fg-muted">{{ t('tangCa.chiTiet.khoangThucTe') }}</dt>
          <dd class="tabular-nums text-fg">{{ khoangGio(p.thoiDiemBatDauThucTe, p.thoiDiemKetThucThucTe) }}</dd>
          <dt class="text-fg-muted">{{ t('tangCa.chiTiet.gioCongNhan') }}</dt>
          <dd class="font-semibold tabular-nums text-fg">{{ t('donTu.donViSo.gio', { n: dinhDangSo(gio) }) }}</dd>
        </template>
        <dt class="text-fg-muted">{{ t('tangCa.danhSach.cot.quyDoi') }}</dt>
        <dd class="font-semibold tabular-nums text-fg">{{ dinhDangSo(p.gioQuyDoi) }}</dd>
        <dt class="text-fg-muted">{{ t('tangCa.truong.hinhThucBu') }}</dt>
        <dd class="text-fg">{{ t(`tangCa.hinhThucBu.${p.hinhThucBu}`) }}</dd>
        <template v-if="p.laLamLeTrongCa">
          <dt class="text-fg-muted">{{ t('tangCa.truong.laLamLeTrongCa') }}</dt>
          <dd class="text-fg">✓</dd>
        </template>
        <dt class="text-fg-muted">{{ t('donTu.chiTiet.capDuyet') }}</dt>
        <dd class="text-fg">{{ p.canDuyetCap2 ? t('donTu.xemTruoc.cap2') : t('donTu.xemTruoc.cap1') }}</dd>
        <dt class="text-fg-muted">{{ t('donTu.chiTiet.ngayGui') }}</dt>
        <dd class="tabular-nums text-fg">{{ dinhDangNgayGio(p.ngayGui) }}</dd>
        <template v-if="p.nguoiLap && p.nguoiLap.id !== p.nhanVien.id">
          <dt class="text-fg-muted">{{ t('donTu.chiTiet.nguoiLap') }}</dt>
          <dd class="text-fg">{{ p.nguoiLap.hoTen }}</dd>
        </template>
        <template v-if="p.lyDo">
          <dt class="text-fg-muted">{{ t('donTu.chiTiet.lyDo') }}</dt>
          <dd class="whitespace-pre-line text-fg">{{ p.lyDo }}</dd>
        </template>
      </dl>
    </section>

    <WinInfoBar
      v-if="p.hinhThucBu === 'NGHI_BU' && p.trangThai === 'DA_DUYET'" severity="info"
      :message="t('tangCa.chiTiet.nghiBu', { gio: dinhDangSo(p.gioCongNhan ?? p.soGio) })"
    />

    <section :aria-label="t('tangCa.chiTiet.phanDoan')">
      <h3 class="mb-2 text-sm font-semibold text-fg">{{ t('tangCa.chiTiet.phanDoan') }}</h3>
      <BangPhanDoanOT :doan="p.phanDoan" :gon="props.gon" />
    </section>

    <LichSuXuLy :lich-su="p.lichSu" />
  </div>
</template>
