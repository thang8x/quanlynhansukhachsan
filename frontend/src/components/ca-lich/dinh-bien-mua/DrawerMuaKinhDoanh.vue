<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinCheckbox, WinDatePicker, WinDrawer, WinInfoBar, WinNumberBox, WinTextBox } from '@/components/ui'
import { useGhiDinhBienMua } from '@/composables/useDinhBienMua'
import type { MuaKinhDoanhFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { BANG_MAU_MUA, formMuaRong, formTuMua, kiemTraMua, sangInputMua, type FormMua, type TruongMua } from '@/utils/dinhBienMua'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'
import { chuanHoaLoi } from '@/utils/loi'

/** Drawer thêm / sửa mùa kinh doanh (BR-MUA-01). `banGhi` null ⇒ thêm. Lỗi E8060 hiển thị đầu form kèm mã mùa chồng. */
const props = defineProps<{ banGhi: MuaKinhDoanhFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiDinhBienMua()

const form = ref<FormMua>(formMuaRong(new Date().getFullYear()))
const loiTruong = ref<LoiTruong<TruongMua>>({})
const loiChung = ref('')
watch(open, (v) => {
  if (!v) return
  form.value = props.banGhi ? formTuMua(props.banGhi) : formMuaRong(new Date().getFullYear())
  loiTruong.value = {}
  loiChung.value = ''
}, { immediate: true })

const ten = (k: string) => t(`dinhBienMua.mua.truong.${k}`)
const loi = (k: TruongMua) => {
  const x = loiTruong.value[k]
  return x ? t(`thongBao.${x.ma}` as never, x.thamSo ?? {}) : undefined
}
const tieuDe = computed(() => t(props.banGhi ? 'dinhBienMua.mua.form.sua' : 'dinhBienMua.mua.form.tao'))

async function luu(): Promise<void> {
  loiChung.value = ''
  loiTruong.value = kiemTraMua(form.value, ten)
  if (Object.keys(loiTruong.value).length) return
  try {
    const input = sangInputMua(form.value)
    const kq = props.banGhi
      ? await ghi.capNhatMuaAsync({ ...input, id: props.banGhi.id, rowVersion: props.banGhi.rowVersion })
      : await ghi.taoMuaAsync(input)
    thongBao.thanhCong(t('dinhBienMua.mua.daLuu', { ma: kq.ma }))
    open.value = false
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDrawer v-model:open="open" :title="tieuDe" :subtitle="t('dinhBienMua.mua.form.moTa')" :persistent="ghi.dangLuu.value">
    <form class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <div class="grid gap-4 sm:grid-cols-2">
        <WinTextBox v-model="form.ma" :label="ten('ma')" :error="loi('ma')" required />
        <WinNumberBox v-model="form.uuTien" :label="ten('uuTien')" :error="loi('uuTien')" :min="0" :max="99" spin />
        <WinTextBox v-model="form.ten" :label="ten('ten')" :error="loi('ten')" required class="sm:col-span-2" />
        <WinDatePicker v-model="form.tuNgay" :label="ten('tuNgay')" :error="loi('tuNgay')" required />
        <WinDatePicker v-model="form.denNgay" :label="ten('denNgay')" :error="loi('denNgay')" required />
        <WinCheckbox v-model="form.lapHangNam" :label="ten('lapHangNam')" class="sm:col-span-2" />
      </div>
      <fieldset class="flex flex-col gap-2">
        <legend class="mb-1 text-sm font-semibold text-fg">{{ ten('mau') }}</legend>
        <div class="flex flex-wrap gap-2">
          <button
            v-for="m in BANG_MAU_MUA" :key="m" type="button"
            class="size-7 rounded-md ring-offset-2 ring-offset-card focus-visible:outline-2 focus-visible:outline-accent"
            :class="form.mauHienThi === m ? 'ring-2 ring-fg' : ''" :style="{ backgroundColor: m }"
            :aria-label="m" :aria-pressed="form.mauHienThi === m" @click="form.mauHienThi = m"
          />
        </div>
      </fieldset>
    </form>
    <template #footer>
      <WinButton :disabled="ghi.dangLuu.value" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :loading="ghi.dangLuu.value" @click="luu">{{ t('chung.luu') }}</WinButton>
    </template>
  </WinDrawer>
</template>
