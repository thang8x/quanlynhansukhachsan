<script setup lang="ts">
import { computed } from 'vue'
import { Menu, Monitor, Moon, Sun } from 'lucide-vue-next'
import { WinButton } from '@/components/ui'
import { useTheme, type ThemeMode } from '@/composables/useTheme'
import ChonNgonNgu from './ChonNgonNgu.vue'
import FlyoutTaiKhoan from './FlyoutTaiKhoan.vue'

/** Title bar 48px Acrylic: ☰ · logo + tên khách sạn · giao diện Sáng/Tối/Hệ thống · tài khoản. */
defineEmits<{ batTatMenu: [] }>()

const TEN_KHACH_SAN = import.meta.env.VITE_TEN_KHACH_SAN || 'Hotel HR'
const { mode } = useTheme()

const THU_TU: readonly ThemeMode[] = ['light', 'dark', 'system']
const CAU_HINH = {
  light: { icon: Sun, nhan: 'Giao diện: Sáng' },
  dark: { icon: Moon, nhan: 'Giao diện: Tối' },
  system: { icon: Monitor, nhan: 'Giao diện: Theo hệ thống' },
} as const
const giaoDien = computed(() => CAU_HINH[mode.value])

function doiGiaoDien(): void {
  mode.value = THU_TU[(THU_TU.indexOf(mode.value) + 1) % THU_TU.length] ?? 'system'
}
</script>

<template>
  <header class="win-acrylic flex h-12 shrink-0 items-center gap-2 border-b border-stroke px-2 md:px-3">
    <WinButton variant="subtle" icon-only :icon="Menu" aria-label="Thu/mở menu" @click="$emit('batTatMenu')" />
    <RouterLink :to="{ name: 'tong-quan' }" class="flex min-w-0 items-center gap-2 rounded-md px-1 py-1">
      <img src="/favicon.svg" alt="" class="size-6 shrink-0" />
      <span class="truncate text-sm font-semibold">{{ TEN_KHACH_SAN }}</span>
    </RouterLink>
    <div class="ml-auto flex items-center gap-1">
      <WinButton
        variant="subtle"
        icon-only
        :icon="giaoDien.icon"
        :aria-label="`${giaoDien.nhan} – bấm để đổi`"
        :title="giaoDien.nhan"
        @click="doiGiaoDien"
      />
      <ChonNgonNgu />
      <FlyoutTaiKhoan />
    </div>
  </header>
</template>
