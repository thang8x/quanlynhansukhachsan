<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { WinButton, WinCheckbox, WinComboBox, WinDatePicker, WinDrawer, WinInfoBar, WinTextArea, WinTextBox } from '@/components/ui'
import CanhBaoTrung from './CanhBaoTrung.vue'
import DanhSachChungChiUngVien from './DanhSachChungChiUngVien.vue'
import { useLuaChonDanhMuc, useQuocTichVietNam } from '@/composables/useDanhMuc'
import { useGhiHoSo } from '@/composables/useHoSoTuyenDung'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import { useTinhThanh } from '@/composables/useTinhThanh'
import { usePhieuDangTuyen } from '@/composables/useTuyenDung'
import type { ChiTietHoSoQuery, GioiTinh } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { sangLocalDate } from '@/utils/dinhDang'
import { formHoSoRong, kiemTraHoSo, thongTinUngVien, type FormHoSo, type TruongHoSo } from '@/utils/formHoSoTuyenDung'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'
import { chuanHoaLoi } from '@/utils/loi'

type HoSoChiTiet = NonNullable<ChiTietHoSoQuery['chiTietHoSoTuyenDung']>

/** Thêm / sửa hồ sơ ứng viên (F2E.2 – 01 §5.3). `hoSo` ≠ null ⇒ sửa (phiếu cố định). */
const props = defineProps<{ hoSo: HoSoChiTiet | null; phieuMacDinh?: number | null }>()
const open = defineModel<boolean>('open', { required: true })
const emit = defineEmits<{ daLuu: [id: number] }>()
const { t } = useI18n()
const thongBao = useThongBaoStore()
const { dangLuu, taoAsync, capNhatAsync } = useGhiHoSo()
const homNay = sangLocalDate(new Date())

const form = ref<FormHoSo>(formHoSoRong(homNay))
const loiTruong = ref<LoiTruong<TruongHoSo>>({})
const loiChung = ref('')

const { luaChon: luaChonPhieu } = usePhieuDangTuyen(() => open.value && !props.hoSo)
const { danhSach: dsNguon, luaChon: luaChonNguon } = useLuaChonDanhMuc('NGUON_TUYEN_DUNG')
const { luaChon: luaChonTrinhDo } = useLuaChonDanhMuc('TRINH_DO_HOC_VAN')
const { id: vietNam, luaChon: luaChonQuocTich } = useQuocTichVietNam()
const { luaChon: luaChonTinh } = useTinhThanh(true)
const { tuKhoa: tuKhoaNv, luaChon: luaChonNv } = useChonNhanVienLienKet()
const luaChonGioiTinh = computed<LuaChon<GioiTinh>[]>(() => (['NAM', 'NU', 'KHAC'] as const).map((g) => ({ value: g, label: t(`tuyenDung.enum.gioiTinh.${g}`) })))

/** Nguồn "Giới thiệu nội bộ" (mã hệ thống) bắt buộc chọn người giới thiệu. */
const laGioiThieu = computed(() => dsNguon.value.find((d) => d.id === form.value.nguonUngTuyenId)?.ma === 'GIOI_THIEU_NOI_BO')
const loi = computed(() => {
  const kq: Partial<Record<TruongHoSo, string>> = {}
  for (const [k, v] of Object.entries(loiTruong.value)) if (v) kq[k as TruongHoSo] = t(`thongBao.${v.ma}` as never, v.thamSo ?? {})
  return kq
})

