<script setup lang="ts">
import { computed, ref } from 'vue'
import { History, KeyRound, Lock, LockOpen, Pencil, Plus, Search } from 'lucide-vue-next'
import {
  WinBadge, WinButton, WinComboBox, WinCursorPager, WinDataTable, WinDialog, WinInfoBar, WinTextBox,
} from '@/components/ui'
import MatKhauTamDialog from '@/components/tai-khoan/MatKhauTamDialog.vue'
import TaiKhoanDrawer from '@/components/tai-khoan/TaiKhoanDrawer.vue'
import { useQuyen } from '@/composables/useQuyen'
import { KICH_THUOC_TRANG_TAI_KHOAN, useDanhSachTaiKhoan, useGhiTaiKhoan } from '@/composables/useTaiKhoan'
import { useDanhSachVaiTro } from '@/composables/useVaiTro'
import type { TaiKhoanFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { useXacThucStore } from '@/stores/useXacThucStore'
import type { LuaChon, TableColumn } from '@/types/ui'
import { dinhDangNgayGio } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tab "Tài khoản": lọc, bảng, tạo/sửa, khóa/mở khóa, đặt lại mật khẩu (module-2/05 §3.7). */
const emit = defineEmits<{ xemNhatKy: [tk: TaiKhoanFieldsFragment] }>()

const ds = useDanhSachTaiKhoan()
const { luaChon: luaChonVaiTro } = useDanhSachVaiTro()
const { coQuyen } = useQuyen()
const quanLy = computed(() => coQuyen('TAI_KHOAN.QUAN_LY'))
const toiId = computed(() => useXacThucStore().nguoiDung?.id ?? null)

const LUA_CHON_TRANG_THAI: LuaChon<'tat-ca' | 'hoat-dong' | 'khoa'>[] = [
  { value: 'tat-ca', label: 'Tất cả trạng thái' },
  { value: 'hoat-dong', label: 'Đang hoạt động' },
  { value: 'khoa', label: 'Đã khóa' },
]
const trangThaiLoc = computed({
  get: () => ds.trangThai.value,
  set: (v) => (ds.trangThai.value = v ?? 'tat-ca'),
})

const COT: TableColumn<TaiKhoanFieldsFragment>[] = [
  { key: 'tenDangNhap', label: 'Tài khoản' },
  { key: 'nhanVien', label: 'Nhân viên liên kết' },
  { key: 'vaiTro', label: 'Vai trò' },
  { key: 'trangThai', label: 'Trạng thái', width: '160px' },
  { key: 'lanDangNhapCuoi', label: 'Đăng nhập cuối', width: '150px', format: (v) => (v ? dinhDangNgayGio(v as string) : '—') },
  { key: 'thaoTac', label: '', align: 'right', width: '168px' },
]

// Tạo / sửa
const moDrawer = ref(false)
const dangSua = ref<TaiKhoanFieldsFragment | null>(null)
function moForm(tk: TaiKhoanFieldsFragment | null): void {
  dangSua.value = tk
  moDrawer.value = true
}

// Mật khẩu tạm (tạo mới / đặt lại) – hiện một lần.
const matKhauTam = ref<{ ten: string; matKhau: string } | null>(null)
const moMatKhau = ref(false)
function hienMatKhau(ten: string, matKhau: string): void {
  matKhauTam.value = { ten, matKhau }
  moMatKhau.value = true
}

// Khóa / mở khóa / đặt lại – luôn xác nhận.
type HanhDong = 'khoa' | 'mo-khoa' | 'dat-lai'
const xacNhan = ref<{ loai: HanhDong; tk: TaiKhoanFieldsFragment } | null>(null)
const moXacNhan = ref(false)
function hoi(loai: HanhDong, tk: TaiKhoanFieldsFragment): void {
  xacNhan.value = { loai, tk }
  moXacNhan.value = true
}
const NOI_DUNG: Record<HanhDong, { title: string; message: string; nut: string; nguyHiem: boolean }> = {
  'khoa': {
    title: 'Khóa tài khoản?',
    message: 'Người dùng bị đăng xuất khỏi mọi thiết bị ngay lập tức và không thể đăng nhập cho đến khi được mở khóa.',
    nut: 'Khóa', nguyHiem: true,
  },
  'mo-khoa': { title: 'Mở khóa tài khoản?', message: 'Người dùng có thể đăng nhập lại bằng mật khẩu hiện có.', nut: 'Mở khóa', nguyHiem: false },
  'dat-lai': {
    title: 'Đặt lại mật khẩu?',
    message: 'Hệ thống sinh mật khẩu tạm mới, đăng xuất mọi phiên hiện tại và buộc người dùng đổi mật khẩu ở lần đăng nhập tới.',
    nut: 'Đặt lại', nguyHiem: true,
  },
}
const { dangLuu, khoaAsync, moKhoaAsync, datLaiMatKhauAsync } = useGhiTaiKhoan()
const thongBao = useThongBaoStore()
async function thucHien(): Promise<void> {
  const x = xacNhan.value
  if (!x) return
  try {
    if (x.loai === 'khoa') {
      await khoaAsync(x.tk.id)
      thongBao.thanhCong('Đã khóa tài khoản', x.tk.tenDangNhap)
    } else if (x.loai === 'mo-khoa') {
      await moKhoaAsync(x.tk.id)
      thongBao.thanhCong('Đã mở khóa tài khoản', x.tk.tenDangNhap)
    } else {
      const kq = await datLaiMatKhauAsync(x.tk.id)
      hienMatKhau(kq.taiKhoan.tenDangNhap, kq.matKhauTam)
    }
  } catch (e) {
    thongBao.loi('Không thực hiện được', chuanHoaLoi(e).message)
  } finally {
    moXacNhan.value = false
  }
}
</script>

<template>
  <div class="flex flex-col gap-3">
    <WinDataTable
      :columns="COT"
      :rows="ds.danhSach.value"
      :row-key="(r) => r.id"
      :loading="ds.loading.value && ds.danhSach.value.length === 0"
      caption="Danh sách tài khoản"
      empty-title="Không có tài khoản phù hợp"
      empty-description="Thử đổi từ khóa hoặc bộ lọc."
    >
      <template #toolbar>
        <WinTextBox v-model="ds.tuKhoa.value" type="search" placeholder="Tên đăng nhập, họ tên, email…" :icon="Search" clearable class="w-72" aria-label="Tìm tài khoản" />
        <WinComboBox v-model="ds.vaiTroId.value" :options="luaChonVaiTro" placeholder="Tất cả vai trò" clearable class="w-52" aria-label="Lọc theo vai trò" />
        <WinComboBox v-model="trangThaiLoc" :options="LUA_CHON_TRANG_THAI" class="w-48" aria-label="Lọc theo trạng thái" />
        <WinButton v-if="quanLy" variant="accent" :icon="Plus" class="ml-auto" @click="moForm(null)">Tạo tài khoản</WinButton>
      </template>
      <template #cell-tenDangNhap="{ row }">
        <span class="flex flex-col">
          <span class="font-semibold">{{ row.tenDangNhap }}</span>
          <span class="text-xs text-fg-muted">{{ row.hoTen }}<template v-if="row.email"> · {{ row.email }}</template></span>
        </span>
      </template>
      <template #cell-nhanVien="{ row }">
        <span v-if="row.nhanVien" class="flex flex-col">
          <span>{{ row.nhanVien.hoTen }} ({{ row.nhanVien.maNhanVien }})</span>
          <span class="text-xs text-fg-muted">{{ row.nhanVien.tenBoPhan }}</span>
        </span>
        <span v-else class="text-fg-muted">Chưa liên kết</span>
      </template>
      <template #cell-vaiTro="{ row }">
        <span class="flex flex-wrap gap-1">
          <WinBadge v-for="v in row.vaiTro" :key="v.id" variant="accent" size="sm">{{ v.tenHienThi }}</WinBadge>
        </span>
      </template>
      <template #cell-trangThai="{ row }">
        <span class="flex flex-col items-start gap-1">
          <WinBadge v-if="!row.dangHoatDong" variant="danger" dot>Đã khóa</WinBadge>
          <WinBadge v-else-if="row.dangBiKhoaDenLuc" variant="warning" dot :title="`Đến ${dinhDangNgayGio(row.dangBiKhoaDenLuc)}`">Tạm khóa</WinBadge>
          <WinBadge v-else variant="success" dot>Hoạt động</WinBadge>
          <WinBadge v-if="row.batBuocDoiMatKhau && row.dangHoatDong" variant="info" size="sm">Chờ đổi mật khẩu</WinBadge>
        </span>
      </template>
      <template #cell-thaoTac="{ row }">
        <div class="flex justify-end gap-1">
          <WinButton variant="subtle" size="sm" icon-only :icon="History" :aria-label="`Nhật ký đăng nhập của ${row.tenDangNhap}`" @click="emit('xemNhatKy', row)" />
          <template v-if="quanLy">
            <WinButton variant="subtle" size="sm" icon-only :icon="Pencil" :aria-label="`Sửa ${row.tenDangNhap}`" @click="moForm(row)" />
            <WinButton variant="subtle" size="sm" icon-only :icon="KeyRound" :aria-label="`Đặt lại mật khẩu ${row.tenDangNhap}`" @click="hoi('dat-lai', row)" />
            <WinButton
              v-if="row.dangHoatDong"
              variant="subtle" size="sm" icon-only :icon="Lock"
              :disabled="row.id === toiId"
              :aria-label="row.id === toiId ? 'Không thể tự khóa tài khoản của mình' : `Khóa ${row.tenDangNhap}`"
              @click="hoi('khoa', row)"
            />
            <WinButton v-else variant="subtle" size="sm" icon-only :icon="LockOpen" :aria-label="`Mở khóa ${row.tenDangNhap}`" @click="hoi('mo-khoa', row)" />
          </template>
        </div>
      </template>
    </WinDataTable>
    <WinInfoBar v-if="ds.error.value" severity="error" :message="chuanHoaLoi(ds.error.value).message" />
    <WinCursorPager
      :trang="ds.trang.value"
      :kich-thuoc="KICH_THUOC_TRANG_TAI_KHOAN"
      :so-dong="ds.danhSach.value.length"
      :tong-so="ds.tongSo.value"
      :co-trang-sau="ds.coTrangSau.value"
      :loading="ds.loading.value"
      don-vi="tài khoản"
      @trang-sau="ds.trangSau"
      @trang-truoc="ds.trangTruoc"
    />
  </div>

  <TaiKhoanDrawer v-model:open="moDrawer" :tai-khoan="dangSua" @da-tao="hienMatKhau" />
  <MatKhauTamDialog
    v-model:open="moMatKhau"
    :ten-dang-nhap="matKhauTam?.ten ?? ''"
    :mat-khau="matKhauTam?.matKhau ?? null"
    @dong="matKhauTam = null"
  />
  <WinDialog
    v-if="xacNhan"
    v-model:open="moXacNhan"
    :title="NOI_DUNG[xacNhan.loai].title"
    :message="`${xacNhan.tk.tenDangNhap} – ${NOI_DUNG[xacNhan.loai].message}`"
    :confirm-text="NOI_DUNG[xacNhan.loai].nut"
    :tone="NOI_DUNG[xacNhan.loai].nguyHiem ? 'danger' : 'default'"
    :loading="dangLuu"
    @confirm="thucHien"
  />
</template>
