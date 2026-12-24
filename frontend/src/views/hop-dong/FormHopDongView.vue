<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter, type RouteLocationRaw } from 'vue-router'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import KhungTruocKhiLuu from '@/components/hop-dong/form/KhungTruocKhiLuu.vue'
import MucLuongHopDong from '@/components/hop-dong/form/MucLuongHopDong.vue'
import MucThongTinHopDong from '@/components/hop-dong/form/MucThongTinHopDong.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useLoaiPhuCap } from '@/composables/useCauHinhHopDong'
import { useChiTietHopDong, useGhiHopDong, useGoiYHopDong } from '@/composables/useHopDong'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useChiTietNhanVien } from '@/composables/useNhanVien'
import { MA_THONG_BAO_THEO_LOI } from '@/i18n/maThongBao'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { sangLocalDate } from '@/utils/dinhDang'
import {
  apDungGoiY, formHopDongRong, formTuHopDong, inputCapNhatHopDong, inputTaoHopDong, kiemTraHopDong, MA_LOI_THEO_TRUONG,
  type FormHopDong, type NguCanhKiemTra, type TraLoaiPhuCap, type TruongHopDong,
} from '@/utils/formHopDong'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Trang lập / sửa HĐ nháp (F3B.2 – D11, 05 §3.3). `id` có ⇒ sửa (chỉ NHAP). Lập mới nhận
 * `?nhanVienId=&hopDongTruocId=` (từ hồ sơ NV / "Tái ký") ⇒ điền theo `goiYHopDong`. Lưu xong ⇒ trang chi tiết.
 */
const props = defineProps<{ id?: number }>()
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const laSua = computed(() => props.id !== undefined)
const soQuery = (v: unknown) => (typeof v === 'string' && /^\d+$/.test(v) ? Number(v) : null)
const nvTuQuery = soQuery(route.query.nhanVienId)
const hdTruocQuery = soQuery(route.query.hopDongTruocId)

const { hopDong, loading, error } = useChiTietHopDong(() => props.id ?? 0)
/** NV đang chọn (lập mới) – tách khỏi form để gợi ý tải được trước khi form khởi tạo. */
const nvChon = ref<number | null>(nvTuQuery)
const nhanVienId = computed(() => (laSua.value ? (hopDong.value?.nhanVien.id ?? null) : nvChon.value))
const { goiY } = useGoiYHopDong(nhanVienId, () => (laSua.value ? null : hdTruocQuery))
const { danhSach: dsLoaiPhuCap } = useLoaiPhuCap(null)
/** Nhãn NV khi mở từ hồ sơ (thường đã có trong cache). */
const { nhanVien: nvTuHoSo } = useChiTietNhanVien(() => (laSua.value ? 0 : (nvTuQuery ?? 0)))

const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormHopDong, TruongHopDong>(() => {
  if (laSua.value) return hopDong.value ? formTuHopDong(hopDong.value) : null
  const rong = formHopDongRong(nvTuQuery, sangLocalDate(new Date()))
  if (nvTuQuery === null) return rong
  return goiY.value ? apDungGoiY(rong, goiY.value, hdTruocQuery) : null
})
watch(() => form.value?.nhanVienId, (id) => { if (id !== undefined) nvChon.value = id })
/** Chọn NV khác khi lập mới ⇒ điền lại theo gợi ý của NV đó. */
watch(goiY, (g) => {
  if (laSua.value || !g || !form.value || form.value.nhanVienId === nvTuQuery) return
  form.value = apDungGoiY(form.value, g, null)
})
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const ghi = useGhiHopDong()

const soNgayThuViecToiDa = ref<number | null>(null)
/** Khi sửa, gợi ý tính cả chính HĐ nháp này ⇒ chỉ dùng ngưỡng lương tối thiểu, các BR khác để backend kiểm. */
const nguCanh = computed<NguCanhKiemTra>(() => ({ goiY: laSua.value ? null : goiY.value, soNgayThuViecToiDa: soNgayThuViecToiDa.value }))
const traLoai: TraLoaiPhuCap = (id) => dsLoaiPhuCap.value.find((l) => l.id === id)

