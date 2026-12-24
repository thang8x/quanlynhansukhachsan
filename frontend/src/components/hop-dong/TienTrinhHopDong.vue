<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { Check } from 'lucide-vue-next'
import type { TrangThaiHopDong } from '@/graphql/generated/graphql'
import { dinhDangNgay } from '@/utils/dinhDang'
import { tienTrinhHopDong } from '@/utils/hopDong'

/**
 * Tiến trình hợp đồng Lập → Duyệt → Ký → Hiệu lực (05 §3.2). Bước xong ghi người + ngày lấy từ lịch sử xử lý;
 * bước hiện tại có vòng accent. HĐ đã hủy ⇒ mọi bước xám (lý do hủy hiển thị ở InfoBar riêng).
 */
const props = defineProps<{
  trangThai: TrangThaiHopDong
  lichSu?: readonly { hanhDong: string; thoiDiem: string; nguoiThucHien?: string | null }[]
  /** Bản gọn (drawer): bỏ dòng người / ngày. */
  gon?: boolean
}>()
const { t } = useI18n()
const buoc = computed(() => tienTrinhHopDong(props.trangThai, props.lichSu ?? []))
const daHuy = computed(() => props.trangThai === 'DA_HUY')
</script>

<template>
  <ol class="flex w-full items-start" :aria-label="t('hopDong.tienTrinh.tieuDe')">
    <li
      v-for="(b, i) in buoc" :key="b.buoc" class="relative flex min-w-0 flex-1 flex-col items-center gap-1 text-center"
      :aria-current="b.tinhTrang === 'hienTai' ? 'step' : undefined"
    >
      <!-- Đường nối tới bước trước: đậm khi bước này đã bắt đầu. -->
      <span
        v-if="i > 0" aria-hidden="true"
        class="absolute top-3 right-1/2 h-0.5 w-full -translate-y-1/2"
        :class="b.tinhTrang === 'cho' || daHuy ? 'bg-stroke' : 'bg-accent'"
      />
      <span
        class="relative z-[1] flex size-6 shrink-0 items-center justify-center rounded-full border-2 text-xs font-semibold tabular-nums"
        :class="{
          'border-accent bg-accent text-fg-on-accent': b.tinhTrang === 'xong',
          'border-accent bg-card text-accent ring-4 ring-accent-soft': b.tinhTrang === 'hienTai',
          'border-stroke-strong bg-card text-fg-subtle': b.tinhTrang === 'cho',
        }"
      >
        <Check v-if="b.tinhTrang === 'xong'" :size="14" :stroke-width="3" aria-hidden="true" />
        <template v-else>{{ i + 1 }}</template>
      </span>
      <span
        class="text-sm"
        :class="[
          b.tinhTrang === 'cho' ? 'text-fg-muted' : 'font-semibold text-fg',
          { 'line-through': daHuy },
        ]"
      >
        {{ t(`hopDong.tienTrinh.${b.buoc}`) }}
        <span class="sr-only">– {{ t(`hopDong.tienTrinh.${b.tinhTrang}`) }}</span>
      </span>
      <span v-if="!props.gon && b.thoiDiem" class="w-full truncate px-1 text-xs text-fg-muted" :title="b.nguoi ?? undefined">
        {{ b.nguoi ? `${b.nguoi}, ` : '' }}{{ dinhDangNgay(b.thoiDiem) }}
      </span>
    </li>
  </ol>
</template>
