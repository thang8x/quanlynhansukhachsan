<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Download, Paperclip } from 'lucide-vue-next'
import { WinButton } from '@/components/ui'
import BadgeTrangThaiDon from './BadgeTrangThaiDon.vue'
import LichSuXuLy from './LichSuXuLy.vue'
import { useMoTaDon } from '@/composables/useMoTaDon'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import type { DonNghiChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgayGio, dinhDangSo } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Nội dung đơn nghỉ (drawer & trang chi tiết – module-4/05 §3.3): thông tin, ngày được tính, giấy tờ, lịch sử xử lý. */
const props = defineProps<{ don: DonNghiChiTietFieldsFragment; gon?: boolean }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { khoang, soLuong, ngayCoThu } = useMoTaDon()
const ngayTinh = computed(() => props.don.ngay.filter((n) => n.tinh))

async function taiGiayTo(): Promise<void> {
  const g = props.don.giayTo
  if (!g) return
  try {
    await taiXuongTep(g.duongDanTai, g.tenFile)
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-5">
    <section :aria-label="t('donTu.chiTiet.thongTin')">
      <dl class="grid grid-cols-[8rem_minmax(0,1fr)] gap-x-4 gap-y-2 text-sm">
        <dt class="text-fg-muted">{{ t('donTu.danhSach.cot.trangThai') }}</dt>
        <dd><BadgeTrangThaiDon :trang-thai="props.don.trangThai" /></dd>
        <dt class="text-fg-muted">{{ t('donTu.danhSach.cot.loai') }}</dt>
        <dd class="text-fg">{{ props.don.loaiNghiPhep.ten }}</dd>
        <dt class="text-fg-muted">{{ t('donTu.danhSach.cot.thoiGian') }}</dt>
        <dd class="text-fg">{{ khoang(props.don) }}</dd>
        <dt class="text-fg-muted">{{ t('donTu.danhSach.cot.soLuong') }}</dt>
        <dd class="font-semibold tabular-nums text-fg">{{ soLuong(props.don) }}</dd>
        <dt class="text-fg-muted">{{ t('donTu.chiTiet.capDuyet') }}</dt>
        <dd class="text-fg">{{ props.don.canDuyetCap2 ? t('donTu.xemTruoc.cap2') : t('donTu.xemTruoc.cap1') }}</dd>
        <dt class="text-fg-muted">{{ t('donTu.chiTiet.ngayGui') }}</dt>
        <dd class="tabular-nums text-fg">{{ dinhDangNgayGio(props.don.ngayGui) }}</dd>
        <template v-if="props.don.nguoiLap && props.don.nguoiLap.id !== props.don.nhanVien.id">
          <dt class="text-fg-muted">{{ t('donTu.chiTiet.nguoiLap') }}</dt>
          <dd class="text-fg">{{ props.don.nguoiLap.hoTen }}</dd>
        </template>
        <template v-if="props.don.lyDo">
          <dt class="text-fg-muted">{{ t('donTu.chiTiet.lyDo') }}</dt>
          <dd class="whitespace-pre-line text-fg">{{ props.don.lyDo }}</dd>
        </template>
        <dt class="text-fg-muted">{{ t('donTu.chiTiet.giayTo') }}</dt>
        <dd>
          <WinButton v-if="props.don.giayTo" variant="subtle" size="sm" :icon="Paperclip" :icon-right="Download" @click="taiGiayTo">
            {{ props.don.giayTo.tenFile }}
          </WinButton>
          <span v-else class="text-fg-subtle">{{ t('donTu.chiTiet.chuaCoGiayTo') }}</span>
        </dd>
      </dl>
    </section>

    <section v-if="!props.gon && ngayTinh.length" :aria-label="t('donTu.chiTiet.ngay')">
      <h3 class="mb-2 text-sm font-semibold text-fg">{{ t('donTu.chiTiet.ngay') }}</h3>
      <ul class="grid gap-x-6 text-sm sm:grid-cols-2">
        <li v-for="n in ngayTinh" :key="n.ngay" class="flex justify-between border-b border-stroke/60 py-1">
          <span>{{ ngayCoThu(n.ngay) }}<span v-if="n.buoi && n.buoi !== 'CA_NGAY'" class="text-fg-muted"> · {{ t(`donTu.buoi.${n.buoi}`) }}</span></span>
          <span class="tabular-nums">{{ n.soGio != null ? t('donTu.donViSo.gio', { n: dinhDangSo(n.soGio) }) : dinhDangSo(n.soNgay) }}</span>
        </li>
      </ul>
    </section>

    <LichSuXuLy :lich-su="props.don.lichSu" />
  </div>
</template>
