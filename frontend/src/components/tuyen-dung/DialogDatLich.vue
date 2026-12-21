<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinComboBox, WinDatePicker, WinInfoBar, WinModal, WinTextBox } from '@/components/ui'
import { useQuyTrinhTuyenDung } from '@/composables/useQuyTrinhTuyenDung'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import type { HinhThucPhongVan } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { sangLocalDate } from '@/utils/dinhDang'
import { chuanHoaLoi } from '@/utils/loi'

/** Đặt lịch phỏng vấn (FR-TD-07). Hồ sơ mới / sàng lọc tự chuyển sang "Phỏng vấn". Giờ nhập theo giờ máy, gửi UTC. */
const props = defineProps<{ hoSoId: number; vongKe: number }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { dangLuu, datLichAsync } = useQuyTrinhTuyenDung()
const { tuKhoa, luaChon: luaChonNv } = useChonNhanVienLienKet()

const vong = ref('1')
const ngay = ref('')
const gio = ref('09:00')
const hinhThuc = ref<HinhThucPhongVan>('TRUC_TIEP')
const diaDiem = ref('')
const nguoi = ref<number | null>(null)
const loi = ref('')
const luaChonHinhThuc = computed<LuaChon<HinhThucPhongVan>[]>(() =>
  (['TRUC_TIEP', 'TRUC_TUYEN', 'THUC_HANH'] as const).map((h) => ({ value: h, label: t(`tuyenDung.enum.hinhThuc.${h}`) })))

watch(open, (mo) => {
  if (!mo) return
  vong.value = String(props.vongKe)
  ngay.value = sangLocalDate(new Date())
  gio.value = '09:00'
  diaDiem.value = ''
  nguoi.value = null
  loi.value = ''
})

async function luu(): Promise<void> {
  if (!ngay.value || !gio.value || nguoi.value === null || !/^\d+$/.test(vong.value) || Number(vong.value) < 1) {
    loi.value = t('thongBao.E0010', { truong: [t('tuyenDung.phongVan.truong.ngay'), t('tuyenDung.phongVan.truong.nguoiPhongVan')].join(', ') })
    return
  }
  try {
    await datLichAsync({
      hoSoTuyenDungId: props.hoSoId, vong: Number(vong.value), thoiGian: new Date(`${ngay.value}T${gio.value}`).toISOString(),
      hinhThuc: hinhThuc.value, diaDiem: diaDiem.value.trim() || null, nguoiPhongVanId: nguoi.value,
    })
    thongBao.thanhCong(t('thongBao.N5011'))
    open.value = false
  } catch (e) {
    loi.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinModal v-model:open="open" size="md" :title="t('tuyenDung.hoSo.hanhDong.datLich')" :persistent="dangLuu">
    <form id="form-dat-lich" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <div class="grid gap-4 sm:grid-cols-[6rem_1fr_7rem]">
        <WinTextBox v-model="vong" type="number" inputmode="numeric" :label="t('tuyenDung.phongVan.truong.vong')" required />
        <WinDatePicker v-model="ngay" :label="t('tuyenDung.phongVan.truong.ngay')" required />
        <WinTextBox v-model="gio" type="time" :label="t('tuyenDung.phongVan.truong.gio')" required />
      </div>
      <WinComboBox v-model="nguoi" :options="luaChonNv" :label="t('tuyenDung.phongVan.truong.nguoiPhongVan')" required @tim-kiem="tuKhoa = $event" />
      <div class="grid gap-4 sm:grid-cols-2">
        <WinComboBox v-model="hinhThuc" :options="luaChonHinhThuc" :label="t('tuyenDung.phongVan.truong.hinhThuc')" required />
        <WinTextBox v-model="diaDiem" :label="t('tuyenDung.phongVan.truong.diaDiem')" :maxlength="300" />
      </div>
    </form>
    <template #footer>
      <WinButton variant="accent" type="submit" form="form-dat-lich" :loading="dangLuu">{{ t('tuyenDung.phongVan.datLich') }}</WinButton>
      <WinButton :disabled="dangLuu" @click="open = false">{{ t('chung.huy') }}</WinButton>
    </template>
  </WinModal>
</template>
