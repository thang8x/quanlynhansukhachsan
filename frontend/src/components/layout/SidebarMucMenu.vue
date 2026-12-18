<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { WinBadge } from '@/components/ui'
import type { MucMenu } from '@/config/menu'
import { TEN_MOC } from '@/utils/thongDiep'

/** Một mục sidebar: icon nét mảnh, vạch active 3×16px (Win11 pill), badge "Sắp có", `aria-current`. */
const props = defineProps<{ muc: MucMenu; thuGon?: boolean }>()
defineEmits<{ chon: [] }>()

const route = useRoute()
const dangChon = computed(() => route.name === props.muc.routeName)
const sapCo = computed(() => props.muc.trangThai === 'sap-co')
const goiY = computed(() =>
  sapCo.value && props.muc.moc ? `${props.muc.ten} – sẽ có ở giai đoạn ${TEN_MOC[props.muc.moc]}` : props.muc.ten,
)
</script>

<template>
  <RouterLink
    :to="{ name: props.muc.routeName }"
    :title="props.thuGon || sapCo ? goiY : undefined"
    :aria-label="props.thuGon ? props.muc.ten : undefined"
    :aria-current="dangChon ? 'page' : undefined"
    class="relative flex h-9 items-center gap-3 rounded-md text-sm transition-colors duration-150 hover:bg-subtle-hover"
    :class="[
      props.thuGon ? 'w-9 justify-center' : 'px-3',
      dangChon ? 'bg-subtle font-semibold text-fg' : sapCo ? 'text-fg-subtle' : 'text-fg',
    ]"
    @click="$emit('chon')"
  >
    <span v-if="dangChon" class="win-pill" aria-hidden="true" />
    <component :is="props.muc.icon" :size="16" :stroke-width="1.75" class="shrink-0" aria-hidden="true" />
    <template v-if="!props.thuGon">
      <span class="min-w-0 flex-1 truncate">{{ props.muc.ten }}</span>
      <WinBadge v-if="sapCo" size="sm">Sắp có</WinBadge>
    </template>
  </RouterLink>
</template>
