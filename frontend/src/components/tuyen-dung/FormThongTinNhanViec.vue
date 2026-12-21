<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinComboBox, WinDatePicker, WinDrawer, WinInfoBar, WinTextBox } from '@/components/ui'
import { useLuaChonDanhMuc } from '@/composables/useDanhMuc'
import { useGhiHoSo } from '@/composables/useHoSoTuyenDung'
import type { ChiTietHoSoQuery, TinhTrangHonNhan } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { sangLocalDate } from '@/utils/dinhDang'
import { kiemTraNhanViec, sangInputNhanViec, type FormNhanViec, type TruongNhanViec } from '@/utils/formHoSoTuyenDung'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'
import { chuanHoaLoi } from '@/utils/loi'

type HoSo = NonNullable<ChiTietHoSoQuery['chiTietHoSoTuyenDung']>

/** Thông tin nhận việc (F2E.4 – 01 §5.3 nhóm "Nhận việc") – HR bổ sung trước khi tiếp nhận; chép sang hồ sơ NV. */
const props = defineProps<{ hoSo: HoSo }>()
const open = defineModel<boolean>('open', { required: true })
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { dangLuu, nhanViecAsync } = useGhiHoSo()
const homNay = sangLocalDate(new Date())

const { luaChon: luaChonDanToc } = useLuaChonDanhMuc('DAN_TOC')
const { luaChon: luaChonTonGiao } = useLuaChonDanhMuc('TON_GIAO')
const { luaChon: luaChonNganHang } = useLuaChonDanhMuc('NGAN_HANG')
const luaChonHonNhan = computed<LuaChon<TinhTrangHonNhan>[]>(() =>
  (['DOC_THAN', 'DA_KET_HON', 'LY_HON'] as const).map((h) => ({ value: h, label: t(`tuyenDung.enum.honNhan.${h}`) })))

const form = ref<FormNhanViec>({} as FormNhanViec)
const loiTruong = ref<LoiTruong<TruongNhanViec>>({})
const loiChung = ref('')
const loi = computed(() => {
  const kq: Partial<Record<TruongNhanViec, string>> = {}
  for (const [k, v] of Object.entries(loiTruong.value)) if (v) kq[k as TruongNhanViec] = t(`thongBao.${v.ma}` as never, v.thamSo ?? {})
  return kq
})

watch(open, (mo) => {
  if (!mo) return
  const n = props.hoSo.thongTinNhanViec
  const s = (v: string | null | undefined) => v ?? ''
  form.value = {
    soCCCD: s(n?.soCCCD), ngayCapCCCD: s(n?.ngayCapCCCD), noiCapCCCD: s(n?.noiCapCCCD), danTocId: n?.danTocId ?? null,
    tonGiaoId: n?.tonGiaoId ?? null, tinhTrangHonNhan: n?.tinhTrangHonNhan ?? null, diaChiThuongTru: s(n?.diaChiThuongTru),
    diaChiTamTru: s(n?.diaChiTamTru), maSoThue: s(n?.maSoThue), maSoBHXH: s(n?.maSoBHXH), nganHangId: n?.nganHangId ?? null,
    chiNhanhNganHang: s(n?.chiNhanhNganHang), soTaiKhoan: s(n?.soTaiKhoan), chuTaiKhoan: s(n?.chuTaiKhoan),
    lienHeKhanCapTen: s(n?.lienHeKhanCapTen), lienHeKhanCapSdt: s(n?.lienHeKhanCapSdt),
  }
  loiTruong.value = {}
  loiChung.value = ''
})

