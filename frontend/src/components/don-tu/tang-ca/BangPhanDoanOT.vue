<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Moon } from 'lucide-vue-next'
import { useMoTaDon } from '@/composables/useMoTaDon'
import type { LoaiOt, PhanDoanOtFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangSo } from '@/utils/dinhDang'
import { gioCuaThoiDiem, gioQuyDoiDoan, heSoPhanTram, tongPhanDoan } from '@/utils/phieuOT'

/**
 * Phân đoạn OT (module-4/05 §3.4–§3.5) – dùng ở xem trước, drawer, chi tiết và hộp thoại xác nhận giờ.
 * Trên cùng là dải thời gian: mỗi đoạn một khối rộng theo số giờ, màu theo loại ngày, đoạn đêm tô đậm.
 * Bên dưới là bảng: ngày lịch, khoảng giờ, loại ngày, giờ, hệ số, giờ × hệ số và dòng tổng.
 */
const props = defineProps<{ doan: readonly PhanDoanOtFieldsFragment[]; gon?: boolean }>()
const { t } = useI18n()
const { ngayCoThu } = useMoTaDon()
const tong = computed(() => tongPhanDoan(props.doan))

const MAU: Record<LoaiOt, { ngay: string; dem: string }> = {
  NGAY_THUONG: { ngay: 'bg-accent-soft text-accent', dem: 'bg-accent text-fg-on-accent' },
  NGAY_NGHI_TUAN: { ngay: 'bg-info-bg text-info-fg', dem: 'bg-info-fg text-fg-on-accent' },
  NGAY_LE: { ngay: 'bg-brass-bg text-brass-fg', dem: 'bg-brass text-fg-on-accent' },
}
const mau = (d: PhanDoanOtFieldsFragment) => (d.laDem ? MAU[d.loaiNgay].dem : MAU[d.loaiNgay].ngay)
const khoang = (d: PhanDoanOtFieldsFragment) => {
  const den = gioCuaThoiDiem(d.denLuc)
  return `${gioCuaThoiDiem(d.tuLuc)}–${den === '00:00' ? '24:00' : den}`
}
const moTa = (d: PhanDoanOtFieldsFragment) =>
  `${ngayCoThu(d.ngayLich)} ${khoang(d)} · ${t(`tangCa.loaiNgay.${d.loaiNgay}`)}${d.laDem ? ` · ${t('tangCa.phanDoan.dem')}` : ''} · ${dinhDangSo(d.soGio)}h × ${heSoPhanTram(d.heSo)}%`
</script>

<template>
  <p v-if="!props.doan.length" class="text-sm text-fg-muted">{{ t('tangCa.phanDoan.rong') }}</p>
  <div v-else class="flex flex-col gap-3">
    <ol class="flex h-9 w-full gap-0.5 overflow-hidden rounded-md" :aria-label="t('tangCa.chiTiet.phanDoan')">
      <li
        v-for="(d, i) in props.doan" :key="i" class="flex min-w-0 items-center justify-center gap-1 px-1 text-[11px] font-semibold tabular-nums"
        :class="mau(d)" :style="{ flexGrow: d.soGio, flexBasis: 0 }" :title="moTa(d)"
      >
        <Moon v-if="d.laDem" :size="12" :stroke-width="1.75" aria-hidden="true" class="shrink-0" />
        <span class="truncate">{{ heSoPhanTram(d.heSo) }}%</span>
        <span class="sr-only">{{ moTa(d) }}</span>
      </li>
    </ol>

    <table v-if="!props.gon" class="w-full text-sm">
      <thead>
        <tr class="border-b border-stroke text-left text-xs text-fg-muted">
          <th scope="col" class="py-1.5 pr-3 font-semibold">{{ t('tangCa.phanDoan.ngay') }}</th>
          <th scope="col" class="py-1.5 pr-3 font-semibold">{{ t('tangCa.phanDoan.khoang') }}</th>
          <th scope="col" class="py-1.5 pr-3 font-semibold">{{ t('tangCa.phanDoan.loaiNgay') }}</th>
          <th scope="col" class="py-1.5 pr-3 text-right font-semibold">{{ t('tangCa.phanDoan.gio') }}</th>
          <th scope="col" class="py-1.5 pr-3 text-right font-semibold">{{ t('tangCa.phanDoan.heSo') }}</th>
          <th scope="col" class="py-1.5 text-right font-semibold">{{ t('tangCa.phanDoan.quyDoi') }}</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="(d, i) in props.doan" :key="i" class="border-b border-stroke/60">
          <td class="py-1.5 pr-3 text-fg">{{ ngayCoThu(d.ngayLich) }}</td>
          <td class="py-1.5 pr-3 tabular-nums text-fg">{{ khoang(d) }}</td>
          <td class="py-1.5 pr-3">
            <span class="inline-flex items-center gap-1.5">
              <span class="size-2 rounded-sm" :class="mau(d)" aria-hidden="true" />
              {{ t(`tangCa.loaiNgay.${d.loaiNgay}`) }}<span v-if="d.laDem" class="text-fg-muted">· {{ t('tangCa.phanDoan.dem') }}</span>
            </span>
          </td>
          <td class="py-1.5 pr-3 text-right tabular-nums">{{ dinhDangSo(d.soGio) }}</td>
          <td class="py-1.5 pr-3 text-right tabular-nums">{{ heSoPhanTram(d.heSo) }}%</td>
          <td class="py-1.5 text-right tabular-nums">{{ dinhDangSo(gioQuyDoiDoan(d)) }}</td>
        </tr>
      </tbody>
      <tfoot>
        <tr class="font-semibold text-fg">
          <th scope="row" colspan="3" class="py-1.5 pr-3 text-left">{{ t('tangCa.phanDoan.tong') }}</th>
          <td class="py-1.5 pr-3 text-right tabular-nums">{{ dinhDangSo(tong.soGio) }}</td>
          <td />
          <td class="py-1.5 text-right tabular-nums">{{ dinhDangSo(tong.gioQuyDoi) }}</td>
        </tr>
      </tfoot>
    </table>
  </div>
</template>
