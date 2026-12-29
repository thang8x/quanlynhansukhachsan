<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import type { BangLuongFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgayGio, dinhDangSo, dinhDangTien } from '@/utils/dinhDang'

/**
 * Thẻ tổng của bảng lương (module-6/05 §3.2): Số NV · Tổng TN · BH NLĐ · Thuế TNCN · Thực lĩnh.
 * Thực lĩnh là con số duy nhất được nhấn (viền trái accent, chữ lớn); kỳ CHI_RIENG thêm dòng SVC chi riêng.
 */
const props = defineProps<{ bang: BangLuongFieldsFragment }>()
const { t } = useI18n()

const phu = computed(() => [
  { khoa: 'soNhanVien', giaTri: dinhDangSo(props.bang.soNhanVien) },
  { khoa: 'tongThuNhap', giaTri: dinhDangTien(props.bang.tongThuNhap) },
  { khoa: 'baoHiem', giaTri: dinhDangTien(props.bang.tongBaoHiemNLD) },
  { khoa: 'thue', giaTri: dinhDangTien(props.bang.tongThueTNCN) },
])
</script>

<template>
  <section class="grid gap-3 sm:grid-cols-2 xl:grid-cols-[repeat(4,minmax(0,1fr))_minmax(0,1.4fr)]" :aria-label="t('bangLuong.the.thucLinh')">
    <div v-for="x in phu" :key="x.khoa" class="rounded-lg border border-stroke bg-card px-4 py-3 shadow-card">
      <p class="text-xs text-fg-muted">{{ t(`bangLuong.the.${x.khoa}`) }}</p>
      <p class="mt-1 text-lg font-semibold tabular-nums text-fg">{{ x.giaTri }}</p>
    </div>
    <div class="relative overflow-hidden rounded-lg border border-stroke bg-card px-4 py-3 shadow-card sm:col-span-2 xl:col-span-1">
      <span class="absolute inset-y-3 left-0 w-[3px] rounded-full bg-accent" aria-hidden="true" />
      <p class="text-xs font-medium text-accent">{{ t('bangLuong.the.thucLinh') }}</p>
      <p class="mt-0.5 text-2xl font-semibold tabular-nums tracking-tight text-fg">{{ dinhDangTien(bang.tongThucLinh) }}</p>
      <p v-if="bang.hinhThucChiSVC === 'CHI_RIENG'" class="mt-0.5 text-xs text-fg-muted tabular-nums">
        {{ t('bangLuong.the.svcChiRieng') }}: {{ dinhDangTien(bang.tongSVCChiRieng) }}
      </p>
      <p v-if="bang.thoiDiemTinh" class="mt-0.5 text-xs text-fg-muted">
        {{ t('bangLuong.the.tinhLuc', { thoiDiem: dinhDangNgayGio(bang.thoiDiemTinh) }) }}
      </p>
    </div>
  </section>
</template>
