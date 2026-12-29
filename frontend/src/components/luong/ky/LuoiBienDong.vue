<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { Download, FileUp, Pencil, Plus, Search, Trash2 } from 'lucide-vue-next'
import {
  WinButton, WinComboBox, WinCursorPager, WinDataTable, WinDialog, WinInfoBar, WinTextBox,
} from '@/components/ui'
import FormBienDong from '@/components/luong/ky/FormBienDong.vue'
import ModalImportBienDong from '@/components/luong/ky/ModalImportBienDong.vue'
import {
  KICH_THUOC_TRANG_BIEN_DONG, useBienDongLuong, useGhiBienDongLuong, useTepMauBienDong, useTongBienDong, type BoLocBienDong,
} from '@/composables/useBienDongLuong'
import { useKhoanLuong } from '@/composables/useCauHinhLuong'
import { useHienThiLuong } from '@/composables/useHienThiLuong'
import { useCayBoPhan } from '@/composables/useToChuc'
import { useTuKhoaTre } from '@/composables/useTrangCursor'
import type { BienDongLuongFieldsFragment, KyLuongLuongFieldsFragment, NguonBienDong } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon, TableColumn } from '@/types/ui'
import { luaChonBoPhan } from '@/utils/cayBoPhan'
import { dinhDangTien } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Tab "Biến động" của kỳ (FR-BD-01..04, module-6/05 §3.4): lọc BP / khoản / nguồn + tìm NV, cursor 50 dòng,
 * tổng theo khoản dạng chip; thêm / sửa (drawer), xóa (Q9010), import Excel, tải mẫu. `choPhepNhap` = false ⇒ chỉ xem.
 */
type BienDong = BienDongLuongFieldsFragment
const props = defineProps<{ ky: KyLuongLuongFieldsFragment; choPhepNhap: boolean; coQuyenGhi: boolean }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { tenKhoan } = useHienThiLuong()
const ghi = useGhiBienDongLuong()
const taiMau = useTepMauBienDong()

const boPhanId = ref<number | null>(null)
const khoanLuongId = ref<number | null>(null)
const nguon = ref<NguonBienDong | null>(null)
const { tuKhoa, daAp } = useTuKhoaTre()
const boLoc = computed<BoLocBienDong>(() => ({ boPhanId: boPhanId.value, khoanLuongId: khoanLuongId.value, nguon: nguon.value, timKiem: daAp.value }))
const bd = useBienDongLuong(() => props.ky.id, boLoc)
const tong = useTongBienDong(() => props.ky.id)

const cay = useCayBoPhan()
const khoan = useKhoanLuong(true)
const boPhanOptions = computed(() => luaChonBoPhan(cay.danhSach.value))
const khoanOptions = computed<LuaChon<number>[]>(() => khoan.danhSach.value.filter((k) => k.nhapTay)
  .map((k) => ({ value: k.id, label: tenKhoan(k.ma, k.ten), moTa: k.ma })))
const nguonOptions = computed<LuaChon<NguonBienDong>[]>(() =>
  (['NHAP_TAY', 'IMPORT_EXCEL'] as const).map((v) => ({ value: v, label: t(`luong.nguon.${v}`) })))

const sua = computed(() => props.choPhepNhap && props.coQuyenGhi)
const COT = computed<TableColumn<BienDong>[]>(() => [
  { key: 'maNhanVien', label: t('luong.bienDong.cot.maNhanVien'), width: '110px' },
  { key: 'hoTen', label: t('luong.bienDong.cot.hoTen') },
  { key: 'tenBoPhan', label: t('luong.bienDong.cot.boPhan'), width: '150px', format: (v) => (v as string | null) ?? t('chung.khongCo') },
  { key: 'tenKhoan', label: t('luong.bienDong.cot.khoan'), width: '190px', value: (r) => tenKhoan(r.maKhoan, r.tenKhoan) },
  { key: 'soTien', label: t('luong.bienDong.cot.soTien'), align: 'right', width: '150px' },
  { key: 'kyGoc', label: t('luong.bienDong.cot.kyGoc'), width: '90px', format: (v) => (v as string | null) ?? '' },
  { key: 'nguon', label: t('luong.bienDong.cot.nguon'), width: '120px', format: (v) => t(`luong.nguon.${String(v)}`) },
  { key: 'ghiChu', label: t('luong.bienDong.cot.ghiChu'), width: '180px', format: (v) => (v as string | null) ?? '' },
  ...(sua.value ? [{ key: 'id', label: t('luong.thaoTac'), align: 'right' as const, width: '96px' }] : []),
])

const moForm = ref(false)
const moImport = ref(false)
const banGhi = ref<BienDong | null>(null)
const canXoa = ref<BienDong | null>(null)
const moXoa = computed({ get: () => canXoa.value !== null, set: (v: boolean) => { if (!v) canXoa.value = null } })
function moSua(x: BienDong | null): void {
  banGhi.value = x
  moForm.value = true
}

