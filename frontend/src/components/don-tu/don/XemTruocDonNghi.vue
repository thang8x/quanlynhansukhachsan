<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinInfoBar, WinSpinner } from '@/components/ui'
import type { XemTruocDonNghiFieldsFragment } from '@/graphql/generated/graphql'
import { useMoTaDon } from '@/composables/useMoTaDon'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import { laCanhBaoDon } from '@/utils/donNghi'
import { thongDiepTheoMa } from '@/utils/loi'

/**
 * Khối xem trước đơn nghỉ (module-4/05 §3.2): lưới ngày, phân bổ quỹ, tổng, số dư sau đơn, cấp duyệt, cảnh báo / lỗi.
 * Dùng chung cho form gửi đơn và hộp thoại đổi thời gian. `aria-live` để trình đọc màn hình đọc kết quả mới.
 */
const props = defineProps<{ xemTruoc: XemTruocDonNghiFieldsFragment | null; dangTinh: boolean; duDuLieu: boolean }>()
const { t } = useI18n()
const { ngayCoThu, soLuong } = useMoTaDon()

const loi = computed(() => (props.xemTruoc?.loi ?? []).map((l) => thongDiepTheoMa(l.ma, l.message, l.chiTiet).noiDung))
const canhBao = computed(() => (props.xemTruoc?.canhBao ?? []).filter(laCanhBaoDon).map((ma) => t(`thongBao.${ma}`)))
const tong = computed(() => props.xemTruoc
  ? soLuong({ soNgay: props.xemTruoc.tongNgay, soGio: props.xemTruoc.tongGio })
  : '')
</script>

<template>
  <section class="rounded-lg border border-stroke bg-subtle/40 p-4" aria-live="polite" :aria-busy="props.dangTinh">
    <header class="mb-3 flex items-center gap-2">
      <h2 class="text-sm font-semibold text-fg">{{ t('donTu.xemTruoc.tieuDe') }}</h2>
      <WinSpinner v-if="props.dangTinh && props.duDuLieu" size="sm" />
      <span v-if="props.dangTinh && props.duDuLieu" class="text-xs text-fg-muted">{{ t('donTu.xemTruoc.dangTinh') }}</span>
    </header>

    <p v-if="!props.duDuLieu" class="text-sm text-fg-muted">{{ t('donTu.xemTruoc.chuaDu') }}</p>
    <template v-else-if="props.xemTruoc">
      <div v-if="loi.length" class="flex flex-col gap-2">
        <WinInfoBar v-for="(l, i) in loi" :key="i" severity="error" :message="l" />
      </div>
      <template v-else>
        <ul class="grid gap-x-6 gap-y-1 text-sm sm:grid-cols-2">
          <li
            v-for="n in props.xemTruoc.ngay" :key="n.ngay"
            class="flex items-baseline justify-between gap-3 border-b border-stroke/60 py-1"
            :class="n.tinh ? 'text-fg' : 'text-fg-subtle'"
          >
            <span>{{ ngayCoThu(n.ngay) }}<span v-if="n.buoi && n.buoi !== 'CA_NGAY'" class="text-fg-muted"> · {{ t(`donTu.buoi.${n.buoi}`) }}</span></span>
            <span class="tabular-nums">
              <template v-if="n.tinh">{{ n.soGio != null ? t('donTu.donViSo.gio', { n: dinhDangSo(n.soGio) }) : dinhDangSo(n.soNgay) }}</template>
              <template v-else>{{ t(`donTu.loaiNgay.${n.loaiNgay}`) }} · {{ t('donTu.xemTruoc.khongTinh') }}</template>
            </span>
          </li>
        </ul>

        <div v-if="props.xemTruoc.phanBo.length" class="mt-3 flex flex-wrap gap-x-4 gap-y-1 text-sm text-fg-muted">
          <span class="font-semibold text-fg">{{ t('donTu.xemTruoc.phanBo') }}:</span>
          <span v-for="(p, i) in props.xemTruoc.phanBo" :key="i" class="tabular-nums">
            {{ p.namPhep ? t('donTu.xemTruoc.quyNam', { quy: t(`soDu.quy.${p.quy}`), nam: p.namPhep }) : t(`soDu.quy.${p.quy}`) }}
            {{ dinhDangSo(p.soLuong) }}<template v-if="p.hanDung"> ({{ t('donTu.xemTruoc.hanDung', { ngay: dinhDangNgay(p.hanDung) }) }})</template>
          </span>
        </div>

        <p class="mt-3 flex flex-wrap gap-x-4 gap-y-1 text-sm">
          <span class="font-semibold text-fg">{{ t('donTu.xemTruoc.tong', { n: tong }) }}</span>
          <span v-if="props.xemTruoc.soDuSauDon != null" class="tabular-nums" :class="props.xemTruoc.soDuSauDon < 0 ? 'text-danger-fg' : 'text-fg-muted'">
            {{ t('donTu.xemTruoc.soDuSau', { n: dinhDangSo(props.xemTruoc.soDuSauDon) }) }}
          </span>
          <span class="text-fg-muted">
            {{ t('donTu.xemTruoc.duyet') }}: {{ props.xemTruoc.canDuyetCap2 ? t('donTu.xemTruoc.cap2') : t('donTu.xemTruoc.cap1') }}
          </span>
        </p>
      </template>
      <div v-if="canhBao.length" class="mt-3 flex flex-col gap-2">
        <WinInfoBar v-for="(c, i) in canhBao" :key="i" severity="warning" :message="c" />
      </div>
    </template>
  </section>
</template>
