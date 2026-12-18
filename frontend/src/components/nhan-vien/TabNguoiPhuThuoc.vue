<script setup lang="ts">
import { ref } from 'vue'
import { CalendarX, Pencil, Plus, Trash2 } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinDatePicker, WinDialog } from '@/components/ui'
import NguoiPhuThuocDrawer from './NguoiPhuThuocDrawer.vue'
import { NHAN_DANG_KY_NPT } from '@/composables/useNhanVien'
import { useGhiNhanVien } from '@/composables/useGhiNhanVien'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { NguoiPhuThuocFieldsFragment, TrangThaiDangKyNpt } from '@/graphql/generated/graphql'
import type { StatusVariant, TableColumn } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Người phụ thuộc (FR-NV-06). Đã đăng ký thuế ⇒ không xóa, chỉ kết thúc giảm trừ.
 * `duocSua`: thêm / kết thúc / xóa; `duocSuaChiTiet`: sửa thông tin (cần xem bản rõ CCCD/MST – D4).
 */
const props = defineProps<{
  nhanVienId: number
  danhSach: readonly NguoiPhuThuocFieldsFragment[]
  duocSua: boolean
  duocSuaChiTiet: boolean
}>()

const MAU: Readonly<Record<TrangThaiDangKyNpt, StatusVariant>> = {
  CHUA_DANG_KY: 'neutral',
  DA_GUI_DANG_KY: 'info',
  DA_CO_MST: 'success',
  NGUNG_GIAM_TRU: 'warning',
}
const ngay = (v: unknown) => (typeof v === 'string' && v ? dinhDangNgay(v) : '—')
const COT: TableColumn<NguoiPhuThuocFieldsFragment>[] = [
  { key: 'hoTen', label: 'Họ tên' },
  { key: 'quanHe', label: 'Quan hệ', value: (r) => r.quanHe.ten },
  { key: 'ngaySinh', label: 'Ngày sinh', format: ngay },
  { key: 'maSoThue', label: 'MST' },
  { key: 'giamTru', label: 'Giảm trừ', value: (r) => `${ngay(r.giamTruTuNgay)} → ${r.giamTruDenNgay ? ngay(r.giamTruDenNgay) : 'nay'}` },
  { key: 'trangThaiDangKy', label: 'Đăng ký thuế' },
  { key: 'hanhDong', label: '', align: 'right', width: '120px' },
]

const daDangKy = (n: NguoiPhuThuocFieldsFragment) => n.trangThaiDangKy === 'DA_GUI_DANG_KY' || n.trangThaiDangKy === 'DA_CO_MST'

const moDrawer = ref(false)
const dangSua = ref<NguoiPhuThuocFieldsFragment | null>(null)
function moForm(n: NguoiPhuThuocFieldsFragment | null): void {
  dangSua.value = n
  moDrawer.value = true
}

const { dangLuu, ketThucGiamTruAsync, xoaNguoiPhuThuocAsync } = useGhiNhanVien()
const thongBao = useThongBaoStore()

const moKetThuc = ref(false)
const ngayKetThuc = ref('')
const canKetThuc = ref<NguoiPhuThuocFieldsFragment | null>(null)
function hoiKetThuc(n: NguoiPhuThuocFieldsFragment): void {
  canKetThuc.value = n
  ngayKetThuc.value = ''
  moKetThuc.value = true
}
async function ketThuc(): Promise<void> {
  const n = canKetThuc.value
  if (!n || !ngayKetThuc.value) return
  try {
    await ketThucGiamTruAsync({ id: n.id, giamTruDenNgay: ngayKetThuc.value, rowVersion: n.rowVersion })
    thongBao.thanhCong('Đã kết thúc giảm trừ', n.hoTen)
    moKetThuc.value = false
  } catch (e) {
    thongBao.loi('Không kết thúc được giảm trừ', chuanHoaLoi(e).message)
  }
}

const moXoa = ref(false)
const canXoa = ref<NguoiPhuThuocFieldsFragment | null>(null)
async function xoa(): Promise<void> {
  const n = canXoa.value
  if (!n) return
  try {
    await xoaNguoiPhuThuocAsync(n.id)
    thongBao.thanhCong('Đã xóa người phụ thuộc', n.hoTen)
    moXoa.value = false
  } catch (e) {
    thongBao.loi('Không xóa được', chuanHoaLoi(e).message)
  }
}
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinDataTable
      :columns="COT"
      :rows="props.danhSach"
      :row-key="(r) => r.id"
      caption="Người phụ thuộc"
      empty-title="Chưa có người phụ thuộc"
      empty-description="Người phụ thuộc dùng để tính giảm trừ gia cảnh thuế TNCN."
    >
      <template v-if="props.duocSua" #toolbar>
        <WinButton variant="accent" size="sm" :icon="Plus" class="ml-auto" @click="moForm(null)">Người phụ thuộc</WinButton>
      </template>
      <template #cell-trangThaiDangKy="{ row }">
        <WinBadge :variant="MAU[row.trangThaiDangKy]">{{ NHAN_DANG_KY_NPT[row.trangThaiDangKy] }}</WinBadge>
      </template>
      <template #cell-hanhDong="{ row }">
        <span v-if="props.duocSua" class="flex justify-end gap-1">
          <WinButton v-if="props.duocSuaChiTiet" size="sm" variant="subtle" icon-only :icon="Pencil" aria-label="Sửa" @click="moForm(row)" />
          <WinButton v-if="!row.giamTruDenNgay" size="sm" variant="subtle" icon-only :icon="CalendarX" aria-label="Kết thúc giảm trừ" @click="hoiKetThuc(row)" />
          <WinButton
            v-if="!daDangKy(row)"
            size="sm"
            variant="subtle"
            icon-only
            :icon="Trash2"
            aria-label="Xóa"
            @click="canXoa = row; moXoa = true"
          />
        </span>
      </template>
    </WinDataTable>

    <NguoiPhuThuocDrawer v-model:open="moDrawer" :nhan-vien-id="props.nhanVienId" :nguoi-phu-thuoc="dangSua" />

    <WinDialog v-model:open="moKetThuc" title="Kết thúc giảm trừ" confirm-text="Kết thúc" :loading="dangLuu" @confirm="ketThuc">
      <p class="mb-3 text-fg-muted">Người phụ thuộc: <strong class="text-fg">{{ canKetThuc?.hoTen }}</strong></p>
      <WinDatePicker v-model="ngayKetThuc" label="Giảm trừ đến ngày" required :min="canKetThuc?.giamTruTuNgay" />
    </WinDialog>

    <WinDialog
      v-model:open="moXoa"
      tone="danger"
      title="Xóa người phụ thuộc?"
      :message="`Xóa ${canXoa?.hoTen ?? ''} khỏi danh sách người phụ thuộc. Chỉ xóa được khi chưa đăng ký thuế.`"
      confirm-text="Xóa"
      :loading="dangLuu"
      @confirm="xoa"
    />
  </div>
</template>
