<script setup lang="ts">
import { ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinDialog, WinFileUpload, WinInfoBar } from '@/components/ui'
import { useThaoTacDon, type DonTomTat, type XuLyLoi } from '@/composables/useDonNghi'
import { useThongBaoStore } from '@/stores/useThongBaoStore'

/** Bổ sung / thay giấy tờ cho đơn (người gửi, người lập hoặc người duyệt – N7019). */
const props = defineProps<{ don: DonTomTat; xuLyLoi: XuLyLoi }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ daXuLy: [] }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const thaoTac = useThaoTacDon()
const tep = ref<File[]>([])
const loi = ref('')

async function xacNhan(): Promise<void> {
  loi.value = ''
  const f = tep.value[0]
  if (!f) {
    loi.value = t('thongBao.E0010', { truong: t('donTu.truong.taiLieu') })
    return
  }
  try {
    await thaoTac.boSungAsync(props.don.id, props.don.rowVersion, f)
    thongBao.thanhCong(t('thongBao.N7019'))
    open.value = false
    emit('daXuLy')
  } catch (e) {
    props.xuLyLoi(e, (m) => (loi.value = m))
  }
}
</script>

<template>
  <WinDialog
    v-model:open="open" :title="t('donTu.thaoTac.tieuDeBoSung')" :confirm-text="t('donTu.thaoTac.boSung')"
    :cancel-text="t('chung.dong')" :loading="thaoTac.dangLuu.value" @confirm="xacNhan"
  >
    <div class="flex flex-col gap-3">
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <WinFileUpload
        v-model="tep" :label="t('donTu.truong.taiLieu')" :duoi-cho-phep="['pdf', 'jpg', 'jpeg', 'png']" :dungLuongToiDaMB="10"
      />
    </div>
  </WinDialog>
</template>
