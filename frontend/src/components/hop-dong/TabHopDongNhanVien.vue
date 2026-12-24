<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import { FileSignature, Plus } from 'lucide-vue-next'
import { WinButton, WinDataTable, WinEmptyState, WinInfoBar } from '@/components/ui'
import BadgeTrangThaiHopDong from './BadgeTrangThaiHopDong.vue'
import ThoiHanHopDong from './ThoiHanHopDong.vue'
import TomTatHopDongDrawer from './TomTatHopDongDrawer.vue'
import { useHopDongCuaNhanVien } from '@/composables/useHopDong'
import { useQuyen } from '@/composables/useQuyen'
import type { HopDongFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Hợp đồng" trong hồ sơ NV (FR-HD-17, 05 §3.4): mọi HĐ của NV (backend lọc theo phạm vi), mới nhất trước. */
const props = defineProps<{ nhanVienId: number }>()
const { t } = useI18n()
const router = useRouter()
const { coQuyen } = useQuyen()
const duocTao = computed(() => coQuyen('HOP_DONG.QUAN_LY'))
const { danhSach, loading, error } = useHopDongCuaNhanVien(() => props.nhanVienId)

const cot = computed<TableColumn<HopDongFieldsFragment>[]>(() => [
  { key: 'soHopDong', label: t('hopDong.danhSach.cot.so'), width: '150px' },
  { key: 'loai', label: t('hopDong.danhSach.cot.loai'), width: '180px' },
  { key: 'thoiHan', label: t('hopDong.danhSach.cot.thoiHan') },
  { key: 'luongThoaThuan', label: t('hopDong.danhSach.cot.luong'), width: '150px', align: 'right' },
  { key: 'trangThai', label: t('hopDong.danhSach.cot.trangThai'), width: '190px' },
])
const lapHopDong = () => router.push({ name: 'nhan-su.hop-dong.tao', query: { nhanVienId: props.nhanVienId } })

const moTomTat = ref(false)
const dangChon = ref<number | null>(null)
function chon(hd: HopDongFieldsFragment): void {
  dangChon.value = hd.id
  moTomTat.value = true
}
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinInfoBar v-if="error" severity="error" :message="chuanHoaLoi(error).message" />
    <WinEmptyState
      v-else-if="!loading && !danhSach.length" :icon="FileSignature" :title="t('hopDong.hoSo.rong')"
      :description="duocTao ? t('hopDong.hoSo.rongMoTa') : undefined"
    >
      <template v-if="duocTao" #action>
        <WinButton variant="accent" :icon="Plus" @click="lapHopDong">{{ t('hopDong.hoSo.lap') }}</WinButton>
      </template>
    </WinEmptyState>
    <WinDataTable
      v-else :columns="cot" :rows="danhSach" :row-key="(r) => r.id" :loading="loading && !danhSach.length"
      :caption="t('hopDong.hoSo.lap')" clickable @row-click="chon"
    >
      <template v-if="duocTao" #toolbar>
        <WinButton variant="accent" :icon="Plus" class="ml-auto" @click="lapHopDong">{{ t('hopDong.hoSo.lap') }}</WinButton>
      </template>
      <template #cell-soHopDong="{ row }"><span class="font-mono">{{ row.soHopDong }}</span></template>
      <template #cell-loai="{ row }">{{ t(`hopDong.loai.${row.loai}`) }}</template>
      <template #cell-thoiHan="{ row }"><ThoiHanHopDong :hop-dong="row" /></template>
      <template #cell-luongThoaThuan="{ row }">
        <span v-if="row.anLuong" class="text-fg-subtle">{{ t('hopDong.danhSach.luongAn') }}</span>
        <span v-else class="tabular-nums">{{ dinhDangTien(row.luongThoaThuan) }}</span>
      </template>
      <template #cell-trangThai="{ row }"><BadgeTrangThaiHopDong :trang-thai="row.trangThai" /></template>
    </WinDataTable>
  </div>
  <TomTatHopDongDrawer v-model:open="moTomTat" :hop-dong-id="dangChon" />
</template>
