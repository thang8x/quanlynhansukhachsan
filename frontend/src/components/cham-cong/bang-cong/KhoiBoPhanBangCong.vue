<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { CheckCircle2, TriangleAlert } from 'lucide-vue-next'
import { WinButton, WinEmptyState, WinSkeleton } from '@/components/ui'
import type { TrangThaiBangCongKyFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgayGio } from '@/utils/dinhDang'

/**
 * Danh sách bộ phận × xác nhận (module-5/05 §3.10). TBP thấy bộ phận trong phạm vi và nút xác nhận khi kỳ mở;
 * bấm tên bộ phận ⇒ lọc bảng chi tiết theo bộ phận đó.
 */
type BoPhan = TrangThaiBangCongKyFieldsFragment['boPhan'][number]
const props = defineProps<{ boPhan: readonly BoPhan[]; loading: boolean; choXacNhan: boolean; boPhanChon: number | null }>()
const emit = defineEmits<{ xacNhan: [bp: BoPhan]; chon: [id: number] }>()
const { t } = useI18n()
</script>

<template>
  <section class="win-layer flex flex-col" :aria-label="t('bangCong.boPhan.tieuDe')">
    <h2 class="border-b border-stroke px-4 py-3 text-sm font-semibold text-fg">{{ t('bangCong.boPhan.tieuDe') }}</h2>
    <WinSkeleton v-if="props.loading && !props.boPhan.length" class="m-4 h-24" />
    <WinEmptyState v-else-if="!props.boPhan.length" compact :title="t('bangCong.boPhan.rong')" />
    <table v-else class="w-full border-separate border-spacing-0 text-sm">
      <thead>
        <tr class="text-xs font-semibold text-fg-muted">
          <th scope="col" class="border-b border-stroke bg-subtle px-4 py-2 text-left">{{ t('bangCong.boPhan.ten') }}</th>
          <th scope="col" class="w-16 border-b border-stroke bg-subtle px-2 py-2 text-right">{{ t('bangCong.boPhan.soNv') }}</th>
          <th scope="col" class="border-b border-stroke bg-subtle px-4 py-2 text-left">{{ t('bangCong.boPhan.xacNhan') }}</th>
          <th scope="col" class="w-24 border-b border-stroke bg-subtle px-4 py-2 text-right">{{ t('bangCong.boPhan.canhBao') }}</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="b in props.boPhan" :key="b.boPhan.id" :class="{ 'bg-accent-soft': props.boPhanChon === b.boPhan.id }">
          <td class="border-b border-stroke px-4 py-2">
            <button type="button" class="font-medium text-fg hover:text-accent hover:underline" @click="emit('chon', b.boPhan.id)">
              {{ b.boPhan.ten }}
            </button>
          </td>
          <td class="border-b border-stroke px-2 py-2 text-right tabular-nums">{{ b.soNhanVien }}</td>
          <td class="border-b border-stroke px-4 py-2">
            <span v-if="b.daXacNhan" class="flex items-center gap-1.5 text-success-fg">
              <CheckCircle2 class="size-4 shrink-0" :stroke-width="1.75" aria-hidden="true" />
              <span class="tabular-nums">
                {{ t('bangCong.boPhan.daXacNhan', { nguoi: b.nguoiXacNhan ?? '—', luc: dinhDangNgayGio(b.thoiDiemXacNhan) }) }}
              </span>
            </span>
            <span v-else class="flex flex-wrap items-center gap-2">
              <span class="text-fg-muted">{{ t('bangCong.boPhan.chuaXacNhan') }}</span>
              <WinButton v-if="props.choXacNhan" size="sm" @click="emit('xacNhan', b)">{{ t('bangCong.nut.xacNhan') }}</WinButton>
            </span>
          </td>
          <td class="border-b border-stroke px-4 py-2 text-right tabular-nums">
            <span v-if="b.soCanhBao > 0" class="inline-flex items-center gap-1 font-semibold text-warning-fg">
              {{ b.soCanhBao }}<TriangleAlert class="size-4" :stroke-width="1.75" :aria-label="t('bangCong.boPhan.canhBao')" />
            </span>
            <span v-else class="text-fg-subtle">0</span>
          </td>
        </tr>
      </tbody>
    </table>
  </section>
</template>
