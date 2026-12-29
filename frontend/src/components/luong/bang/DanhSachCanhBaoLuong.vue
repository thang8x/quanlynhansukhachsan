<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { OctagonAlert, TriangleAlert } from 'lucide-vue-next'
import { WinBadge } from '@/components/ui'
import type { CanhBaoLuongFieldsFragment } from '@/graphql/generated/graphql'
import { BIEN_THE_MUC, gomCanhBao } from '@/utils/bangLuong'

/**
 * Danh sách cảnh báo lương (CHAN / CANH_BAO) – nội dung dịch theo `maThongBao` (E9030…, W9030…), luôn icon + nhãn mức.
 * `gom` = gộp cùng mã (cảnh báo cấp bảng nhiều NV) kèm số lượng.
 */
const props = defineProps<{ ds: readonly CanhBaoLuongFieldsFragment[]; gom?: boolean }>()
const { t, te } = useI18n()

const dong = computed(() => props.gom
  ? gomCanhBao(props.ds)
  : [...props.ds].sort((a, b) => (a.muc === b.muc ? 0 : a.muc === 'CHAN' ? -1 : 1)).map((dau) => ({ dau, soLuong: 1 })))
const noiDung = (c: CanhBaoLuongFieldsFragment) => (te(`thongBao.${c.maThongBao}`) ? t(`thongBao.${c.maThongBao}`) : c.ma)
</script>

<template>
  <ul class="flex flex-col gap-1.5">
    <li
      v-for="x in dong" :key="`${x.dau.ma}:${x.dau.nhanVienId ?? ''}:${x.dau.chiTiet?.join('|') ?? ''}`"
      class="flex items-start gap-2 rounded-md border border-stroke px-3 py-2 text-sm"
      :class="x.dau.muc === 'CHAN' ? 'bg-danger-bg' : 'bg-warning-bg'"
    >
      <component
        :is="x.dau.muc === 'CHAN' ? OctagonAlert : TriangleAlert" class="mt-0.5 size-4 shrink-0" :stroke-width="1.75"
        :class="x.dau.muc === 'CHAN' ? 'text-danger-fg' : 'text-warning-fg'" aria-hidden="true"
      />
      <div class="min-w-0 flex-1">
        <p class="text-fg">{{ noiDung(x.dau) }}</p>
        <p v-if="!gom && x.dau.chiTiet?.length" class="mt-0.5 text-xs text-fg-muted tabular-nums">{{ x.dau.chiTiet.join(' · ') }}</p>
      </div>
      <WinBadge :variant="BIEN_THE_MUC[x.dau.muc]" size="sm">
        {{ t(`bangLuong.muc.${x.dau.muc}`) }}<template v-if="x.soLuong > 1"> × {{ x.soLuong }}</template>
      </WinBadge>
    </li>
  </ul>
</template>
