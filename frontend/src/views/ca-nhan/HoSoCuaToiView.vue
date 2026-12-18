<script setup lang="ts">
import { computed, ref } from 'vue'
import { BadgeCheck, Pencil, UserRound, Users } from 'lucide-vue-next'
import { WinButton, WinInfoBar, WinSkeleton, WinTabs } from '@/components/ui'
import CapNhatLienHeDrawer from '@/components/nhan-vien/CapNhatLienHeDrawer.vue'
import DauTrangNhanVien from '@/components/nhan-vien/DauTrangNhanVien.vue'
import TabChungChi from '@/components/nhan-vien/TabChungChi.vue'
import TabHoSoNhanVien from '@/components/nhan-vien/TabHoSoNhanVien.vue'
import TabNguoiPhuThuoc from '@/components/nhan-vien/TabNguoiPhuThuoc.vue'
import { useHoSoCuaToi } from '@/composables/useNhanVien'
import type { TheTab } from '@/types/ui'
import { chuanHoaLoi } from '@/utils/loi'

/** Hồ sơ của tôi (F2B.4 – FR-CN-01/02): xem toàn bộ hồ sơ, tự sửa 5 trường liên hệ. */
const { hoSo, loading, error } = useHoSoCuaToi()
const loi = computed(() => (error.value ? chuanHoaLoi(error.value).message : null))
const moSua = ref(false)

const tab = ref('ho-so')
const tabs = computed<TheTab[]>(() => [
  { key: 'ho-so', label: 'Hồ sơ', icon: UserRound },
  { key: 'nguoi-phu-thuoc', label: 'Người phụ thuộc', icon: Users, badge: hoSo.value?.nguoiPhuThuoc.length || undefined },
  { key: 'chung-chi', label: 'Chứng chỉ', icon: BadgeCheck, badge: hoSo.value?.chungChi.length || undefined },
])
</script>

<template>
  <div class="flex flex-col gap-4">
    <WinInfoBar v-if="loi && !hoSo" severity="error" title="Không tải được hồ sơ" :message="loi" />
    <WinSkeleton v-else-if="!hoSo" class="h-28 w-full" :class="{ invisible: !loading }" />

    <template v-else>
      <DauTrangNhanVien :nhan-vien="hoSo" :duoc-doi-anh="false">
        <template #hanh-dong>
          <WinButton :icon="Pencil" @click="moSua = true">Cập nhật liên hệ</WinButton>
        </template>
      </DauTrangNhanVien>
      <WinTabs v-model="tab" :tabs="tabs" aria-label="Hồ sơ của tôi">
        <template #panel-ho-so>
          <TabHoSoNhanVien :nhan-vien="hoSo" :duoc-sua="false" />
        </template>
        <template #panel-nguoi-phu-thuoc>
          <TabNguoiPhuThuoc :nhan-vien-id="hoSo.id" :danh-sach="hoSo.nguoiPhuThuoc" :duoc-sua="false" :duoc-sua-chi-tiet="false" />
          <p class="mt-2 text-xs text-fg-muted">Thêm hoặc thay đổi người phụ thuộc: gửi giấy tờ cho phòng Nhân sự.</p>
        </template>
        <template #panel-chung-chi>
          <TabChungChi :nhan-vien-id="hoSo.id" :danh-sach="hoSo.chungChi" :duoc-sua="false" />
        </template>
      </WinTabs>
      <CapNhatLienHeDrawer v-model:open="moSua" :ho-so="hoSo" />
    </template>
  </div>
</template>
