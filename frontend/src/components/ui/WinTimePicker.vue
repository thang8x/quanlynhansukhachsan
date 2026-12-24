<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import WinComboBox from './WinComboBox.vue'
import type { LuaChon } from '@/types/ui'
import { danhSachGio } from '@/utils/gio'

/**
 * Ô chọn giờ Fluent 24h (module-4/05 §5): danh sách theo bước phút (mặc định 15), gõ để lọc ("07" → 07:00…07:45).
 * v-model là chuỗi `HH:mm` (rỗng = chưa chọn); đổi sang `LocalTime` (`HH:mm:ss`) khi gửi backend.
 * Dựa trên `WinComboBox` để dùng chung bàn phím, ARIA và kiểu dáng.
 */
const props = withDefaults(
  defineProps<{
    label?: string
    hint?: string
    error?: string
    required?: boolean
    disabled?: boolean
    clearable?: boolean
    /** Bước phút giữa hai lựa chọn (chia hết 60). */
    buoc?: number
    /** Giới hạn khoảng chọn `HH:mm` (gồm hai đầu). */
    tu?: string
    den?: string
    id?: string
    ariaLabel?: string
  }>(),
  { buoc: 15, tu: '00:00', den: '23:59' },
)
const model = defineModel<string>({ default: '' })
const { t } = useI18n()

const options = computed<LuaChon<string>[]>(() =>
  danhSachGio(props.buoc, props.tu, props.den).map((g) => ({ value: g, label: g })))

const giaTri = computed<string | null>({
  get: () => (model.value ? model.value.slice(0, 5) : null),
  set: (v) => { model.value = v ?? '' },
})
</script>

<template>
  <WinComboBox
    v-model="giaTri" :options="options" :label="props.label" :hint="props.hint" :error="props.error"
    :required="props.required" :disabled="props.disabled" :clearable="props.clearable" :id="props.id"
    :aria-label="props.ariaLabel" :placeholder="t('chung.chonGio')" :empty-text="t('chung.khongCoGio')"
  />
</template>
