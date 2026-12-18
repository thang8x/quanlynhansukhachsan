<script setup lang="ts">
import { watch } from 'vue'
import { RefreshCw, X } from 'lucide-vue-next'
import { WinBadge, WinButton, WinComboBox, WinCursorPager, WinDataTable, WinDatePicker, WinInfoBar } from '@/components/ui'
import { useNhatKyDangNhap } from '@/composables/useTaiKhoan'
import type { NhatKyDangNhapQuery } from '@/graphql/generated/graphql'
import type { LuaChon, TableColumn } from '@/types/ui'
import { dinhDangNgayGio } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Nhật ký đăng nhập" (B2C.3) – lọc theo tài khoản (từ bảng tài khoản), khoảng ngày, kết quả. */
export interface TaiKhoanLoc {
  id: number
  tenDangNhap: string
}
const taiKhoan = defineModel<TaiKhoanLoc | null>('taiKhoan', { default: null })

type DongNhatKy = NonNullable<NonNullable<NhatKyDangNhapQuery['nhatKyDangNhap']>['nodes']>[number]
const KICH_THUOC = 50

const nk = useNhatKyDangNhap()
watch(taiKhoan, (tk) => (nk.nguoiDungId.value = tk?.id ?? null), { immediate: true })

const LUA_CHON_KET_QUA: LuaChon<'tat-ca' | 'thanh-cong' | 'that-bai'>[] = [
  { value: 'tat-ca', label: 'Mọi kết quả' },
  { value: 'thanh-cong', label: 'Thành công' },
  { value: 'that-bai', label: 'Thất bại' },
]

const COT: TableColumn<DongNhatKy>[] = [
  { key: 'thoiDiem', label: 'Thời điểm', width: '160px', format: (v) => dinhDangNgayGio(v as string) },
  { key: 'tenDangNhap', label: 'Tên đăng nhập', width: '180px' },
  { key: 'thanhCong', label: 'Kết quả', width: '200px' },
  { key: 'diaChiIP', label: 'Địa chỉ IP', width: '140px', format: (v) => (v as string | null) ?? '—' },
  { key: 'userAgent', label: 'Thiết bị / trình duyệt' },
]
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinDataTable
      :columns="COT"
      :rows="nk.danhSach.value"
      :row-key="(r) => r.id"
      :loading="nk.loading.value && nk.danhSach.value.length === 0"
      caption="Nhật ký đăng nhập"
      empty-title="Không có lượt đăng nhập phù hợp"
    >
      <template #toolbar>
        <span v-if="taiKhoan" class="flex items-center gap-1 rounded-md bg-accent-soft py-1 pl-3 pr-1 text-sm text-accent">
          Tài khoản: <strong>{{ taiKhoan.tenDangNhap }}</strong>
          <WinButton variant="subtle" size="sm" icon-only :icon="X" aria-label="Bỏ lọc tài khoản" @click="taiKhoan = null" />
        </span>
        <WinDatePicker v-model="nk.tuNgay.value" placeholder="Từ ngày" clearable :max="nk.denNgay.value || undefined" class="w-44" />
        <WinDatePicker v-model="nk.denNgay.value" placeholder="Đến ngày" clearable :min="nk.tuNgay.value || undefined" class="w-44" />
        <WinComboBox
          :model-value="nk.thanhCong.value"
          :options="LUA_CHON_KET_QUA"
          class="w-44"
          aria-label="Lọc theo kết quả"
          @update:model-value="nk.thanhCong.value = $event ?? 'tat-ca'"
        />
        <WinButton :icon="RefreshCw" class="ml-auto" :loading="nk.loading.value" @click="nk.refetch()">Làm mới</WinButton>
      </template>
      <template #cell-thanhCong="{ row }">
        <WinBadge v-if="row.thanhCong" variant="success" dot>Thành công</WinBadge>
        <span v-else class="flex flex-col items-start gap-0.5">
          <WinBadge variant="danger" dot>Thất bại</WinBadge>
          <span v-if="row.lyDoThatBai" class="text-xs text-fg-muted">{{ row.lyDoThatBai }}</span>
        </span>
      </template>
      <template #cell-userAgent="{ row }">
        <span class="line-clamp-1 text-xs text-fg-muted" :title="row.userAgent ?? undefined">{{ row.userAgent ?? '—' }}</span>
      </template>
    </WinDataTable>
    <WinInfoBar v-if="nk.error.value" severity="error" :message="chuanHoaLoi(nk.error.value).message" />
    <WinCursorPager
      :trang="nk.trang.value"
      :kich-thuoc="KICH_THUOC"
      :so-dong="nk.danhSach.value.length"
      :tong-so="nk.tongSo.value"
      :co-trang-sau="nk.coTrangSau.value"
      :loading="nk.loading.value"
      don-vi="lượt"
      @trang-sau="nk.trangSau"
      @trang-truoc="nk.trangTruoc"
    />
  </div>
</template>
