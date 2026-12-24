<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Pencil, Plus, Power } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinDialog, WinInfoBar } from '@/components/ui'
import { useGhiCauHinhHopDong, useLoaiPhuCap } from '@/composables/useCauHinhHopDong'
import { useQuyen } from '@/composables/useQuyen'
import type { LoaiPhuCapFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Loại phụ cấp" (FR-PC-01…03): danh sách; ngừng (Q6011) chỉ ẩn khỏi HĐ mới; thêm / sửa ở trang riêng. */
type LoaiPhuCap = LoaiPhuCapFieldsFragment

const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const { coQuyen } = useQuyen()
const duocSua = computed(() => coQuyen('HOP_DONG.QUAN_LY'))
const { danhSach, loading, error } = useLoaiPhuCap()
const ghi = useGhiCauHinhHopDong()
const coKhong = (v: boolean) => (v ? t('hopDong.coKhong.co') : t('hopDong.coKhong.khong'))

const COT = computed<TableColumn<LoaiPhuCap>[]>(() => [
  { key: 'ma', label: t('hopDong.phuCap.cot.ma'), width: '140px' },
  { key: 'ten', label: t('hopDong.phuCap.cot.ten') },
  {
    key: 'donViTinh', label: t('hopDong.phuCap.cot.donViTinh'), width: '190px',
    format: (v, r) => (v === 'TY_LE' ? t('hopDong.phuCap.tyLeTren', { coSo: t(`hopDong.coSoTinh.${r.coSoTinh}`) }) : t('hopDong.donViTinh.SO_TIEN')),
  },
  { key: 'cachTinh', label: t('hopDong.phuCap.cot.cachTinh'), width: '150px', format: (v) => t(`hopDong.cachTinh.${String(v)}`) },
  { key: 'chiuThue', label: t('hopDong.phuCap.cot.chiuThue'), align: 'center', width: '110px', format: (v) => coKhong(v === true) },
  { key: 'tinhBaoHiem', label: t('hopDong.phuCap.cot.tinhBaoHiem'), align: 'center', width: '100px', format: (v) => coKhong(v === true) },
  {
    key: 'mucMienThue', label: t('hopDong.phuCap.cot.mucMienThue'), align: 'right', width: '170px',
    format: (v) => (v == null ? t('chung.khongCo') : dinhDangTien(v as number)),
  },
  { key: 'dangHoatDong', label: t('hopDong.phuCap.cot.trangThai'), width: '130px' },
  ...(duocSua.value ? [{ key: 'id', label: t('hopDong.thaoTac'), align: 'right' as const, width: '130px' }] : []),
])

const canNgung = ref<LoaiPhuCap | null>(null)
const moHop = computed({ get: () => canNgung.value !== null, set: (v: boolean) => { if (!v) canNgung.value = null } })

async function doiTrangThai(pc: LoaiPhuCap, dangHoatDong: boolean): Promise<void> {
  try {
    await ghi.doiTrangThaiLoaiPhuCapAsync(pc.id, pc.rowVersion, dangHoatDong)
    thongBao.thanhCong(t('thongBao.N6020', { ten: pc.ten }))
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
    :columns="COT" :rows="danhSach" :row-key="(r) => r.id" :loading="loading" :caption="t('hopDong.cauHinh.tab.phuCap')"
    :empty-title="t('hopDong.phuCap.rong')"
  >
    <template #toolbar>
      <span class="text-sm text-fg-muted">{{ t('hopDong.phuCap.goiY.tomTat') }}</span>
      <WinButton
        v-if="duocSua" variant="accent" :icon="Plus" class="ml-auto"
        @click="router.push({ name: 'nhan-su.hop-dong.cau-hinh.phu-cap.tao' })"
      >
        {{ t('hopDong.phuCap.them') }}
      </WinButton>
    </template>
    <template #cell-ma="{ row }"><span class="font-mono text-xs">{{ row.ma }}</span></template>
    <template #cell-dangHoatDong="{ row }">
      <WinBadge :variant="row.dangHoatDong ? 'success' : 'neutral'" dot>
        {{ row.dangHoatDong ? t('hopDong.dangDung') : t('hopDong.daNgung') }}
      </WinBadge>
    </template>
    <template #cell-id="{ row }">
      <div class="flex justify-end gap-1">
        <WinButton
          variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="t('chung.sua')" :title="t('chung.sua')"
          @click="router.push({ name: 'nhan-su.hop-dong.cau-hinh.phu-cap.sua', params: { id: row.id } })"
        />
        <WinButton
          v-if="row.dangHoatDong" variant="subtle" size="sm" icon-only :icon="Power"
          :aria-label="t('hopDong.ngung')" :title="t('hopDong.ngung')" @click="canNgung = row"
        />
        <WinButton v-else variant="subtle" size="sm" :disabled="ghi.dangLuu.value" @click="doiTrangThai(row, true)">
          {{ t('hopDong.kichHoat') }}
        </WinButton>
      </div>
    </template>
  </WinDataTable>

  <WinDialog
    v-model:open="moHop" :title="t('hopDong.phuCap.tieuDeNgung')" :message="t('thongBao.Q6011', { ten: canNgung?.ten ?? '' })"
    tone="danger" :confirm-text="t('hopDong.ngung')" :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value"
    @confirm="canNgung && doiTrangThai(canNgung, false)"
  />
</template>
