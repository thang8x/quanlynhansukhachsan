<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { CalendarClock, Hourglass, Sun } from 'lucide-vue-next'
import type { SoDuNghiFieldsFragment } from '@/graphql/generated/graphql'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'

/**
 * Thẻ số dư (module-4/05 §3.1): phép năm (thanh đã dùng / chờ duyệt / còn), phép tồn năm trước kèm hạn, nghỉ bù
 * kèm phần sắp hết hạn. Dùng ở "Đơn của tôi" và trang chi tiết số dư của NV.
 */
const props = defineProps<{ soDu: SoDuNghiFieldsFragment; homNay: string }>()
const { t } = useI18n()

const tong = computed(() => Math.max(props.soDu.daCap, props.soDu.dinhMuc, 0.01))
const phanTram = (so: number) => `${String(Math.min(100, Math.max(0, (so / tong.value) * 100)))}%`
const tonHetHan = computed(() => props.soDu.hanTon != null && props.soDu.hanTon < props.homNay)
/** Hạn sớm nhất của nguồn nghỉ bù còn giờ – mốc của dòng "sắp hết hạn". */
const hanBuSomNhat = computed(() =>
  props.soDu.nguonNghiBu.filter((n) => n.conLai > 0).map((n) => n.hanDung).sort()[0] ?? null)
</script>

<template>
  <div class="grid gap-3 md:grid-cols-3">
    <section class="win-layer flex flex-col gap-3 p-4" :aria-label="t('soDu.the.phepNam', { nam: props.soDu.namPhep })">
      <h2 class="flex items-center gap-2 text-sm font-semibold text-fg-muted">
        <Sun class="size-4 text-accent" :stroke-width="1.75" aria-hidden="true" />
        {{ t('soDu.the.phepNam', { nam: props.soDu.namPhep }) }}
      </h2>
      <p class="flex items-baseline gap-1.5">
        <span class="text-3xl font-semibold tabular-nums text-fg">{{ dinhDangSo(props.soDu.conLai) }}</span>
        <span class="text-sm text-fg-muted">/ {{ t('soDu.donVi.ngay', { n: dinhDangSo(props.soDu.daCap) }) }}</span>
      </p>
      <div class="flex h-2 overflow-hidden rounded-full bg-subtle" role="presentation">
        <span class="bg-accent" :style="{ width: phanTram(props.soDu.daDung) }" />
        <span class="the-so-du__cho bg-accent/40" :style="{ width: phanTram(props.soDu.choDuyet) }" />
      </div>
      <dl class="flex flex-wrap gap-x-4 gap-y-1 text-xs text-fg-muted">
        <div class="flex items-center gap-1.5">
          <span class="size-2 rounded-full bg-accent" aria-hidden="true" />
          <dt class="sr-only">{{ t('soDu.danhSach.cot.daDung') }}</dt>
          <dd class="tabular-nums">{{ t('soDu.the.daDung', { n: dinhDangSo(props.soDu.daDung) }) }}</dd>
        </div>
        <div class="flex items-center gap-1.5">
          <span class="size-2 rounded-full bg-accent/40" aria-hidden="true" />
          <dt class="sr-only">{{ t('soDu.danhSach.cot.choDuyet') }}</dt>
          <dd class="tabular-nums">{{ t('soDu.the.choDuyet', { n: dinhDangSo(props.soDu.choDuyet) }) }}</dd>
        </div>
        <div v-if="props.soDu.daCap < props.soDu.dinhMuc" class="tabular-nums">
          {{ t('soDu.danhSach.cot.dinhMuc') }} {{ dinhDangSo(props.soDu.dinhMuc) }}
        </div>
      </dl>
    </section>

    <section class="win-layer flex flex-col gap-3 p-4" :aria-label="t('soDu.the.ton', { nam: props.soDu.namPhep - 1 })">
      <h2 class="flex items-center gap-2 text-sm font-semibold text-fg-muted">
        <CalendarClock class="size-4 text-brass" :stroke-width="1.75" aria-hidden="true" />
        {{ t('soDu.the.ton', { nam: props.soDu.namPhep - 1 }) }}
      </h2>
      <template v-if="props.soDu.tonNamTruoc > 0 && props.soDu.hanTon">
        <p
          class="text-3xl font-semibold tabular-nums"
          :class="tonHetHan ? 'text-fg-subtle line-through decoration-1' : 'text-fg'"
        >
          {{ dinhDangSo(props.soDu.tonNamTruoc) }}
        </p>
        <p class="text-xs" :class="tonHetHan ? 'text-fg-subtle' : 'text-fg-muted'">
          {{ t(tonHetHan ? 'soDu.the.tonHetHan' : 'soDu.the.tonCon', {
            n: dinhDangSo(props.soDu.tonNamTruoc), ngay: dinhDangNgay(props.soDu.hanTon) }) }}
        </p>
      </template>
      <p v-else class="text-sm text-fg-subtle">{{ t('soDu.the.khongTon') }}</p>
    </section>

    <section class="win-layer flex flex-col gap-3 p-4" :aria-label="t('soDu.the.nghiBu')">
      <h2 class="flex items-center gap-2 text-sm font-semibold text-fg-muted">
        <Hourglass class="size-4 text-accent" :stroke-width="1.75" aria-hidden="true" />
        {{ t('soDu.the.nghiBu') }}
      </h2>
      <template v-if="props.soDu.nghiBuConLai > 0 || props.soDu.nghiBuDuKien > 0">
        <p class="flex items-baseline gap-1.5">
          <span class="text-3xl font-semibold tabular-nums text-fg">{{ dinhDangSo(props.soDu.nghiBuConLai) }}</span>
          <span class="text-sm text-fg-muted">{{ t('chung.donVi.gio') }}</span>
        </p>
        <p v-if="props.soDu.nghiBuSapHetHan > 0 && hanBuSomNhat" class="text-xs font-semibold text-warning-fg">
          {{ t('soDu.the.nghiBuSapHet', { n: dinhDangSo(props.soDu.nghiBuSapHetHan), ngay: dinhDangNgay(hanBuSomNhat) }) }}
        </p>
        <p v-if="props.soDu.nghiBuDuKien > 0" class="text-xs text-fg-muted">
          {{ t('soDu.the.nghiBuDuKien', { n: dinhDangSo(props.soDu.nghiBuDuKien) }) }}
        </p>
      </template>
      <p v-else class="text-sm text-fg-subtle">{{ t('soDu.the.khongNghiBu') }}</p>
    </section>
  </div>
</template>

<style scoped>
/* Phần chờ duyệt: sọc chéo để phân biệt với đã dùng mà không cần thêm màu. */
.the-so-du__cho {
  background-image: repeating-linear-gradient(135deg, transparent 0 3px, rgb(255 255 255 / 0.5) 3px 6px);
}
</style>
