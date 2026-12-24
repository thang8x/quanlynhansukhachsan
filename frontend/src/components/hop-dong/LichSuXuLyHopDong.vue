<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import type { HopDongChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgayGio } from '@/utils/dinhDang'

/** Lịch sử xử lý HĐ (05 §3.2) – mới nhất ở trên; ý kiến / lý do hiển thị dưới dòng hành động. */
const props = defineProps<{ lichSu: HopDongChiTietFieldsFragment['lichSuXuLy'] }>()
const { t } = useI18n()
</script>

<template>
  <section class="win-layer flex flex-col gap-3 p-4">
    <h2 class="text-base font-semibold text-fg">{{ t('hopDong.lichSu.tieuDe') }}</h2>
    <p v-if="!props.lichSu.length" class="text-sm text-fg-muted">{{ t('hopDong.lichSu.rong') }}</p>
    <ol v-else class="flex flex-col">
      <li v-for="l in [...props.lichSu].reverse()" :key="l.id" class="flex gap-3 border-l-2 border-stroke pb-3 pl-3 last:pb-0">
        <div class="flex min-w-0 flex-col gap-0.5">
          <p class="text-sm">
            <span class="font-semibold text-fg">{{ t(`hopDong.lichSu.${l.hanhDong}`) }}</span>
            <span v-if="l.nguoiThucHien" class="text-fg-muted"> – {{ l.nguoiThucHien }}</span>
          </p>
          <p class="text-xs tabular-nums text-fg-muted">{{ dinhDangNgayGio(l.thoiDiem) }}</p>
          <p v-if="l.yKien" class="text-sm whitespace-pre-line text-fg">{{ l.yKien }}</p>
        </div>
      </li>
    </ol>
  </section>
</template>
