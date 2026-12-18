<script setup lang="ts">
import { computed } from 'vue'
import { Construction, House } from 'lucide-vue-next'
import { WinBadge, WinButton } from '@/components/ui'
import { TAT_CA_MUC } from '@/config/menu'
import { TEN_MOC } from '@/utils/thongDiep'

/** Trang giới thiệu cho mục menu chưa triển khai – route tự sinh từ registry (`taoRouteSapCo`). */
const props = defineProps<{ maMuc: string }>()
const muc = computed(() => TAT_CA_MUC.find((m) => m.ma === props.maMuc))
</script>

<template>
  <div class="win-layer flex flex-col items-center gap-4 px-6 py-12 text-center">
    <div class="grid size-16 place-items-center rounded-2xl bg-accent-soft text-accent">
      <component :is="muc?.icon ?? Construction" :size="32" :stroke-width="1.5" aria-hidden="true" />
    </div>
    <div class="flex flex-col items-center gap-2">
      <WinBadge v-if="muc?.moc" variant="brass">Sắp có · {{ muc.moc }}</WinBadge>
      <p class="max-w-md text-base">
        <strong>{{ muc?.ten ?? 'Chức năng này' }}</strong> đang được xây dựng
        <template v-if="muc?.moc"> và sẽ có ở giai đoạn {{ TEN_MOC[muc.moc] }}</template>.
      </p>
      <p v-if="muc?.moTa" class="max-w-md text-sm text-fg-muted">{{ muc.moTa }}</p>
    </div>
    <RouterLink v-slot="{ navigate }" :to="{ name: 'tong-quan' }" custom>
      <WinButton :icon="House" @click="navigate">Về Tổng quan</WinButton>
    </RouterLink>
  </div>
</template>