function tuHoSo(h: HoSoChiTiet): FormHoSo {
  return {
    phieuNhuCauTuyenDungId: h.phieuNhuCauTuyenDungId, nguonUngTuyenId: h.nguonUngTuyenId, nguoiGioiThieuId: h.nguoiGioiThieu?.id ?? null,
    ngayNop: h.ngayNop, luongMongMuon: h.luongMongMuon == null ? '' : String(h.luongMongMuon), ngayCoTheDiLam: h.ngayCoTheDiLam ?? '',
    dongYXuLyDuLieu: true, hoTen: h.hoTen, gioiTinh: h.gioiTinh ?? null, ngaySinh: h.ngaySinh, noiSinhTinhThanhId: h.noiSinhTinhThanhId ?? null,
    quocTichId: h.quocTichId ?? null, soDienThoai: h.soDienThoai ?? '', email: h.email ?? '', diaChiLienHe: h.diaChiLienHe ?? '',
    trinhDoHocVanId: h.trinhDoHocVanId ?? null, chuyenNganh: h.chuyenNganh ?? '', kinhNghiem: h.kinhNghiem ?? '', ngoaiNgu: h.ngoaiNgu ?? '',
    soCCCD: h.thongTinNhanViec?.soCCCD ?? '',
    chungChi: h.chungChi.map((c) => ({ loai: c.loai, ten: c.ten, ngayCap: c.ngayCap, ngayHetHan: c.ngayHetHan ?? '' })),
  }
}

watch(open, (mo) => {
  if (!mo) return
  loiTruong.value = {}
  loiChung.value = ''
  if (props.hoSo) {
    form.value = tuHoSo(props.hoSo)
    return
  }
  const f = formHoSoRong(homNay)
  f.phieuNhuCauTuyenDungId = props.phieuMacDinh ?? null
  f.quocTichId = vietNam.value
  form.value = f
})

async function luu(): Promise<void> {
  loiChung.value = ''
  loiTruong.value = kiemTraHoSo(form.value, (k) => t(`tuyenDung.hoSo.truong.${k}` as never), homNay, laGioiThieu.value)
  if (Object.keys(loiTruong.value).length > 0) return
  try {
    const h = props.hoSo
    const thongTin = thongTinUngVien(form.value, laGioiThieu.value)
    if (h) {
      await capNhatAsync({ ...thongTin, id: h.id, rowVersion: h.rowVersion })
      thongBao.thanhCong(t('thongBao.N5006'))
      emit('daLuu', h.id)
    } else {
      const kq = await taoAsync({ ...thongTin, phieuNhuCauTuyenDungId: form.value.phieuNhuCauTuyenDungId as number })
      thongBao.thanhCong(t('thongBao.N5005', { ma: kq.maHoSo }))
      emit('daLuu', kq.id)
    }
    open.value = false
  } catch (e) {
    loiChung.value = chuanHoaLoi(e).message
  }
}
</script>

