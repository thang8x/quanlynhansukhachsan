<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinComboBox, WinDatePicker, WinDialog, WinInfoBar, WinNumberBox } from '@/components/ui'
import XemTruocDonNghi from './XemTruocDonNghi.vue'
import { useThaoTacDon, useXemTruocDonNghi, type DonDoiThoiGian, type XuLyLoi } from '@/composables/useDonNghi'
import { useMoTaDon } from '@/composables/useMoTaDon'
import type { BuoiNghi } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import { buoiChoPhep, chuanHoaBuoi, docSoGio, duDeXemTruoc, sangInputXemTruoc, type FormDonNghi } from '@/utils/formDonNghi'
import type { KhoangDon } from '@/utils/keoThaDon'

/**
 * Đổi thời gian đơn chưa duyệt (module-4/05 §3.11 – BR-DN-14): dùng chung cho nút "Đổi thời gian" và kết thúc kéo thả
 * trên Gantt (`khoangDeXuat`). Xem trước gọi `tinhSoNgayNghi(donTuId)`; Q7009 → `doiThoiGianDonNghi` → N7020.
 * Đơn chờ GM duyệt hiện W7009 (sẽ quay về chờ duyệt cấp 1).
 */
const props = defineProps<{ don: DonDoiThoiGian; xuLyLoi: XuLyLoi; khoangDeXuat?: KhoangDon | null; nhanVienId?: number }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ daXuLy: []; boQua: [] }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const thaoTac = useThaoTacDon()
const { khoang } = useMoTaDon()
const donVi = props.don.loaiNghiPhep.donViToiThieu

const goc = props.khoangDeXuat ?? props.don
const form = ref<FormDonNghi>({
  nhanVienId: props.nhanVienId ?? props.don.nhanVien?.id ?? null, loaiNghiPhepId: props.don.loaiNghiPhep.id,
  tuNgay: goc.tuNgay, denNgay: goc.denNgay, buoiBatDau: goc.buoiBatDau, buoiKetThuc: goc.buoiKetThuc,
  soGio: props.don.soGio != null ? String(props.don.soGio) : '', lyDo: '',
})
const loi = ref('')
const motNgay = computed(() => form.value.tuNgay === form.value.denNgay)
const luaChon = (dau: boolean) => computed<LuaChon<BuoiNghi>[]>(() =>
  buoiChoPhep(donVi, motNgay.value, dau).map((b) => ({ value: b, label: t(`donTu.buoi.${b}`) })))
const buoiDau = luaChon(true)
const buoiCuoi = luaChon(false)
watch(() => [form.value.tuNgay, form.value.denNgay, form.value.buoiBatDau] as const, () => {
  if (form.value.tuNgay && form.value.denNgay < form.value.tuNgay) form.value.denNgay = form.value.tuNgay
  Object.assign(form.value, chuanHoaBuoi(form.value, donVi))
})

const duDuLieu = computed(() => duDeXemTruoc(form.value, donVi))
const { xemTruoc, dangTinh } = useXemTruocDonNghi(() => (duDuLieu.value ? sangInputXemTruoc(form.value, donVi, props.don.id) : null))
const khoa = computed(() => !duDuLieu.value || dangTinh.value || (xemTruoc.value?.loi.length ?? 0) > 0)
const soLuongMoi = computed(() => {
  const x = xemTruoc.value
  if (!x) return ''
  return x.tongGio != null ? t('donTu.donViSo.gio', { n: dinhDangSo(x.tongGio) }) : t('donTu.donViSo.ngay', { n: dinhDangSo(x.tongNgay) })
})
const cauHoi = computed(() => t('thongBao.Q7009', {
  loai: props.don.loaiNghiPhep.ten, tuCu: dinhDangNgay(props.don.tuNgay), denCu: dinhDangNgay(props.don.denNgay),
  tuMoi: dinhDangNgay(form.value.tuNgay), denMoi: dinhDangNgay(form.value.denNgay), soNgay: soLuongMoi.value,
}))

async function xacNhan(): Promise<void> {
  if (khoa.value) return
  loi.value = ''
  const f = form.value
  try {
    const kq = await thaoTac.doiThoiGianAsync({
      id: props.don.id, rowVersion: props.don.rowVersion, tuNgay: f.tuNgay, denNgay: f.denNgay,
      buoiBatDau: f.buoiBatDau, buoiKetThuc: f.buoiKetThuc, soGio: donVi === 'GIO' ? docSoGio(f.soGio) : null,
    })
    thongBao.thanhCong(t('thongBao.N7020', { tu: dinhDangNgay(kq.don.tuNgay), den: dinhDangNgay(kq.don.denNgay) }))
    open.value = false
    emit('daXuLy')
  } catch (e) {
    props.xuLyLoi(e, (m) => (loi.value = m))
  }
}

watch(open, (v) => { if (!v) emit('boQua') })
</script>

<template>
  <WinDialog
    v-model:open="open" :title="t('donTu.thaoTac.tieuDeDoiThoiGian')" :confirm-text="t('donTu.thaoTac.doiThoiGian')"
    :cancel-text="t('chung.dong')" :loading="thaoTac.dangLuu.value" @confirm="xacNhan"
  >
    <div class="flex flex-col gap-3">
      <p class="text-sm text-fg-muted">{{ t('donTu.thaoTac.thoiGianCu', { khoang: khoang(props.don) }) }}</p>
      <WinInfoBar v-if="props.don.trangThai === 'CHO_GM_DUYET'" severity="warning" :message="t('thongBao.W7009')" />
      <WinInfoBar v-if="loi" severity="error" :message="loi" />
      <div class="grid gap-3 sm:grid-cols-2">
        <div class="flex gap-2">
          <WinDatePicker v-model="form.tuNgay" :label="t('donTu.truong.tuNgay')" required class="min-w-0 flex-1" />
          <WinComboBox v-if="donVi === 'NUA_NGAY'" v-model="form.buoiBatDau" :options="buoiDau" :aria-label="t('donTu.truong.buoiBatDau')" class="mt-6 w-28" />
        </div>
        <div class="flex gap-2">
          <WinDatePicker v-model="form.denNgay" :label="t('donTu.truong.denNgay')" :min="form.tuNgay" required class="min-w-0 flex-1" />
          <WinComboBox
            v-if="donVi === 'NUA_NGAY'" v-model="form.buoiKetThuc" :options="buoiCuoi" :aria-label="t('donTu.truong.buoiKetThuc')"
            :disabled="motNgay" class="mt-6 w-28"
          />
        </div>
        <WinNumberBox
          v-if="donVi === 'GIO'" v-model="form.soGio" :decimals="1" :min="0.5" :step="0.5" :label="t('donTu.truong.soGio')"
          :suffix="t('chung.donVi.gio')" required
        />
      </div>
      <XemTruocDonNghi :xem-truoc="xemTruoc" :dang-tinh="dangTinh" :du-du-lieu="duDuLieu" />
      <p v-if="!khoa" class="text-sm text-fg">{{ cauHoi }}</p>
    </div>
  </WinDialog>
</template>
