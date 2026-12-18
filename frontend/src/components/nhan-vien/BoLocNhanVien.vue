<script setup lang="ts">
import { computed } from 'vue'
import { Search, X } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinTextBox } from '@/components/ui'
import type { BoLocNhanVien } from '@/composables/useDanhSachNhanVien'
import { NHAN_LOAI_HINH, NHAN_TRANG_THAI_NV, luaChonTu } from '@/composables/useNhanVien'
import { NHAN_NHOM_LAO_DONG, useCayBoPhan, useChucDanh } from '@/composables/useToChuc'
import { luaChonBoPhan } from '@/utils/cayBoPhan'
import type { LoaiHinhLamViec, NhomLaoDong, TrangThaiNhanVien } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'

/** Thanh lọc danh sách NV (05 §3.2): tìm không dấu, bộ phận (gồm con), trạng thái, nhóm, chức danh, loại hình. */
const boLoc = defineModel<BoLocNhanVien>({ required: true })
const tuKhoa = defineModel<string>('tuKhoa', { required: true })
defineEmits<{ xoaBoLoc: [] }>()

const { danhSach: boPhan } = useCayBoPhan(false)
const { danhSach: chucDanh } = useChucDanh(() => boLoc.value.boPhanId, false)

const luaChonBp = computed(() => luaChonBoPhan(boPhan.value))
const luaChonCd = computed<LuaChon<number>[]>(() => chucDanh.value.map((c) => ({ value: c.id, label: c.ten, moTa: c.ma })))

/** Trạng thái: 'dang-lam' (mặc định) | 'tat-ca' | 1 trạng thái cụ thể. */
const DANG_LAM = 'dang-lam'
const TAT_CA = 'tat-ca'
const luaChonTt: LuaChon<string>[] = [
  { value: DANG_LAM, label: 'Đang làm việc' },
  { value: TAT_CA, label: 'Tất cả trạng thái' },
  ...luaChonTu(NHAN_TRANG_THAI_NV),
]
const trangThai = computed<string | null>({
  get: () => {
    const tt = boLoc.value.trangThai
    if (tt.length === 0) return TAT_CA
    if (tt.length === 1) return tt[0] ?? null
    return DANG_LAM
  },
  set: (v) => {
    const ds: TrangThaiNhanVien[] =
      v === TAT_CA ? [] : v === DANG_LAM || !v ? ['THU_VIEC', 'CHINH_THUC', 'TAM_NGHI'] : [v as TrangThaiNhanVien]
    boLoc.value = { ...boLoc.value, trangThai: ds }
  },
})

function dat<K extends keyof BoLocNhanVien>(k: K, v: BoLocNhanVien[K]): void {
  boLoc.value = { ...boLoc.value, [k]: v }
}
const boPhanId = computed({ get: () => boLoc.value.boPhanId, set: (v: number | null) => (boLoc.value = { ...boLoc.value, boPhanId: v, chucDanhId: null }) })
const chucDanhId = computed({ get: () => boLoc.value.chucDanhId, set: (v: number | null) => dat('chucDanhId', v) })
const nhom = computed({ get: () => boLoc.value.nhomLaoDong, set: (v: NhomLaoDong | null) => dat('nhomLaoDong', v) })
const loaiHinh = computed({ get: () => boLoc.value.loaiHinhLamViec, set: (v: LoaiHinhLamViec | null) => dat('loaiHinhLamViec', v) })

const dangLoc = computed(
  () => !!(tuKhoa.value || boLoc.value.boPhanId || boLoc.value.chucDanhId || boLoc.value.nhomLaoDong || boLoc.value.loaiHinhLamViec)
    || trangThai.value !== DANG_LAM,
)
</script>

<template>
  <div class="flex w-full flex-wrap items-end gap-2">
    <WinTextBox
      v-model="tuKhoa"
      type="search"
      :icon="Search"
      placeholder="Tìm tên, mã NV, SĐT…"
      clearable
      class="w-full sm:w-64"
      aria-label="Tìm nhân viên"
    />
    <WinComboBox v-model="boPhanId" :options="luaChonBp" placeholder="Tất cả bộ phận" clearable class="w-full sm:w-56" aria-label="Bộ phận" />
    <WinComboBox v-model="trangThai" :options="luaChonTt" class="w-full sm:w-44" aria-label="Trạng thái" />
    <WinComboBox v-model="chucDanhId" :options="luaChonCd" placeholder="Chức danh" clearable class="w-full sm:w-44" aria-label="Chức danh" />
    <WinComboBox v-model="nhom" :options="luaChonTu(NHAN_NHOM_LAO_DONG)" placeholder="Nhóm lao động" clearable class="w-full sm:w-48" aria-label="Nhóm lao động" />
    <WinComboBox v-model="loaiHinh" :options="luaChonTu(NHAN_LOAI_HINH)" placeholder="Loại hình" clearable class="w-full sm:w-40" aria-label="Loại hình làm việc" />
    <WinButton v-if="dangLoc" variant="subtle" :icon="X" @click="$emit('xoaBoLoc')">Xóa lọc</WinButton>
  </div>
</template>
