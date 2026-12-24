<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinComboBox, WinDatePicker, WinDrawer, WinInfoBar, WinTextBox } from '@/components/ui'
import MucLuongQuyetDinh from './MucLuongQuyetDinh.vue'
import TruongTheoLoaiQuyetDinh from './TruongTheoLoaiQuyetDinh.vue'
import { useLoaiPhuCap } from '@/composables/useCauHinhHopDong'
import { useQuyen } from '@/composables/useQuyen'
import { DS_LOAI_QUYET_DINH, LOAI_CHUA_HO_TRO, useGhiQuyetDinh } from '@/composables/useQuyetDinh'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import type { LoaiQuyetDinh, QuyetDinhFieldsFragment } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import type { TraLoaiPhuCap } from '@/utils/formHopDong'
import {
  coLuong, DO_DAI_QD, formRong, formTuQuyetDinh, kiemTraForm, kiemTraLuong, nhomTruong, sangInputCapNhat, sangInputTao,
  type FormQuyetDinh, type GiaTriKhoiTaoQuyetDinh, type LoiFormQuyetDinh, type TruongLoi,
} from '@/utils/formQuyetDinh'
import { chuanHoaLoi } from '@/utils/loi'

/** Lập / sửa quyết định nháp (F2D.1 – 05 §3.6). `quyetDinh` ≠ null ⇒ sửa (loại & nhân viên cố định). */
const props = defineProps<{ quyetDinh: QuyetDinhFieldsFragment | null; khoiTao?: GiaTriKhoiTaoQuyetDinh | null }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ daLuu: [id: number] }>()
const { t } = useI18n()

const form = ref<FormQuyetDinh>(formRong())
const loiTruong = ref<LoiFormQuyetDinh>({})
const loiChung = ref('')
const laSua = computed(() => props.quyetDinh !== null)

const { tuKhoa: tuKhoaNv, luaChon: luaChonNv } = useChonNhanVienLienKet()
const { dangLuu, taoAsync, capNhatAsync } = useGhiQuyetDinh()
const thongBao = useThongBaoStore()
// Lương & phụ cấp mới (3D): chỉ người xem được lương mới thấy / gửi – thiếu quyền thì backend giữ nguyên mức đã có.
const { coQuyen } = useQuyen()
const xemLuong = computed(() => coQuyen('HOP_DONG.XEM_LUONG'))
const { danhSach: dsLoaiPhuCap } = useLoaiPhuCap(null)
const traLoai: TraLoaiPhuCap = (id) => dsLoaiPhuCap.value.find((l) => l.id === id)
const coKhoiLuong = computed(() => xemLuong.value && coLuong(form.value.loai))

const luaChonLoai = computed<LuaChon<LoaiQuyetDinh>[]>(() =>
  DS_LOAI_QUYET_DINH.filter((l) => !LOAI_CHUA_HO_TRO.includes(l)).map((l) => ({ value: l, label: t(`quyetDinh.loai.${l}`) })),
)
/** Giữ NV đã chọn sẵn (sửa / khởi tạo) trong danh sách để ô chọn hiện đúng nhãn. */
const luaChonNhanVien = computed<LuaChon<number>[]>(() => {
  const nv = props.quyetDinh?.nhanVien ?? props.khoiTao?.nhanVien
  const ds = luaChonNv.value
  if (!nv || ds.some((o) => o.value === nv.id)) return ds
  return [{ value: nv.id, label: `${nv.hoTen} (${nv.maNhanVien})`, moTa: nv.tenBoPhan }, ...ds]
})
const loi = computed(() => {
  const kq: Partial<Record<TruongLoi, string>> = {}
  for (const [k, v] of Object.entries(loiTruong.value)) if (v) kq[k as TruongLoi] = t(`thongBao.${v.ma}` as never, v.thamSo ?? {})
  return kq
})
const coNgayHet = computed(() => form.value.loai === 'BO_NHIEM' || nhomTruong(form.value.loai) === 'tien')
const laThoiViec = computed(() => form.value.loai === 'THOI_VIEC')

