<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter, type RouteLocationRaw } from 'vue-router'
import PhuongTrinhLuong from '@/components/hop-dong/PhuongTrinhLuong.vue'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import MucDieuChinhPhuLuc from '@/components/hop-dong/phu-luc/MucDieuChinhPhuLuc.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useLoaiPhuCap } from '@/composables/useCauHinhHopDong'
import { useChiTietHopDong } from '@/composables/useHopDong'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useChiTietPhuLuc, useGhiPhuLuc, useLuongApDungTheoNgay } from '@/composables/usePhuLuc'
import { MA_THONG_BAO_THEO_LOI } from '@/i18n/maThongBao'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangTien, sangLocalDate } from '@/utils/dinhDang'
import type { TraLoaiPhuCap } from '@/utils/formHopDong'
import {
  formPhuLucRong, formTuPhuLuc, inputCapNhatPhuLuc, inputTaoPhuLuc, kiemTraPhuLuc, luongSauPhuLuc,
  MA_LOI_THEO_TRUONG_PHU_LUC, ngayTruoc, type FormPhuLuc, type TruongPhuLuc,
} from '@/utils/formPhuLuc'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Trang lập / sửa phụ lục nháp (F3D.1 – 05 §3.11). `hopDongId` ⇒ lập mới trên HĐ đó; `id` ⇒ sửa (chỉ phụ lục nháp
 * lập thủ công). Cột "Đang áp dụng" lấy `luongApDungTheoNgay` tại ngày hiệu lực − 1. Lưu xong ⇒ trang chi tiết phụ lục.
 */
const props = defineProps<{ id?: number; hopDongId?: number }>()
const { t } = useI18n()
const router = useRouter()
const thongBao = useThongBaoStore()
const laSua = computed(() => props.id !== undefined)

const { phuLuc, loading: dangTaiPl, error: loiPl } = useChiTietPhuLuc(() => props.id ?? 0)
const { hopDong: hdTao, loading: dangTaiHd, error: loiHd } = useChiTietHopDong(() => (laSua.value ? 0 : (props.hopDongId ?? 0)))
/** HĐ cha – cùng hình dạng tối thiểu cho cả hai chế độ. */
const hd = computed(() => (laSua.value ? phuLuc.value?.hopDong : hdTao.value) ?? null)
const { danhSach: dsLoaiPhuCap } = useLoaiPhuCap(null)
const traLoai: TraLoaiPhuCap = (id) => dsLoaiPhuCap.value.find((l) => l.id === id)

const suaDuoc = computed(() => !!phuLuc.value && phuLuc.value.trangThai === 'NHAP' && !phuLuc.value.quyetDinhId)
const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormPhuLuc, TruongPhuLuc>(() => {
  if (laSua.value) return phuLuc.value && suaDuoc.value ? formTuPhuLuc(phuLuc.value) : null
  return hdTao.value ? formPhuLucRong(sangLocalDate(new Date())) : null
})
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiPhuLuc()

const ngayApDung = computed(() => (form.value?.ngayHieuLuc ? ngayTruoc(form.value.ngayHieuLuc) : ''))
const { luong: apDung, loading: dangTaiApDung } = useLuongApDungTheoNgay(
  () => hd.value?.nhanVien.id ?? 0, () => ngayApDung.value || null,
)
const sau = computed(() => (form.value ? luongSauPhuLuc(form.value, apDung.value) : null))

const loiTai = computed(() => {
  const e = laSua.value ? loiPl.value : loiHd.value
  if (e) return chuanHoaLoi(e).message
  if (laSua.value && phuLuc.value && !suaDuoc.value) return t('phuLuc.lap.khongSuaDuoc')
  const dangTai = laSua.value ? dangTaiPl.value : dangTaiHd.value
  return !dangTai && !hd.value ? t('thongBao.E0012') : ''
})
const tieuDe = computed(() => (laSua.value
  ? t('phuLuc.lap.sua', { so: phuLuc.value?.soPhuLuc ?? '' })
  : t('phuLuc.lap.tao', { so: hd.value?.soHopDong ?? '' })))
const veTruoc = computed<RouteLocationRaw>(() => {
  if (props.id) return { name: 'nhan-su.hop-dong.phu-luc.chi-tiet', params: { id: props.id } }
  return props.hopDongId ? { name: 'nhan-su.hop-dong.chi-tiet', params: { id: props.hopDongId } } : { name: 'nhan-su.hop-dong' }
})
const loiChung = ref('')

async function luu(): Promise<void> {
  const f = form.value
  const hopDongId = hd.value?.id
  if (!f || !hopDongId) return
  loiChung.value = ''
  loiTruong.value = kiemTraPhuLuc(f, (k) => t(`phuLuc.truong.${k}`), traLoai)
  if (loiTruong.value.chung) loiChung.value = t(`thongBao.${loiTruong.value.chung.ma}` as never)
  if (Object.keys(loiTruong.value).length) return
  try {
    const kq = laSua.value && phuLuc.value
      ? await ghi.capNhatAsync(inputCapNhatPhuLuc(f, traLoai, phuLuc.value.id, phuLuc.value.rowVersion))
      : await ghi.taoAsync(inputTaoPhuLuc(f, traLoai, hopDongId))
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N6011', { so: kq.phuLuc.soPhuLuc }))
    for (const ma of kq.canhBao) {
      const maFe = MA_THONG_BAO_THEO_LOI[ma]
      if (maFe) thongBao.canhBao(t(`thongBao.${maFe}` as never))
    }
    void router.push({ name: 'nhan-su.hop-dong.phu-luc.chi-tiet', params: { id: kq.phuLuc.id } })
  } catch (e) {
    const l = chuanHoaLoi(e)
    const truong = MA_LOI_THEO_TRUONG_PHU_LUC[l.ma]
    if (truong && l.maThongBao) loiTruong.value = { [truong]: { ma: l.maThongBao } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="tieuDe" :mo-ta="t('phuLuc.lap.moTa')" :ve-truoc="veTruoc"
    :nhan-quay-lai="t('phuLuc.lap.quayLai')" :dang-tai="!form && !loiTai" :dang-luu="ghi.dangLuu.value"
    :loi-chung="loiChung" :loi-tai="loiTai" @luu="luu" @roi-trang="roiTrang"
  >
    <MucDieuChinhPhuLuc
      v-if="form && hd" v-model:form="form" :loi="loi" :ap-dung="apDung" :dang-tai-ap-dung="dangTaiApDung"
      :ngay-ap-dung="ngayApDung" :ds-loai-phu-cap="dsLoaiPhuCap" :tra-loai="traLoai"
      :ngay-min="hd.ngayHieuLuc" :ngay-max="hd.ngayHetHan ?? undefined"
    />
    <template #tom-tat>
      <template v-if="hd && sau">
        <p class="text-sm text-fg">
          <span class="font-mono">{{ hd.soHopDong }}</span> · {{ hd.nhanVien.hoTen }}
        </p>
        <p class="text-xs font-semibold text-fg-muted">{{ t('phuLuc.lap.moi') }}</p>
        <PhuongTrinhLuong :co-ban="sau.coBan" :hieu-qua="sau.hieuQua" :thoa-thuan="sau.thoaThuan" />
        <p class="text-sm text-fg-muted">
          {{ t('phuLuc.truong.luongDongBaoHiem') }}: <span class="tabular-nums text-fg">{{ dinhDangTien(sau.baoHiem) }}</span>
        </p>
      </template>
    </template>
  </TrangFormCauHinh>
</template>
