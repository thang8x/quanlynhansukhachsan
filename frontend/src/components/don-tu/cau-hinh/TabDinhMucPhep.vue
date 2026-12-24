<script setup lang="ts">
import { computed, reactive } from 'vue'
import { useI18n } from 'vue-i18n'
import { Save } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinInfoBar, WinNumberBox } from '@/components/ui'
import { useDinhMucPhep, useGhiCauHinhNghiPhep } from '@/composables/useCauHinhNghiPhep'
import type { DanhSachDinhMucPhepQuery } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { TableColumn } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Định mức" (module-4/05 §3.9, 03 §3.8): chức danh × số ngày phép năm cơ bản, sửa tại chỗ, lưu từng dòng.
 * Định mức riêng của NV quản lý ở trang số dư NV (4B).
 */
type DongDinhMuc = DanhSachDinhMucPhepQuery['danhSachDinhMucPhep'][number]

const TOI_THIEU = 12
const TOI_DA = 16
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { danhSach, loading, error } = useDinhMucPhep()
const ghi = useGhiCauHinhNghiPhep()

/** Giá trị đang sửa theo chức danh (chuỗi chuẩn của WinNumberBox); không có khóa = chưa sửa. */
const banSua = reactive<Record<number, string>>({})
const giaTri = (r: DongDinhMuc) => banSua[r.chucDanhId] ?? String(r.soNgayPhepNamCoBan)
const hopLe = (s: string) => /^\d+$/.test(s) && Number(s) >= TOI_THIEU && Number(s) <= TOI_DA
const daDoi = (r: DongDinhMuc) => r.chucDanhId in banSua && banSua[r.chucDanhId] !== String(r.soNgayPhepNamCoBan)

const COT = computed<TableColumn<DongDinhMuc>[]>(() => [
  { key: 'tenBoPhan', label: t('nghiPhep.dinhMuc.cot.boPhan'), width: '220px' },
  { key: 'ten', label: t('nghiPhep.dinhMuc.cot.chucDanh') },
  { key: 'soNgayPhepNamCoBan', label: t('nghiPhep.dinhMuc.cot.soNgay'), align: 'right', width: '200px' },
  { key: 'chucDanhId', label: t('nghiPhep.thaoTac'), align: 'right', width: '130px' },
])

async function luu(r: DongDinhMuc): Promise<void> {
  const s = giaTri(r)
  if (!hopLe(s)) return
  try {
    await ghi.capNhatDinhMucPhepAsync(r.chucDanhId, Number(s))
    delete banSua[r.chucDanhId]
    thongBao.thanhCong(t('thongBao.N7017'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinDataTable
    :columns="COT" :rows="danhSach" :row-key="(r) => r.chucDanhId" :loading="loading"
    :caption="t('nghiPhep.cauHinh.tab.dinhMuc')" :empty-title="t('nghiPhep.dinhMuc.rong')"
  >
    <template #toolbar>
      <span class="text-sm text-fg-muted">{{ t('nghiPhep.dinhMuc.goiY') }}</span>
    </template>
    <template #cell-ten="{ row }">
      <span class="flex items-center gap-2">
        {{ row.ten }}
        <WinBadge v-if="!row.dangHoatDong" size="sm">{{ t('nghiPhep.dinhMuc.ngungChucDanh') }}</WinBadge>
      </span>
    </template>
    <template #cell-soNgayPhepNamCoBan="{ row }">
      <div class="ml-auto w-36">
        <WinNumberBox
          :model-value="giaTri(row)" :min="TOI_THIEU" :max="TOI_DA" spin :suffix="t('chung.donVi.ngay')"
          :aria-label="`${t('nghiPhep.dinhMuc.cot.soNgay')} – ${row.ten}`"
          :error="hopLe(giaTri(row)) ? undefined : t('nghiPhep.dinhMuc.khoang')"
          @update:model-value="(v: string) => (banSua[row.chucDanhId] = v)" @enter="luu(row)"
        />
      </div>
    </template>
    <template #cell-chucDanhId="{ row }">
      <WinButton
        variant="subtle" size="sm" :icon="Save" :disabled="!daDoi(row) || !hopLe(giaTri(row)) || ghi.dangLuu.value"
        @click="luu(row)"
      >
        {{ t('nghiPhep.dinhMuc.luu') }}
      </WinButton>
    </template>
  </WinDataTable>
</template>