async function xoa(x: BienDong): Promise<void> {
  try {
    await ghi.xoaAsync(x.id, x.rowVersion)
    thongBao.thanhCong(t('thongBao.N9014'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    canXoa.value = null
  }
}
async function taiTepMau(): Promise<void> {
  try { await taiMau() } catch (e) { thongBao.loi(chuanHoaLoi(e).message) }
}
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinInfoBar v-if="bd.error.value" severity="error" :message="chuanHoaLoi(bd.error.value).message" />
    <div v-if="tong.danhSach.value.length" class="flex flex-wrap items-center gap-2" :aria-label="t('luong.bienDong.tong')">
      <span class="text-xs font-medium text-fg-muted">{{ t('luong.bienDong.tong') }}</span>
      <span
        v-for="x in tong.danhSach.value" :key="x.khoanLuongId"
        class="inline-flex items-center gap-2 rounded-md border border-stroke bg-card px-2.5 py-1 text-xs"
      >
        <span class="size-1.5 rounded-full" :class="x.loaiKhoan === 'KHAU_TRU' ? 'bg-danger-fg' : 'bg-success-fg'" aria-hidden="true" />
        <span class="text-fg">{{ tenKhoan(x.maKhoan, x.tenKhoan) }}</span>
        <span class="font-semibold tabular-nums">{{ dinhDangTien(x.tongTien) }}</span>
        <span class="text-fg-muted tabular-nums">· {{ x.soDong }} {{ t('luong.bienDong.donVi') }}</span>
      </span>
    </div>
    <WinDataTable
      :columns="COT" :rows="bd.danhSach.value" :row-key="(r) => r.id" :loading="bd.loading.value && !bd.danhSach.value.length"
      :page-size="KICH_THUOC_TRANG_BIEN_DONG" :caption="t('luong.ky.tab.bienDong')"
      :empty-title="t('luong.bienDong.rong')" :empty-description="t('luong.bienDong.rongMoTa')"
    >
      <template #toolbar>
        <WinComboBox v-model="boPhanId" :options="boPhanOptions" :placeholder="t('luong.bienDong.tatCaBoPhan')" clearable class="w-52" />
        <WinComboBox v-model="khoanLuongId" :options="khoanOptions" :placeholder="t('luong.bienDong.tatCaKhoan')" clearable class="w-52" />
        <WinComboBox v-model="nguon" :options="nguonOptions" :placeholder="t('luong.bienDong.tatCaNguon')" clearable class="w-40" />
        <WinTextBox v-model="tuKhoa" type="search" :icon="Search" :placeholder="t('luong.bienDong.timKiem')" class="w-56" />
        <div v-if="coQuyenGhi" class="ml-auto flex gap-2">
          <WinButton variant="subtle" :icon="Download" @click="taiTepMau">{{ t('luong.bienDong.taiMau') }}</WinButton>
          <WinButton :icon="FileUp" :disabled="!choPhepNhap" @click="moImport = true">{{ t('luong.bienDong.import') }}</WinButton>
          <WinButton variant="accent" :icon="Plus" :disabled="!choPhepNhap" @click="moSua(null)">{{ t('luong.bienDong.them') }}</WinButton>
        </div>
      </template>
      <template #cell-soTien="{ row }">
        <span class="tabular-nums" :class="row.loaiKhoan === 'KHAU_TRU' ? 'text-danger-fg' : ''">
          {{ row.loaiKhoan === 'KHAU_TRU' ? '−' : '' }}{{ dinhDangTien(row.soTien) }}
        </span>
      </template>
      <template #cell-id="{ row }">
        <div class="flex justify-end gap-1">
          <WinButton variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="t('chung.sua')" :title="t('chung.sua')" @click="moSua(row)" />
          <WinButton
            variant="subtle" size="sm" icon-only :icon="Trash2" :aria-label="t('luong.bienDong.xoa')" :title="t('luong.bienDong.xoa')"
            @click="canXoa = row"
          />
        </div>
      </template>
    </WinDataTable>
    <WinCursorPager
      :trang="bd.trang.value" :kich-thuoc="KICH_THUOC_TRANG_BIEN_DONG" :so-dong="bd.danhSach.value.length" :tong-so="bd.tongSo.value"
      :co-trang-sau="bd.coTrangSau.value" :loading="bd.loading.value" :don-vi="t('luong.bienDong.donVi')"
      @trang-sau="bd.trangSau" @trang-truoc="bd.trangTruoc"
    />
  </div>

  <FormBienDong v-model:open="moForm" :ky="ky" :ban-ghi="banGhi" />
  <ModalImportBienDong v-model:open="moImport" :ky-luong-id="ky.id" />
  <WinDialog
    v-model:open="moXoa" :title="t('luong.bienDong.tieuDeXoa')" tone="danger"
    :message="t('thongBao.Q9010', { khoan: canXoa ? tenKhoan(canXoa.maKhoan, canXoa.tenKhoan) : '', hoTen: canXoa?.hoTen ?? '' })"
    :confirm-text="t('luong.bienDong.xoa')" :cancel-text="t('chung.huy')" :loading="ghi.dangLuu.value"
    @confirm="canXoa && xoa(canXoa)"
  />
</template>
