<script setup lang="ts">
import { useId } from 'vue'
import { Check } from 'lucide-vue-next'

/** CheckBox Fluent Win11: ô vuông bo 4px, khi chọn nền accent + dấu check. */
const props = defineProps<{ label?: string; disabled?: boolean }>()
const model = defineModel<boolean>({ default: false })
const id = `cb-${useId()}`
</script>

<template>
  <label
    :for="id"
    class="group inline-flex cursor-default select-none items-center gap-2 text-sm text-fg"
    :class="{ 'pointer-events-none opacity-50': props.disabled }"
  >
    <span class="relative grid size-5 place-items-center">
      <input :id="id" v-model="model" type="checkbox" :disabled="props.disabled" class="peer absolute inset-0 appearance-none opacity-0" />
      <span
        class="size-5 rounded border border-stroke-strong bg-control transition-colors duration-150 group-hover:bg-control-hover peer-checked:border-accent peer-checked:bg-accent peer-checked:group-hover:bg-accent-hover peer-focus-visible:outline-2 peer-focus-visible:outline-offset-1 peer-focus-visible:outline-accent"
        aria-hidden="true"
      />
      <Check
        :size="14"
        :stroke-width="2.25"
        class="pointer-events-none absolute text-fg-on-accent opacity-0 peer-checked:opacity-100 dark:text-black"
        aria-hidden="true"
      />
    </span>
    <span v-if="props.label || $slots.default"><slot>{{ props.label }}</slot></span>
  </label>
</template>
