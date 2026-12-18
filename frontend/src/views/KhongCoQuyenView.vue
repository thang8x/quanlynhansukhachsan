<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { House, ShieldX } from 'lucide-vue-next'
import { WinButton, WinEmptyState } from '@/components/ui'
import { timMucTheoRoute } from '@/config/menu'
import { useQuyen } from '@/composables/useQuyen'
import { THONG_DIEP } from '@/utils/thongDiep'

const route = useRoute()
const { thoaMan } = useQuyen()
const duongDanBiChan = computed(() => (typeof route.query.tu === 'string' ? route.query.tu : null))
/** Ẩn nút khi chính Tổng quan cũng không vào được (tránh vòng lặp 403). */
const vaoDuocTongQuan = computed(() => thoaMan(timMucTheoRoute('tong-quan')?.dieuKien))
</script>

<template>
  <div class="grid min-h-[60vh] place-items-center">
    <div class="win-layer w-full max-w-lg">
      <WinEmptyState :icon="ShieldX" :title="THONG_DIEP.khongCoQuyenTieuDe" :description="THONG_DIEP.khongCoQuyenMoTa">
        <template #action>
          <div class="flex flex-col items-center gap-3">
            <code v-if="duongDanBiChan" class="rounded bg-subtle px-2 py-0.5 text-xs text-fg-muted">{{ duongDanBiChan }}</code>
            <RouterLink v-if="vaoDuocTongQuan" v-slot="{ navigate }" :to="{ name: 'tong-quan' }" custom>
              <WinButton :icon="House" @click="navigate">Về Tổng quan</WinButton>
            </RouterLink>
          </div>
        </template>
      </WinEmptyState>
    </div>
  </div>
</template>