<template>
  <WinDrawer
    v-model:open="open" width="720px" :persistent="dangLuu"
    :title="t(props.hoSo ? 'tuyenDung.hoSo.form.sua' : 'tuyenDung.hoSo.form.tao')" :subtitle="props.hoSo?.maHoSo"
  >
    <form id="form-ho-so" class="flex flex-col gap-6" novalidate @submit.prevent="luu">
      <WinInfoBar v-if="loiChung" severity="error" :message="loiChung" />
      <fieldset class="flex flex-col gap-4">
        <legend class="mb-3 text-base font-semibold text-fg">{{ t('tuyenDung.hoSo.form.nhomUngTuyen') }}</legend>
        <WinComboBox
          v-model="form.phieuNhuCauTuyenDungId" :options="luaChonPhieu" :label="t('tuyenDung.hoSo.truong.phieuNhuCauTuyenDungId')"
          required :disabled="!!props.hoSo" :error="loi.phieuNhuCauTuyenDungId"
        />
        <div class="grid gap-4 sm:grid-cols-2">
          <WinComboBox v-model="form.nguonUngTuyenId" :options="luaChonNguon" :label="t('tuyenDung.hoSo.truong.nguonUngTuyenId')" required :error="loi.nguonUngTuyenId" />
          <WinComboBox
            v-if="laGioiThieu" v-model="form.nguoiGioiThieuId" :options="luaChonNv" :label="t('tuyenDung.hoSo.truong.nguoiGioiThieuId')"
            required :error="loi.nguoiGioiThieuId" @tim-kiem="tuKhoaNv = $event"
          />
          <WinDatePicker v-model="form.ngayNop" :label="t('tuyenDung.hoSo.truong.ngayNop')" required :max="homNay" :error="loi.ngayNop" />
          <WinTextBox v-model="form.luongMongMuon" inputmode="numeric" :label="t('tuyenDung.hoSo.truong.luongMongMuon')" :error="loi.luongMongMuon" />
          <WinDatePicker v-model="form.ngayCoTheDiLam" :label="t('tuyenDung.hoSo.truong.ngayCoTheDiLam')" clearable />
        </div>
        <div class="flex flex-col gap-1">
          <WinCheckbox v-model="form.dongYXuLyDuLieu" :label="t('tuyenDung.hoSo.truong.dongYXuLyDuLieu')" :disabled="!!props.hoSo" />
          <p v-if="loi.dongYXuLyDuLieu" class="text-xs text-danger-fg" role="alert">{{ loi.dongYXuLyDuLieu }}</p>
        </div>
      </fieldset>

      <fieldset class="flex flex-col gap-4">
        <legend class="mb-3 text-base font-semibold text-fg">{{ t('tuyenDung.hoSo.form.nhomCaNhan') }}</legend>
        <div class="grid gap-4 sm:grid-cols-2">
          <WinTextBox v-model="form.hoTen" :label="t('tuyenDung.hoSo.truong.hoTen')" required :maxlength="150" :error="loi.hoTen" />
          <WinComboBox v-model="form.gioiTinh" :options="luaChonGioiTinh" :label="t('tuyenDung.hoSo.truong.gioiTinh')" clearable />
          <WinDatePicker v-model="form.ngaySinh" :label="t('tuyenDung.hoSo.truong.ngaySinh')" required :max="homNay" :error="loi.ngaySinh" />
          <WinComboBox v-model="form.noiSinhTinhThanhId" :options="luaChonTinh" :label="t('tuyenDung.hoSo.truong.noiSinhTinhThanhId')" clearable />
          <WinComboBox v-model="form.quocTichId" :options="luaChonQuocTich" :label="t('tuyenDung.hoSo.truong.quocTichId')" clearable />
          <WinTextBox v-model="form.soCCCD" inputmode="numeric" :label="t('tuyenDung.hoSo.truong.soCCCD')" :maxlength="12" :error="loi.soCCCD" />
          <WinTextBox v-model="form.soDienThoai" type="tel" :label="t('tuyenDung.hoSo.truong.soDienThoai')" required :error="loi.soDienThoai" />
          <WinTextBox v-model="form.email" type="email" :label="t('tuyenDung.hoSo.truong.email')" :maxlength="256" :error="loi.email" />
        </div>
        <CanhBaoTrung :so-dien-thoai="form.soDienThoai" :email="form.email" :so-c-c-c-d="form.soCCCD" :bo-qua-ho-so-id="props.hoSo?.id ?? null" />
        <WinTextBox v-model="form.diaChiLienHe" :label="t('tuyenDung.hoSo.truong.diaChiLienHe')" :maxlength="500" />
        <div class="grid gap-4 sm:grid-cols-2">
          <WinComboBox v-model="form.trinhDoHocVanId" :options="luaChonTrinhDo" :label="t('tuyenDung.hoSo.truong.trinhDoHocVanId')" clearable />
          <WinTextBox v-model="form.chuyenNganh" :label="t('tuyenDung.hoSo.truong.chuyenNganh')" :maxlength="200" />
          <WinTextBox v-model="form.ngoaiNgu" :label="t('tuyenDung.hoSo.truong.ngoaiNgu')" :maxlength="500" />
        </div>
        <WinTextArea v-model="form.kinhNghiem" :label="t('tuyenDung.hoSo.truong.kinhNghiem')" :rows="3" :maxlength="2000" />
        <DanhSachChungChiUngVien v-model="form.chungChi" :loi="loi.chungChi" />
      </fieldset>
    </form>
    <template #footer>
      <WinButton :disabled="dangLuu" @click="open = false">{{ t('chung.huy') }}</WinButton>
      <WinButton variant="accent" type="submit" form="form-ho-so" :loading="dangLuu">{{ t('chung.luu') }}</WinButton>
    </template>
  </WinDrawer>
</template>