const loiTai = computed(() => {
  if (!laSua.value) return ''
  if (error.value) return chuanHoaLoi(error.value).message
  if (hopDong.value && hopDong.value.trangThai !== 'NHAP') return t('hopDong.lap.khongSuaDuoc')
  return !loading.value && !hopDong.value ? t('thongBao.E0012') : ''
})
const tieuDe = computed(() => {
  if (laSua.value) return t('hopDong.lap.sua', { so: hopDong.value?.soHopDong ?? '' })
  return t(hdTruocQuery ? 'hopDong.lap.taiKy' : 'hopDong.lap.tao')
})
const veTruoc = computed<RouteLocationRaw>(() => {
  const id = props.id ?? hdTruocQuery
  return id ? { name: 'nhan-su.hop-dong.chi-tiet', params: { id } } : { name: 'nhan-su.hop-dong' }
})
const nhanVienSan = computed(() => {
  const nv = hopDong.value?.nhanVien ?? (nvTuHoSo.value && { id: nvTuHoSo.value.id, hoTen: nvTuHoSo.value.hoTen, maNhanVien: nvTuHoSo.value.maNhanVien, tenBoPhan: nvTuHoSo.value.boPhan.ten })
  return nv ? { value: nv.id, label: `${nv.hoTen} (${nv.maNhanVien})`, moTa: nv.tenBoPhan } : null
})
const soHopDongTruoc = computed(() => hopDong.value?.hopDongTruoc?.soHopDong ?? goiY.value?.hopDongHienHanh?.soHopDong ?? null)
const loiChung = ref('')

async function luu(): Promise<void> {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraHopDong(f, (k) => t(`hopDong.truong.${k}`), nguCanh.value, traLoai)
  if (Object.keys(loiTruong.value).length) return
  try {
    const kq = laSua.value && hopDong.value
      ? await ghi.capNhatAsync(inputCapNhatHopDong(f, traLoai, hopDong.value.id, hopDong.value.rowVersion))
      : await ghi.taoAsync(inputTaoHopDong(f, traLoai))
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N6001', { so: kq.hopDong.soHopDong }))
    for (const ma of kq.canhBao) {
      const maFe = MA_THONG_BAO_THEO_LOI[ma]
      if (maFe) thongBao.canhBao(t(`thongBao.${maFe}` as never))
    }
    void router.push({ name: 'nhan-su.hop-dong.chi-tiet', params: { id: kq.hopDong.id } })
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
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="tieuDe" :mo-ta="t('hopDong.lap.moTa')" :ve-truoc="veTruoc"
    :nhan-quay-lai="t('hopDong.lap.quayLai')" :dang-tai="!form && !loiTai" :dang-luu="ghi.dangLuu.value"
    :loi-chung="loiChung" :loi-tai="loiTai" @luu="luu" @roi-trang="roiTrang"
  >
    <template v-if="form">
      <MucThongTinHopDong
        v-model:form="form" :loi="loi" :goi-y="goiY" :khoa-nhan-vien="laSua || hdTruocQuery !== null"
        :nhan-vien-san="nhanVienSan" :so-hop-dong-truoc="hdTruocQuery ? soHopDongTruoc : null"
        @so-ngay-thu-viec="soNgayThuViecToiDa = $event"
      />
      <MucLuongHopDong
        v-model:form="form" :loi="loi" :goi-y="goiY" :ds-loai-phu-cap="dsLoaiPhuCap" :ngu-canh="nguCanh" :tra-loai="traLoai"
      />
    </template>
    <template #tom-tat>
      <KhungTruocKhiLuu v-if="form" :form="form" :tra-loai="traLoai" :ngu-canh="nguCanh" />
    </template>
  </TrangFormCauHinh>
</template>
