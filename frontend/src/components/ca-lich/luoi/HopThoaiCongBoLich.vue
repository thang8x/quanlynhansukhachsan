<script setup lang="ts">
import { ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinCheckbox, WinInfoBar, WinModal } from '@/components/ui'
import { useGhiLich } from '@/composables/useLichLamViec'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Công bố lịch (module-5/02 §3.6, 05 §3.5): lần đầu gửi không xác nhận; backend trả Q8001 kèm mã cảnh báo ⇒ hiện danh
 * sách, bắt tick "đã xem" rồi gửi lại với `xacNhanCanhBao`. Còn ô ⛔ ⇒ E8012 hiển thị trong hộp.
 */
const props = defineProps<{ boPhanId: number; tuNgay: string; denNgay: string }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiLich()

const canhBao = ref<string[] | null>(null)
const daXem = ref(false)
const loi = ref('')
watch(open, (v) => { if (v) { canhBao.value = null; daXem.value = false; loi.value = '' } })

async function congBo(): Promise<void> {
  loi.value = ''
  try {
    const kq = await ghi.congBoAsync(props.boPhanId, props.tuNgay, props.denNgay, canhBao.value !== null)
    thongBao.thanhCong(t('thongBao.N8001', { n: kq.soDong }))
    open.value = false
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.ma === 'LICH_CON_CANH_BAO') canhBao.value = [...l.chiTiet]
    else loi.value = l.message
  }
}
</script>

<template>
  <WinModal v-model:open="open" :title="t('lich.congBo.tieuDe')" size="sm" :persistent="ghi.dangLuu.value">
    <div class="flex flex-col gap-3">
      <p class="text-sm text-fg">{{ t('lich.congBo.moTa', { tu: dinhDangNgay(tuNgay), den: dinhDangNgay(denNgay) }) }}</p>
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <template v-if="canhBao">
        <WinInfoBar severity="warning" :message="t('thongBao.Q8001')" />
        <ul class="list-disc pl-5 text-sm text-fg-muted">
          <li v-for="m in canhBao" :key="m">{{ t(`thongBao.${m}` as never, { soNguoi: '…', toiThieu: '…' }) }}</li>
        </ul>
        <WinCheckbox v-model="daXem" :label="t('lich.congBo.daXem')" />
      </template>
    </div>
    <template #footer>
      <WinButton :disabled="ghi.dangLuu.value" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" :loading="ghi.dangLuu.value" :disabled="canhBao !== null && !daXem" @click="congBo">
        {{ t('lich.congBo.xacNhan') }}
      </WinButton>
    </template>
  </WinModal>
</template>
