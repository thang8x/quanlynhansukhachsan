<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { Pencil, Plus, Power } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinDialog, WinInfoBar } from '@/components/ui'
import { useGhiCauHinhNghiPhep, useLoaiNghi } from '@/composables/useCauHinhNghiPhep'
import type { LoaiNghiPhepFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { dinhDangSo } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Loại nghỉ" (FR-NP-01): danh sách cả loại đã ngừng; ngừng bằng hộp thoại (Q7006); thêm / sửa ở trang riêng. */
type LoaiNghi = LoaiNghiPhepFieldsFragment

const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const { danhSach, loading, error } = useLoaiNghi(true)
const ghi = useGhiCauHinhNghiPhep()
const soNgay = (v: unknown) => (v == null ? t('chung.khongCo') : `${dinhDangSo(v as number)} ${t('chung.donVi.ngay')}`)

const COT = computed<TableColumn<LoaiNghi>[]>(() => [
  { key: 'ma', label: t('nghiPhep.loaiNghi.cot.ma'), width: '200px' },
  { key: 'ten', label: t('nghiPhep.loaiNghi.cot.ten') },
  { key: 'nhom', label: t('nghiPhep.loaiNghi.cot.nhom'), width: '170px', format: (v) => t(`nghiPhep.nhom.${String(v)}`) },
  { key: 'traLuong', label: t('nghiPhep.loaiNghi.cot.traLuong'), width: '170px', format: (v) => t(`nghiPhep.traLuong.${String(v)}`) },
  { key: 'donViToiThieu', label: t('nghiPhep.loaiNghi.cot.donVi'), width: '110px', format: (v) => t(`nghiPhep.donVi.${String(v)}`) },
  { key: 'gioiHanNgay', label: t('nghiPhep.loaiNghi.cot.gioiHan'), align: 'right', width: '110px', format: soNgay },
  { key: 'nguongCap2Ngay', label: t('nghiPhep.loaiNghi.cot.cap2'), align: 'right', width: '120px', format: soNgay },
  { key: 'dangSuDung', label: t('nghiPhep.loaiNghi.cot.trangThai'), width: '120px' },
  { key: 'id', label: t('nghiPhep.thaoTac'), align: 'right', width: '120px' },
])

const canNgung = ref<LoaiNghi | null>(null)
const moHop = computed({ get: () => canNgung.value !== null, set: (v: boolean) => { if (!v) canNgung.value = null } })

async function doiTrangThai(x: LoaiNghi, dangSuDung: boolean): Promise<void> {
  try {
    await ghi.ngungLoaiNghiAsync(x.id, x.rowVersion, dangSuDung)
    thongBao.thanhCong(t('thongBao.N7010', { ma: x.ma }))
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
    :columns="COT" :rows="danhSach" :row-key="(r) => r.id" :loading="loading" :caption="t('nghiPhep.cauHinh.tab.loaiNghi')"
    :empty-title="t('nghiPhep.loaiNghi.rong')"
  >
    <template #toolbar>
      <span class="text-sm text-fg-muted">{{ t('nghiPhep.loaiNghi.tomTat') }}</span>
      <WinButton variant="accent" :icon="Plus" class="ml-auto" @click="router.push({ name: 'don-tu.cau-hinh.loai-nghi.tao' })">
        {{ t('nghiPhep.loaiNghi.them') }}
      </WinButton>
    </template>
    <template #cell-ma="{ row }"><span class="font-mono text-xs">{{ row.ma }}</span></template>
    <template #cell-dangSuDung="{ row }">
      <WinBadge :variant="row.dangSuDung ? 'success' : 'neutral'" dot>
        {{ row.dangSuDung ? t('nghiPhep.dangDung') : t('nghiPhep.daNgung') }}
      </WinBadge>
    </template>
    <template #cell-id="{ row }">
      <div class="flex justify-end gap-1">
        <WinButton
          variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="t('chung.sua')" :title="t('chung.sua')"
          @click="router.push({ name: 'don-tu.cau-hinh.loai-nghi.sua', params: { id: row.id } })"
        />
        <WinButton
          v-if="row.dangSuDung" variant="subtle" size="sm" icon-only :icon="Power"
          :aria-label="t('nghiPhep.ngung')" :title="t('nghiPhep.ngung')" @click="canNgung = row"
        />
        <WinButton v-else variant="subtle" size="sm" :disabled="ghi.dangLuu.value" @click="doiTrangThai(row, true)">
          {{ t('nghiPhep.kichHoat') }}
        </WinButton>
      </div>
    </template>
  </WinDataTable>

  <WinDialog
    v-model:open="moHop" :title="t('nghiPhep.loaiNghi.tieuDeNgung')" :message="t('thongBao.Q7006', { ma: canNgung?.ma ?? '' })"
    tone="danger" :confirm-text="t('nghiPhep.ngung')" :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value"
    @confirm="canNgung && doiTrangThai(canNgung, false)"
  />
</template>
