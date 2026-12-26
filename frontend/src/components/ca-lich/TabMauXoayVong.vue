<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Pencil, Plus } from 'lucide-vue-next'
import { WinButton, WinDataTable, WinInfoBar } from '@/components/ui'
import ChipCa from '@/components/ca-lich/ChipCa.vue'
import { useMauXoayVong } from '@/composables/useCaLich'
import { useQuyen } from '@/composables/useQuyen'
import type { MauXoayVongFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Mẫu xoay vòng" (FR-MX-01/02, module-5/05 §3.3): chuỗi ca theo chu kỳ; thêm / sửa ở trang trình soạn. */
type Mau = MauXoayVongFieldsFragment

const { t } = useI18n()
const router = useRouter()
const { coQuyen, phamVi } = useQuyen()
const quanLy = computed(() => coQuyen('CA.QUAN_LY'))
const suaDuoc = (x: Mau) => phamVi('CA.QUAN_LY') === 'TOAN_KHACH_SAN' || x.boPhanId != null
const { danhSach, loading, error } = useMauXoayVong()

const COT = computed<TableColumn<Mau>[]>(() => [
  { key: 'ma', label: t('caLich.mau.cot.ma'), width: '120px' },
  { key: 'ten', label: t('caLich.mau.cot.ten'), width: '220px' },
  { key: 'tenBoPhan', label: t('caLich.mau.cot.boPhan'), width: '160px', format: (v) => (v ? String(v) : t('caLich.boPhan.dungChung')) },
  { key: 'soNgayChuKy', label: t('caLich.mau.cot.chuKy'), align: 'right', width: '90px', format: (v) => `${String(v)} ${t('chung.donVi.ngay')}` },
  { key: 'chiTiet', label: t('caLich.mau.cot.chuoiCa') },
  { key: 'soKipDung', label: t('caLich.mau.cot.soKip'), align: 'right', width: '110px' },
  ...(quanLy.value ? [{ key: 'id', label: t('caLich.thaoTac'), align: 'right' as const, width: '80px' }] : []),
])
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinDataTable
    :columns="COT" :rows="danhSach" :row-key="(r) => r.id" :loading="loading" :caption="t('caLich.tab.mau')"
    :empty-title="t('caLich.mau.rong')"
  >
    <template #toolbar>
      <span class="text-sm text-fg-muted">{{ t('caLich.mau.tomTat') }}</span>
      <WinButton v-if="quanLy" variant="accent" :icon="Plus" class="ml-auto" @click="router.push({ name: 'ca-lich.mau.tao' })">
        {{ t('caLich.mau.them') }}
      </WinButton>
    </template>
    <template #cell-ma="{ row }"><span class="font-mono text-xs font-semibold">{{ row.ma }}</span></template>
    <template #cell-chiTiet="{ row }">
      <ol class="flex flex-wrap gap-1" :aria-label="t('caLich.mau.cot.chuoiCa')">
        <li v-for="c in row.chiTiet" :key="c.ngayThu">
          <ChipCa :ma="c.ca.ma" :mau="c.ca.mauHienThi" :la-ca-nghi="c.ca.laCaNghi" :title="t('caLich.mau.ngay', { n: c.ngayThu })" />
        </li>
      </ol>
    </template>
    <template #cell-id="{ row }">
      <WinButton
        v-if="suaDuoc(row)" variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="t('chung.sua')" :title="t('chung.sua')"
        @click="router.push({ name: 'ca-lich.mau.sua', params: { id: row.id } })"
      />
    </template>
  </WinDataTable>
</template>
