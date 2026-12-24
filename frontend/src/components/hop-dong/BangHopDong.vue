<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { FileSpreadsheet, Plus, Search } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinCursorPager, WinDataTable, WinInfoBar, WinTextBox } from '@/components/ui'
import BadgeTrangThaiHopDong from './BadgeTrangThaiHopDong.vue'
import ThoiHanHopDong from './ThoiHanHopDong.vue'
import { DS_NGUONG_HET_HAN, KICH_THUOC_TRANG_HOP_DONG, type DanhSachHopDong } from '@/composables/useHopDong'
import { useCayBoPhan } from '@/composables/useToChuc'
import type { HopDongFieldsFragment, LoaiHopDong, NhomLaoDong } from '@/graphql/generated/graphql'
import type { LuaChon, TableColumn } from '@/types/ui'
import { dinhDangTien } from '@/utils/dinhDang'
import { DS_LOAI_HOP_DONG, DS_NHOM_LAO_DONG } from '@/utils/hopDong'
import { chuanHoaLoi } from '@/utils/loi'
import { useThongBaoStore } from '@/stores/useThongBaoStore'

/** Bảng hợp đồng + thanh lọc (05 §3.1). Bộ lọc nằm trong `ds` do view giữ – dùng chung giữa các tab. */
const props = defineProps<{ ds: DanhSachHopDong; duocTao: boolean; laTabSapHetHan?: boolean }>()
const emit = defineEmits<{ taoMoi: []; chon: [hd: HopDongFieldsFragment] }>()
const { t } = useI18n()
const { danhSach: dsBoPhan } = useCayBoPhan()

const luaChonLoai = computed<LuaChon<LoaiHopDong>[]>(() => DS_LOAI_HOP_DONG.map((l) => ({ value: l, label: t(`hopDong.loai.${l}`) })))
const luaChonBoPhan = computed<LuaChon<number>[]>(() => dsBoPhan.value.map((b) => ({ value: b.id, label: b.ten, moTa: b.ma })))
const loaiLoc = computed({ get: () => props.ds.loai.value, set: (v) => (props.ds.loai.value = v ?? null) })
const boPhanLoc = computed({ get: () => props.ds.boPhanId.value, set: (v) => (props.ds.boPhanId.value = v ?? null) })
const luaChonNhom = computed<LuaChon<NhomLaoDong>[]>(() => DS_NHOM_LAO_DONG.map((v) => ({ value: v, label: t(`chung.nhomLaoDong.${v}`) })))
const nhomLoc = computed({ get: () => props.ds.nhomLaoDong.value, set: (v) => (props.ds.nhomLaoDong.value = v ?? null) })
const luaChonNguong = computed<LuaChon<number>[]>(() => DS_NGUONG_HET_HAN.map((n) => ({ value: n, label: t('hopDong.danhSach.trongNgay', { n }) })))
const nguongLoc = computed({ get: () => props.ds.soNgayCanhBao.value, set: (v) => (props.ds.soNgayCanhBao.value = v ?? DS_NGUONG_HET_HAN[0]) })

const thongBao = useThongBaoStore()
async function xuat(): Promise<void> {
  try {
    await props.ds.xuatExcel()
    thongBao.thanhCong(t('hopDong.danhSach.daXuat'))
  } catch (e) {
    thongBao.loi(t('hopDong.danhSach.khongXuatDuoc'), chuanHoaLoi(e).message)
  }
}

