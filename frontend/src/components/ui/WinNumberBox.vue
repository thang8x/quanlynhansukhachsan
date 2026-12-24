<script setup lang="ts">
import { computed, ref, useId } from 'vue'
import { useI18n } from 'vue-i18n'
import { ChevronDown, ChevronUp } from 'lucide-vue-next'
import { dinhDangChuoiSo, docChuoiSoNhap, kyHieuSo, lamTronSo } from '@/utils/dinhDang'

/**
 * NumberBox Fluent: ô nhập số có nhóm nghìn ngay khi gõ theo ngôn ngữ đang chọn (vi `1.500.000`, en `1,500,000`,
 * fr `1 500 000`), giữ vị trí con trỏ, chữ số thẳng cột (`tabular-nums`), đơn vị mờ ở cuối ô.
 *
 * v-model là **chuỗi chuẩn** không phân cách (`"1500000"`, `"0.85"`, rỗng = chưa nhập) để các hàm đọc số sẵn có
 * (`docSoTien`, `docSoThapPhan`, `Number`) dùng trực tiếp. Không kẹp min/max khi gõ – để lỗi do form báo;
 * chỉ nút tăng/giảm (và phím ↑/↓) tôn trọng `min`/`max`.
 */
const props = withDefaults(
  defineProps<{
    label?: string
    hint?: string
    error?: string
    placeholder?: string
    disabled?: boolean
    readonly?: boolean
    required?: boolean
    /** Số chữ số thập phân tối đa; 0 = số nguyên. */
    decimals?: number
    min?: number
    max?: number
    step?: number
    /** Hiện nút tăng/giảm – dùng cho số nguyên nhỏ (vòng, số lượng, số ngày). */
    spin?: boolean
    /** Đơn vị hiển thị mờ cuối ô (VD `₫`, `ngày`). */
    suffix?: string
    id?: string
    ariaLabel?: string
  }>(),
  { decimals: 0, min: 0, step: 1 },
)

const model = defineModel<string>({ default: '' })
const emit = defineEmits<{ blur: [event: FocusEvent]; enter: [] }>()
const { t, locale } = useI18n()

const idTuDong = useId()
const idInput = computed(() => props.id ?? `nb-${idTuDong}`)
const idMoTa = computed(() => `${idInput.value}-mo-ta`)
const coLoi = computed(() => Boolean(props.error))
const moTa = computed(() => props.error || props.hint)
const choSua = computed(() => !props.disabled && !props.readonly)

const kyHieu = computed(() => kyHieuSo(locale.value))
const hienThi = computed(() => dinhDangChuoiSo(model.value, kyHieu.value))
const tuyChonDoc = computed(() => ({ soLe: props.decimals, choAm: props.min < 0 }))

const oNhap = ref<HTMLInputElement | null>(null)
defineExpose({ focus: () => oNhap.value?.focus() })

/** Ký tự "có nghĩa" (chữ số, dấu thập phân, dấu âm) – dùng để đặt lại con trỏ sau khi nhóm nghìn. */
function laKyTuCoNghia(c: string): boolean {
  return /\d/.test(c) || c === kyHieu.value.thapPhan || c === '-'
}

function datLaiConTro(el: HTMLInputElement, soKyTuTruoc: number): void {
  let viTri = 0
  let dem = 0
  while (viTri < el.value.length && dem < soKyTuTruoc) {
    if (laKyTuCoNghia(el.value[viTri]!)) dem++
    viTri++
  }
  el.setSelectionRange(viTri, viTri)
}

function capNhat(el: HTMLInputElement): void {
  const conTro = el.selectionStart ?? el.value.length
  const soKyTuTruoc = [...el.value.slice(0, conTro)].filter(laKyTuCoNghia).length
  model.value = docChuoiSoNhap(el.value, kyHieu.value, tuyChonDoc.value)
  // Gán trực tiếp: nếu model không đổi (gõ ký tự bị loại) Vue sẽ không vẽ lại ô.
  el.value = dinhDangChuoiSo(model.value, kyHieu.value)
  if (document.activeElement === el) datLaiConTro(el, soKyTuTruoc)
}

function chen(el: HTMLInputElement, chuoi: string): void {
  el.setRangeText(chuoi, el.selectionStart ?? el.value.length, el.selectionEnd ?? el.value.length, 'end')
  capNhat(el)
}

