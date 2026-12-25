<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinComboBox, WinDatePicker, WinDialog, WinInfoBar, WinTextArea } from '@/components/ui'
import { useThaoTacDon, type DonTomTat, type XuLyLoi } from '@/composables/useDonNghi'
import { useMoTaDon } from '@/composables/useMoTaDon'
import type { BuoiNghi } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { congNgay } from '@/utils/donNghi'
import { buoiChoPhep } from '@/utils/formDonNghi'

/**
 * Rút ngắn đơn đã duyệt (người duyệt – module-4/02 §4.4): chọn ngày kết thúc mới trong khoảng cũ, lý do bắt buộc;
 * ngày bỏ đi được hoàn số dư (Q7008 → N7006).
 */
const props = defineProps<{ don: DonTomTat; xuLyLoi: XuLyLoi }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ daXuLy: [] }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const thaoTac = useThaoTacDon()
const { khoang } = useMoTaDon()

const motNgayTruoc = props.don.denNgay > props.don.tuNgay ? congNgay(props.don.denNgay, -1) : props.don.tuNgay
const denNgay = ref(motNgayTruoc)
const buoi = ref<BuoiNghi>('CA_NGAY')
const lyDo = ref('')
const loi = ref('')
const donVi = props.don.loaiNghiPhep.donViToiThieu
const motNgay = computed(() => denNgay.value === props.don.tuNgay)
const luaChonBuoi = computed<LuaChon<BuoiNghi>[]>(() =>
  buoiChoPhep(donVi, motNgay.value, false).map((b) => ({ value: b, label: t(`donTu.buoi.${b}`) })))
watch(luaChonBuoi, (ds) => { if (!ds.some((o) => o.value === buoi.value)) buoi.value = 'CA_NGAY' })

async function xacNhan(): Promise<void> {
  loi.value = ''
  if (!lyDo.value.trim()) {
    loi.value = t('thongBao.E7026')
    return
  }
  try {
    await thaoTac.rutNganAsync({
      id: props.don.id, rowVersion: props.don.rowVersion, denNgayMoi: denNgay.value, buoiKetThucMoi: buoi.value, lyDo: lyDo.value.trim(),
    })
    thongBao.thanhCong(t('thongBao.N7006', { ngay: dinhDangNgay(denNgay.value) }))
    open.value = false
    emit('daXuLy')
  } catch (e) {
    props.xuLyLoi(e, (m) => (loi.value = m))
  }
}
</script>

<template>
  <WinDialog
    v-model:open="open" :title="t('donTu.thaoTac.tieuDeRutNgan')" :confirm-text="t('donTu.thaoTac.rutNgan')"
    :cancel-text="t('chung.dong')" :loading="thaoTac.dangLuu.value" @confirm="xacNhan"
  >
    <div class="flex flex-col gap-3">
      <p class="text-sm text-fg-muted">{{ t('donTu.thaoTac.thoiGianCu', { khoang: khoang(props.don) }) }}</p>
      <p class="text-fg-muted">{{ t('thongBao.Q7008', { ngay: dinhDangNgay(denNgay) }) }}</p>
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <div class="flex gap-2">
        <WinDatePicker
          v-model="denNgay" :label="t('donTu.thaoTac.denNgayMoi')" :min="props.don.tuNgay" :max="props.don.denNgay" required
          class="min-w-0 flex-1"
        />
        <WinComboBox
          v-if="donVi === 'NUA_NGAY'" v-model="buoi" :options="luaChonBuoi" :label="t('donTu.thaoTac.buoiKetThucMoi')" class="w-32"
        />
      </div>
      <WinTextArea v-model="lyDo" :label="t('donTu.thaoTac.lyDo')" required :maxlength="500" :rows="3" />
    </div>
  </WinDialog>
</template>