const cot = computed<TableColumn<HopDongFieldsFragment>[]>(() => [
  { key: 'soHopDong', label: t('hopDong.danhSach.cot.so'), width: '150px' },
  { key: 'nhanVien', label: t('hopDong.danhSach.cot.nhanVien') },
  { key: 'loai', label: t('hopDong.danhSach.cot.loai'), width: '170px' },
  { key: 'thoiHan', label: t('hopDong.danhSach.cot.thoiHan'), width: '210px' },
  { key: 'luongThoaThuan', label: t('hopDong.danhSach.cot.luong'), width: '150px', align: 'right' },
  { key: 'trangThai', label: t('hopDong.danhSach.cot.trangThai'), width: '190px' },
])
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinDataTable
      :columns="cot" :rows="props.ds.danhSach.value" :row-key="(r) => r.id"
      :loading="props.ds.loading.value && props.ds.danhSach.value.length === 0"
      :caption="t('hopDong.danhSach.cot.so')" :empty-title="t('hopDong.danhSach.rong')"
      :empty-description="t('hopDong.danhSach.rongMoTa')" clickable @row-click="emit('chon', $event)"
    >
      <template #toolbar>
        <WinTextBox
          v-model="props.ds.tuKhoa.value" type="search" :placeholder="t('hopDong.danhSach.timKiem')"
          :aria-label="t('chung.timKiem')" :icon="Search" clearable class="w-72"
        />
        <WinComboBox
          v-model="loaiLoc" :options="luaChonLoai" :placeholder="t('hopDong.danhSach.locLoai')"
          :aria-label="t('hopDong.danhSach.locLoai')" clearable class="w-52"
        />
        <WinComboBox
          v-model="boPhanLoc" :options="luaChonBoPhan" :placeholder="t('hopDong.danhSach.locBoPhan')"
          :aria-label="t('hopDong.danhSach.locBoPhan')" clearable class="w-52"
        />
        <WinComboBox
          v-model="nhomLoc" :options="luaChonNhom" :placeholder="t('hopDong.danhSach.locNhom')"
          :aria-label="t('hopDong.danhSach.locNhom')" clearable class="w-52"
        />
        <WinComboBox
          v-if="props.laTabSapHetHan" v-model="nguongLoc" :options="luaChonNguong"
          :aria-label="t('hopDong.danhSach.nguong')" class="w-40"
        />
        <WinButton
          :icon="FileSpreadsheet" :loading="props.ds.dangXuat.value" :disabled="props.ds.tongSo.value === 0"
          :class="props.duocTao ? '' : 'ml-auto'" @click="xuat"
        >
          {{ t('hopDong.danhSach.xuatExcel') }}
        </WinButton>
        <WinButton v-if="props.duocTao" variant="accent" :icon="Plus" class="ml-auto" @click="emit('taoMoi')">
          {{ t('hopDong.danhSach.taoMoi') }}
        </WinButton>
      </template>
      <template #cell-soHopDong="{ row }">
        <span class="font-mono">{{ row.soHopDong }}</span>
      </template>
      <template #cell-nhanVien="{ row }">
        <span class="flex flex-col">
          <span>{{ row.nhanVien.hoTen }} <span class="font-mono text-xs text-fg-muted">({{ row.nhanVien.maNhanVien }})</span></span>
          <span class="text-xs text-fg-muted">{{ row.nhanVien.tenBoPhan }}</span>
        </span>
      </template>
      <template #cell-loai="{ row }">
        <span class="flex flex-col">
          <span>{{ t(`hopDong.loai.${row.loai}`) }}</span>
          <span class="text-xs text-fg-muted">{{ t(`hopDong.danhSach.nhom.${row.nhomLaoDong}`) }}</span>
        </span>
      </template>
      <template #cell-thoiHan="{ row }">
        <ThoiHanHopDong :hop-dong="row" />
      </template>
      <template #cell-luongThoaThuan="{ row }">
        <span v-if="row.anLuong" class="text-fg-subtle">{{ t('hopDong.danhSach.luongAn') }}</span>
        <span v-else class="tabular-nums">{{ dinhDangTien(row.luongThoaThuan) }}</span>
      </template>
      <template #cell-trangThai="{ row }">
        <BadgeTrangThaiHopDong :trang-thai="row.trangThai" />
      </template>
    </WinDataTable>
    <WinInfoBar v-if="props.ds.error.value" severity="error" :message="chuanHoaLoi(props.ds.error.value).message" />
    <WinCursorPager
      :trang="props.ds.trang.value" :kich-thuoc="KICH_THUOC_TRANG_HOP_DONG" :so-dong="props.ds.danhSach.value.length"
      :tong-so="props.ds.tongSo.value" :co-trang-sau="props.ds.coTrangSau.value" :loading="props.ds.loading.value"
      :don-vi="t('hopDong.danhSach.donVi')" @trang-sau="props.ds.trangSau" @trang-truoc="props.ds.trangTruoc"
    />
  </div>
</template>
