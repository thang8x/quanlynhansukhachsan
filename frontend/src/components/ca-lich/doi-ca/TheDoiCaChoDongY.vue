<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinCard, WinDialog } from '@/components/ui'
import CapCaDoi from './CapCaDoi.vue'
import { useDoiCaChoToiDongY, useThaoTacDoiCa } from '@/composables/useLichLamViec'
import type { DonDoiCaFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/** "Đổi ca chờ bạn đồng ý" (module-5/05 §3.6): người nhận đồng ý (kiểm lại ràng buộc) hoặc từ chối. Ẩn khi rỗng. */
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { danhSach } = useDoiCaChoToiDongY()
const thaoTac = useThaoTacDoiCa()
const canTuChoi = ref<DonDoiCaFieldsFragment | null>(null)
const moTuChoi = computed({ get: () => canTuChoi.value !== null, set: (v: boolean) => { if (!v) canTuChoi.value = null } })

async function dongY(d: DonDoiCaFieldsFragment): Promise<void> {
  try {
    await thaoTac.dongYAsync(d.id, d.rowVersion)
    thongBao.thanhCong(t('thongBao.N8011'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  }
}

async function tuChoi(): Promise<void> {
  const d = canTuChoi.value
  if (!d) return
  try {
    await thaoTac.tuChoiNhanAsync(d.id, d.rowVersion, null)
    thongBao.thanhCong(t('thongBao.N8017'))
  } catch (e) {
    thongBao.loi(chuanHoaLoi(e).message)
  } finally {
    canTuChoi.value = null
  }
}
</script>

<template>
  <WinCard v-if="danhSach.length" :title="t('lich.cuaToi.choDongY')">
    <ul class="flex flex-col divide-y divide-stroke">
      <li v-for="d in danhSach" :key="d.id" class="flex flex-wrap items-center gap-3 py-2">
        <CapCaDoi :don="d" />
        <span v-if="d.lyDo" class="text-xs text-fg-muted">“{{ d.lyDo }}”</span>
        <span class="ml-auto flex gap-2">
          <WinButton size="sm" :disabled="thaoTac.dangLuu.value" @click="canTuChoi = d">{{ t('lich.doiCa.tuChoi') }}</WinButton>
          <WinButton size="sm" variant="accent" :loading="thaoTac.dangLuu.value" @click="dongY(d)">{{ t('lich.doiCa.dongY') }}</WinButton>
        </span>
      </li>
    </ul>
  </WinCard>
  <WinDialog
    v-model:open="moTuChoi" :title="t('lich.doiCa.tieuDeTuChoi')" :message="t('lich.doiCa.tuChoi') + '?'" tone="danger"
    :confirm-text="t('lich.doiCa.tuChoi')" :cancel-text="t('chung.huy')" :loading="thaoTac.dangLuu.value" @confirm="tuChoi"
  />
</template>
