<script setup lang="ts">
import { computed, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinCard, WinComboBox, WinDatePicker, WinInfoBar } from '@/components/ui'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import { useCayBoPhan, useChucDanh } from '@/composables/useToChuc'
import type { LoaiHopDong, NhomLaoDong } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'
import { dinhDangNgay } from '@/utils/dinhDang'
import { coNgayHetHan, soNgayLich, type FormHopDong, type GoiYHopDong, type TruongHopDong } from '@/utils/formHopDong'
import { DS_LOAI_HOP_DONG, DS_NHOM_LAO_DONG } from '@/utils/hopDong'

/**
 * Mục "Nhân viên & loại", "Thời hạn", "Công việc" của form HĐ (05 §3.3). Gợi ý loại / HĐ hiện hành / W6001 lấy từ
 * `goiYHopDong`; NV khóa khi sửa hoặc tái ký. Thời hạn thử việc tối đa theo chức danh đang chọn (BR-31).
 * Nhóm lao động (BO / xoay ca) mặc định theo hồ sơ NV – khác hồ sơ chỉ cảnh báo W6009.
 */
const props = defineProps<{
  loi: Partial<Record<TruongHopDong, string>>
  goiY: GoiYHopDong | null
  khoaNhanVien: boolean
  /** Nhãn NV đang chọn khi không có trong kết quả tìm kiếm (sửa / mở từ hồ sơ). */
  nhanVienSan: LuaChon<number> | null
  soHopDongTruoc: string | null
}>()
const form = defineModel<FormHopDong>('form', { required: true })
const emit = defineEmits<{ soNgayThuViec: [n: number | null] }>()
const { t } = useI18n()
const ten = (k: string) => t(`hopDong.truong.${k}`)

const { tuKhoa, luaChon: dsNv } = useChonNhanVienLienKet()
const luaChonNv = computed(() => {
  const san = props.nhanVienSan
  return san && !dsNv.value.some((o) => o.value === san.value) ? [san, ...dsNv.value] : dsNv.value
})
const luaChonLoai = computed<LuaChon<LoaiHopDong>[]>(() =>
  DS_LOAI_HOP_DONG.map((l) => ({
    value: l,
    label: t(`hopDong.loai.${l}`),
    moTa: props.goiY?.loaiGoiY === l ? t('hopDong.lap.goiYLoai', { loai: t(`hopDong.loai.${l}`) }) : undefined,
  })),
)
const { danhSach: dsBoPhan } = useCayBoPhan()
const { danhSach: dsChucDanh } = useChucDanh(() => form.value.boPhanId)
const luaChonBoPhan = computed<LuaChon<number>[]>(() => dsBoPhan.value.map((b) => ({ value: b.id, label: b.ten, moTa: b.ma })))
const luaChonChucDanh = computed<LuaChon<number>[]>(() => dsChucDanh.value.map((c) => ({ value: c.id, label: c.ten, moTa: c.ma })))

const luaChonNhom = computed<LuaChon<NhomLaoDong>[]>(() =>
  DS_NHOM_LAO_DONG.map((v) => ({
    value: v, label: t(`chung.nhomLaoDong.${v}`),
    moTa: props.goiY?.nhomLaoDongGoiY === v ? t('hopDong.lap.theoHoSo') : undefined,
  })))
/** Đổi nhóm ⇒ thay thời giờ làm việc nếu ô đang trống hoặc còn là mặc định của nhóm cũ (P1). */
function macDinhCua(nhom: NhomLaoDong | null): string {
  const g = props.goiY
  return (nhom === 'XOAY_CA' ? g?.thoiGioLamViecXoayCa : nhom === 'BO' ? g?.thoiGioLamViecBo : null) ?? ''
}
watch(() => form.value.nhomLaoDong, (moi, cu) => {
  if (moi === cu || !props.goiY) return
  const hienTai = form.value.thoiGioLamViec.trim()
  if (!hienTai || hienTai === macDinhCua(cu).trim()) form.value.thoiGioLamViec = macDinhCua(moi)
})

