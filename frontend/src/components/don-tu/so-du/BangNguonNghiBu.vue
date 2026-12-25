<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinBadge, WinDataTable } from '@/components/ui'
import type { SoDuNghiFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import { idSapHetHan, nguonConGio, type NguonNghiBu } from '@/utils/nguonNghiBu'

/**
 * Nguồn giờ nghỉ bù còn dùng được (đợt 4E – module-4/05 §3.1): mỗi dòng là một bút toán cộng (phiếu OT quy đổi,
 * lễ trùng nghỉ tuần hoặc điều chỉnh), hạn dùng và giờ còn lại; nguồn hạn sớm nhất được trừ trước.
 */
const props = defineProps<{ soDu: SoDuNghiFieldsFragment }>()
const emit = defineEmits<{ xemPhieu: [id: number] }>()
const { t } = useI18n()
const dong = computed(() => nguonConGio(props.soDu.nguonNghiBu))
const sapHet = computed(() => idSapHetHan(props.soDu.nguonNghiBu, props.soDu.nghiBuSapHetHan))

const cot = computed<TableColumn<NguonNghiBu>[]>(() => [
  { key: 'nguon', label: t('soDu.nguonBu.nguon') },
  { key: 'ngayHieuLuc', label: t('soDu.nguonBu.ngayHieuLuc'), width: '128px', format: (v) => dinhDangNgay(v as string) },
  { key: 'hanDung', label: t('soDu.nguonBu.hanDung'), width: '200px' },
  { key: 'conLai', label: t('soDu.nguonBu.conLai'), width: '112px', align: 'right', format: (v) => dinhDangSo(v as number) },
])
</script>

<template>
  <WinDataTable
    :columns="cot" :rows="dong" :row-key="(r) => r.butToanId" :caption="t('soDu.nguonBu.tieuDe')"
    :empty-title="t('soDu.nguonBu.rong')"
  >
    <template #toolbar>
      <h2 class="text-sm font-semibold text-fg">{{ t('soDu.nguonBu.tieuDe') }}</h2>
      <span class="text-xs text-fg-muted">{{ t('soDu.nguonBu.moTa') }}</span>
    </template>
    <template #cell-nguon="{ row }">
      <button
        v-if="row.donTuId != null" type="button" @click="emit('xemPhieu', row.donTuId)"
        class="text-accent hover:underline focus-visible:outline-2 focus-visible:outline-accent"
      >
        {{ t('soDu.nguonBu.phieuOT', { id: row.donTuId }) }}
      </button>
      <span v-else class="text-fg-muted">{{ t('soDu.nguonBu.khac') }}</span>
    </template>
    <template #cell-hanDung="{ row }">
      <span class="flex items-center gap-2">
        <span class="tabular-nums">{{ dinhDangNgay(row.hanDung) }}</span>
        <WinBadge v-if="sapHet.has(row.butToanId)" variant="warning" size="sm">{{ t('soDu.nguonBu.sapHetHan') }}</WinBadge>
      </span>
    </template>
  </WinDataTable>
</template>
