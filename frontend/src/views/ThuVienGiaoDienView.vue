<script setup lang="ts">
import { Monitor, Moon, Sun } from 'lucide-vue-next'
import MauBangDuLieu from '@/components/thu-vien/MauBangDuLieu.vue'
import MauFormKiemTra from '@/components/thu-vien/MauFormKiemTra.vue'
import MauHopThoaiVaTrangThai from '@/components/thu-vien/MauHopThoaiVaTrangThai.vue'
import MauNutVaNhapLieu from '@/components/thu-vien/MauNutVaNhapLieu.vue'
import MauThanhPhanNangCao from '@/components/thu-vien/MauThanhPhanNangCao.vue'
import { useTheme, type ThemeMode } from '@/composables/useTheme'

/** Thư viện giao diện (chỉ dev): xem nhanh toàn bộ component Win* ở chế độ Sáng/Tối. */
const { mode } = useTheme()

const CHE_DO: Array<{ giaTri: ThemeMode; nhan: string; icon: typeof Sun }> = [
  { giaTri: 'light', nhan: 'Sáng', icon: Sun },
  { giaTri: 'dark', nhan: 'Tối', icon: Moon },
  { giaTri: 'system', nhan: 'Hệ thống', icon: Monitor },
]
</script>

<template>
  <div class="min-h-full">
    <header class="win-acrylic sticky top-0 z-10 border-b border-stroke">
      <div class="mx-auto flex max-w-6xl items-center justify-between gap-4 px-6 py-3">
        <div>
          <h1 class="text-2xl font-semibold">Thư viện giao diện</h1>
          <p class="text-xs text-fg-muted">Bộ component Win11 Fluent · <code>@/components/ui</code></p>
        </div>
        <div class="flex rounded-md border border-stroke bg-subtle p-0.5" role="radiogroup" aria-label="Chế độ giao diện">
          <button
            v-for="cd in CHE_DO"
            :key="cd.giaTri"
            type="button"
            role="radio"
            :aria-checked="mode === cd.giaTri"
            class="flex items-center gap-1.5 rounded px-2.5 py-1 text-xs transition-colors duration-150"
            :class="mode === cd.giaTri ? 'bg-card font-semibold shadow-card' : 'text-fg-muted hover:text-fg'"
            @click="mode = cd.giaTri"
          >
            <component :is="cd.icon" :size="14" :stroke-width="1.75" />
            <span class="hidden sm:inline">{{ cd.nhan }}</span>
          </button>
        </div>
      </div>
    </header>

    <main class="mx-auto flex max-w-6xl flex-col gap-8 px-6 py-6">
      <section class="flex flex-col gap-3">
        <h2 class="text-lg font-semibold">Điều khiển cơ bản</h2>
        <MauNutVaNhapLieu />
      </section>

      <section class="flex flex-col gap-3">
        <h2 class="text-lg font-semibold">Thành phần nâng cao (Module 2)</h2>
        <MauThanhPhanNangCao />
      </section>

      <section class="flex flex-col gap-3">
        <h2 class="text-lg font-semibold">Bảng dữ liệu</h2>
        <MauBangDuLieu />
      </section>

      <section class="grid gap-4 lg:grid-cols-[minmax(0,1fr)_minmax(0,2fr)]">
        <div class="flex flex-col gap-3">
          <h2 class="text-lg font-semibold">Form</h2>
          <MauFormKiemTra />
        </div>
        <div class="flex flex-col gap-3">
          <h2 class="text-lg font-semibold">Hộp thoại & trạng thái</h2>
          <MauHopThoaiVaTrangThai />
        </div>
      </section>
    </main>
  </div>
</template>
