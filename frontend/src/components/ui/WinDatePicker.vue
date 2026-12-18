<script setup lang="ts">
import { computed, nextTick, ref, useId, watch } from 'vue'
import { CalendarDays, X } from 'lucide-vue-next'
import { dinhDangNgay, docNgayNhap } from '@/utils/dinhDang'
import WinCalendar from './WinCalendar.vue'

/**
 * Chọn ngày Fluent: gõ trực tiếp `dd/mm/yyyy` hoặc mở lịch (nút lịch / Alt+↓).
 * v-model là chuỗi `yyyy-MM-dd` (scalar `LocalDate`), rỗng = chưa chọn – khớp kiểu GraphQL, không lệch múi giờ.
 */
const props = withDefaults(
  defineProps<{
    label?: string
    hint?: string
    error?: string
    required?: boolean
    disabled?: boolean
    clearable?: boolean
    /** Giới hạn `yyyy-MM-dd`. */
    min?: string
    max?: string
    placeholder?: string
    id?: string
  }>(),
  { placeholder: 'dd/mm/yyyy' },
)

const model = defineModel<string>({ default: '' })

const idTuDong = useId()
const idInput = computed(() => props.id ?? `dp-${idTuDong}`)
const idMoTa = computed(() => `${idInput.value}-mo-ta`)
const idLich = computed(() => `${idInput.value}-lich`)

const vanBan = ref(hienThi(model.value))
const loiNhap = ref('')
const mo = ref(false)
const goc = ref<HTMLElement | null>(null)
const oNhap = ref<HTMLInputElement | null>(null)
const lich = ref<InstanceType<typeof WinCalendar> | null>(null)

const loiHienThi = computed(() => props.error || loiNhap.value)
const moTa = computed(() => loiHienThi.value || props.hint)

function hienThi(giaTri: string): string {
  return giaTri ? dinhDangNgay(giaTri) : ''
}

/** Đọc ô nhập khi rời ô / Enter: rỗng ⇒ xóa; sai ⇒ báo lỗi, giữ giá trị cũ. */
function xacNhanVanBan(): void {
  const s = vanBan.value.trim()
  if (s === '') {
    loiNhap.value = ''
    model.value = ''
    return
  }
  const ngay = docNgayNhap(s)
  if (!ngay) {
    loiNhap.value = 'Ngày không hợp lệ (dd/mm/yyyy).'
    return
  }
  if ((props.min && ngay < props.min) || (props.max && ngay > props.max)) {
    loiNhap.value = `Ngày phải trong khoảng ${props.min ? dinhDangNgay(props.min) : '…'} – ${props.max ? dinhDangNgay(props.max) : '…'}.`
    return
  }
  loiNhap.value = ''
  model.value = ngay
  vanBan.value = hienThi(ngay)
}

async function moLich(): Promise<void> {
  if (props.disabled) return
  mo.value = true
  await nextTick()
  await lich.value?.focus()
}

function dongLich(traFocus = true): void {
  mo.value = false
  if (traFocus) oNhap.value?.focus()
}

function chonNgay(ngay: string): void {
  model.value = ngay
  loiNhap.value = ''
  dongLich()
}

function onKeydown(su: KeyboardEvent): void {
  if (su.key === 'Enter') xacNhanVanBan()
  else if (su.key === 'ArrowDown' && su.altKey) {
    su.preventDefault()
    void moLich()
  }
}

function onKeydownLich(su: KeyboardEvent): void {
  if (su.key === 'Escape') {
    su.stopPropagation()
    dongLich()
  }
}

function onFocusOut(su: FocusEvent): void {
  if (!goc.value?.contains(su.relatedTarget as Node | null)) mo.value = false
}

function xoa(): void {
  model.value = ''
  loiNhap.value = ''
  oNhap.value?.focus()
}

watch(model, (v) => {
  vanBan.value = hienThi(v)
})

defineExpose({ focus: () => oNhap.value?.focus() })
</script>

<template>
  <div ref="goc" class="flex flex-col gap-1.5" @focusout="onFocusOut">
    <label v-if="props.label" :for="idInput" class="text-sm text-fg">
      {{ props.label }}<span v-if="props.required" class="ml-0.5 text-danger-fg" aria-hidden="true">*</span>
    </label>

    <div class="relative">
      <div
        class="win-textbox relative flex h-8 items-center rounded border border-stroke-strong/40 bg-control transition-colors duration-150 focus-within:bg-card hover:bg-control-hover"
        :class="{ 'pointer-events-none opacity-50': props.disabled, 'win-textbox--loi': Boolean(loiHienThi) }"
      >
        <input
          :id="idInput"
          ref="oNhap"
          v-model="vanBan"
          inputmode="numeric"
          autocomplete="off"
          :placeholder="props.placeholder"
          :disabled="props.disabled"
          :aria-invalid="Boolean(loiHienThi) || undefined"
          :aria-required="props.required || undefined"
          :aria-describedby="moTa ? idMoTa : undefined"
          class="h-full min-w-0 flex-1 bg-transparent px-2.5 text-sm text-fg outline-none placeholder:text-fg-subtle"
          @blur="xacNhanVanBan"
          @keydown="onKeydown"
        />
        <button
          v-if="props.clearable && model && !props.disabled"
          type="button"
          tabindex="-1"
          aria-label="Xóa ngày"
          class="grid size-6 place-items-center rounded text-fg-muted hover:bg-subtle-hover"
          @click="xoa"
        >
          <X :size="14" :stroke-width="1.75" />
        </button>
        <button
          type="button"
          aria-label="Mở lịch"
          aria-haspopup="dialog"
          :aria-expanded="mo"
          :aria-controls="idLich"
          :disabled="props.disabled"
          class="mr-1 grid size-6 place-items-center rounded text-fg-muted hover:bg-subtle-hover"
          @click="mo ? dongLich() : moLich()"
        >
          <CalendarDays :size="16" :stroke-width="1.75" />
        </button>
      </div>

      <div
        v-if="mo"
        :id="idLich"
        role="dialog"
        :aria-label="props.label ? `Chọn ${props.label.toLowerCase()}` : 'Chọn ngày'"
        class="win-acrylic absolute left-0 top-full z-40 mt-1 rounded-lg border border-stroke shadow-flyout"
        @keydown="onKeydownLich"
      >
        <WinCalendar ref="lich" :value="model" :min="props.min" :max="props.max" @chon="chonNgay" />
      </div>
    </div>

    <p v-if="moTa" :id="idMoTa" class="text-xs" :class="loiHienThi ? 'text-danger-fg' : 'text-fg-muted'" :role="loiHienThi ? 'alert' : undefined">
      {{ moTa }}
    </p>
  </div>
</template>
