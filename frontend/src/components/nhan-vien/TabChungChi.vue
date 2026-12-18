<script setup lang="ts">
import { computed, ref } from 'vue'
import { Pencil, Plus, Trash2 } from 'lucide-vue-next'
import { WinBadge, WinButton, WinDataTable, WinDialog } from '@/components/ui'
import ChungChiDrawer from './ChungChiDrawer.vue'
import { NHAN_LOAI_CHUNG_CHI, useChungChiSapHetHan } from '@/composables/useNhanVien'
import { useGhiNhanVien } from '@/composables/useGhiNhanVien'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { ChungChiFieldsFragment } from '@/graphql/generated/graphql'
import type { StatusVariant, TableColumn } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Chứng chỉ (FR-NV-08). Mức "sắp hết hạn" lấy từ `chungChiSapHetHan` (ngưỡng theo tham số hệ thống) –
 * không cố định số ngày ở FE.
 */
const props = defineProps<{ nhanVienId: number; danhSach: readonly ChungChiFieldsFragment[]; duocSua: boolean }>()

const { danhSach: sapHetHan } = useChungChiSapHetHan()
const idSapHetHan = computed(() => new Set(sapHetHan.value.map((c) => c.chungChi.id)))

function tinhTrang(c: ChungChiFieldsFragment): { nhan: string; mau: StatusVariant } {
  if (c.soNgayConLai == null) return { nhan: 'Không thời hạn', mau: 'neutral' }
  if (c.soNgayConLai < 0) return { nhan: 'Đã hết hạn', mau: 'danger' }
  if (idSapHetHan.value.has(c.id)) return { nhan: `Còn ${c.soNgayConLai} ngày`, mau: 'warning' }
  return { nhan: 'Còn hiệu lực', mau: 'success' }
}

const ngay = (v: unknown) => (typeof v === 'string' && v ? dinhDangNgay(v) : '—')
const COT: TableColumn<ChungChiFieldsFragment>[] = [
  { key: 'ten', label: 'Chứng chỉ' },
  { key: 'loai', label: 'Loại', value: (r) => NHAN_LOAI_CHUNG_CHI[r.loai] },
  { key: 'soHieu', label: 'Số hiệu' },
  { key: 'ngayCap', label: 'Ngày cấp', format: ngay },
  { key: 'ngayHetHan', label: 'Hết hạn', format: ngay },
  { key: 'tinhTrang', label: 'Tình trạng' },
  { key: 'hanhDong', label: '', align: 'right', width: '96px' },
]

const moDrawer = ref(false)
const dangSua = ref<ChungChiFieldsFragment | null>(null)
function moForm(c: ChungChiFieldsFragment | null): void {
  dangSua.value = c
  moDrawer.value = true
}

const { dangLuu, xoaChungChiAsync } = useGhiNhanVien()
const thongBao = useThongBaoStore()
const moXoa = ref(false)
const canXoa = ref<ChungChiFieldsFragment | null>(null)
async function xoa(): Promise<void> {
  const c = canXoa.value
  if (!c) return
  try {
    await xoaChungChiAsync(c.id)
    thongBao.thanhCong('Đã xóa chứng chỉ', c.ten)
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
      caption="Chứng chỉ"
      empty-title="Chưa có chứng chỉ"
      empty-description="VD: an toàn thực phẩm, khám sức khỏe, PCCC, ngoại ngữ."
    >
      <template v-if="props.duocSua" #toolbar>
        <WinButton variant="accent" size="sm" :icon="Plus" class="ml-auto" @click="moForm(null)">Chứng chỉ</WinButton>
      </template>
      <template #cell-tinhTrang="{ row }">
        <WinBadge :variant="tinhTrang(row).mau">{{ tinhTrang(row).nhan }}</WinBadge>
      </template>
      <template #cell-hanhDong="{ row }">
        <span v-if="props.duocSua" class="flex justify-end gap-1">
          <WinButton size="sm" variant="subtle" icon-only :icon="Pencil" aria-label="Sửa" @click="moForm(row)" />
          <WinButton size="sm" variant="subtle" icon-only :icon="Trash2" aria-label="Xóa" @click="canXoa = row; moXoa = true" />
        </span>
      </template>
    </WinDataTable>

    <ChungChiDrawer v-model:open="moDrawer" :nhan-vien-id="props.nhanVienId" :chung-chi="dangSua" />
    <WinDialog
      v-model:open="moXoa"
      tone="danger"
      title="Xóa chứng chỉ?"
      :message="`Xóa chứng chỉ “${canXoa?.ten ?? ''}” khỏi hồ sơ.`"
      confirm-text="Xóa"
      :loading="dangLuu"
      @confirm="xoa"
    />
  </div>
</template>