function tangGiam(huong: 1 | -1): void {
  if (!choSua.value) return
  const hienTai = model.value === '' || model.value === '-' ? null : Number(model.value)
  let moi = hienTai === null ? Math.max(props.min, 0) : hienTai + huong * props.step
  if (props.max !== undefined) moi = Math.min(moi, props.max)
  moi = Math.max(moi, props.min)
  model.value = String(lamTronSo(moi, props.decimals))
}

function xuLyPhim(e: KeyboardEvent): void {
  const el = e.target as HTMLInputElement
  const viTri = el.selectionStart ?? 0
  const khongChon = viTri === el.selectionEnd
  if (e.key === 'Enter') emit('enter')
  // Xóa sát dấu nhóm nghìn: nhảy qua dấu để xóa chữ số bên cạnh (nếu không, dấu bị xóa rồi được chèn lại – trông như "đơ").
  else if (e.key === 'Backspace' && khongChon && el.value[viTri - 1] === kyHieu.value.nhom) el.setSelectionRange(viTri - 1, viTri - 1)
  else if (e.key === 'Delete' && khongChon && el.value[viTri] === kyHieu.value.nhom) el.setSelectionRange(viTri + 1, viTri + 1)
  else if (e.key === 'ArrowUp' || e.key === 'ArrowDown') {
    e.preventDefault()
    tangGiam(e.key === 'ArrowUp' ? 1 : -1)
  } else if (e.code === 'NumpadDecimal' || ((e.key === '.' || e.key === ',') && e.key !== kyHieu.value.thapPhan && props.decimals > 0)) {
    // Phím "." bàn phím số / dấu thập phân kiểu khác ⇒ luôn chèn dấu thập phân của ngôn ngữ hiện tại.
    e.preventDefault()
    if (props.decimals > 0) chen(el, kyHieu.value.thapPhan)
  }
}

/** Rời ô: bỏ dấu thập phân treo ("12," → "12") và dấu âm đứng một mình. */
function xuLyBlur(e: FocusEvent): void {
  if (model.value.endsWith('.')) model.value = model.value.slice(0, -1)
  if (model.value === '-') model.value = ''
  emit('blur', e)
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
      <input
        :id="idInput"
        ref="oNhap"
        :value="hienThi"
        type="text"
        :inputmode="props.decimals > 0 ? 'decimal' : 'numeric'"
        autocomplete="off"
        :placeholder="props.placeholder"
        :disabled="props.disabled"
        :readonly="props.readonly"
        :required="props.required"
        :aria-label="props.label ? undefined : props.ariaLabel"
        :aria-invalid="coLoi || undefined"
        :aria-describedby="moTa ? idMoTa : undefined"
        :aria-valuemin="props.spin ? props.min : undefined"
        :aria-valuemax="props.spin ? props.max : undefined"
        :aria-valuenow="props.spin && model !== '' ? Number(model) : undefined"
        :role="props.spin ? 'spinbutton' : undefined"
        class="h-full min-w-0 flex-1 bg-transparent px-2.5 text-sm tabular-nums text-fg outline-none placeholder:text-fg-subtle"
        @input="capNhat($event.target as HTMLInputElement)"
        @keydown="xuLyPhim"
        @blur="xuLyBlur"
      />
      <span v-if="props.suffix" class="pointer-events-none shrink-0 pr-2.5 text-sm text-fg-muted" aria-hidden="true">{{ props.suffix }}</span>
      <div v-if="props.spin && choSua" class="mr-1 flex shrink-0 items-center gap-0.5">
        <button
          type="button"
          tabindex="-1"
          :aria-label="t('chung.soHoc.tang')"
          class="grid size-6 place-items-center rounded text-fg-muted hover:bg-subtle-hover disabled:opacity-40"
          :disabled="props.max !== undefined && model !== '' && Number(model) >= props.max"
          @click="tangGiam(1)"
        >
          <ChevronUp :size="14" :stroke-width="1.75" />
        </button>
        <button
          type="button"
          tabindex="-1"
          :aria-label="t('chung.soHoc.giam')"
          class="grid size-6 place-items-center rounded text-fg-muted hover:bg-subtle-hover disabled:opacity-40"
          :disabled="model !== '' && Number(model) <= props.min"
          @click="tangGiam(-1)"
        >
          <ChevronDown :size="14" :stroke-width="1.75" />
        </button>
      </div>
    </div>

    <p v-if="moTa" :id="idMoTa" class="text-xs" :class="coLoi ? 'text-danger-fg' : 'text-fg-muted'" :role="coLoi ? 'alert' : undefined">
      {{ moTa }}
    </p>
  </div>
</template>
