<script setup lang="ts">
import { ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinComboBox, WinDialog, WinInfoBar, WinTextArea } from '@/components/ui'
import { useLuaChonDanhMuc } from '@/composables/useDanhMuc'
import { useGhiHoSo } from '@/composables/useHoSoTuyenDung'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { chuanHoaLoi } from '@/utils/loi'

/** Loại hồ sơ (→ KHONG_TUYEN) – bắt buộc lý do danh mục LY_DO_KHONG_TUYEN (FR-TD-06). Emit `huy` khi đóng không lưu (kanban hoàn tác kéo). */
const props = defineProps<{ hoSo: { id: number; maHoSo: string; rowVersion: string } | null }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ daLuu: []; huy: [] }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { dangLuu, chuyenAsync } = useGhiHoSo()
const { luaChon } = useLuaChonDanhMuc('LY_DO_KHONG_TUYEN')

const lyDo = ref<number | null>(null)
const ghiChu = ref('')
const loi = ref('')
const loiChung = ref('')
let daLuu = false
watch(open, (mo) => {
  if (mo) {
    lyDo.value = null
    ghiChu.value = ''
    loi.value = ''
    loiChung.value = ''
    daLuu = false
  } else if (!daLuu) emit('huy')
})

async function xacNhan(): Promise<void> {
  if (!props.hoSo) return
  loi.value = lyDo.value === null ? t('thongBao.E0010', { truong: t('tuyenDung.hoSo.truong.lyDoKhongTuyenId') }) : ''
  if (loi.value) return
  try {
    await chuyenAsync(props.hoSo.id, props.hoSo.rowVersion, 'KHONG_TUYEN', lyDo.value, ghiChu.value.trim() || null)
    thongBao.thanhCong(t('thongBao.N5007', { ma: props.hoSo.maHoSo, trangThai: t('tuyenDung.enum.trangThaiHoSo.KHONG_TUYEN') }))
    daLuu = true
    open.value = false
    emit('daLuu')
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDialog
    v-model:open="open" :title="t('tuyenDung.hoSo.dialog.loai')" :confirm-text="t('tuyenDung.hoSo.hanhDong.loai')"
    :cancel-text="t('chung.dong')" tone="danger" :loading="dangLuu" @confirm="xacNhan"
  >
    <div class="flex flex-col gap-3">
      <p class="text-fg-muted">{{ t('tuyenDung.hoSo.dialog.moTaLoai') }}</p>
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinComboBox v-model="lyDo" :options="luaChon" :label="t('tuyenDung.hoSo.truong.lyDoKhongTuyenId')" required :error="loi" />
      <WinTextArea v-model="ghiChu" :label="t('tuyenDung.hoSo.truong.ghiChu')" :rows="2" :maxlength="1000" />
    </div>
  </WinDialog>
</template>
