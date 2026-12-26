<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Pencil, Plus } from 'lucide-vue-next'
import { WinButton, WinDataTable, WinInfoBar } from '@/components/ui'
import { useKip } from '@/composables/useCaLich'
import { useQuyen } from '@/composables/useQuyen'
import type { KipFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Kíp" (FR-MX-03/04, module-5/05 §3.4): mẫu, pha chu kỳ, số NV; thêm / sửa + gán NV ở trang riêng. */
type Kip = KipFieldsFragment

const { t } = useI18n()
const router = useRouter()
const { coQuyen } = useQuyen()
const quanLy = computed(() => coQuyen('CA.QUAN_LY'))
const { danhSach, loading, error } = useKip()

const COT = computed<TableColumn<Kip>[]>(() => [
  { key: 'ma', label: t('caLich.kip.cot.ma'), width: '110px' },
  { key: 'ten', label: t('caLich.kip.cot.ten') },
  { key: 'tenBoPhan', label: t('caLich.kip.cot.boPhan'), width: '180px' },
  { key: 'tenMau', label: t('caLich.kip.cot.mau'), format: (_v, r) => `${r.maMau} – ${r.tenMau}` },
  { key: 'ngayBatDauChuKy', label: t('caLich.kip.cot.ngayBatDau'), width: '140px', format: (v) => dinhDangNgay(v as string) },
  { key: 'nhanVien', label: t('caLich.kip.cot.soNv'), align: 'right', width: '90px', format: (_v, r) => String(r.nhanVien.length) },
  ...(quanLy.value ? [{ key: 'id', label: t('caLich.thaoTac'), align: 'right' as const, width: '80px' }] : []),
])
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinDataTable
    :columns="COT" :rows="danhSach" :row-key="(r) => r.id" :loading="loading" :caption="t('caLich.tab.kip')"
    :empty-title="t('caLich.kip.rong')"
  >
    <template v-if="quanLy" #toolbar>
      <WinButton variant="accent" :icon="Plus" class="ml-auto" @click="router.push({ name: 'ca-lich.kip.tao' })">
        {{ t('caLich.kip.them') }}
      </WinButton>
    </template>
    <template #cell-ma="{ row }"><span class="font-mono text-xs font-semibold">{{ row.ma }}</span></template>
    <template #cell-id="{ row }">
      <WinButton
        variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="t('chung.sua')" :title="t('chung.sua')"
        @click="router.push({ name: 'ca-lich.kip.sua', params: { id: row.id } })"
      />
    </template>
  </WinDataTable>
</template>
