<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { ArrowLeftRight, ArrowRight } from 'lucide-vue-next'
import ChipCa from '@/components/ca-lich/ChipCa.vue'
import type { DonDoiCaFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgay } from '@/utils/dinhDang'

/** Cặp ca trước → sau của một đơn đổi ca: "A · S 06/01 ⇄ B · C 06/01" hoặc "A · S 06/01 → B" (nhường). */
defineProps<{ don: DonDoiCaFieldsFragment }>()
const { t } = useI18n()
</script>

<template>
  <span class="inline-flex flex-wrap items-center gap-1.5 text-sm">
    <span class="text-fg">{{ don.nhanVien.hoTen }}</span>
    <ChipCa :ma="don.lichA.maCa" :mau="don.lichA.mauHienThi" />
    <span class="tabular-nums text-fg-muted">{{ dinhDangNgay(don.lichA.ngay) }}</span>
    <component
      :is="don.laNhuongCa ? ArrowRight : ArrowLeftRight" class="size-4 text-fg-muted" :stroke-width="1.75"
      :aria-label="don.laNhuongCa ? t('lich.doiCa.nhuongCho') : t('lich.doiCa.doiVoi')"
    />
    <span class="text-fg">{{ don.nhanVienNhan.hoTen }}</span>
    <template v-if="don.lichB">
      <ChipCa :ma="don.lichB.maCa" :mau="don.lichB.mauHienThi" />
      <span class="tabular-nums text-fg-muted">{{ dinhDangNgay(don.lichB.ngay) }}</span>
    </template>
  </span>
</template>
