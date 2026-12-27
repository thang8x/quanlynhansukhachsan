<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinCard, WinNumberBox } from '@/components/ui'
import type { MuaKinhDoanhFieldsFragment } from '@/graphql/generated/graphql'
import { COT_KE_HOACH, khoaKeHoach, muaCuaNgay, oKeHoachSai, type BangNhapKeHoach } from '@/utils/dinhBienMua'

/** Lưới tháng một loại (kế hoạch / thực tế): mỗi ngày một dòng, nhập trực tiếp; ô sai viền đỏ. Cột mùa tra theo BR-MUA-01. */
const props = defineProps<{ ngays: readonly string[]; laThucTe: boolean; mua: readonly MuaKinhDoanhFieldsFragment[]; suaDuoc: boolean }>()
const nhap = defineModel<BangNhapKeHoach>({ required: true })
const { t, locale } = useI18n()

const thu = (iso: string) => new Intl.DateTimeFormat(locale.value, { weekday: 'short', timeZone: 'UTC' })
  .format(new Date(`${iso}T00:00:00Z`))
const cuoiTuan = (iso: string) => [0, 6].includes(new Date(`${iso}T00:00:00Z`).getUTCDay())
const dong = computed(() => props.ngays.map((ngay) => {
  const k = khoaKeHoach(ngay, props.laThucTe)
  if (!nhap.value[k]) nhap.value[k] = { soPhongBan: '', soPhongTra: '', soKhach: '', soSuatAn: '' }
  return { ngay, k, mua: muaCuaNgay(props.mua, ngay) }
}))
</script>

<template>
  <WinCard padding="none" class="overflow-x-auto">
    <table class="w-full text-sm">
      <caption class="sr-only">{{ t('dinhBienMua.keHoach.bieuDo.bangSo') }}</caption>
      <thead>
        <tr class="border-b border-stroke bg-subtle text-left text-xs font-semibold text-fg-muted">
          <th scope="col" class="w-32 px-4 py-2">{{ t('dinhBienMua.keHoach.cot.ngay') }}</th>
          <th scope="col" class="w-40 px-4 py-2">{{ t('dinhBienMua.keHoach.cot.mua') }}</th>
          <th v-for="c in COT_KE_HOACH" :key="c" scope="col" class="px-4 py-2 text-right">{{ t(`dinhBienMua.keHoach.cot.${c}`) }}</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="d in dong" :key="d.k" class="border-b border-stroke last:border-b-0" :class="cuoiTuan(d.ngay) ? 'bg-subtle/60' : ''">
          <th scope="row" class="px-4 py-1 text-left font-normal tabular-nums">
            <span class="font-semibold">{{ d.ngay.slice(8, 10) }}</span>
            <span class="ml-1.5 text-xs text-fg-muted">{{ thu(d.ngay) }}</span>
          </th>
          <td class="px-4 py-1">
            <span v-if="d.mua" class="inline-flex items-center gap-1.5 text-xs">
              <span class="size-2 rounded-full" :style="{ backgroundColor: d.mua.mauHienThi || 'var(--color-accent)' }" />{{ d.mua.ten }}
            </span>
          </td>
          <td v-for="c in COT_KE_HOACH" :key="c" class="px-2 py-1">
            <WinNumberBox
              v-model="nhap[d.k]![c]" :aria-label="`${d.ngay} – ${t(`dinhBienMua.keHoach.cot.${c}`)}`" :min="0" :max="1000000"
              :readonly="!suaDuoc" :error="c === 'soPhongBan' && oKeHoachSai(nhap[d.k]!) ? t('dinhBienMua.keHoach.soSai') : undefined"
              class="ml-auto w-32"
            />
          </td>
        </tr>
      </tbody>
    </table>
  </WinCard>
</template>
