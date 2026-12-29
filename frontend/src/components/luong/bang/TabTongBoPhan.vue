<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinEmptyState } from '@/components/ui'
import type { BangLuongFieldsFragment } from '@/graphql/generated/graphql'
import { tyTrong } from '@/utils/bangLuong'
import { dinhDangPhanTram, dinhDangSo, dinhDangTien } from '@/utils/dinhDang'

/**
 * Tab "Tổng bộ phận" (module-6/05 §3.2): bảng số liệu là chính; cột tỷ trọng thực lĩnh có thanh ngang mảnh một màu
 * (accent) + nhãn phần trăm – không mã hóa chỉ bằng màu, không trục kép. Sắp giảm dần theo thực lĩnh.
 */
const props = defineProps<{ bang: BangLuongFieldsFragment }>()
const { t } = useI18n()

const dong = computed(() => [...props.bang.tongTheoBoPhan]
  .sort((a, b) => b.tongThucLinh - a.tongThucLinh)
  .map((x) => ({ ...x, tyTrong: tyTrong(x.tongThucLinh, props.bang.tongThucLinh) })))
</script>

<template>
  <WinEmptyState v-if="!dong.length" compact :title="t('bangLuong.rong')" />
  <div v-else class="overflow-x-auto rounded-lg border border-stroke bg-card shadow-card">
    <table class="w-full text-sm">
      <caption class="sr-only">{{ t('bangLuong.tongBoPhan.tieuDe') }}</caption>
      <thead>
        <tr class="border-b border-stroke bg-subtle text-xs text-fg-muted">
          <th scope="col" class="px-4 py-2 text-left font-semibold">{{ t('bangLuong.tongBoPhan.cot.boPhan') }}</th>
          <th scope="col" class="px-4 py-2 text-right font-semibold">{{ t('bangLuong.tongBoPhan.cot.soNhanVien') }}</th>
          <th scope="col" class="px-4 py-2 text-right font-semibold">{{ t('bangLuong.tongBoPhan.cot.tongThuNhap') }}</th>
          <th scope="col" class="px-4 py-2 text-right font-semibold">{{ t('bangLuong.tongBoPhan.cot.tongThucLinh') }}</th>
          <th scope="col" class="w-[28%] px-4 py-2 text-left font-semibold">{{ t('bangLuong.tongBoPhan.cot.tyTrong') }}</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="x in dong" :key="x.boPhanId" class="border-b border-stroke transition-colors duration-150 last:border-0 hover:bg-subtle-hover">
          <th scope="row" class="px-4 py-2 text-left font-normal text-fg">{{ x.tenBoPhan }}</th>
          <td class="px-4 py-2 text-right tabular-nums">{{ dinhDangSo(x.soNhanVien) }}</td>
          <td class="px-4 py-2 text-right tabular-nums">{{ dinhDangTien(x.tongThuNhap) }}</td>
          <td class="px-4 py-2 text-right font-semibold tabular-nums">{{ dinhDangTien(x.tongThucLinh) }}</td>
          <td class="px-4 py-2">
            <div class="flex items-center gap-2">
              <div class="h-2 flex-1 rounded-full bg-subtle-hover" aria-hidden="true">
                <div class="h-2 rounded-full bg-accent" :style="{ width: `${x.tyTrong * 100}%` }" />
              </div>
              <span class="w-14 text-right text-xs tabular-nums text-fg-muted">{{ dinhDangPhanTram(x.tyTrong) }}</span>
            </div>
          </td>
        </tr>
      </tbody>
      <tfoot>
        <tr class="border-t border-stroke-strong font-semibold">
          <th scope="row" class="px-4 py-2 text-left">{{ t('bangLuong.tongBoPhan.tongCong') }}</th>
          <td class="px-4 py-2 text-right tabular-nums">{{ dinhDangSo(bang.soNhanVien) }}</td>
          <td class="px-4 py-2 text-right tabular-nums">{{ dinhDangTien(bang.tongThuNhap) }}</td>
          <td class="px-4 py-2 text-right tabular-nums">{{ dinhDangTien(bang.tongThucLinh) }}</td>
          <td />
        </tr>
      </tfoot>
    </table>
  </div>
</template>
