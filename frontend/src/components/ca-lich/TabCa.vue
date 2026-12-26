<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Pencil, Plus, Power } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinDialog, WinInfoBar } from '@/components/ui'
import DaiThoiGianCa from '@/components/ca-lich/DaiThoiGianCa.vue'
import { useDanhSachCa, useGhiCaLich } from '@/composables/useCaLich'
import { useQuyen } from '@/composables/useQuyen'
import type { CaFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { dinhDangSo } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Ca" (FR-CA-01..03, module-5/05 §3.1): dải 24h từng ca; ngừng bằng hộp thoại Q8003; thêm / sửa ở trang riêng. */
type Ca = CaFieldsFragment

const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const { coQuyen, phamVi } = useQuyen()
const quanLy = computed(() => coQuyen('CA.QUAN_LY'))
/** Ca dùng chung chỉ phạm vi toàn KS sửa được (BE vẫn kiểm). */
const suaDuoc = (x: Ca) => phamVi('CA.QUAN_LY') === 'TOAN_KHACH_SAN' || x.boPhanId != null
const { danhSach, loading, error } = useDanhSachCa(null, true)
const ghi = useGhiCaLich()

const COT = computed<TableColumn<Ca>[]>(() => [
  { key: 'ma', label: t('caLich.ca.cot.ma'), width: '110px' },
  { key: 'ten', label: t('caLich.ca.cot.ten') },
  { key: 'tenBoPhan', label: t('caLich.ca.cot.boPhan'), width: '170px', format: (v) => (v ? String(v) : t('caLich.boPhan.dungChung')) },
  { key: 'doanGio', label: t('caLich.ca.cot.gio'), width: '34%' },
  { key: 'gioChuan', label: t('caLich.ca.cot.gioChuan'), align: 'right', width: '100px', format: (v) => dinhDangSo(v as number) },
  { key: 'soCongQuyDoi', label: t('caLich.ca.cot.cong'), align: 'right', width: '80px', format: (v) => dinhDangSo(v as number) },
  { key: 'dangHoatDong', label: t('caLich.ca.cot.trangThai'), width: '120px' },
  ...(quanLy.value ? [{ key: 'id', label: t('caLich.thaoTac'), align: 'right' as const, width: '110px' }] : []),
])

const canNgung = ref<Ca | null>(null)
const moHop = computed({ get: () => canNgung.value !== null, set: (v: boolean) => { if (!v) canNgung.value = null } })

async function doiTrangThai(x: Ca, dangHoatDong: boolean): Promise<void> {
  try {
    await ghi.ngungCaAsync(x.id, x.rowVersion, dangHoatDong)
    thongBao.thanhCong(t('thongBao.N8004', { ma: x.ma }))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    canNgung.value = null
  }
}
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinDataTable
    :columns="COT" :rows="danhSach" :row-key="(r) => r.id" :loading="loading" :caption="t('caLich.tab.ca')"
    :empty-title="t('caLich.ca.rong')"
  >
    <template #toolbar>
      <span class="text-sm text-fg-muted">{{ t('caLich.ca.tomTat') }}</span>
      <WinButton v-if="quanLy" variant="accent" :icon="Plus" class="ml-auto" @click="router.push({ name: 'ca-lich.ca.tao' })">
        {{ t('caLich.ca.them') }}
      </WinButton>
    </template>
    <template #cell-ma="{ row }">
      <span class="inline-flex items-center gap-2">
        <span class="size-2.5 shrink-0 rounded-full" :style="{ backgroundColor: row.mauHienThi || 'var(--color-accent)' }" />
        <span class="font-mono text-xs font-semibold">{{ row.ma }}</span>
      </span>
    </template>
    <template #cell-doanGio="{ row }">
      <DaiThoiGianCa :doan-gio="row.doanGio" :mau="row.mauHienThi" :la-ca-nghi="row.laCaNghi" />
    </template>
    <template #cell-dangHoatDong="{ row }">
      <WinBadge :variant="row.dangHoatDong ? 'success' : 'neutral'" dot>
        {{ row.dangHoatDong ? t('caLich.dangDung') : t('caLich.daNgung') }}
      </WinBadge>
    </template>
    <template #cell-id="{ row }">
      <div v-if="suaDuoc(row)" class="flex justify-end gap-1">
        <WinButton
          variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="t('chung.sua')" :title="t('chung.sua')"
          @click="router.push({ name: 'ca-lich.ca.sua', params: { id: row.id } })"
        />
        <WinButton
          v-if="row.dangHoatDong" variant="subtle" size="sm" icon-only :icon="Power"
          :aria-label="t('caLich.ngung')" :title="t('caLich.ngung')" @click="canNgung = row"
        />
        <WinButton v-else variant="subtle" size="sm" :disabled="ghi.dangLuu.value" @click="doiTrangThai(row, true)">
          {{ t('caLich.kichHoat') }}
        </WinButton>
      </div>
    </template>
  </WinDataTable>

  <WinDialog
    v-model:open="moHop" :title="t('caLich.ca.tieuDeNgung')" :message="t('thongBao.Q8003', { ma: canNgung?.ma ?? '' })"
    tone="danger" :confirm-text="t('caLich.ngung')" :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value"
    @confirm="canNgung && doiTrangThai(canNgung, false)"
  />
</template>
