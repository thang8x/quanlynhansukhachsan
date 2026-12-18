<script setup lang="ts">
import { computed, nextTick, ref, useId } from 'vue'
import type { TheTab } from '@/types/ui'

/**
 * Tab Fluent (kiểu Pivot Win11): chữ đậm + vạch accent dưới tab đang chọn.
 * Nội dung mỗi tab đặt ở slot `panel-<key>`. Bàn phím: ←/→ chuyển tab (tự kích hoạt), Home/End.
 */
const props = withDefaults(
  defineProps<{
    tabs: TheTab[]
    /** Nhãn cho trình đọc màn hình. */
    ariaLabel?: string
    /** Giữ nội dung các tab đã mở (v-show) thay vì dựng lại (v-if). */
    giuNoiDung?: boolean
  }>(),
  { giuNoiDung: false },
)

const active = defineModel<string>({ required: true })

const idGoc = useId()
const idTab = (key: string): string => `tab-${idGoc}-${key}`
const idPanel = (key: string): string => `panel-${idGoc}-${key}`
const dsNut = ref<HTMLButtonElement[]>([])
const daMo = ref(new Set<string>([active.value]))

const dsBat = computed(() => props.tabs.filter((t) => !t.disabled))

function chon(tab: TheTab): void {
  if (tab.disabled) return
  active.value = tab.key
  daMo.value.add(tab.key)
}

async function onKeydown(su: KeyboardEvent): Promise<void> {
  const ds = dsBat.value
  const viTri = ds.findIndex((t) => t.key === active.value)
  const moi: Record<string, number> = {
    ArrowRight: (viTri + 1) % ds.length,
    ArrowLeft: (viTri - 1 + ds.length) % ds.length,
    Home: 0,
    End: ds.length - 1,
  }
  const den = moi[su.key]
  const tab = den === undefined ? undefined : ds[den]
  if (!tab) return
  su.preventDefault()
  chon(tab)
  await nextTick()
  dsNut.value.find((n) => n.id === idTab(tab.key))?.focus()
}
</script>

<template>
  <div class="flex flex-col">
    <div
      role="tablist"
      :aria-label="props.ariaLabel"
      class="flex gap-1 overflow-x-auto border-b border-stroke"
      @keydown="onKeydown"
    >
      <button
        v-for="tab in props.tabs"
        :id="idTab(tab.key)"
        :key="tab.key"
        ref="dsNut"
        type="button"
        role="tab"
        :aria-selected="tab.key === active"
        :aria-controls="idPanel(tab.key)"
        :tabindex="tab.key === active ? 0 : -1"
        :disabled="tab.disabled"
        class="relative flex shrink-0 items-center gap-1.5 rounded-t px-3 py-2 text-sm transition-colors duration-150 disabled:opacity-40"
        :class="tab.key === active ? 'font-semibold text-fg' : 'text-fg-muted hover:bg-subtle-hover hover:text-fg'"
        @click="chon(tab)"
      >
        <component :is="tab.icon" v-if="tab.icon" :size="16" :stroke-width="1.75" aria-hidden="true" />
        {{ tab.label }}
        <span v-if="tab.badge !== undefined" class="rounded-full bg-subtle px-1.5 text-xs font-normal text-fg-muted">{{ tab.badge }}</span>
        <span
          v-if="tab.key === active"
          class="absolute inset-x-3 -bottom-px h-[3px] rounded-full bg-accent"
          aria-hidden="true"
        />
      </button>
      <div class="ml-auto flex items-center"><slot name="actions" /></div>
    </div>

    <template v-for="tab in props.tabs" :key="tab.key">
      <div
        v-if="props.giuNoiDung ? daMo.has(tab.key) : tab.key === active"
        v-show="tab.key === active"
        :id="idPanel(tab.key)"
        role="tabpanel"
        :aria-labelledby="idTab(tab.key)"
        tabindex="0"
        class="pt-4 outline-none"
      >
        <slot :name="`panel-${tab.key}`" />
      </div>
    </template>
  </div>
</template>