async function luu(): Promise<void> {
  loiChung.value = ''
  loiTruong.value = kiemTraNhanViec(form.value, homNay)
  if (Object.keys(loiTruong.value).length > 0) return
  try {
    await nhanViecAsync({ ...sangInputNhanViec(form.value), id: props.hoSo.id, rowVersion: props.hoSo.rowVersion })
    thongBao.thanhCong(t('thongBao.N5017'))
    open.value = false
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
const tr = (k: string) => t(`tuyenDung.nhanViec.truong.${k}`)
</script>

<template>
  <WinDrawer v-model:open="open" width="720px" :persistent="dangLuu" :title="t('tuyenDung.nhanViec.tieuDe')" :subtitle="`${props.hoSo.maHoSo} ${props.hoSo.hoTen}`">
    <form id="form-nhan-viec" class="flex flex-col gap-6" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <fieldset class="grid gap-4 sm:grid-cols-3">
        <legend class="mb-3 text-base font-semibold text-fg">{{ t('tuyenDung.nhanViec.nhom.giayTo') }}</legend>
        <WinTextBox v-model="form.soCCCD" inputmode="numeric" :maxlength="12" :label="tr('soCCCD')" :error="loi.soCCCD" />
        <WinDatePicker v-model="form.ngayCapCCCD" :label="tr('ngayCapCCCD')" :max="homNay" clearable :error="loi.ngayCapCCCD" />
        <WinTextBox v-model="form.noiCapCCCD" :label="tr('noiCapCCCD')" :maxlength="200" />
      </fieldset>
      <fieldset class="grid gap-4 sm:grid-cols-3">
        <legend class="mb-3 text-base font-semibold text-fg">{{ t('tuyenDung.nhanViec.nhom.caNhan') }}</legend>
        <WinComboBox v-model="form.danTocId" :options="luaChonDanToc" :label="tr('danTocId')" clearable />
        <WinComboBox v-model="form.tonGiaoId" :options="luaChonTonGiao" :label="tr('tonGiaoId')" clearable />
        <WinComboBox v-model="form.tinhTrangHonNhan" :options="luaChonHonNhan" :label="tr('tinhTrangHonNhan')" clearable />
        <WinTextBox v-model="form.diaChiThuongTru" :label="tr('diaChiThuongTru')" :maxlength="500" class="sm:col-span-3" />
        <WinTextBox v-model="form.diaChiTamTru" :label="tr('diaChiTamTru')" :maxlength="500" class="sm:col-span-3" />
      </fieldset>
      <fieldset class="grid gap-4 sm:grid-cols-2">
        <legend class="mb-3 text-base font-semibold text-fg">{{ t('tuyenDung.nhanViec.nhom.thue') }}</legend>
        <WinTextBox v-model="form.maSoThue" inputmode="numeric" :maxlength="12" :label="tr('maSoThue')" :error="loi.maSoThue" />
        <WinTextBox v-model="form.maSoBHXH" inputmode="numeric" :maxlength="10" :label="tr('maSoBHXH')" :error="loi.maSoBHXH" />
      </fieldset>
      <fieldset class="grid gap-4 sm:grid-cols-2">
        <legend class="mb-3 text-base font-semibold text-fg">{{ t('tuyenDung.nhanViec.nhom.nganHang') }}</legend>
        <WinComboBox v-model="form.nganHangId" :options="luaChonNganHang" :label="tr('nganHangId')" clearable :error="loi.nganHangId" />
        <WinTextBox v-model="form.chiNhanhNganHang" :label="tr('chiNhanhNganHang')" :maxlength="200" />
        <WinTextBox v-model="form.soTaiKhoan" inputmode="numeric" :label="tr('soTaiKhoan')" :maxlength="30" />
        <WinTextBox v-model="form.chuTaiKhoan" :label="tr('chuTaiKhoan')" :maxlength="200" :hint="t('tuyenDung.nhanViec.goiY.chuTaiKhoan')" />
      </fieldset>
      <fieldset class="grid gap-4 sm:grid-cols-2">
        <legend class="mb-3 text-base font-semibold text-fg">{{ t('tuyenDung.nhanViec.nhom.khanCap') }}</legend>
        <WinTextBox v-model="form.lienHeKhanCapTen" :label="tr('lienHeKhanCapTen')" :maxlength="150" />
        <WinTextBox v-model="form.lienHeKhanCapSdt" type="tel" :label="tr('lienHeKhanCapSdt')" :error="loi.lienHeKhanCapSdt" />
      </fieldset>
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" type="submit" form="form-nhan-viec" :loading="dangLuu">{{ t('chung.luu') }}</WinButton>
    </template>
  </WinDrawer>
</template>