watch(open, (mo) => {
  if (!mo) return
  loiTruong.value = {}
  loiChung.value = ''
  if (props.quyetDinh) {
    form.value = formTuQuyetDinh(props.quyetDinh)
    return
  }
  const f = formRong()
  const kt = props.khoiTao
  if (kt) {
    f.loai = kt.loai
    f.nhanVienId = kt.nhanVienId
    if (nhomTruong(kt.loai) === 'chucVu') f.boPhanChucVuId = kt.boPhanId ?? null
    else if (nhomTruong(kt.loai) === 'congTac') f.boPhanMoiId = kt.boPhanId ?? null
  }
  form.value = f
})

/** Người dùng đổi nhân viên ⇒ nhiệm kỳ (miễn nhiệm) của NV cũ không còn đúng. */
function doiNhanVien(id: number | null): void {
  if (id === form.value.nhanVienId) return
  form.value.nhanVienId = id
  if (form.value.loai !== 'MIEN_NHIEM') return
  form.value.chucVuId = null
  form.value.boPhanChucVuId = null
}

async function luu(): Promise<void> {
  loiChung.value = ''
  loiTruong.value = {
    ...kiemTraForm(form.value, (truong) => t(`quyetDinh.truong.${truong}` as never)),
    ...(coKhoiLuong.value ? kiemTraLuong(form.value, traLoai) : {}),
  }
  if (Object.keys(loiTruong.value).length > 0) return
  try {
    const qd = props.quyetDinh
    const kq = qd
      ? await capNhatAsync(sangInputCapNhat(form.value, qd.id, qd.rowVersion, xemLuong.value ? traLoai : null))
      : await taoAsync(sangInputTao(form.value, xemLuong.value ? traLoai : null))
    thongBao.thanhCong(t(qd ? 'thongBao.N4002' : 'thongBao.N4001'))
    open.value = false
    emit('daLuu', kq.id)
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDrawer
    v-model:open="open"
    :title="t(laSua ? 'quyetDinh.form.sua' : 'quyetDinh.form.tao')"
    :subtitle="props.quyetDinh ? t(`quyetDinh.loai.${props.quyetDinh.loai}`) : undefined"
    :persistent="dangLuu"
  >
    <form id="form-quyet-dinh" class="flex flex-col gap-4" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <WinComboBox
        v-model="form.loai" :options="luaChonLoai" :label="t('quyetDinh.truong.loai')" required
        :disabled="laSua" :error="loi.loai"
      />
      <WinComboBox
        :model-value="form.nhanVienId" :options="luaChonNhanVien" :label="t('quyetDinh.truong.nhanVien')" required
        :disabled="laSua" :error="loi.nhanVienId" @update:model-value="doiNhanVien" @tim-kiem="tuKhoaNv = $event"
      />
      <TruongTheoLoaiQuyetDinh v-if="form.loai" v-model:form="form" :loi="loi" />
      <MucLuongQuyetDinh v-if="coKhoiLuong" v-model:form="form" :loi="loi" :ds-loai-phu-cap="dsLoaiPhuCap" :tra-loai="traLoai" />
      <div class="grid gap-4 sm:grid-cols-2">
        <WinDatePicker
          v-model="form.ngayHieuLuc" required :error="loi.ngayHieuLuc"
          :label="t(laThoiViec ? 'quyetDinh.truong.ngayNghiViec' : 'quyetDinh.truong.ngayHieuLuc')"
          :hint="laThoiViec ? t('quyetDinh.goiY.ngayNghiViec') : undefined"
        />
        <WinDatePicker
          v-if="coNgayHet" v-model="form.ngayHetHieuLuc" :label="t('quyetDinh.truong.ngayHetHieuLuc')"
          :min="form.ngayHieuLuc || undefined" clearable :error="loi.ngayHetHieuLuc"
        />
      </div>
      <WinTextBox
        v-model="form.soQuyetDinh" :label="t('quyetDinh.truong.soQuyetDinh')" :maxlength="DO_DAI_QD.soQuyetDinh"
        :hint="t('quyetDinh.goiY.soQuyetDinh')"
      />
      <WinTextBox
        v-model="form.noiDung" :label="t(laThoiViec ? 'quyetDinh.truong.ghiChu' : 'quyetDinh.truong.noiDung')"
        :maxlength="DO_DAI_QD.noiDung" :required="nhomTruong(form.loai) === 'tien'" :error="loi.noiDung"
      />
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" type="submit" form="form-quyet-dinh" :loading="dangLuu">{{ t('chung.luu') }}</WinButton>
    </template>
  </WinDrawer>
</template>
