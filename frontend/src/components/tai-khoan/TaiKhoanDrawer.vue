<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import { WinButton, WinCheckbox, WinComboBox, WinDrawer, WinInfoBar, WinTextBox } from '@/components/ui'
import { useChonNhanVienLienKet, useGhiTaiKhoan } from '@/composables/useTaiKhoan'
import { useDanhSachVaiTro } from '@/composables/useVaiTro'
import type { TaiKhoanFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/** Tạo / sửa tài khoản (module-2/05 §3.7). `taiKhoan = null` → tạo mới, trả mật khẩu tạm qua `daTao`. */
const props = defineProps<{ taiKhoan: TaiKhoanFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ daTao: [tenDangNhap: string, matKhauTam: string] }>()

const MAU_TEN = /^[a-zA-Z0-9._-]{3,50}$/
const MAU_EMAIL = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
const DO_DAI = { hoTen: 200, email: 256, ghiChu: 500 } as const

const form = reactive({ tenDangNhap: '', hoTen: '', email: '', nhanVienId: null as number | null, ghiChu: '' })
const vaiTroIds = ref<number[]>([])
const loiTruong = reactive<Partial<Record<'tenDangNhap' | 'hoTen' | 'email' | 'nhanVienId' | 'vaiTro', string>>>({})
const loiChung = ref('')

const { danhSach: dsVaiTro } = useDanhSachVaiTro()
const { tuKhoa: tuKhoaNv, luaChon: luaChonNv } = useChonNhanVienLienKet()
const { dangLuu, taoAsync, capNhatAsync, ganVaiTroAsync } = useGhiTaiKhoan()
const thongBao = useThongBaoStore()

const laSua = computed(() => props.taiKhoan !== null)
/** Giữ NV đang liên kết trong danh sách để ô chọn luôn hiện đúng nhãn. */
const luaChonNhanVien = computed<LuaChon<number>[]>(() => {
  const nv = props.taiKhoan?.nhanVien
  const ds = luaChonNv.value
  if (!nv || ds.some((o) => o.value === nv.id)) return ds
  return [{ value: nv.id, label: `${nv.hoTen} (${nv.maNhanVien})`, moTa: nv.tenBoPhan }, ...ds]
})

watch(open, (mo) => {
  if (!mo) return
  const tk = props.taiKhoan
  Object.assign(form, {
    tenDangNhap: tk?.tenDangNhap ?? '',
    hoTen: tk?.hoTen ?? '',
    email: tk?.email ?? '',
    nhanVienId: tk?.nhanVienId ?? null,
    ghiChu: tk?.ghiChu ?? '',
  })
  vaiTroIds.value = tk?.vaiTro.map((v) => v.id) ?? []
  for (const k of Object.keys(loiTruong) as (keyof typeof loiTruong)[]) delete loiTruong[k]
  loiChung.value = ''
})

function batVaiTro(id: number, bat: boolean): void {
  vaiTroIds.value = bat ? [...new Set([...vaiTroIds.value, id])] : vaiTroIds.value.filter((v) => v !== id)
}

function kiemTra(): boolean {
  for (const k of Object.keys(loiTruong) as (keyof typeof loiTruong)[]) delete loiTruong[k]
  if (!laSua.value && !MAU_TEN.test(form.tenDangNhap.trim()))
    loiTruong.tenDangNhap = '3–50 ký tự: chữ không dấu, số, dấu chấm, gạch dưới, gạch ngang.'
  // Họ tên có thể bỏ trống khi tạo nếu đã chọn nhân viên (backend lấy từ hồ sơ).
  if (!form.hoTen.trim() && (laSua.value || !form.nhanVienId)) loiTruong.hoTen = 'Vui lòng nhập họ tên hoặc chọn nhân viên.'
  else if (form.hoTen.trim().length > DO_DAI.hoTen) loiTruong.hoTen = `Tối đa ${DO_DAI.hoTen} ký tự.`
  if (form.email.trim() && (!MAU_EMAIL.test(form.email.trim()) || form.email.trim().length > DO_DAI.email))
    loiTruong.email = 'Email không hợp lệ.'
  if (vaiTroIds.value.length === 0) loiTruong.vaiTro = 'Chọn ít nhất một vai trò.'
  return Object.keys(loiTruong).length === 0
}

const tuyChon = (s: string): string | null => s.trim() || null
const cungTapHop = (a: number[], b: number[]): boolean => a.length === b.length && a.every((x) => b.includes(x))

async function luu(): Promise<void> {
  if (!kiemTra()) return
  loiChung.value = ''
  try {
    const tk = props.taiKhoan
    if (tk) {
      await capNhatAsync({
        id: tk.id,
        hoTen: form.hoTen.trim(),
        email: tuyChon(form.email),
        nhanVienId: form.nhanVienId,
        ghiChu: tuyChon(form.ghiChu),
        rowVersion: tk.rowVersion,
      })
      if (!cungTapHop(vaiTroIds.value, tk.vaiTro.map((v) => v.id))) await ganVaiTroAsync(tk.id, vaiTroIds.value)
      thongBao.thanhCong('Đã lưu tài khoản', tk.tenDangNhap)
    } else {
      const kq = await taoAsync({
        tenDangNhap: form.tenDangNhap.trim(),
        hoTen: tuyChon(form.hoTen),
        email: tuyChon(form.email),
        nhanVienId: form.nhanVienId,
        vaiTroIds: vaiTroIds.value,
        ghiChu: tuyChon(form.ghiChu),
      })
      emit('daTao', kq.taiKhoan.tenDangNhap, kq.matKhauTam)
    }
    open.value = false
  } catch (e) {
    const loi = chuanHoaLoi(e)
    if (loi.ma === 'TEN_DANG_NHAP_DA_TON_TAI') loiTruong.tenDangNhap = loi.message
    else if (loi.ma === 'NHAN_VIEN_DA_CO_TAI_KHOAN' || loi.ma === 'NHAN_VIEN_DA_NGHI_VIEC') loiTruong.nhanVienId = loi.message
    else if (loi.ma === 'KHONG_THE_GO_QUYEN_QUAN_TRI') loiTruong.vaiTro = loi.message
    else loiChung.value = loi.message
  }
}
</script>

<template>
  <WinDrawer
    v-model:open="open"
    :title="laSua ? 'Sửa tài khoản' : 'Tạo tài khoản'"
    :subtitle="props.taiKhoan?.tenDangNhap"
    :persistent="dangLuu"
  >
    <form id="form-tai-khoan" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinTextBox
        v-if="!laSua"
        v-model="form.tenDangNhap"
        label="Tên đăng nhập"
        required
        autocomplete="off"
        :error="loiTruong.tenDangNhap"
        hint="Không đổi được sau khi tạo."
      />
      <WinComboBox
        v-model="form.nhanVienId"
        :options="luaChonNhanVien"
        label="Liên kết hồ sơ nhân viên"
        placeholder="Gõ tên hoặc mã nhân viên…"
        clearable
        :error="loiTruong.nhanVienId"
        hint="Chỉ nhân viên đang làm việc. Mỗi nhân viên có tối đa một tài khoản."
        @tim-kiem="tuKhoaNv = $event"
      />
      <WinTextBox
        v-model="form.hoTen"
        label="Họ tên hiển thị"
        :required="laSua"
        :error="loiTruong.hoTen"
        :hint="laSua ? undefined : 'Bỏ trống để lấy theo hồ sơ nhân viên.'"
      />
      <WinTextBox v-model="form.email" label="Email" type="email" autocomplete="off" :error="loiTruong.email" />
      <fieldset class="flex flex-col gap-2">
        <legend class="mb-1 text-sm font-semibold">Vai trò <span class="text-danger-fg" aria-hidden="true">*</span></legend>
        <WinCheckbox
          v-for="v in dsVaiTro"
          :key="v.id"
          :model-value="vaiTroIds.includes(v.id)"
          :label="v.tenHienThi"
          @update:model-value="batVaiTro(v.id, $event)"
        />
        <p v-if="loiTruong.vaiTro" class="text-xs text-danger-fg" role="alert">{{ loiTruong.vaiTro }}</p>
        <p v-else-if="laSua" class="text-xs text-fg-muted">Đổi vai trò có hiệu lực ngay – người dùng được làm mới phiên tự động.</p>
      </fieldset>
      <WinTextBox v-model="form.ghiChu" label="Ghi chú" />
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">Hủy</WinButton>
      <WinButton variant="accent" type="submit" form="form-tai-khoan" :loading="dangLuu">
        {{ laSua ? 'Lưu' : 'Tạo tài khoản' }}
      </WinButton>
    </template>
  </WinDrawer>
</template>
