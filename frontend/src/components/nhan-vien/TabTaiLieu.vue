<script setup lang="ts">
import { ref } from 'vue'
import { Download, Trash2, Upload } from 'lucide-vue-next'
import { WinButton, WinComboBox, WinDataTable, WinDialog, WinFileUpload, WinModal, WinTextBox } from '@/components/ui'
import { NHAN_LOAI_TAI_LIEU, luaChonTu } from '@/composables/useNhanVien'
import { useGhiNhanVien } from '@/composables/useGhiNhanVien'
import { taiXuongTep } from '@/composables/useTepBaoMat'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LoaiTaiLieu, TaiLieuFieldsFragment } from '@/graphql/generated/graphql'
import type { TableColumn } from '@/types/ui'
import { dinhDangNgayGio, dinhDangSo } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Tài liệu hồ sơ (FR-NV-09): tải lên / tải xuống qua endpoint có kiểm quyền (D5) / xóa mềm. */
const props = defineProps<{ nhanVienId: number; danhSach: readonly TaiLieuFieldsFragment[]; duocSua: boolean }>()

const kichThuoc = (v: unknown) => {
  const b = typeof v === 'number' ? v : 0
  return b >= 1024 * 1024 ? `${dinhDangSo(Math.round((b / 1024 / 1024) * 10) / 10)} MB` : `${dinhDangSo(Math.ceil(b / 1024))} KB`
}
const COT: TableColumn<TaiLieuFieldsFragment>[] = [
  { key: 'tenFile', label: 'Tệp' },
  { key: 'loai', label: 'Loại', value: (r) => NHAN_LOAI_TAI_LIEU[r.loai] },
  { key: 'moTa', label: 'Mô tả' },
  { key: 'kichThuoc', label: 'Dung lượng', align: 'right', format: kichThuoc },
  { key: 'ngayTao', label: 'Tải lên', format: (v) => dinhDangNgayGio(v as string) },
  { key: 'hanhDong', label: '', align: 'right', width: '96px' },
]

const { dangLuu, taiLenTaiLieuAsync, xoaTaiLieuAsync } = useGhiNhanVien()
const thongBao = useThongBaoStore()

const moTaiLen = ref(false)
const tep = ref<File[]>([])
const loai = ref<LoaiTaiLieu | null>(null)
const moTa = ref('')
const loiTaiLen = ref<{ tep?: string; loai?: string }>({})
function moFormTaiLen(): void {
  tep.value = []
  loai.value = null
  moTa.value = ''
  loiTaiLen.value = {}
  moTaiLen.value = true
}
async function taiLen(): Promise<void> {
  const f = tep.value[0]
  loiTaiLen.value = { tep: f ? undefined : 'Vui lòng chọn tệp.', loai: loai.value ? undefined : 'Vui lòng chọn loại tài liệu.' }
  if (!f || !loai.value) return
  try {
    await taiLenTaiLieuAsync({ nhanVienId: props.nhanVienId, loai: loai.value, tep: f, moTa: moTa.value.trim() || null })
    thongBao.thanhCong('Đã tải lên tài liệu', f.name)
    moTaiLen.value = false
  } catch (e) {
    loiTaiLen.value = { tep: chuanHoaLoi(e).message }
  }
}

async function taiXuong(t: TaiLieuFieldsFragment): Promise<void> {
  try {
    await taiXuongTep(t.duongDanTai, t.tenFile)
  } catch (e) {
    thongBao.loi('Không tải được tệp', chuanHoaLoi(e).message)
  }
}

const moXoa = ref(false)
const canXoa = ref<TaiLieuFieldsFragment | null>(null)
async function xoa(): Promise<void> {
  const t = canXoa.value
  if (!t) return
  try {
    await xoaTaiLieuAsync(t.id)
    thongBao.thanhCong('Đã xóa tài liệu', t.tenFile)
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
      caption="Tài liệu hồ sơ"
      empty-title="Chưa có tài liệu"
      empty-description="CV, bằng cấp, giấy khám sức khỏe, giấy tờ tùy thân…"
    >
      <template v-if="props.duocSua" #toolbar>
        <WinButton variant="accent" size="sm" :icon="Upload" class="ml-auto" @click="moFormTaiLen">Tải lên</WinButton>
      </template>
      <template #cell-hanhDong="{ row }">
        <span class="flex justify-end gap-1">
          <WinButton size="sm" variant="subtle" icon-only :icon="Download" :aria-label="`Tải ${row.tenFile}`" @click="taiXuong(row)" />
          <WinButton
            v-if="props.duocSua"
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

    <WinModal v-model:open="moTaiLen" title="Tải lên tài liệu" :persistent="dangLuu">
      <form id="form-tai-lieu" class="flex flex-col gap-4" novalidate @submit.prevent="taiLen">
        <WinComboBox v-model="loai" :options="luaChonTu(NHAN_LOAI_TAI_LIEU)" label="Loại tài liệu" required :error="loiTaiLen.loai" />
        <WinFileUpload v-model="tep" label="Tệp" :error="loiTaiLen.tep" hint="Định dạng và dung lượng theo cấu hình hệ thống." />
        <WinTextBox v-model="moTa" label="Mô tả" :maxlength="500" />
      </form>
      <template #footer>
        <WinButton variant="accent" type="submit" form="form-tai-lieu" :loading="dangLuu">Tải lên</WinButton>
        <WinButton :disabled="dangLuu" @click="moTaiLen = false">Hủy</WinButton>
      </template>
    </WinModal>

    <WinDialog
      v-model:open="moXoa"
      tone="danger"
      title="Xóa tài liệu?"
      :message="`Xóa “${canXoa?.tenFile ?? ''}” khỏi hồ sơ.`"
      confirm-text="Xóa"
      :loading="dangLuu"
      @confirm="xoa"
    />
  </div>
</template>
