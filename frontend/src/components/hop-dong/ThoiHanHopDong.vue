<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { SO_NGAY_CANH_BAO_HET_HAN } from '@/composables/useHopDong'
import type { TrangThaiHopDong } from '@/graphql/generated/graphql'
import { dinhDangNgay, sangLocalDate } from '@/utils/dinhDang'
import { soNgayConLai } from '@/utils/hopDong'

/**
 * Thời hạn "01/01/2027 – 31/12/2027" + số ngày còn lại (chỉ với HĐ đang hiệu lực / đã ký, 05 §3.1).
 * Trong ngưỡng cảnh báo ⇒ chữ cảnh báo; quá hạn ⇒ chữ lỗi.
 */
const props = defineProps<{
  hopDong: { ngayHieuLuc: string; ngayHetHan?: string | null; trangThai: TrangThaiHopDong }
}>()
const { t } = useI18n()

const conLai = computed(() => {
  const hd = props.hopDong
  if (hd.trangThai !== 'HIEU_LUC' && hd.trangThai !== 'DA_KY') return null
  return soNgayConLai(hd.ngayHetHan, sangLocalDate(new Date()))
})
</script>

<template>
  <span class="flex flex-col">
    <span class="tabular-nums">
      {{ dinhDangNgay(props.hopDong.ngayHieuLuc) }} –
      <template v-if="props.hopDong.ngayHetHan">{{ dinhDangNgay(props.hopDong.ngayHetHan) }}</template>
      <template v-else>{{ t('hopDong.danhSach.khongThoiHan') }}</template>
    </span>
    <span
      v-if="conLai !== null && conLai <= SO_NGAY_CANH_BAO_HET_HAN" class="text-xs tabular-nums"
      :class="conLai < 0 ? 'text-danger-fg' : 'text-warning-fg'"
    >
      {{ conLai < 0 ? t('hopDong.danhSach.quaHan', { n: -conLai }) : t('hopDong.danhSach.conNgay', { n: conLai }) }}
    </span>
  </span>
</template>
