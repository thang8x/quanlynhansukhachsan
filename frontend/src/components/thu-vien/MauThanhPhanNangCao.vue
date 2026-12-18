<script setup lang="ts">
import { ref } from 'vue'
import { Building2, Layers, Users } from 'lucide-vue-next'
import {
  WinButton,
  WinCard,
  WinComboBox,
  WinDatePicker,
  WinDrawer,
  WinFileUpload,
  WinTabs,
  WinTextBox,
  WinTreeView,
} from '@/components/ui'
import type { LuaChon, NutCay, TheTab } from '@/types/ui'

/** Mẫu các component nền Module 2 (F2A.1): ComboBox, DatePicker, Tabs, Drawer, TreeView, FileUpload. */
const tinhThanh: LuaChon<number>[] = [
  { value: 1, label: 'Hà Nội', moTa: 'Thành phố' },
  { value: 8, label: 'Tuyên Quang' },
  { value: 35, label: 'Hà Giang (nay là Tuyên Quang)', moTa: 'Tên cũ trước 01/07/2025' },
  { value: 48, label: 'Đà Nẵng', moTa: 'Thành phố' },
  { value: 79, label: 'TP. Hồ Chí Minh', moTa: 'Thành phố' },
  { value: 99, label: 'Đơn vị ngừng sử dụng', disabled: true },
]
const noiSinh = ref<number | null>(35)
const ngaySinh = ref('1995-05-01')
const ngayVaoLam = ref('')

const tabs: TheTab[] = [
  { key: 'bo-phan', label: 'Bộ phận', icon: Building2, badge: 23 },
  { key: 'chuc-danh', label: 'Chức danh', icon: Users },
  { key: 'cap-bac', label: 'Cấp bậc', icon: Layers },
  { key: 'khoa', label: 'Đang khóa', disabled: true },
]
const tabDangChon = ref('bo-phan')

const cay: NutCay[] = [
  {
    id: 1, label: 'Tiền sảnh', phu: 42,
    children: [
      { id: 2, label: 'Lễ tân', phu: 18 },
      { id: 3, label: 'Concierge / Hành lý', phu: 14 },
      { id: 4, label: 'Tổng đài', phu: 10 },
    ],
  },
  { id: 5, label: 'Buồng phòng', phu: 55, children: [{ id: 6, label: 'Giặt là', phu: 12 }] },
  { id: 7, label: 'Kỹ thuật', phu: 9 },
  { id: 8, label: 'Spa (đã ngừng)', phu: 0, mo: true },
]
const nutChon = ref<number | string | null>(2)
const nutMo = ref<Array<number | string>>([1])
const timCay = ref('')

const tep = ref<File[]>([])
const moDrawer = ref(false)
</script>

<template>
  <div class="grid gap-4 lg:grid-cols-2">
    <WinCard title="ComboBox & DatePicker" subtitle="Tìm không dấu · gõ dd/mm/yyyy hoặc mở lịch (Alt+↓)">
      <div class="flex flex-col gap-3">
        <WinComboBox v-model="noiSinh" :options="tinhThanh" label="Nơi sinh" required clearable hint="Gõ “ha giang” để thử tìm không dấu" />
        <div class="grid gap-3 sm:grid-cols-2">
          <WinDatePicker v-model="ngaySinh" label="Ngày sinh" required max="2011-12-31" />
          <WinDatePicker v-model="ngayVaoLam" label="Ngày vào làm" clearable min="2020-01-01" />
        </div>
        <p class="text-xs text-fg-muted">Giá trị: nơi sinh = {{ noiSinh ?? '—' }} · ngày sinh = {{ ngaySinh || '—' }}</p>
      </div>
    </WinCard>

    <WinCard title="TreeView" subtitle="↑/↓ · → mở · ← đóng · Enter chọn">
      <div class="flex flex-col gap-3">
        <WinTextBox v-model="timCay" placeholder="Tìm bộ phận…" type="search" clearable />
        <WinTreeView v-model="nutChon" v-model:expanded="nutMo" :nodes="cay" :tu-khoa="timCay" aria-label="Cây bộ phận mẫu" />
      </div>
    </WinCard>

    <WinCard title="Tabs" subtitle="←/→ chuyển tab">
      <WinTabs v-model="tabDangChon" :tabs="tabs" aria-label="Tổ chức mẫu">
        <template #panel-bo-phan><p class="text-sm text-fg-muted">Nội dung tab Bộ phận.</p></template>
        <template #panel-chuc-danh><p class="text-sm text-fg-muted">Nội dung tab Chức danh.</p></template>
        <template #panel-cap-bac><p class="text-sm text-fg-muted">Nội dung tab Cấp bậc.</p></template>
      </WinTabs>
    </WinCard>

    <WinCard title="FileUpload & Drawer" subtitle="Kiểm tra đuôi / dung lượng ở client">
      <div class="flex flex-col gap-3">
        <WinFileUpload v-model="tep" label="Tài liệu đính kèm" multiple :duoi-cho-phep="['pdf', 'jpg', 'jpeg', 'png', 'docx', 'xlsx']" :dung-luong-toi-da-m-b="10" />
        <div><WinButton @click="moDrawer = true">Mở drawer</WinButton></div>
      </div>
    </WinCard>

    <WinDrawer v-model:open="moDrawer" title="Sửa bộ phận" subtitle="Lễ tân (FO-LT)">
      <div class="flex flex-col gap-3">
        <WinTextBox label="Tên bộ phận" model-value="Lễ tân" required />
        <WinComboBox v-model="noiSinh" :options="tinhThanh" label="Ô chọn trong drawer (Esc chỉ đóng danh sách)" />
      </div>
      <template #footer>
        <WinButton @click="moDrawer = false">Hủy</WinButton>
        <WinButton variant="accent" @click="moDrawer = false">Lưu</WinButton>
      </template>
    </WinDrawer>
  </div>
</template>
