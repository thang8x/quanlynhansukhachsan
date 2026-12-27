<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Pencil, Plus, Power } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCheckbox, WinDataTable, WinDialog, WinInfoBar } from '@/components/ui'
import DrawerMuaKinhDoanh from '@/components/ca-lich/dinh-bien-mua/DrawerMuaKinhDoanh.vue'
import { useGhiDinhBienMua, useMuaKinhDoanh } from '@/composables/useDinhBienMua'
import { useQuyen } from '@/composables/useQuyen'
import type { MuaKinhDoanhFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Mùa kinh doanh" (API-DB-01/02): xem `CA.XEM`; thêm / sửa / ngừng chỉ `CA.QUAN_LY` toàn KS (BE kiểm). */
type Mua = MuaKinhDoanhFieldsFragment
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { phamVi } = useQuyen()
const quanLy = computed(() => phamVi('CA.QUAN_LY') === 'TOAN_KHACH_SAN')
const xemNgung = ref(false)
const { danhSach, loading, error } = useMuaKinhDoanh(xemNgung)
const ghi = useGhiDinhBienMua()

const COT = computed<TableColumn<Mua>[]>(() => [
  { key: 'ma', label: t('dinhBienMua.mua.cot.ma'), width: '140px' },
  { key: 'ten', label: t('dinhBienMua.mua.cot.ten') },
  { key: 'tuNgay', label: t('dinhBienMua.mua.cot.khoang'), width: '220px' },
  { key: 'lapHangNam', label: t('dinhBienMua.mua.cot.lap'), width: '140px',
    format: (v) => t(v ? 'dinhBienMua.mua.lapHangNam' : 'dinhBienMua.mua.riengNam') },
  { key: 'uuTien', label: t('dinhBienMua.mua.cot.uuTien'), align: 'right', width: '90px' },
  { key: 'dangHoatDong', label: t('dinhBienMua.mua.cot.trangThai'), width: '120px' },
  ...(quanLy.value ? [{ key: 'id', label: t('caLich.thaoTac'), align: 'right' as const, width: '110px' }] : []),
])

/** Mùa lặp hằng năm chỉ hiện ngày / tháng. */
const khoang = (m: Mua) => (m.lapHangNam
  ? `${m.tuNgay.slice(8, 10)}/${m.tuNgay.slice(5, 7)} – ${m.denNgay.slice(8, 10)}/${m.denNgay.slice(5, 7)}`
  : `${dinhDangNgay(m.tuNgay)} – ${dinhDangNgay(m.denNgay)}`)

const moDrawer = ref(false)
const dangSua = ref<Mua | null>(null)
function mo(m: Mua | null): void {
  dangSua.value = m
  moDrawer.value = true
}

const canNgung = ref<Mua | null>(null)
const moHop = computed({ get: () => canNgung.value !== null, set: (v: boolean) => { if (!v) canNgung.value = null } })
async function doiTrangThai(m: Mua, moLai: boolean): Promise<void> {
  try {
    await ghi.ngungMuaAsync(m.id, m.rowVersion, moLai)
    thongBao.thanhCong(t('dinhBienMua.mua.daLuu', { ma: m.ma }))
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
    :columns="COT" :rows="danhSach" :row-key="(r) => r.id" :loading="loading" :caption="t('dinhBienMua.tab.mua')"
    :empty-title="t('dinhBienMua.mua.rong')"
  >
    <template #toolbar>
      <span class="text-sm text-fg-muted">{{ t('dinhBienMua.mua.tomTat') }}</span>
      <WinCheckbox v-model="xemNgung" :label="t('caLich.daNgung')" class="ml-auto" />
      <WinButton v-if="quanLy" variant="accent" :icon="Plus" @click="mo(null)">{{ t('dinhBienMua.mua.them') }}</WinButton>
    </template>
    <template #cell-ma="{ row }">
      <span class="inline-flex items-center gap-2">
        <span class="size-2.5 shrink-0 rounded-full" :style="{ backgroundColor: row.mauHienThi || 'var(--color-accent)' }" />
        <span class="font-mono text-xs font-semibold">{{ row.ma }}</span>
      </span>
    </template>
    <template #cell-tuNgay="{ row }"><span class="tabular-nums">{{ khoang(row) }}</span></template>
    <template #cell-dangHoatDong="{ row }">
      <WinBadge :variant="row.dangHoatDong ? 'success' : 'neutral'" dot>
        {{ row.dangHoatDong ? t('caLich.dangDung') : t('caLich.daNgung') }}
      </WinBadge>
    </template>
    <template #cell-id="{ row }">
      <div class="flex justify-end gap-1">
        <WinButton variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="t('chung.sua')" :title="t('chung.sua')" @click="mo(row)" />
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

  <DrawerMuaKinhDoanh v-model:open="moDrawer" :ban-ghi="dangSua" />
  <WinDialog
    v-model:open="moHop" :title="t('dinhBienMua.mua.tieuDeNgung')"
    :message="t('dinhBienMua.mua.xacNhanNgung', { ma: canNgung?.ma ?? '' })" tone="danger" :confirm-text="t('caLich.ngung')"
    :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value" @confirm="canNgung && doiTrangThai(canNgung, false)"
  />
</template>
