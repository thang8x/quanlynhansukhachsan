<script setup lang="ts">
import { computed, ref, useId } from 'vue'
import { FileText, Upload, X } from 'lucide-vue-next'

/**
 * Vùng tải tệp Fluent: kéo–thả hoặc bấm chọn; kiểm tra đuôi & dung lượng ở client cho phản hồi nhanh
 * (backend vẫn kiểm tra lại theo tham số `TEP_DUOI_CHO_PHEP` / `TEP_DUNG_LUONG_MB` – BR-11).
 * v-model là danh sách `File` đã hợp lệ; gửi lên GraphQL qua scalar `Upload`.
 */
const props = withDefaults(
  defineProps<{
    label?: string
    hint?: string
    error?: string
    /** Đuôi cho phép, không dấu chấm (VD `['pdf','jpg']`); rỗng = không giới hạn ở client. */
    duoiChoPhep?: string[]
    /** Dung lượng tối đa mỗi tệp (MB); không truyền = không giới hạn ở client. */
    dungLuongToiDaMB?: number
    multiple?: boolean
    disabled?: boolean
  }>(),
  { duoiChoPhep: () => [], multiple: false },
)

const model = defineModel<File[]>({ default: () => [] })

const id = `fu-${useId()}`
const oChon = ref<HTMLInputElement | null>(null)
const dangKeo = ref(false)
const loiChon = ref('')

const accept = computed(() => props.duoiChoPhep.map((d) => `.${d}`).join(','))
const loiHienThi = computed(() => props.error || loiChon.value)
const moTaMacDinh = computed(() => {
  const phan: string[] = []
  if (props.duoiChoPhep.length) phan.push(props.duoiChoPhep.map((d) => d.toUpperCase()).join(', '))
  if (props.dungLuongToiDaMB) phan.push(`tối đa ${props.dungLuongToiDaMB} MB`)
  return phan.join(' · ')
})

const BYTE_MB = 1024 * 1024

function dinhDangDungLuong(byte: number): string {
  return byte >= BYTE_MB ? `${(byte / BYTE_MB).toFixed(1)} MB` : `${Math.max(1, Math.round(byte / 1024))} KB`
}

function kiemTra(tep: File): string | null {
  const duoi = tep.name.includes('.') ? (tep.name.split('.').pop() ?? '').toLowerCase() : ''
  if (props.duoiChoPhep.length && !props.duoiChoPhep.includes(duoi)) return `“${tep.name}”: định dạng không được hỗ trợ.`
  if (props.dungLuongToiDaMB && tep.size > props.dungLuongToiDaMB * BYTE_MB)
    return `“${tep.name}”: vượt ${props.dungLuongToiDaMB} MB.`
  return null
}

function nhanTep(ds: FileList | null): void {
  if (!ds || props.disabled) return
  const loi: string[] = []
  const hopLe: File[] = []
  for (const tep of Array.from(ds)) {
    const l = kiemTra(tep)
    if (l) loi.push(l)
    else hopLe.push(tep)
  }
  loiChon.value = loi.join(' ')
  if (hopLe.length) model.value = props.multiple ? [...model.value, ...hopLe] : hopLe.slice(0, 1)
  if (oChon.value) oChon.value.value = ''
}

function onDrop(su: DragEvent): void {
  dangKeo.value = false
  nhanTep(su.dataTransfer?.files ?? null)
}

function boTep(i: number): void {
  model.value = model.value.filter((_, j) => j !== i)
}
</script>

<template>
  <div class="flex flex-col gap-1.5">
    <label v-if="props.label" :for="id" class="text-sm text-fg">{{ props.label }}</label>

    <div
      class="flex flex-col items-center gap-2 rounded-lg border border-dashed px-4 py-5 text-center transition-colors duration-150"
      :class="[
        dangKeo ? 'border-accent bg-accent-soft' : 'border-stroke-strong/60 bg-subtle',
        props.disabled ? 'pointer-events-none opacity-50' : '',
        loiHienThi ? 'border-danger-fg' : '',
      ]"
      @dragover.prevent="dangKeo = true"
      @dragleave.prevent="dangKeo = false"
      @drop.prevent="onDrop"
    >
      <Upload :size="20" :stroke-width="1.75" class="text-fg-muted" aria-hidden="true" />
      <p class="text-sm text-fg">
        Kéo thả tệp vào đây hoặc
        <button type="button" class="font-semibold text-accent hover:underline" :disabled="props.disabled" @click="oChon?.click()">
          chọn tệp
        </button>
      </p>
      <p v-if="props.hint || moTaMacDinh" class="text-xs text-fg-muted">{{ props.hint || moTaMacDinh }}</p>
      <input
        :id="id"
        ref="oChon"
        type="file"
        class="sr-only"
        :accept="accept || undefined"
        :multiple="props.multiple"
        :disabled="props.disabled"
        @change="nhanTep(($event.target as HTMLInputElement).files)"
      />
    </div>

    <ul v-if="model.length" class="flex flex-col gap-1" aria-label="Tệp đã chọn">
      <li v-for="(tep, i) in model" :key="`${tep.name}-${tep.size}-${i}`" class="flex items-center gap-2 rounded border border-stroke bg-card px-2.5 py-1.5">
        <FileText :size="16" :stroke-width="1.75" class="shrink-0 text-fg-muted" aria-hidden="true" />
        <span class="min-w-0 flex-1 truncate text-sm">{{ tep.name }}</span>
        <span class="shrink-0 text-xs text-fg-muted">{{ dinhDangDungLuong(tep.size) }}</span>
        <button
          type="button"
          :aria-label="`Bỏ tệp ${tep.name}`"
          class="grid size-6 place-items-center rounded text-fg-muted hover:bg-subtle-hover"
          @click="boTep(i)"
        >
          <X :size="14" :stroke-width="1.75" />
        </button>
      </li>
    </ul>

    <p v-if="loiHienThi" class="text-xs text-danger-fg" role="alert">{{ loiHienThi }}</p>
  </div>
</template>
