<script setup lang="ts">
import { ref } from 'vue'
import { Camera } from 'lucide-vue-next'
import { WinBadge, WinSpinner } from '@/components/ui'
import AnhDaiDien from './AnhDaiDien.vue'
import { MAU_TRANG_THAI_NV, NHAN_TRANG_THAI_NV } from '@/composables/useNhanVien'
import { useGhiNhanVien } from '@/composables/useGhiNhanVien'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { NhanVienChiTietFieldsFragment } from '@/graphql/generated/graphql'
import { catAnhVuong } from '@/utils/anh'
import { dinhDangNgay } from '@/utils/dinhDang'
import { NHAN_NHOM_LAO_DONG } from '@/composables/useToChuc'
import { chuanHoaLoi } from '@/utils/loi'

/** Đầu trang hồ sơ: ảnh (bấm để đổi nếu được sửa), họ tên, mã, chức danh · bộ phận, trạng thái. */
const props = defineProps<{ nhanVien: NhanVienChiTietFieldsFragment; duocDoiAnh: boolean }>()

const oChonTep = ref<HTMLInputElement | null>(null)
const { taiLenAnhAsync } = useGhiNhanVien()
const thongBao = useThongBaoStore()
const dangTai = ref(false)

async function chonAnh(e: Event): Promise<void> {
  const input = e.target as HTMLInputElement
  const tep = input.files?.[0]
  input.value = ''
  if (!tep) return
  dangTai.value = true
  try {
    await taiLenAnhAsync(props.nhanVien.id, await catAnhVuong(tep))
    thongBao.thanhCong('Đã cập nhật ảnh đại diện')
  } catch (loi) {
    thongBao.loi('Không tải lên được ảnh', chuanHoaLoi(loi).message)
  } finally {
    dangTai.value = false
  }
}
</script>

<template>
  <header class="win-layer flex flex-col gap-4 p-4 sm:flex-row sm:items-center">
    <div class="relative self-start">
      <AnhDaiDien :ho-ten="props.nhanVien.hoTen" :url="props.nhanVien.anhDaiDienUrl" kich-thuoc="lg" />
      <button
        v-if="props.duocDoiAnh"
        type="button"
        class="absolute -bottom-1 -right-1 flex size-8 items-center justify-center rounded-full border border-stroke bg-card text-fg shadow-sm transition-colors hover:bg-subtle-hover"
        :disabled="dangTai"
        aria-label="Đổi ảnh đại diện"
        @click="oChonTep?.click()"
      >
        <WinSpinner v-if="dangTai" size="sm" />
        <Camera v-else :size="16" :stroke-width="1.75" />
      </button>
      <input ref="oChonTep" type="file" accept=".jpg,.jpeg,.png" class="hidden" @change="chonAnh" />
    </div>
    <div class="min-w-0 flex-1">
      <div class="flex flex-wrap items-center gap-2">
        <h1 class="truncate text-2xl font-semibold text-fg">{{ props.nhanVien.hoTen }}</h1>
        <WinBadge :variant="MAU_TRANG_THAI_NV[props.nhanVien.trangThai]" dot>{{ NHAN_TRANG_THAI_NV[props.nhanVien.trangThai] }}</WinBadge>
      </div>
      <p class="mt-1 text-sm text-fg-muted">
        <span class="font-mono">{{ props.nhanVien.maNhanVien }}</span> ·
        {{ props.nhanVien.chucDanh.ten }} · {{ props.nhanVien.boPhan.ten }}
      </p>
      <p class="mt-0.5 text-xs text-fg-subtle">
        Vào làm {{ dinhDangNgay(props.nhanVien.ngayVaoLam) }} · {{ NHAN_NHOM_LAO_DONG[props.nhanVien.nhomLaoDong] }}
      </p>
    </div>
    <slot name="hanh-dong" />
  </header>
</template>
