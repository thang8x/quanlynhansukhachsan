<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Lock, Pencil, Plus } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCheckbox, WinDataTable, WinInfoBar } from '@/components/ui'
import DrawerKhoanLuong from '@/components/luong/cau-hinh/DrawerKhoanLuong.vue'
import { useKhoanLuong } from '@/composables/useCauHinhLuong'
import { useHienThiLuong } from '@/composables/useHienThiLuong'
import type { KhoanLuongFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Khoản lương" (FR-CH-01, module-6/05 §3.6): danh mục khoản, khoản hệ thống có khóa; thêm / sửa bằng drawer. */
type Khoan = KhoanLuongFieldsFragment

defineProps<{ coTheSua: boolean }>()
const { t } = useI18n()
const { tenKhoan } = useHienThiLuong()
const { danhSach, loading, error } = useKhoanLuong(true)

const hienNgung = ref(false)
const kichThuoc = ref(50)
const dong = computed(() => danhSach.value.filter((x) => hienNgung.value || x.dangHoatDong))
const coKhong = (v: unknown) => t(v ? 'luong.coKhong.co' : 'luong.coKhong.khong')

const COT = computed<TableColumn<Khoan>[]>(() => [
  { key: 'ma', label: t('luong.cauHinh.khoan.cot.ma'), width: '190px' },
  { key: 'ten', label: t('luong.cauHinh.khoan.cot.ten'), value: (r) => tenKhoan(r.ma, r.ten) },
  { key: 'loai', label: t('luong.cauHinh.khoan.cot.loai'), width: '120px', format: (v) => t(`luong.loaiKhoan.${String(v)}`) },
  { key: 'chiuThue', label: t('luong.cauHinh.khoan.cot.chiuThue'), width: '110px', format: coKhong },
  { key: 'tinhBaoHiem', label: t('luong.cauHinh.khoan.cot.tinhBaoHiem'), width: '100px', format: coKhong },
  { key: 'nhapTay', label: t('luong.cauHinh.khoan.cot.cachNhap'), width: '120px' },
  { key: 'dangHoatDong', label: t('luong.cauHinh.khoan.cot.trangThai'), width: '130px' },
  { key: 'id', label: t('luong.thaoTac'), align: 'right', width: '80px' },
])

const moDrawer = ref(false)
const banGhi = ref<Khoan | null>(null)
function mo(x: Khoan | null): void {
  banGhi.value = x
  moDrawer.value = true
}
</script>

<template>
  <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" class="mb-4" />
  <WinDataTable
    v-model:page-size="kichThuoc" :columns="COT" :rows="dong" :row-key="(r) => r.id" :loading="loading" :caption="t('luong.cauHinh.tab.khoan')"
    :empty-title="t('luong.cauHinh.khoan.rong')"
  >
    <template #toolbar>
      <WinCheckbox v-model="hienNgung" :label="t('luong.cauHinh.khoan.baoGomNgung')" />
      <WinButton v-if="coTheSua" variant="accent" :icon="Plus" class="ml-auto" @click="mo(null)">
        {{ t('luong.cauHinh.khoan.them') }}
      </WinButton>
    </template>
    <template #cell-ma="{ row }">
      <span class="inline-flex items-center gap-1.5 font-mono text-xs">
        <Lock v-if="row.laHeThong" class="size-3.5 text-fg-muted" :stroke-width="1.75" :aria-label="t('luong.cauHinh.khoan.heThong')" />
        {{ row.ma }}
      </span>
    </template>
    <template #cell-nhapTay="{ row }">
      <span class="text-sm" :class="row.nhapTay ? 'text-fg' : 'text-fg-muted'">
        {{ row.nhapTay ? t('luong.cauHinh.khoan.nhapTay') : t('luong.cauHinh.khoan.tuDong') }}
      </span>
    </template>
    <template #cell-dangHoatDong="{ row }">
      <WinBadge :variant="row.dangHoatDong ? 'success' : 'neutral'" dot>
        {{ row.dangHoatDong ? t('luong.cauHinh.khoan.dangDung') : t('luong.cauHinh.khoan.daNgung') }}
      </WinBadge>
    </template>
    <template #cell-id="{ row }">
      <WinButton
        v-if="coTheSua" variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="t('chung.sua')" :title="t('chung.sua')"
        @click="mo(row)"
      />
    </template>
  </WinDataTable>
  <DrawerKhoanLuong v-model:open="moDrawer" :ban-ghi="banGhi" />
</template>
