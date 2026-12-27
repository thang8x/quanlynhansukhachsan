<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinCard, WinDataTable, WinEmptyState, WinSkeleton } from '@/components/ui'
import ChipCa from '@/components/ca-lich/ChipCa.vue'
import { useBaoCaoHieuChinh } from '@/composables/useDinhBienMua'
import type { CaGon } from '@/utils/dinhBienMua'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'

/** Báo cáo hiệu chỉnh định mức (API-DB-10, BR-DM-01..03): chỉ gợi ý; "Dùng trung vị" đẩy giá trị vào form, người dùng tự lưu. */
const props = defineProps<{ boPhanId: number | null; ca: readonly CaGon[]; coDinhMuc: boolean; suaDuoc: boolean }>()
const emit = defineEmits<{ dungTrungVi: [giaTri: number] }>()
const { t } = useI18n()
const { baoCao, loading } = useBaoCaoHieuChinh(() => props.boPhanId, () => props.coDinhMuc)

interface Diem { ngay: string; caId: number; chiSo: number; soNguoi: number; nangSuat: number }
const COT = computed<TableColumn<Diem>[]>(() => [
  { key: 'ngay', label: t('dinhBienMua.hieuChinh.cot.ngay'), width: '130px', format: (v) => dinhDangNgay(v as string) },
  { key: 'caId', label: t('dinhBienMua.hieuChinh.cot.ca') },
  { key: 'chiSo', label: t('dinhBienMua.hieuChinh.cot.chiSo'), align: 'right', format: (v) => dinhDangSo(v as number) },
  { key: 'soNguoi', label: t('dinhBienMua.hieuChinh.cot.soNguoi'), align: 'right' },
  { key: 'nangSuat', label: t('dinhBienMua.hieuChinh.cot.nangSuat'), align: 'right', format: (v) => dinhDangSo(v as number) },
])
const caTheoId = computed(() => new Map(props.ca.map((c) => [c.id, c])))
const so = (v: number | null | undefined) => (v == null ? '—' : dinhDangSo(v))
const diem = computed<Diem[]>(() => [...(baoCao.value?.diem ?? [])].reverse())
</script>

<template>
  <WinCard :title="t('dinhBienMua.hieuChinh.tieuDe')" :subtitle="t('dinhBienMua.hieuChinh.moTa')">
    <WinSkeleton v-if="loading && !baoCao" :lines="3" />
    <WinEmptyState v-else-if="!coDinhMuc || !baoCao || !baoCao.soNgayDuLieu" :title="t('dinhBienMua.hieuChinh.khongCoDuLieu')" />
    <div v-else class="flex flex-col gap-4">
      <p class="text-xs text-fg-muted">
        {{ t('dinhBienMua.hieuChinh.khoang', { tu: dinhDangNgay(baoCao.tuNgay), den: dinhDangNgay(baoCao.denNgay) }) }}
      </p>
      <dl class="grid gap-3 sm:grid-cols-3">
        <div class="rounded-md border border-stroke px-4 py-3">
          <dt class="text-xs text-fg-muted">{{ t('dinhBienMua.hieuChinh.hienHanh') }}</dt>
          <dd class="text-xl font-semibold tabular-nums text-fg">{{ so(baoCao.nangSuatHienHanh) }}</dd>
        </div>
        <div class="rounded-md border border-stroke px-4 py-3">
          <dt class="text-xs text-fg-muted">{{ t('dinhBienMua.hieuChinh.trungVi') }}</dt>
          <dd class="text-xl font-semibold tabular-nums text-fg">{{ so(baoCao.nangSuatTrungVi) }}</dd>
        </div>
        <div class="rounded-md border border-stroke px-4 py-3">
          <dt class="text-xs text-fg-muted">{{ t('dinhBienMua.hieuChinh.soNgay') }}</dt>
          <dd class="text-xl font-semibold tabular-nums text-fg">{{ baoCao.soNgayDuLieu }}</dd>
        </div>
      </dl>
      <p class="text-sm text-fg-muted">
        {{ baoCao.heSoB != null
          ? t('dinhBienMua.hieuChinh.hoiQuy', { a: so(baoCao.heSoA), b: so(baoCao.heSoB), r2: so(baoCao.r2) })
          : t('dinhBienMua.hieuChinh.chuaDuHoiQuy') }}
      </p>
      <div v-if="suaDuoc && baoCao.nangSuatTrungVi != null">
        <WinButton @click="emit('dungTrungVi', baoCao.nangSuatTrungVi)">{{ t('dinhBienMua.hieuChinh.apGoiY') }}</WinButton>
      </div>
      <WinDataTable :columns="COT" :rows="diem" :row-key="(r) => `${r.ngay}-${r.caId}`" :caption="t('dinhBienMua.hieuChinh.tieuDe')">
        <template #cell-caId="{ row }">
          <ChipCa v-if="caTheoId.get(row.caId)" :ma="caTheoId.get(row.caId)!.ma" :mau="caTheoId.get(row.caId)!.mauHienThi" />
        </template>
      </WinDataTable>
    </div>
  </WinCard>
</template>
