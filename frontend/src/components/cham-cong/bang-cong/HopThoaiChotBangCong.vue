<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { TriangleAlert } from 'lucide-vue-next'
import { WinButton, WinInfoBar, WinModal, WinTextArea } from '@/components/ui'
import { useThaoTacBangCong } from '@/composables/useBangCong'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { type DieuKien, khoaMa } from '@/utils/bangCong'
import type { Ky } from '@/utils/kyDonTu'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Hộp thoại chốt bảng công (module-5/05 §3.10, 04 §6): liệt kê cảnh báo (Q8002); quá hạn mà còn bộ phận chưa xác nhận ⇒
 * bắt buộc lý do (E7026). Backend phát hiện cảnh báo mới (`BANG_CONG_CON_CANH_BAO`) ⇒ hiện mã W rồi chờ xác nhận lại.
 */
const props = defineProps<{ ky: Ky; canhBao: readonly DieuKien[]; canLyDo: boolean }>()
const mo = defineModel<boolean>('open', { required: true })
const { t, te } = useI18n()
const thongBao = useThongBaoStore()
const thaoTac = useThaoTacBangCong()

const lyDo = ref('')
const loiLyDo = ref('')
const loi = ref('')
/** Mã W backend trả kèm Q8002 – ưu tiên hơn danh sách tính sẵn ở trang. */
const canhBaoMay = ref<string[]>([])
const batLyDo = ref(false)

watch(mo, (v) => {
  if (!v) return
  lyDo.value = ''
  loiLyDo.value = ''
  loi.value = ''
  canhBaoMay.value = []
  batLyDo.value = props.canLyDo
})

const dongCanhBao = computed(() => canhBaoMay.value.length
  ? canhBaoMay.value.map((ma) => ({ ma, nhan: t(`thongBao.${ma}`), soLuong: null as number | null }))
  : props.canhBao.map((d) => ({ ma: d.ma, nhan: nhan(d.ma), soLuong: d.soLuong as number | null })))
const coCanhBao = computed(() => dongCanhBao.value.length > 0)

function nhan(ma: string): string {
  const khoa = ma.startsWith('DS-') ? `bangCong.doiSoat.ma.${khoaMa(ma)}` : `bangCong.dieuKien.${ma}`
  return te(khoa) ? t(khoa) : ma
}

async function chot(): Promise<void> {
  if (batLyDo.value && !lyDo.value.trim()) {
    loiLyDo.value = t('thongBao.E7026')
    return
  }
  loi.value = ''
  try {
    await thaoTac.chotAsync(props.ky, lyDo.value, coCanhBao.value)
    mo.value = false
    thongBao.thanhCong(t('thongBao.N8050', props.ky))
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.ma === 'BANG_CONG_CON_CANH_BAO') canhBaoMay.value = [...l.chiTiet]
    else if (l.ma === 'LY_DO_BAT_BUOC') {
      batLyDo.value = true
      loiLyDo.value = l.message
    } else loi.value = l.message
  }
}
</script>

<template>
  <WinModal v-model:open="mo" :title="t('bangCong.chot.tieuDe', props.ky)" size="md" :persistent="thaoTac.dangLuu.value">
    <div class="flex flex-col gap-4">
      <p class="text-sm text-fg-muted">{{ t('bangCong.chot.moTa') }}</p>
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <div v-if="coCanhBao" class="flex flex-col gap-2">
        <p class="text-sm font-semibold text-fg">{{ t('thongBao.Q8002') }}</p>
        <p class="text-sm text-fg-muted">{{ t('bangCong.chot.canhBao') }}</p>
        <ul class="flex flex-col gap-1 rounded-md border border-stroke p-2">
          <li v-for="d in dongCanhBao" :key="d.ma" class="flex items-start gap-2 text-sm">
            <TriangleAlert class="mt-0.5 size-4 shrink-0 text-warning-fg" :stroke-width="1.75" aria-hidden="true" />
            <span class="flex-1 text-fg">{{ d.nhan }}</span>
            <span v-if="d.soLuong !== null" class="font-semibold tabular-nums text-warning-fg">{{ d.soLuong }}</span>
          </li>
        </ul>
      </div>
      <template v-if="batLyDo">
        <WinInfoBar severity="warning" :message="t('bangCong.chot.lyDoGoiY')" />
        <WinTextArea v-model="lyDo" :label="t('bangCong.chot.lyDo')" required :maxlength="500" :rows="3" :error="loiLyDo" />
      </template>
    </div>
    <template #footer>
      <WinButton :disabled="thaoTac.dangLuu.value" @click="mo = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :loading="thaoTac.dangLuu.value" @click="chot">{{ t('bangCong.nut.chot') }}</WinButton>
    </template>
  </WinModal>
</template>
