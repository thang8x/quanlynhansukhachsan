<script setup lang="ts">
import { ref } from 'vue'
import { CalendarClock, FileSignature, MessageSquare, SquareStack, Trash2 } from 'lucide-vue-next'
import { WinButton, WinCard, WinDialog, WinEmptyState, WinInfoBar, WinModal, WinSkeleton, WinTextBox } from '@/components/ui'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay, dinhDangNgayGio, dinhDangPhanTram, dinhDangTien } from '@/utils/dinhDang'

const thongBao = useThongBaoStore()

const moModal = ref(false)
const moXacNhan = ref(false)
const dangXoa = ref(false)
const ghiChu = ref('')

function xacNhanXoa(): void {
  dangXoa.value = true
  window.setTimeout(() => {
    dangXoa.value = false
    moXacNhan.value = false
    thongBao.thanhCong('Đã xóa phụ lục hợp đồng')
  }, 1200)
}

const VI_DU_DINH_DANG = [
  { nhan: 'dinhDangTien(12500000)', giaTri: dinhDangTien(12_500_000) },
  { nhan: "dinhDangNgay('2026-12-17')", giaTri: dinhDangNgay('2026-12-17') },
  { nhan: "dinhDangNgayGio('2026-12-17T01:30:00Z')", giaTri: dinhDangNgayGio('2026-12-17T01:30:00Z') },
  { nhan: 'dinhDangPhanTram(0.105)', giaTri: dinhDangPhanTram(0.105) },
  { nhan: 'dinhDangTien(null)', giaTri: dinhDangTien(null) },
]
</script>

<template>
  <div class="grid gap-4 lg:grid-cols-2">
    <WinCard title="Modal & Dialog" subtitle="WinModal (Acrylic) · WinDialog (ContentDialog xác nhận)" :icon="SquareStack">
      <div class="flex flex-wrap gap-2">
        <WinButton variant="accent" :icon="FileSignature" @click="moModal = true">Mở modal</WinButton>
        <WinButton variant="danger" :icon="Trash2" @click="moXacNhan = true">Xóa phụ lục…</WinButton>
      </div>
      <div class="mt-4 flex flex-wrap gap-2">
        <WinButton size="sm" @click="thongBao.thanhCong('Đã lưu hồ sơ')">Toast thành công</WinButton>
        <WinButton size="sm" @click="thongBao.canhBao('Thiếu định biên', 'Ca đêm Lễ tân 20/12 còn thiếu 1 người')">Toast cảnh báo</WinButton>
        <WinButton size="sm" @click="thongBao.loi('Không thể kết nối tới máy chủ')">Toast lỗi</WinButton>
      </div>
    </WinCard>

    <WinCard title="InfoBar" subtitle="Thông báo nội tuyến">
      <div class="flex flex-col gap-2">
        <WinInfoBar severity="info" title="Thông tin" message="Kỳ lương tháng 12 mở đến 25/12." />
        <WinInfoBar severity="success" message="Đã chốt bảng công bộ phận Buồng phòng." />
        <WinInfoBar severity="warning" title="Cảnh báo" message="3 hợp đồng hết hạn trong 30 ngày." />
        <WinInfoBar severity="error" message="Tên đăng nhập hoặc mật khẩu không đúng." closable />
      </div>
    </WinCard>

    <WinCard title="Skeleton" subtitle="Khung chờ khi tải dữ liệu">
      <div class="flex items-center gap-3">
        <WinSkeleton shape="circle" />
        <WinSkeleton :lines="2" class="flex-1" />
      </div>
      <div class="mt-4 grid grid-cols-2 gap-3">
        <WinSkeleton shape="rect" height="72px" />
        <WinSkeleton shape="rect" height="72px" />
      </div>
    </WinCard>

    <WinCard title="Định dạng dữ liệu" subtitle="utils/dinhDang.ts">
      <dl class="divide-y divide-[var(--win-stroke)]">
        <div v-for="vd in VI_DU_DINH_DANG" :key="vd.nhan" class="flex items-center justify-between gap-4 py-2">
          <dt class="font-mono text-xs text-fg-muted">{{ vd.nhan }}</dt>
          <dd class="font-semibold tabular-nums">{{ vd.giaTri }}</dd>
        </div>
      </dl>
    </WinCard>

    <WinCard title="Empty state" class="lg:col-span-2" padding="none">
      <WinEmptyState
        :icon="CalendarClock"
        title="Chưa có dữ liệu"
        description="Dữ liệu sẽ có khi triển khai phân hệ Ca & Chấm công (M4)."
      />
    </WinCard>
  </div>

  <WinModal v-model:open="moModal" title="Gia hạn hợp đồng" subtitle="NV0012 – Trần Thị Linh · Lễ tân">
    <div class="flex flex-col gap-4">
      <WinInfoBar severity="warning" message="Hợp đồng hiện tại hết hạn ngày 31/12/2026." />
      <WinTextBox v-model="ghiChu" label="Ghi chú" placeholder="Lý do gia hạn…" :icon="MessageSquare" autofocus />
    </div>
    <template #footer>
      <WinButton variant="accent" class="sm:min-w-28" @click="moModal = false">Lưu</WinButton>
      <WinButton class="sm:min-w-28" @click="moModal = false">Hủy</WinButton>
    </template>
  </WinModal>

  <WinDialog
    v-model:open="moXacNhan"
    tone="danger"
    title="Xóa phụ lục hợp đồng?"
    message="Phụ lục PL-2026-014 sẽ bị xóa. Thao tác này không thể hoàn tác."
    confirm-text="Xóa"
    :loading="dangXoa"
    @confirm="xacNhanXoa"
  />
</template>