const soNgayThuViec = computed(() => dsChucDanh.value.find((c) => c.id === form.value.chucDanhId)?.soNgayThuViecToiDa ?? null)
watch(soNgayThuViec, (n) => emit('soNgayThuViec', n), { immediate: true })

const coHetHan = computed(() => coNgayHetHan(form.value.loai))
watch(coHetHan, (co) => { if (!co) form.value.ngayHetHan = '' })
const soNgay = computed(() => {
  const f = form.value
  return coHetHan.value && f.ngayHieuLuc && f.ngayHetHan && f.ngayHetHan >= f.ngayHieuLuc ? soNgayLich(f.ngayHieuLuc, f.ngayHetHan) : null
})
const hienHanh = computed(() => {
  const hd = props.goiY?.hopDongHienHanh
  if (!hd || props.soHopDongTruoc) return ''
  const thamSo = { so: hd.soHopDong, loai: t(`hopDong.loai.${hd.loai}`), ngay: dinhDangNgay(hd.ngayHetHan) }
  return t(hd.ngayHetHan ? 'hopDong.lap.hopDongHienHanh' : 'hopDong.lap.hopDongHienHanhKhongHan', thamSo)
})
</script>

<template>
  <WinCard>
    <div class="flex flex-col gap-4">
      <h2 class="text-base font-semibold text-fg">{{ t('hopDong.lap.nhom.nhanVien') }}</h2>
      <WinInfoBar v-if="props.soHopDongTruoc" severity="info" :message="t('hopDong.lap.taiKyTu', { so: props.soHopDongTruoc })" />
      <WinInfoBar v-else-if="hienHanh" severity="info" :message="hienHanh" />
      <WinInfoBar
        v-if="props.goiY?.lyDo.includes('DA_DU_SO_LAN_HD_XAC_DINH_THOI_HAN')" severity="warning"
        :message="t('thongBao.W6001', { n: props.goiY.soLanXacDinhThoiHanLienTiep })"
      />
      <div class="grid gap-4 sm:grid-cols-2">
        <WinComboBox
          v-model="form.nhanVienId" :options="luaChonNv" :label="ten('nhanVienId')" required :disabled="props.khoaNhanVien"
          :error="props.loi.nhanVienId" @tim-kiem="tuKhoa = $event"
        />
        <WinComboBox v-model="form.loai" :options="luaChonLoai" :label="ten('loai')" required :error="props.loi.loai" />
      </div>

      <h2 class="pt-2 text-base font-semibold text-fg">{{ t('hopDong.lap.nhom.thoiHan') }}</h2>
      <div class="grid gap-4 sm:grid-cols-3">
        <WinDatePicker v-model="form.ngayKy" :label="ten('ngayKy')" required :error="props.loi.ngayKy" />
        <WinDatePicker v-model="form.ngayHieuLuc" :label="ten('ngayHieuLuc')" required :error="props.loi.ngayHieuLuc" />
        <WinDatePicker
          v-if="coHetHan" v-model="form.ngayHetHan" :label="ten('ngayHetHan')" required :min="form.ngayHieuLuc || undefined"
          :error="props.loi.ngayHetHan"
          :hint="soNgay !== null ? t('hopDong.lap.soNgay', { n: soNgay }) : undefined"
        />
      </div>
      <p v-if="form.loai === 'THU_VIEC' && soNgayThuViec" class="text-sm text-fg-muted">
        {{ t('hopDong.lap.thuViecToiDa', { n: soNgayThuViec }) }}
      </p>

      <h2 class="pt-2 text-base font-semibold text-fg">{{ t('hopDong.lap.nhom.congViec') }}</h2>
      <div class="grid gap-4 sm:grid-cols-3">
        <WinComboBox v-model="form.boPhanId" :options="luaChonBoPhan" :label="ten('boPhanId')" required :error="props.loi.boPhanId" />
        <WinComboBox v-model="form.chucDanhId" :options="luaChonChucDanh" :label="ten('chucDanhId')" required :error="props.loi.chucDanhId" />
        <WinComboBox
          v-model="form.nhomLaoDong" :options="luaChonNhom" :label="ten('nhomLaoDong')" required
          :hint="t('hopDong.lap.goiYNhom')"
        />
      </div>
    </div>
  </WinCard>
</template>
