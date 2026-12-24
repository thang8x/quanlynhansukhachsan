<script setup lang="ts">
import { reactive, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinDrawer, WinInfoBar, WinNumberBox, WinTextBox } from '@/components/ui'
import { useLuuToChuc } from '@/composables/useToChuc'
import type { CapBacFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { docSoThapPhan, loiBatBuoc, loiSoNguyen, xoaLoi } from '@/utils/kiemTraForm'
import { chuanHoaLoi } from '@/utils/loi'

/** Thêm / sửa cấp bậc + khung lương (chỉ người có `TO_CHUC.QUAN_LY` mở được – họ thấy lương thật). */
const props = defineProps<{ capBac: CapBacFieldsFragment | null }>()
const open = defineModel<boolean>('open', { required: true })

const DO_DAI = { ma: 20, ten: 100 } as const
type Truong = 'ma' | 'ten' | 'bac' | 'luongToiThieu' | 'luongToiDa' | 'heSoDiemSVC'

const form = reactive<Record<Truong, string>>({ ma: '', ten: '', bac: '', luongToiThieu: '', luongToiDa: '', heSoDiemSVC: '' })
const loiTruong = reactive<Partial<Record<Truong, string>>>({})
const loiChung = ref('')
const { dangLuu, taoCapBacAsync, capNhatCapBacAsync } = useLuuToChuc()
const thongBao = useThongBaoStore()
const { t } = useI18n()

watch(open, (mo) => {
  if (!mo) return
  const c = props.capBac
  Object.assign(form, {
    ma: c?.ma ?? '',
    ten: c?.ten ?? '',
    bac: c ? String(c.bac) : '',
    luongToiThieu: c ? String(c.luongToiThieu) : '0',
    luongToiDa: c ? String(c.luongToiDa) : '0',
    heSoDiemSVC: c ? String(c.heSoDiemSVC) : '1',
  })
  xoaLoi(loiTruong)
  loiChung.value = ''
})

const MA_LOI_THEO_TRUONG: Readonly<Record<string, Truong>> = {
  MA_CAP_BAC_DA_TON_TAI: 'ma',
  BAC_DA_TON_TAI: 'bac',
  KHUNG_LUONG_KHONG_HOP_LE: 'luongToiDa',
}

function docSo(truong: Truong): number | null {
  const so = docSoThapPhan(form[truong])
  if (so == null) loiTruong[truong] = 'Phải là số không âm.'
  return so
}

async function luu(): Promise<void> {
  xoaLoi(loiTruong)
  loiChung.value = ''
  loiTruong.ma = loiBatBuoc(form.ma, DO_DAI.ma, 'mã cấp bậc')
  loiTruong.ten = loiBatBuoc(form.ten, DO_DAI.ten, 'tên cấp bậc')
  loiTruong.bac = loiSoNguyen(form.bac) ?? (Number(form.bac) < 1 ? 'Bậc phải từ 1 trở lên.' : undefined)
  const luongToiThieu = docSo('luongToiThieu')
  const luongToiDa = docSo('luongToiDa')
  const heSoDiemSVC = docSo('heSoDiemSVC')
  if (luongToiThieu != null && luongToiDa != null && luongToiDa < luongToiThieu) {
    loiTruong.luongToiDa = 'Lương tối đa phải ≥ lương tối thiểu.'
  }
  if (Object.values(loiTruong).some(Boolean) || luongToiThieu == null || luongToiDa == null || heSoDiemSVC == null) return

  const duLieu = { ma: form.ma.trim(), ten: form.ten.trim(), bac: Number(form.bac), luongToiThieu, luongToiDa, heSoDiemSVC }
  try {
    const kq = props.capBac
      ? await capNhatCapBacAsync({ ...duLieu, id: props.capBac.id, rowVersion: props.capBac.rowVersion })
      : await taoCapBacAsync(duLieu)
    thongBao.thanhCong(props.capBac ? 'Đã lưu cấp bậc' : 'Đã thêm cấp bậc', kq.ten)
    open.value = false
  } catch (e) {
    const loi = chuanHoaLoi(e)
    const truong = MA_LOI_THEO_TRUONG[loi.ma]
    if (truong) loiTruong[truong] = loi.message
    else loiChung.value = loi.message
  }
}
</script>

<template>
  <WinDrawer v-model:open="open" :title="props.capBac ? 'Sửa cấp bậc' : 'Thêm cấp bậc'" :subtitle="props.capBac?.ten" :persistent="dangLuu">
    <form id="form-cap-bac" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <div class="grid grid-cols-[1fr_128px] gap-3">
        <WinTextBox v-model="form.ma" label="Mã" required :error="loiTruong.ma" autocomplete="off" />
        <WinNumberBox v-model="form.bac" label="Bậc" required :min="1" spin :error="loiTruong.bac" />
      </div>
      <WinTextBox v-model="form.ten" label="Tên cấp bậc" required :error="loiTruong.ten" autocomplete="off" />
      <div class="grid grid-cols-2 gap-3">
        <WinNumberBox v-model="form.luongToiThieu" label="Lương tối thiểu" required :suffix="t('chung.donVi.tien')" :error="loiTruong.luongToiThieu" />
        <WinNumberBox v-model="form.luongToiDa" label="Lương tối đa" required :suffix="t('chung.donVi.tien')" :error="loiTruong.luongToiDa" />
      </div>
      <WinNumberBox
        v-model="form.heSoDiemSVC"
        label="Hệ số điểm service charge"
        required
        :decimals="2"
        :step="0.1"
        spin
        :error="loiTruong.heSoDiemSVC"
        hint="Dùng khi chia phí dịch vụ theo điểm (M5)."
      />
      <WinInfoBar
        severity="info"
        message="Khung lương 0 – 0 nghĩa là chưa cấu hình; hợp đồng (M3) sẽ cảnh báo khi lương nằm ngoài khung."
      />
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">Hủy</WinButton>
      <WinButton variant="accent" type="submit" form="form-cap-bac" :loading="dangLuu">Lưu</WinButton>
    </template>
  </WinDrawer>
</template>
