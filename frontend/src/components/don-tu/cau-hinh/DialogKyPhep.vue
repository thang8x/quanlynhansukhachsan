<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinDatePicker, WinDialog, WinInfoBar, WinTextArea } from '@/components/ui'
import { useGhiKyPhep } from '@/composables/useKyPhepNam'
import type { KyPhepNamFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay } from '@/utils/dinhDang'
import { loiHanTon } from '@/utils/formSoDu'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Hộp thoại của tab Kỳ phép năm (module-4/05 §3.10): `mo-lai` – lý do bắt buộc (E7026), kỳ lương đã khóa ⇒ E7030
 * hiện trong InfoBar; `han-ton` – hạn mới phải sau 31/12/N (E7033), đã chốt tồn ⇒ E7029.
 */
const props = defineProps<{ cheDo: 'mo-lai' | 'han-ton'; ky: KyPhepNamFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const ghi = useGhiKyPhep()
const lyDo = ref('')
const hanTon = ref('')
const loiTruong = ref('')
const loiChung = ref('')

watch(open, (mo) => {
  if (!mo) return
  lyDo.value = ''
  hanTon.value = props.ky?.hanTon ?? ''
  loiTruong.value = ''
  loiChung.value = ''
})

const tieuDe = computed(() => {
  const nam = props.ky?.nam ?? 0
  return props.cheDo === 'mo-lai' ? t('soDu.kyPhep.moLaiTieuDe', { nam }) : t('soDu.kyPhep.hanTonTieuDe', { nam })
})

async function xacNhan(): Promise<void> {
  const ky = props.ky
  if (!ky) return
  loiTruong.value = ''
  loiChung.value = ''
  try {
    if (props.cheDo === 'mo-lai') {
      if (!lyDo.value.trim()) { loiTruong.value = t('thongBao.E7026'); return }
      await ghi.moLaiAsync(ky.nam, ky.rowVersion, lyDo.value.trim())
      thongBao.thanhCong(t('thongBao.N7023', { nam: ky.nam }))
    } else {
      const ma = loiHanTon(ky.nam, hanTon.value)
      if (ma) { loiTruong.value = t(`thongBao.${ma}`, { nam: ky.nam, truong: t('soDu.kyPhep.hanTonMoi') }); return }
      await ghi.capNhatHanTonAsync(ky.nam, ky.rowVersion, hanTon.value)
      thongBao.thanhCong(t('thongBao.N7024', { nam: ky.nam, ngay: dinhDangNgay(hanTon.value) }))
    }
    open.value = false
  } catch (e) {
    const l = chuanHoaLoi(e)
    if (l.ma === 'LY_DO_BAT_BUOC') loiTruong.value = l.message
    else loiChung.value = l.message
  }
}
</script>

<template>
  <WinDialog
    v-model:open="open" :title="tieuDe" :confirm-text="props.cheDo === 'mo-lai' ? t('soDu.kyPhep.moLai') : t('soDu.kyPhep.luu')"
    :tone="props.cheDo === 'mo-lai' ? 'danger' : 'default'" :loading="ghi.dangLuu.value" @confirm="xacNhan"
  >
    <div class="flex flex-col gap-3">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <template v-if="props.cheDo === 'mo-lai'">
        <p class="text-fg-muted">{{ t('soDu.kyPhep.moLaiMoTa') }}</p>
        <WinTextArea v-model="lyDo" :label="t('soDu.kyPhep.lyDo')" :error="loiTruong" :maxlength="500" required />
      </template>
      <WinDatePicker
        v-else v-model="hanTon" :label="t('soDu.kyPhep.hanTonMoi')" :error="loiTruong" required
        :hint="t('soDu.kyPhep.hanTonGoiY', { nam: props.ky?.nam ?? 0 })"
      />
    </div>
  </WinDialog>
</template>
