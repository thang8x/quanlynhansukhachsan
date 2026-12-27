<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { RouterLink } from 'vue-router'
import { CheckCircle2, CircleX, TriangleAlert } from 'lucide-vue-next'
import { WinSkeleton } from '@/components/ui'
import { type DieuKien, khoaMa, noiXuLyDieuKien } from '@/utils/bangCong'

/**
 * Khối "Điều kiện chốt" (module-5/05 §3.10, 02 §7.3): chỉ liệt kê điều kiện chưa đạt; mỗi dòng dẫn tới nơi xử lý
 * (hàng chờ duyệt, tab Đối soát…). Chặn ⇒ đỏ, cảnh báo ⇒ vàng; nhãn chữ đi kèm màu.
 */
const props = defineProps<{ dieuKien: readonly DieuKien[]; loading: boolean }>()
const emit = defineEmits<{ doiSoat: [] }>()
const { t, te } = useI18n()

const chuaDat = computed(() => props.dieuKien.filter((x) => !x.dat)
  .map((x) => ({ ...x, noi: noiXuLyDieuKien(x.ma), nhan: nhan(x.ma) }))
  .sort((a, b) => Number(b.chan) - Number(a.chan)))

function nhan(ma: string): string {
  const khoa = ma.startsWith('DS-') ? `bangCong.doiSoat.ma.${khoaMa(ma)}` : `bangCong.dieuKien.${ma}`
  return te(khoa) ? t(khoa) : ma
}
</script>

<template>
  <section class="win-layer flex flex-col" :aria-label="t('bangCong.dieuKien.tieuDe')">
    <h2 class="border-b border-stroke px-4 py-3 text-sm font-semibold text-fg">{{ t('bangCong.dieuKien.tieuDe') }}</h2>
    <WinSkeleton v-if="props.loading && !props.dieuKien.length" class="m-4 h-24" />
    <p v-else-if="!chuaDat.length" class="flex items-center gap-2 px-4 py-3 text-sm text-success-fg">
      <CheckCircle2 class="size-4" :stroke-width="1.75" aria-hidden="true" />{{ t('bangCong.dieuKien.xong') }}
    </p>
    <ul v-else class="flex flex-col gap-1 p-2">
      <li v-for="d in chuaDat" :key="d.ma">
        <component
          :is="d.noi && d.noi !== 'doi-soat' ? RouterLink : 'button'" v-bind="d.noi && d.noi !== 'doi-soat' ? { to: d.noi } : { type: 'button' }"
          class="flex w-full items-start gap-2 rounded-md px-2 py-1.5 text-left text-sm hover:bg-subtle-hover"
          :class="{ 'cursor-default hover:bg-transparent': !d.noi }"
          @click="d.noi === 'doi-soat' && emit('doiSoat')"
        >
          <CircleX v-if="d.chan" class="mt-0.5 size-4 shrink-0 text-danger-fg" :stroke-width="1.75" aria-hidden="true" />
          <TriangleAlert v-else class="mt-0.5 size-4 shrink-0 text-warning-fg" :stroke-width="1.75" aria-hidden="true" />
          <span class="flex-1 text-fg">{{ d.nhan }}</span>
          <span class="tabular-nums font-semibold" :class="d.chan ? 'text-danger-fg' : 'text-warning-fg'">{{ d.soLuong }}</span>
          <span class="sr-only">{{ d.chan ? t('bangCong.dieuKien.chan') : t('bangCong.dieuKien.canhBao') }}</span>
        </component>
      </li>
    </ul>
  </section>
</template>
