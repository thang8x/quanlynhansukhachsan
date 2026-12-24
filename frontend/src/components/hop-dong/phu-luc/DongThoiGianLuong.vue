<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { RouterLink } from 'vue-router'
import { TrendingUp } from 'lucide-vue-next'
import { WinCard, WinSkeleton } from '@/components/ui'
import { useLuongApDungTheoKhoang } from '@/composables/usePhuLuc'
import { dinhDangNgay, dinhDangTien, sangLocalDate } from '@/utils/dinhDang'
import { khoangLuongApDung } from '@/utils/formPhuLuc'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Dòng thời gian lương áp dụng của NV trên chi tiết HĐ (analyze/luong-ap-dung API-LG-002): mỗi đoạn một mức
 * (HĐ gốc + phụ lục hiệu lực), mới nhất trên cùng. Chỉ hiện khi người xem được xem lương (component cha quyết định).
 */
const props = defineProps<{
  nhanVienId: number
  hopDong: { ngayHieuLuc: string; ngayHetHan?: string | null; ngayChamDut?: string | null }
}>()
const { t } = useI18n()
const khoang = computed(() => khoangLuongApDung(props.hopDong, sangLocalDate(new Date())))
const { doan, loading, error } = useLuongApDungTheoKhoang(
  () => props.nhanVienId, () => khoang.value?.tuNgay ?? '', () => khoang.value?.denNgay ?? '', () => khoang.value !== null,
)
const dsDoan = computed(() => [...doan.value].reverse())
</script>

<template>
  <WinCard v-if="khoang" :title="t('phuLuc.dongThoiGian.tieuDe')" :icon="TrendingUp" padding="sm">
    <WinSkeleton v-if="loading && dsDoan.length === 0" class="h-16 w-full" />
    <p v-else-if="error" class="px-1 py-2 text-sm text-danger-fg">{{ chuanHoaLoi(error).message }}</p>
    <p v-else-if="dsDoan.length === 0" class="px-1 py-2 text-sm text-fg-muted">{{ t('phuLuc.dongThoiGian.rong') }}</p>
    <ol v-else class="flex flex-col divide-y divide-stroke">
      <li v-for="d in dsDoan" :key="d.tuNgay" class="flex flex-col gap-0.5 px-1 py-2.5">
        <div class="flex items-baseline justify-between gap-2">
          <span class="text-xs text-fg-muted tabular-nums">
            {{ t('phuLuc.dongThoiGian.khoang', { tu: dinhDangNgay(d.tuNgay), den: dinhDangNgay(d.denNgay) }) }}
          </span>
          <span class="text-sm font-semibold tabular-nums text-fg">{{ dinhDangTien(d.luong.luongThoaThuan) }}</span>
        </div>
        <div class="flex items-baseline justify-between gap-2 text-xs text-fg-muted">
          <span class="tabular-nums">
            {{ t('phuLuc.truong.luongCoBan') }} {{ dinhDangTien(d.luong.luongCoBan) }} ·
            {{ t('phuLuc.truong.luongHieuQua') }} {{ dinhDangTien(d.luong.luongHieuQua) }}
            <template v-if="d.luong.phuCap.length"> · {{ t('phuLuc.dongThoiGian.soPhuCap', { n: d.luong.phuCap.length }) }}</template>
          </span>
          <RouterLink
            v-if="d.luong.phuLucNguon" :to="{ name: 'nhan-su.hop-dong.phu-luc.chi-tiet', params: { id: d.luong.phuLucNguon.id } }"
            class="shrink-0 font-mono text-accent hover:underline"
          >
            {{ d.luong.phuLucNguon.soPhuLuc }}
          </RouterLink>
          <span v-else class="shrink-0">{{ t('phuLuc.dongThoiGian.theoHd') }}</span>
        </div>
      </li>
    </ol>
  </WinCard>
</template>
