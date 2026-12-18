<script setup lang="ts" generic="T extends string | number">
import { computed, nextTick, ref, useId, watch } from 'vue'
import { ChevronDown, X } from 'lucide-vue-next'
import type { LuaChon } from '@/types/ui'
import { khopTuKhoa } from '@/utils/chuoi'

/**
 * ComboBox Fluent có ô tìm kiếm **không dấu** (gõ "nguyen" khớp "Nguyễn").
 * Bàn phím: ↓/↑ di chuyển · Enter chọn · Esc đóng · Home/End · Tab rời đi. ARIA combobox + listbox.
 */
const props = withDefaults(
  defineProps<{
    options: LuaChon<T>[]
    label?: string
    placeholder?: string
    hint?: string
    error?: string
    required?: boolean
    disabled?: boolean
    clearable?: boolean
    emptyText?: string
    id?: string
    /** Nhãn cho trình đọc màn hình khi không có `label` hiển thị. */
    ariaLabel?: string
  }>(),
  { placeholder: 'Chọn…', emptyText: 'Không có kết quả phù hợp' },
)

const model = defineModel<T | null>({ default: null })
/** Từ khóa gõ trong ô – dùng khi lựa chọn nạp từ server (VD: chọn nhân viên). Lọc cục bộ vẫn áp dụng. */
const emit = defineEmits<{ timKiem: [tuKhoa: string] }>()

const idTuDong = useId()
const idInput = computed(() => props.id ?? `cb-${idTuDong}`)
const idDanhSach = computed(() => `${idInput.value}-ds`)
const idMoTa = computed(() => `${idInput.value}-mo-ta`)
const idMuc = (i: number): string => `${idInput.value}-muc-${i}`

const mo = ref(false)
const tuKhoa = ref('')
const chiSo = ref(-1)
const goc = ref<HTMLElement | null>(null)
const oNhap = ref<HTMLInputElement | null>(null)
const danhSach = ref<HTMLElement | null>(null)

const mucDaChon = computed(() => props.options.find((o) => o.value === model.value) ?? null)
const dsLoc = computed(() =>
  props.options.filter((o) => khopTuKhoa(`${o.label} ${o.moTa ?? ''}`, tuKhoa.value)),
)
const giaTriO = computed({
  get: () => (mo.value ? tuKhoa.value : (mucDaChon.value?.label ?? '')),
  set: (v: string) => {
    tuKhoa.value = v
    emit('timKiem', v)
    mo.value = true
    chiSo.value = dsLoc.value.findIndex((o) => !o.disabled)
  },
})
const coLoi = computed(() => Boolean(props.error))
const moTa = computed(() => props.error || props.hint)

function moDanhSach(): void {
  if (props.disabled || mo.value) return
  tuKhoa.value = ''
  mo.value = true
  const viTri = dsLoc.value.findIndex((o) => o.value === model.value)
  chiSo.value = viTri >= 0 ? viTri : dsLoc.value.findIndex((o) => !o.disabled)
}

function dong(): void {
  mo.value = false
  tuKhoa.value = ''
}

function chon(muc: LuaChon<T>): void {
  if (muc.disabled) return
  model.value = muc.value
  dong()
}

function diChuyen(buoc: 1 | -1): void {
  const ds = dsLoc.value
  if (ds.length === 0) return
  let i = chiSo.value
  for (let lan = 0; lan < ds.length; lan++) {
    i = (i + buoc + ds.length) % ds.length
    if (!ds[i]?.disabled) {
      chiSo.value = i
      return
    }
  }
}

function onKeydown(su: KeyboardEvent): void {
  switch (su.key) {
    case 'ArrowDown':
    case 'ArrowUp':
      su.preventDefault()
      if (!mo.value) moDanhSach()
      else diChuyen(su.key === 'ArrowDown' ? 1 : -1)
      break
    case 'Home':
    case 'End':
      if (!mo.value) return
      su.preventDefault()
      chiSo.value = su.key === 'Home' ? -1 : dsLoc.value.length
      diChuyen(su.key === 'Home' ? 1 : -1)
      break
    case 'Enter': {
      const muc = dsLoc.value[chiSo.value]
      if (mo.value && muc) {
        su.preventDefault()
        chon(muc)
      }
      break
    }
    case 'Escape':
      if (mo.value) {
        su.stopPropagation() // không đóng modal/drawer chứa ô này
        dong()
      }
      break
    case 'Tab':
      dong()
      break
  }
}

