<script setup lang="ts">
import { ref } from 'vue'
import { Search } from 'lucide-vue-next'
import { WinBadge, WinCheckbox, WinDataTable, WinTextBox } from '@/components/ui'
import { useDataTable } from '@/composables/useDataTable'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { StatusVariant, TableColumn } from '@/types/ui'
import { dinhDangNgay, dinhDangTien } from '@/utils/dinhDang'

/** Dữ liệu minh họa cho thư viện giao diện (chỉ chạy ở môi trường dev). Cột có `group` ⇒ hàng tiêu đề nhóm. */
interface NhanVienMau {
  id: number
  maNhanVien: string
  hoTen: string
  boPhan: string
  ngayVaoLam: string
  luongCoBan: number
  trangThai: 'CHINH_THUC' | 'THU_VIEC' | 'SAP_HET_HAN'
}

const HO = ['Nguyễn', 'Trần', 'Lê', 'Phạm', 'Hoàng', 'Đặng', 'Võ', 'Bùi']
const TEN = ['An', 'Bình', 'Châu', 'Dũng', 'Giang', 'Hạnh', 'Khoa', 'Linh', 'Minh', 'Ngọc', 'Phúc', 'Quyên']
const BO_PHAN = ['Lễ tân', 'Buồng phòng', 'F&B', 'Bếp', 'An ninh', 'Kế toán']
const TRANG_THAI: NhanVienMau['trangThai'][] = ['CHINH_THUC', 'CHINH_THUC', 'THU_VIEC', 'SAP_HET_HAN']

const duLieu: NhanVienMau[] = Array.from({ length: 57 }, (_, i) => ({
  id: i + 1,
  maNhanVien: `NV${String(i + 1).padStart(4, '0')}`,
  hoTen: `${HO[i % HO.length]} Thị ${TEN[(i * 7) % TEN.length]}`,
  boPhan: BO_PHAN[i % BO_PHAN.length] ?? '',
  ngayVaoLam: `20${String(18 + (i % 8))}-${String((i % 12) + 1).padStart(2, '0')}-${String((i % 27) + 1).padStart(2, '0')}`,
  luongCoBan: 6_500_000 + ((i * 370_000) % 9_000_000),
  trangThai: TRANG_THAI[i % TRANG_THAI.length] ?? 'CHINH_THUC',
}))

const BADGE_TRANG_THAI: Record<NhanVienMau['trangThai'], { nhan: string; bienThe: StatusVariant }> = {
  CHINH_THUC: { nhan: 'Chính thức', bienThe: 'success' },
  THU_VIEC: { nhan: 'Thử việc', bienThe: 'info' },
  SAP_HET_HAN: { nhan: 'HĐ sắp hết hạn', bienThe: 'warning' },
}

const cot: TableColumn<NhanVienMau>[] = [
  { key: 'maNhanVien', label: 'Mã NV', sortable: true, width: '110px' },
  { key: 'hoTen', label: 'Họ và tên', sortable: true },
  { key: 'boPhan', label: 'Bộ phận', sortable: true },
  { key: 'ngayVaoLam', label: 'Ngày vào làm', group: 'Công việc', sortable: true, format: (v) => dinhDangNgay(v as string) },
  { key: 'luongCoBan', label: 'Lương cơ bản', group: 'Công việc', sortable: true, align: 'right', format: (v) => dinhDangTien(v as number) },
  { key: 'trangThai', label: 'Trạng thái' },
]

const dangTai = ref(false)
const { search, sort, page, pageSize, total, pageRows } = useDataTable(() => (dangTai.value ? [] : duLieu), {
  columns: cot,
  searchBy: (nv) => [nv.maNhanVien, nv.hoTen, nv.boPhan],
  pageSize: 10,
})

const thongBao = useThongBaoStore()
</script>

<template>
  <WinDataTable
    v-model:sort="sort"
    v-model:page="page"
    v-model:page-size="pageSize"
    :columns="cot"
    :rows="pageRows"
    :row-key="(nv) => nv.id"
    :total="total"
    :loading="dangTai"
    caption="Danh sách nhân viên mẫu"
    empty-title="Không tìm thấy nhân viên"
    empty-description="Thử từ khóa khác, VD: “nguyen” hoặc “le tan”."
    clickable
    @row-click="(nv) => thongBao.thongTin('Mở hồ sơ', `${nv.maNhanVien} – ${nv.hoTen}`)"
  >
    <template #toolbar>
      <div class="w-full max-w-xs">
        <WinTextBox v-model="search" type="search" placeholder="Tìm theo mã, tên, bộ phận…" :icon="Search" clearable />
      </div>
      <WinCheckbox v-model="dangTai" class="ml-auto" label="Giả lập đang tải" />
    </template>

    <template #cell-hoTen="{ row }">
      <span class="font-medium">{{ row.hoTen }}</span>
    </template>
    <template #cell-trangThai="{ row }">
      <WinBadge :variant="BADGE_TRANG_THAI[row.trangThai].bienThe" dot>{{ BADGE_TRANG_THAI[row.trangThai].nhan }}</WinBadge>
    </template>
  </WinDataTable>
</template>
