<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinCard } from '@/components/ui'
import type { PhuLucChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangPhanTram, dinhDangTien } from '@/utils/dinhDang'

/**
 * Bảng "Trước phụ lục → Theo phụ lục" (05 §3.11, tab Thông tin): lương CB / HQ / thỏa thuận / đóng BH và từng phụ cấp
 * thay đổi. Mức cũ = lương áp dụng ngày trước hiệu lực (`apDungTruoc`); ô mới trống = không đổi; phụ cấp 0 = bỏ.
 */
const props = defineProps<{ phuLuc: PhuLucChiTietFieldsFragment }>()
const { t } = useI18n()

interface Dong { nhan: string; cu: string; moi: string; doi: boolean }

const muc = (soTien: number | null | undefined, tyLe: number | null | undefined) =>
  tyLe != null ? dinhDangPhanTram(tyLe / 100) : soTien != null ? dinhDangTien(soTien) : '—'

const dong = computed<Dong[]>(() => {
  const pl = props.phuLuc
  const cu = pl.apDungTruoc
  const coBan = pl.luongCoBanMoi ?? cu?.luongCoBan
  const hieuQua = pl.luongHieuQuaMoi ?? cu?.luongHieuQua
  const luong = (nhan: string, giaCu: number | undefined, giaMoi: number | null | undefined): Dong => ({
    nhan: t(`phuLuc.truong.${nhan}`),
    cu: giaCu != null ? dinhDangTien(giaCu) : '—',
    moi: giaMoi != null ? dinhDangTien(giaMoi) : t('phuLuc.chiTiet.khongDoi'),
    doi: giaMoi != null && giaMoi !== giaCu,
  })
  const thoaThuanMoi = coBan != null && hieuQua != null ? coBan + hieuQua : null
  const ds: Dong[] = [
    luong('luongCoBan', cu?.luongCoBan, pl.luongCoBanMoi),
    luong('luongHieuQua', cu?.luongHieuQua, pl.luongHieuQuaMoi),
    luong('luongThoaThuan', cu?.luongThoaThuan,
      pl.luongCoBanMoi != null || pl.luongHieuQuaMoi != null ? thoaThuanMoi : null),
    luong('luongDongBaoHiem', cu?.luongDongBaoHiem, pl.luongDongBaoHiemMoi),
  ]
  for (const p of pl.phuCapDeXuat) {
    const truoc = cu?.phuCap.find((x) => x.loaiPhuCapId === p.loaiPhuCapId)
    const bo = (p.soTienMoi ?? p.tyLeMoi ?? 0) === 0
    ds.push({
      nhan: p.tenLoaiPhuCap,
      cu: truoc ? muc(truoc.soTien, truoc.tyLe) : '—',
      moi: bo ? t('phuLuc.chiTiet.bo') : muc(p.soTienMoi, p.tyLeMoi),
      doi: true,
    })
  }
  return ds
})
</script>

<template>
  <WinCard :title="t('phuLuc.chiTiet.dieuChinh')" padding="sm">
    <table class="w-full text-sm">
      <thead>
        <tr class="text-left text-xs text-fg-muted">
          <th scope="col" class="px-1 py-1.5 font-medium" />
          <th scope="col" class="px-1 py-1.5 text-right font-medium">{{ t('phuLuc.chiTiet.cu') }}</th>
          <th scope="col" class="px-1 py-1.5 text-right font-medium">{{ t('phuLuc.chiTiet.moi') }}</th>
        </tr>
      </thead>
      <tbody class="divide-y divide-stroke">
        <tr v-for="d in dong" :key="d.nhan">
          <th scope="row" class="px-1 py-2 text-left font-normal text-fg">{{ d.nhan }}</th>
          <td class="px-1 py-2 text-right tabular-nums text-fg-muted">{{ d.cu }}</td>
          <td class="px-1 py-2 text-right tabular-nums" :class="d.doi ? 'font-semibold text-fg' : 'text-fg-muted'">{{ d.moi }}</td>
        </tr>
      </tbody>
    </table>
    <p v-if="props.phuLuc.noiDung" class="mt-3 whitespace-pre-line border-t border-stroke px-1 pt-3 text-sm text-fg">
      {{ props.phuLuc.noiDung }}
    </p>
  </WinCard>
</template>
