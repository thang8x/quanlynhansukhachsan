<script setup lang="ts">
import { ref } from 'vue'
import { BadgeCheck, Plus, Save, Search, Star, Trash2, UserRound } from 'lucide-vue-next'
import { WinBadge, WinButton, WinCard, WinCheckbox, WinNumberBox, WinTextBox, WinTimePicker } from '@/components/ui'

const luong = ref('15000000')
const heSo = ref('1.25')
const soNgay = ref('60')
const cccd = ref('')
const gioBatDau = ref('17:30')
const hoTen = ref('')
const timKiem = ref('')
const matKhau = ref('')
const ghiNho = ref(true)
const dangLuu = ref(false)

function luuThu(): void {
  dangLuu.value = true
  window.setTimeout(() => (dangLuu.value = false), 1500)
}
</script>

<template>
  <div class="grid gap-4 lg:grid-cols-2">
    <WinCard title="Nút bấm" subtitle="WinButton – accent / standard / subtle / danger">
      <div class="flex flex-wrap items-center gap-2">
        <WinButton variant="accent" :icon="Plus">Thêm nhân viên</WinButton>
        <WinButton :icon="Save" :loading="dangLuu" @click="luuThu">Lưu</WinButton>
        <WinButton variant="subtle">Bỏ qua</WinButton>
        <WinButton variant="danger" :icon="Trash2">Xóa</WinButton>
        <WinButton icon-only :icon="Star" aria-label="Đánh dấu" />
      </div>
      <div class="mt-3 flex flex-wrap items-center gap-2">
        <WinButton size="sm" variant="accent">Nhỏ</WinButton>
        <WinButton size="lg" variant="accent">Lớn</WinButton>
        <WinButton disabled>Vô hiệu</WinButton>
      </div>
    </WinCard>

    <WinCard title="Badge trạng thái" subtitle="WinBadge – nền pastel, chữ đậm cùng tông">
      <div class="flex flex-wrap gap-2">
        <WinBadge variant="success" dot>Hiệu lực</WinBadge>
        <WinBadge variant="warning" dot>Sắp hết hạn</WinBadge>
        <WinBadge variant="danger" dot>Đã hết hạn</WinBadge>
        <WinBadge variant="info">Thử việc</WinBadge>
        <WinBadge variant="accent">Xoay ca</WinBadge>
        <WinBadge variant="brass" :icon="BadgeCheck">Hưởng SVC</WinBadge>
        <WinBadge>Nháp</WinBadge>
        <WinBadge size="sm" variant="success">sm</WinBadge>
      </div>
    </WinCard>

    <WinCard title="Ô nhập liệu" subtitle="WinTextBox – viền đáy accent khi focus" class="lg:col-span-2">
      <div class="grid gap-4 sm:grid-cols-2">
        <WinTextBox v-model="hoTen" label="Họ và tên" placeholder="Nguyễn Văn A" :icon="UserRound" required hint="Theo CCCD" />
        <WinTextBox v-model="timKiem" type="search" label="Tìm kiếm" placeholder="Tìm nhân viên…" :icon="Search" clearable />
        <WinTextBox v-model="matKhau" type="password" label="Mật khẩu" autocomplete="new-password" />
        <WinTextBox model-value="sai@" label="Email" error="Email không hợp lệ" />
        <WinTextBox model-value="NV-0001" label="Mã nhân viên" readonly />
        <WinTextBox label="Vô hiệu" disabled placeholder="Không nhập được" />
      </div>
      <div class="mt-4 flex gap-6">
        <WinCheckbox v-model="ghiNho" label="Ghi nhớ đăng nhập" />
        <WinCheckbox label="Vô hiệu" disabled />
      </div>
    </WinCard>

    <WinCard title="Ô nhập số" subtitle="WinNumberBox – nhóm nghìn khi gõ · WinTextBox chi-so cho mã định danh" class="lg:col-span-2">
      <div class="grid gap-4 sm:grid-cols-3">
        <WinNumberBox v-model="luong" label="Lương chính thức" suffix="₫" required />
        <WinNumberBox v-model="heSo" label="Hệ số" :decimals="2" :step="0.1" spin />
        <WinNumberBox v-model="soNgay" label="Số ngày thử việc" suffix="ngày" spin :max="180" />
        <WinTextBox v-model="cccd" label="Số CCCD" chi-so :maxlength="12" hint="Chỉ nhận chữ số, giữ số 0 đầu." />
        <WinNumberBox model-value="-5" label="Lỗi" error="Phải là số không âm." />
        <WinNumberBox model-value="25000000" label="Chỉ đọc" suffix="₫" readonly />
      </div>
      <p class="mt-3 text-xs tabular-nums text-fg-muted">v-model: {{ luong || '∅' }} · {{ heSo || '∅' }} · {{ soNgay || '∅' }} · {{ cccd || '∅' }}</p>
    </WinCard>

    <WinCard title="Ô chọn giờ" subtitle="WinTimePicker – 24h, bước 15 phút, gõ để lọc; v-model HH:mm" class="lg:col-span-2">
      <div class="grid gap-4 sm:grid-cols-3">
        <WinTimePicker v-model="gioBatDau" label="Giờ bắt đầu" required />
        <WinTimePicker label="Bước 30 phút, 18:00–23:30" :buoc="30" tu="18:00" den="23:30" clearable />
        <WinTimePicker label="Lỗi" error="Giờ kết thúc phải sau giờ bắt đầu." />
      </div>
      <p class="mt-3 text-xs tabular-nums text-fg-muted">v-model: {{ gioBatDau || '∅' }}</p>
    </WinCard>
  </div>
</template>
