<script setup lang="ts">
import { House, MapPinOff } from 'lucide-vue-next'
import { WinButton, WinEmptyState } from '@/components/ui'
</script>

<template>
  <main class="grid min-h-full place-items-center p-6">
    <div class="win-layer w-full max-w-lg">
      <WinEmptyState :icon="MapPinOff" title="Không tìm thấy trang" description="Đường dẫn không tồn tại hoặc đã được thay đổi.">
        <template #action>
          <RouterLink v-slot="{ navigate }" to="/" custom>
            <WinButton :icon="House" @click="navigate">Về trang chủ</WinButton>
          </RouterLink>
        </template>
      </WinEmptyState>
    </div>
  </main>
</template>
