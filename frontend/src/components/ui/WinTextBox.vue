<script setup lang="ts">
import { computed, ref, useId } from 'vue'
import { Eye, EyeOff, X } from 'lucide-vue-next'
import type { IconComponent } from '@/types/ui'

/**
 * TextBox Fluent (viền đáy dùng class chung `.win-textbox` trong main.css): viền mảnh, viền đáy đậm hơn; khi focus viền đáy 2px màu accent.
 * `type="password"` tự có nút hiện/ẩn mật khẩu. Dùng với vee-validate: truyền `error` từ `errors.<truong>`.
 */
const props = withDefaults(
  defineProps<{
    label?: string
    type?: 'text' | 'password' | 'email' | 'search' | 'tel' | 'url' | 'time'
    placeholder?: string
    hint?: string
    error?: string
    icon?: IconComponent
    disabled?: boolean
    readonly?: boolean
    required?: boolean
    clearable?: boolean
    autocomplete?: string
    inputmode?: 'text' | 'numeric' | 'decimal' | 'tel' | 'email' | 'search' | 'url' | 'none'
    maxlength?: number
    id?: string
    /** Nhãn cho trình đọc màn hình khi không có `label` hiển thị (VD: ô tìm kiếm trên thanh công cụ). */
    ariaLabel?: string
    /**
     * Chỉ nhận chữ số – cho mã định danh (CCCD, MST, mã BHXH, số tài khoản): giữ số 0 đầu, không nhóm nghìn.
     * Tự bật `inputmode="numeric"`. Giá trị tiền / số lượng dùng `WinNumberBox`.
     */
    chiSo?: boolean
  }>(),
  { type: 'text' },
)

const model = defineModel<string>({ default: '' })
const emit = defineEmits<{ blur: [event: FocusEvent]; enter: [] }>()

const idTuDong = useId()
const idInput = computed(() => props.id ?? `tb-${idTuDong}`)
const idMoTa = computed(() => `${idInput.value}-mo-ta`)

const hienMatKhau = ref(false)
const kieuThucTe = computed(() => (props.type === 'password' && hienMatKhau.value ? 'text' : props.type))
const coLoi = computed(() => Boolean(props.error))
const moTa = computed(() => props.error || props.hint)
const dangNhapComposition = ref(false)

const oNhap = ref<HTMLInputElement | null>(null)
defineExpose({ focus: () => oNhap.value?.focus() })

function capNhatModel(event: Event): void {
  if (dangNhapComposition.value) return
  const el = event.target as HTMLInputElement
  if (!props.chiSo) {
    model.value = el.value
    return
  }
  const conTro = el.selectionStart ?? el.value.length
  const soTruocConTro = el.value.slice(0, conTro).replace(/\D/g, '').length
  const chuSo = el.value.replace(/\D/g, '')
  model.value = chuSo
  if (el.value !== chuSo) {
    // Gõ / dán ký tự không phải số: gỡ khỏi ô ngay (model có thể không đổi nên Vue không tự vẽ lại).
    el.value = chuSo
    el.setSelectionRange(soTruocConTro, soTruocConTro)
  }
}

function ketThucComposition(event: CompositionEvent): void {
  if (!dangNhapComposition.value) return
  dangNhapComposition.value = false
  capNhatModel(event)
}
</script>

<template>
  <div class="flex flex-col gap-1.5">
    <label v-if="props.label" :for="idInput" class="text-sm text-fg">
      {{ props.label }}<span v-if="props.required" class="ml-0.5 text-danger-fg" aria-hidden="true">*</span>
    </label>

    <div
      class="win-textbox group relative flex h-8 items-center rounded border border-stroke-strong/40 bg-control transition-colors duration-150 focus-within:bg-card hover:bg-control-hover focus-within:hover:bg-card"
      :class="{ 'pointer-events-none opacity-50': props.disabled, 'win-textbox--loi': coLoi }"
    >
      <component :is="props.icon" v-if="props.icon" :size="16" :stroke-width="1.75" class="ml-2.5 shrink-0 text-fg-muted" aria-hidden="true" />
      <input
        :id="idInput"
        ref="oNhap"
        :value="model"
        :type="kieuThucTe"
        :placeholder="props.placeholder"
        :disabled="props.disabled"
        :readonly="props.readonly"
        :required="props.required"
        :autocomplete="props.autocomplete"
        :inputmode="props.chiSo ? 'numeric' : props.inputmode"
        :maxlength="props.maxlength"
        :aria-label="props.label ? undefined : props.ariaLabel"
        :aria-invalid="coLoi || undefined"
        :aria-describedby="moTa ? idMoTa : undefined"
        class="h-full min-w-0 flex-1 bg-transparent px-2.5 text-sm text-fg outline-none placeholder:text-fg-subtle"
        @input="capNhatModel"
        @compositionstart="dangNhapComposition = true"
        @compositionend="ketThucComposition"
        @blur="emit('blur', $event)"
        @keydown.enter="emit('enter')"
      />
      <button
        v-if="props.clearable && model && !props.disabled && !props.readonly"
        type="button"
        tabindex="-1"
        aria-label="Xóa nội dung"
        class="mr-1 grid size-6 place-items-center rounded text-fg-muted hover:bg-subtle-hover"
        @click="model = ''"
      >
        <X :size="14" :stroke-width="1.75" />
      </button>
      <button
        v-if="props.type === 'password'"
        type="button"
        :aria-label="hienMatKhau ? 'Ẩn mật khẩu' : 'Hiện mật khẩu'"
        :aria-pressed="hienMatKhau"
        class="mr-1 grid size-6 place-items-center rounded text-fg-muted hover:bg-subtle-hover"
        @click="hienMatKhau = !hienMatKhau"
      >
        <component :is="hienMatKhau ? EyeOff : Eye" :size="16" :stroke-width="1.75" />
      </button>
      <slot name="suffix" />
    </div>

    <p v-if="moTa" :id="idMoTa" class="text-xs" :class="coLoi ? 'text-danger-fg' : 'text-fg-muted'" :role="coLoi ? 'alert' : undefined">
      {{ moTa }}
    </p>
  </div>
</template>

