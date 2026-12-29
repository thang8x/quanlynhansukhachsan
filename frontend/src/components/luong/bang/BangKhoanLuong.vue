<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import type { ChiTietBangLuongFieldsFragment } from '@/graphql/generated/graphql'
import { useHienThiLuong } from '@/composables/useHienThiLuong'
import { dinhDangSo, dinhDangTien } from '@/utils/dinhDang'

/** Bảng khoản của một nhóm (Thu nhập / Khấu trừ) trong drawer chi tiết: Khoản | SL | Đơn giá | Hệ số | Số tiền, ghi chú dòng phụ. */
type Khoan = ChiTietBangLuongFieldsFragment['khoan'][number]
const props = defineProps<{ tieuDe: string; ds: readonly Khoan[]; tong: number; am?: boolean }>()
const { t } = useI18n()
const { tenKhoan } = useHienThiLuong()
const so = (v: number | null | undefined) => (v == null ? '' : dinhDangSo(v))
</script>

<template>
  <section class="flex flex-col gap-1.5">
    <h3 class="text-sm font-semibold text-fg">{{ props.tieuDe }}</h3>
    <p v-if="!props.ds.length" class="text-sm text-fg-muted">{{ t('bangLuong.chiTiet.khongCoKhoan') }}</p>
    <table v-else class="w-full text-sm">
      <thead>
        <tr class="border-b border-stroke text-xs text-fg-muted">
          <th scope="col" class="py-1.5 text-left font-medium">{{ t('bangLuong.chiTiet.khoan.khoan') }}</th>
          <th scope="col" class="py-1.5 text-right font-medium">{{ t('bangLuong.chiTiet.khoan.soLuong') }}</th>
          <th scope="col" class="py-1.5 text-right font-medium">{{ t('bangLuong.chiTiet.khoan.donGia') }}</th>
          <th scope="col" class="py-1.5 text-right font-medium">{{ t('bangLuong.chiTiet.khoan.heSo') }}</th>
          <th scope="col" class="py-1.5 text-right font-medium">{{ t('bangLuong.chiTiet.khoan.soTien') }}</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="k in props.ds" :key="k.ma" class="border-b border-stroke align-top last:border-0">
          <td class="py-1.5 pr-2">
            <span class="text-fg">{{ tenKhoan(k.ma, k.ten) }}</span>
            <span v-if="k.ghiChu" class="block text-xs text-fg-muted">{{ k.ghiChu }}</span>
          </td>
          <td class="py-1.5 text-right tabular-nums text-fg-muted">{{ so(k.soLuong) }}</td>
          <td class="py-1.5 text-right tabular-nums text-fg-muted">{{ k.donGia == null ? '' : dinhDangTien(k.donGia) }}</td>
          <td class="py-1.5 text-right tabular-nums text-fg-muted">{{ k.heSo == null ? '' : `${dinhDangSo(k.heSo)}%` }}</td>
          <td class="py-1.5 text-right font-medium tabular-nums text-fg">{{ props.am ? '−' : '' }}{{ dinhDangTien(k.soTien) }}</td>
        </tr>
      </tbody>
      <tfoot>
        <tr class="border-t border-stroke-strong">
          <th scope="row" colspan="4" class="py-1.5 text-left font-semibold text-fg">{{ props.tieuDe }}</th>
          <td class="py-1.5 text-right font-semibold tabular-nums text-fg">{{ props.am ? '−' : '' }}{{ dinhDangTien(props.tong) }}</td>
        </tr>
      </tfoot>
    </table>
  </section>
</template>
