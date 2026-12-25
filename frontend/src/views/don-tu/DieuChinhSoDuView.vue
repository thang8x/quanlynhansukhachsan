<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinCard, WinComboBox, WinDatePicker, WinNumberBox, WinTextArea, WinTextBox } from '@/components/ui'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useGhiSoDu, useSoDuNhanVien } from '@/composables/useSoDuNghi'
import { useChonNhanVienLienKet } from '@/composables/useTaiKhoan'
import type { LoaiQuyNghi } from '@/graphql/generated/graphql'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import type { LuaChon } from '@/types/ui'
import { dinhDangSo, sangLocalDate } from '@/utils/dinhDang'
import {
  DS_LOAI_QUY, formDieuChinhRong, inputDieuChinh, kiemTraDieuChinh, soDuTruocSau, type FormDieuChinh, type TruongDieuChinh,
} from '@/utils/formSoDu'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Điều chỉnh số dư (FR-PN-05 – module-4/05 §3.6): một bút toán `DIEU_CHINH` có lý do. Xem trước số dư trước / sau.
 * Lỗi gắn ô: E7026 → lý do, E7002 / E7018 → số lượng, E7031 → năm phép, E7005 → ngày hiệu lực.
 */
const MA_LOI_THEO_TRUONG: Record<string, TruongDieuChinh> = {
  LY_DO_BAT_BUOC: 'lyDo', SO_DU_PHEP_KHONG_DU: 'soLuong', SO_DU_NGHI_BU_KHONG_DU: 'soLuong',
  KY_PHEP_DA_CHOT: 'namPhep', KY_DON_TU_DA_CHOT: 'ngayHieuLuc',
}
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const homNay = sangLocalDate(new Date())
const nvQuery = Number(route.query.nv)
const nvBanDau = Number.isInteger(nvQuery) && nvQuery > 0 ? nvQuery : null
const veTruoc = nvBanDau ? { name: 'don-tu.so-du.chi-tiet', params: { id: nvBanDau } } : { name: 'don-tu.so-du' }

const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormDieuChinh, TruongDieuChinh>(() =>
  formDieuChinhRong(homNay, nvBanDau))
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiSoDu()
const { tuKhoa, luaChon: dsNv } = useChonNhanVienLienKet()

const nhanVienId = computed(() => form.value?.nhanVienId ?? 0)
const namXem = computed(() => (form.value?.loaiQuy === 'PHEP_NAM' && /^\d{4}$/.test(form.value.namPhep) ? Number(form.value.namPhep) : null))
const { soDu } = useSoDuNhanVien(nhanVienId, namXem)
const luaChonNv = computed<LuaChon<number>[]>(() => {
  const nv = soDu.value?.nhanVien
  const san = nv ? { value: nv.id, label: `${nv.hoTen} (${nv.maNhanVien})`, moTa: nv.tenBoPhan } : null
  return san && !dsNv.value.some((o) => o.value === san.value) ? [san, ...dsNv.value] : dsNv.value
})
const luaChonQuy = computed<LuaChon<LoaiQuyNghi>[]>(() => DS_LOAI_QUY.map((q) => ({ value: q, label: t(`soDu.quy.${q}`) })))
const truocSau = computed(() => (form.value ? soDuTruocSau(soDu.value, form.value) : null))
const donVi = computed(() => (form.value?.loaiQuy === 'NGHI_BU' ? 'gio' : 'ngay'))
const ten = (k: string) => t(`soDu.dieuChinh.truong.${k}`)
const loiChung = ref('')

async function luu(): Promise<void> {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraDieuChinh(f, ten)
  if (Object.keys(loiTruong.value).length) return
  try {
    const kq = await ghi.dieuChinhAsync(inputDieuChinh(f))
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N7014', { nv: kq.nhanVien.hoTen }))
    void router.push({ name: 'don-tu.so-du.chi-tiet', params: { id: kq.nhanVien.id } })
  } catch (e) {
    const l = chuanHoaLoi(e)
    const truong = MA_LOI_THEO_TRUONG[l.ma]
    if (truong && l.maThongBao) loiTruong.value = { [truong]: { ma: l.maThongBao } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="t('soDu.dieuChinh.tieuDe')" :mo-ta="t('soDu.dieuChinh.moTa')"
    :ve-truoc="veTruoc" :nhan-quay-lai="t('soDu.chiTiet.quayLai')" :dang-tai="false" :dang-luu="ghi.dangLuu.value"
    :loi-chung="loiChung" @luu="luu" @roi-trang="roiTrang"
  >
    <WinCard v-if="form">
      <div class="grid gap-4 sm:grid-cols-2">
        <WinComboBox
          v-model="form.nhanVienId" :options="luaChonNv" :label="ten('nhanVien')" :hint="t('soDu.dieuChinh.goiY.nhanVien')"
          :error="loi.nhanVienId" required class="sm:col-span-2" @tim-kiem="tuKhoa = $event"
        />
        <WinComboBox v-model="form.loaiQuy" :options="luaChonQuy" :label="ten('loaiQuy')" required />
        <WinNumberBox
          v-model="form.soLuong" :decimals="2" :min="-999" :label="ten('soLuong')" :suffix="t(`chung.donVi.${donVi}`)"
          :hint="t('soDu.dieuChinh.goiY.soLuong')" :error="loi.soLuong" required
        />
        <WinTextBox
          v-if="form.loaiQuy === 'PHEP_NAM'" v-model="form.namPhep" chi-so :maxlength="4" :label="ten('namPhep')"
          :hint="t('soDu.dieuChinh.goiY.namPhep')" :error="loi.namPhep" required
        />
        <WinDatePicker v-model="form.ngayHieuLuc" :label="ten('ngayHieuLuc')" :error="loi.ngayHieuLuc" required />
        <WinDatePicker
          v-if="form.loaiQuy === 'NGHI_BU'" v-model="form.ngayHetHan" :label="ten('ngayHetHan')"
          :hint="t('soDu.dieuChinh.goiY.ngayHetHan')" :error="loi.ngayHetHan"
        />
        <WinTextArea v-model="form.lyDo" :label="ten('lyDo')" :error="loi.lyDo" :maxlength="500" required class="sm:col-span-2" />
      </div>
    </WinCard>
    <template #tom-tat>
      <dl v-if="truocSau" class="grid grid-cols-2 gap-y-1 text-sm">
        <dt class="text-fg-muted">{{ t('soDu.dieuChinh.hienTai') }}</dt>
        <dd class="text-right tabular-nums">{{ dinhDangSo(truocSau.truoc) }}</dd>
        <dt class="text-fg-muted">{{ t('soDu.dieuChinh.sau') }}</dt>
        <dd class="text-right font-semibold tabular-nums" :class="(truocSau.sau ?? 0) < 0 ? 'text-danger-fg' : 'text-fg'">
          {{ truocSau.sau === null ? '–' : dinhDangSo(truocSau.sau) }}
        </dd>
      </dl>
      <p class="text-sm text-fg-muted">{{ t('soDu.dieuChinh.tomTat') }}</p>
    </template>
  </TrangFormCauHinh>
</template>