function onFocusOut(su: FocusEvent): void {
  if (!goc.value?.contains(su.relatedTarget as Node | null)) dong()
}

function xoa(): void {
  model.value = null
  oNhap.value?.focus()
}

watch(chiSo, async (i) => {
  await nextTick()
  danhSach.value?.querySelector<HTMLElement>(`#${CSS.escape(idMuc(i))}`)?.scrollIntoView({ block: 'nearest' })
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
        :class="{ 'pointer-events-none opacity-50': props.disabled, 'win-textbox--loi': coLoi }"
      >
        <input
          :id="idInput"
          ref="oNhap"
          v-model="giaTriO"
          role="combobox"
          :aria-label="props.label ? undefined : props.ariaLabel"
          aria-autocomplete="list"
          autocomplete="off"
          :aria-expanded="mo"
          :aria-controls="idDanhSach"
          :aria-activedescendant="mo && chiSo >= 0 ? idMuc(chiSo) : undefined"
          :aria-invalid="coLoi || undefined"
          :aria-required="props.required || undefined"
          :aria-describedby="moTa ? idMoTa : undefined"
          :placeholder="mo && mucDaChon ? mucDaChon.label : props.placeholder"
          :disabled="props.disabled"
          class="h-full min-w-0 flex-1 bg-transparent px-2.5 text-sm text-fg outline-none placeholder:text-fg-subtle"
          @click="moDanhSach"
          @keydown="onKeydown"
        />
        <button
          v-if="props.clearable && model !== null && !props.disabled"
          type="button"
          tabindex="-1"
          aria-label="Bỏ chọn"
          class="grid size-6 place-items-center rounded text-fg-muted hover:bg-subtle-hover"
          @click="xoa"
        >
          <X :size="14" :stroke-width="1.75" />
        </button>
        <button
          type="button"
          tabindex="-1"
          :aria-label="mo ? 'Đóng danh sách' : 'Mở danh sách'"
          class="mr-1 grid size-6 place-items-center rounded text-fg-muted hover:bg-subtle-hover"
          @mousedown.prevent
          @click="mo ? dong() : (moDanhSach(), oNhap?.focus())"
        >
          <ChevronDown :size="16" :stroke-width="1.75" class="transition-transform duration-150" :class="{ 'rotate-180': mo }" />
        </button>
      </div>

      <ul
        v-show="mo"
        :id="idDanhSach"
        ref="danhSach"
        role="listbox"
        :aria-label="props.label"
        class="win-acrylic absolute inset-x-0 top-full z-40 mt-1 max-h-64 overflow-y-auto rounded-lg border border-stroke p-1 shadow-flyout"
      >
        <li
          v-for="(muc, i) in dsLoc"
          :id="idMuc(i)"
          :key="String(muc.value)"
          role="option"
          :aria-selected="muc.value === model"
          :aria-disabled="muc.disabled || undefined"
          class="relative flex cursor-default flex-col rounded px-3 py-1.5 transition-colors duration-100"
          :class="[
            muc.disabled ? 'opacity-40' : 'hover:bg-subtle-hover',
            i === chiSo && !muc.disabled ? 'bg-subtle-hover' : '',
            muc.value === model ? 'font-semibold' : '',
          ]"
          @mousedown.prevent
          @click="chon(muc)"
          @mousemove="chiSo = i"
        >
          <span v-if="muc.value === model" class="win-pill" aria-hidden="true" />
          <span class="truncate text-sm text-fg">{{ muc.label }}</span>
          <span v-if="muc.moTa" class="truncate text-xs font-normal text-fg-muted">{{ muc.moTa }}</span>
        </li>
        <li v-if="dsLoc.length === 0" class="px-3 py-2 text-sm text-fg-muted">{{ props.emptyText }}</li>
      </ul>
    </div>

    <p v-if="moTa" :id="idMoTa" class="text-xs" :class="coLoi ? 'text-danger-fg' : 'text-fg-muted'" :role="coLoi ? 'alert' : undefined">
      {{ moTa }}
    </p>
  </div>
</template>
