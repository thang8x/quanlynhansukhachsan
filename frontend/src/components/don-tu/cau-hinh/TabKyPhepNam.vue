<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { CalendarCog, Lock, LockOpen } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinInfoBar } from '@/components/ui'
import DialogKyPhep from './DialogKyPhep.vue'
import { useDanhSachKyPhepNam } from '@/composables/useKyPhepNam'
import type { KyPhepNamFieldsFragment, TrangThaiKyPhep } from '@/graphql/generated/graphql'
import type { StatusVariant, TableColumn } from '@/types/ui'
import { dinhDangNgay, dinhDangNgayGio, dinhDangSo, sangLocalDate } from '@/utils/dinhDang'
import { thaoTacKyPhep } from '@/utils/formSoDu'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Kỳ phép năm" (v0.13 – module-4/05 §3.10): danh sách kỳ + trạng thái; chốt năm / chốt tồn mở trang xem trước,
 * mở lại và sửa hạn tồn qua hộp thoại. Nút tắt kèm gợi ý khi chưa tới ngày (backend vẫn chặn E7029 / E7032).
 */
const { t } = useI18n()
const router = useRouter()
const homNay = sangLocalDate(new Date())
const { danhSach, loading, error } = useDanhSachKyPhepNam()

const MAU: Record<TrangThaiKyPhep, StatusVariant> = { MO: 'info', DA_CHOT_NAM: 'accent', DA_CHOT_TON: 'success' }
const cot = computed<TableColumn<KyPhepNamFieldsFragment>[]>(() => [
  { key: 'nam', label: t('soDu.kyPhep.cot.nam'), width: '80px' },
  { key: 'trangThai', label: t('soDu.kyPhep.cot.trangThai'), width: '150px' },
  { key: 'hanTon', label: t('soDu.kyPhep.cot.hanTon'), width: '120px', format: (v) => dinhDangNgay(v as string) },
  { key: 'soNhanVien', label: t('soDu.kyPhep.cot.soNv'), width: '90px', align: 'right' },
  { key: 'tongTonChuyen', label: t('soDu.kyPhep.cot.tonChuyen'), width: '110px', align: 'right', format: (v) => dinhDangSo(v as number) },
  { key: 'tongQuyDoiTien', label: t('soDu.kyPhep.cot.quyDoi'), width: '110px', align: 'right', format: (v) => dinhDangSo(v as number) },
  { key: 'chotBoi', label: t('soDu.kyPhep.cot.chotBoi') },
  { key: 'thaoTac', label: t('nghiPhep.thaoTac'), align: 'right', width: '330px' },
])

const thaoTac = (k: KyPhepNamFieldsFragment) => thaoTacKyPhep(k, homNay)
const diChot = (k: KyPhepNamFieldsFragment, buoc: 'chot-nam' | 'chot-ton') =>
  router.push({ name: 'don-tu.cau-hinh.ky-phep.chot', params: { nam: k.nam }, query: { buoc } })

const kyDialog = ref<KyPhepNamFieldsFragment | null>(null)
const cheDo = ref<'mo-lai' | 'han-ton'>('mo-lai')
const moDialog = ref(false)
function mo(k: KyPhepNamFieldsFragment, c: 'mo-lai' | 'han-ton'): void {
  kyDialog.value = k
  cheDo.value = c
  moDialog.value = true
}
</script>

<template>
  <div class="flex flex-col gap-3">
    <p class="max-w-3xl text-sm text-fg-muted">{{ t('soDu.kyPhep.moTa') }}</p>
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinDataTable
      :columns="cot" :rows="danhSach" :row-key="(r) => r.id" :loading="loading && danhSach.length === 0"
      :caption="t('soDu.kyPhep.tab')" :empty-title="t('soDu.kyPhep.rong')"
    >
      <template #cell-nam="{ row }"><span class="font-semibold tabular-nums">{{ row.nam }}</span></template>
      <template #cell-trangThai="{ row }">
        <WinBadge :variant="MAU[row.trangThai]" size="sm">{{ t(`soDu.kyPhep.trangThai.${row.trangThai}`) }}</WinBadge>
      </template>
      <template #cell-tongQuyDoiTien="{ row }">
        <span class="flex flex-col items-end">
          <span class="tabular-nums">{{ dinhDangSo(row.tongQuyDoiTien) }}</span>
          <span v-if="row.kyLuongQuyDoi" class="text-xs text-fg-muted">
            {{ t('soDu.kyPhep.kyLuong', { thang: row.kyLuongQuyDoi.thang, nam: row.kyLuongQuyDoi.nam }) }}
          </span>
        </span>
      </template>
      <template #cell-chotBoi="{ row }">
        <span class="flex flex-col text-xs text-fg-muted">
          <span v-if="row.thoiDiemChotNam">{{ t('soDu.kyPhep.chotNam') }}: {{ row.nguoiChotNam }} – {{ dinhDangNgayGio(row.thoiDiemChotNam) }}</span>
          <span v-if="row.thoiDiemChotTon">{{ t('soDu.kyPhep.chotTon') }}: {{ row.nguoiChotTon }} – {{ dinhDangNgayGio(row.thoiDiemChotTon) }}</span>
        </span>
      </template>
      <template #cell-thaoTac="{ row }">
        <div class="flex flex-wrap justify-end gap-1">
          <WinButton
            v-if="row.trangThai === 'MO'" size="sm" variant="accent" :icon="Lock" :disabled="!thaoTac(row).chotNam"
            :title="thaoTac(row).chotNam ? undefined : t('soDu.kyPhep.khoaChotNam', { nam: row.nam })" @click="diChot(row, 'chot-nam')"
          >
            {{ t('soDu.kyPhep.chotNam') }}
          </WinButton>
          <WinButton
            v-if="row.trangThai === 'DA_CHOT_NAM'" size="sm" variant="accent" :icon="Lock" :disabled="!thaoTac(row).chotTon"
            :title="thaoTac(row).chotTon ? undefined : t('soDu.kyPhep.khoaChotTon', { ngay: dinhDangNgay(row.hanTon) })"
            @click="diChot(row, 'chot-ton')"
          >
            {{ t('soDu.kyPhep.chotTon') }}
          </WinButton>
          <WinButton v-if="thaoTac(row).suaHanTon" size="sm" variant="subtle" :icon="CalendarCog" @click="mo(row, 'han-ton')">
            {{ t('soDu.kyPhep.suaHanTon') }}
          </WinButton>
          <WinButton v-if="thaoTac(row).moLai" size="sm" variant="subtle" :icon="LockOpen" @click="mo(row, 'mo-lai')">
            {{ t('soDu.kyPhep.moLai') }}
          </WinButton>
        </div>
      </template>
    </WinDataTable>
    <DialogKyPhep v-model:open="moDialog" :che-do="cheDo" :ky="kyDialog" />
  </div>
</template>
