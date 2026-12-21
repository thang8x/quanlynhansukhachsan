<script setup lang="ts">
import { computed, useId } from 'vue'

/** Ô nhập nhiều dòng kiểu Fluent TextBox (viền đáy đậm khi focus – lớp `win-textbox`). Đếm ký tự khi có `maxlength`. */
const props = withDefaults(
  defineProps<{
    label?: string
    placeholder?: string
    hint?: string
    error?: string
    required?: boolean
    disabled?: boolean
    rows?: number
    maxlength?: number
    ariaLabel?: string
  }>(),
  { rows: 4 },
)
const model = defineModel<string>({ default: '' })

const idO = `textarea-${useId()}`
const idMoTa = `${idO}-mo-ta`
const coLoi = computed(() => !!props.error)
const moTa = computed(() => props.error || props.hint)
</script>

<template>
  <div class="flex flex-col gap-1.5">
    <label v-if="props.label" :for="idO" class="text-sm text-fg">
      {{ props.label }}<span v-if="props.required" class="ml-0.5 text-danger-fg" aria-hidden="true">*</span>
    </label>
    <div
      class="win-textbox relative rounded border border-stroke-strong/40 bg-control transition-colors duration-150 focus-within:bg-card hover:bg-control-hover focus-within:hover:bg-card"
      :class="{ 'pointer-events-none opacity-50': props.disabled, 'win-textbox--loi': coLoi }"
    >
      <textarea
        :id="idO"
        v-model="model"
        :rows="props.rows"
        :placeholder="props.placeholder"
        :disabled="props.disabled"
        :required="props.required"
        :maxlength="props.maxlength"
        :aria-label="props.label ? undefined : props.ariaLabel"
        :aria-invalid="coLoi || undefined"
        :aria-describedby="moTa ? idMoTa : undefined"
        class="block w-full resize-y bg-transparent px-2.5 py-1.5 text-sm leading-6 text-fg outline-none placeholder:text-fg-subtle"
      />
    </div>
    <div v-if="moTa || props.maxlength" class="flex items-start gap-2 text-xs">
      <p v-if="moTa" :id="idMoTa" class="flex-1" :class="coLoi ? 'text-danger-fg' : 'text-fg-muted'" :role="coLoi ? 'alert' : undefined">
        {{ moTa }}
      </p>
      <span v-if="props.maxlength" class="ml-auto tabular-nums text-fg-subtle">{{ model.length }}/{{ props.maxlength }}</span>
    </div>
  </div>
</template>
