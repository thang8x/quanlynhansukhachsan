<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'
import { WinCard, WinDialog } from '@/components/ui'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import KhoiFormDonNghi from '@/components/don-tu/don/FormDonNghi.vue'
import XemTruocDonNghi from '@/components/don-tu/don/XemTruocDonNghi.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useLoaiNghi } from '@/composables/useCauHinhNghiPhep'
import { useThaoTacDon, useXemTruocDonNghi } from '@/composables/useDonNghi'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useMoTaDon } from '@/composables/useMoTaDon'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { dinhDangNgay, dinhDangSo, sangLocalDate } from '@/utils/dinhDang'
import { laCanhBaoDon } from '@/utils/donNghi'
import {
  duDeXemTruoc, formDonNghiRong, kiemTraDonNghi, sangInputGui, sangInputXemTruoc, type FormDonNghi, type TruongDonNghi,
} from '@/utils/formDonNghi'
import { chuanHoaLoi } from '@/utils/loi'

/**
 * Gửi đơn nghỉ (F4C.1 – module-4/05 §3.2). Hai route dùng chung: `ca-nhan.don.nghi-phep.tao` (cho chính mình) và
 * `don-tu.nghi-phep.tao` (đơn hộ – chọn NV; BE yêu cầu `DON.TAO` toàn khách sạn). `?tu=` / `?nv=` điền sẵn (từ lịch).
 * Xem trước gọi `tinhSoNgayNghi` (300 ms); còn lỗi ⇒ khóa nút gửi. Có cảnh báo ⇒ hỏi Q7001 trước khi gửi.
 */
const MA_LOI_THEO_TRUONG: Record<string, TruongDonNghi> = {
  LY_DO_BAT_BUOC: 'lyDo', DON_VI_NGHI_KHONG_HOP_LE: 'tuNgay', KHONG_CO_NGAY_NGHI: 'tuNgay', DON_NGHI_TRUNG_NGAY: 'tuNgay',
  VUOT_GIOI_HAN_LOAI_NGHI: 'denNgay', LOAI_NGHI_NGUNG_SU_DUNG: 'loaiNghiPhepId', SO_DU_PHEP_KHONG_DU: 'loaiNghiPhepId',
  SO_DU_NGHI_BU_KHONG_DU: 'soGio', KY_DON_TU_DA_CHOT: 'tuNgay',
}
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const { khoang } = useMoTaDon()
const homNay = sangLocalDate(new Date())
const donHo = computed(() => route.name === 'don-tu.nghi-phep.tao')
const tuQuery = typeof route.query.tu === 'string' && /^\d{4}-\d{2}-\d{2}$/.test(route.query.tu) ? route.query.tu : homNay
const nvQuery = Number(route.query.nv)
const veTruoc = computed(() => (donHo.value ? { name: 'don-tu.nghi-phep' } : { name: 'ca-nhan.don', query: { tab: 'nghi-phep' } }))

const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormDonNghi, TruongDonNghi>(() =>
  formDonNghiRong(tuQuery, donHo.value && nvQuery > 0 ? nvQuery : null))
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const tep = ref<File[]>([])
const { danhSach: tatCaLoai } = useLoaiNghi(false)
const dsLoai = computed(() => tatCaLoai.value.filter((l) => l.dangSuDung && l.nhom !== 'NGHI_LE'))
const donVi = computed(() => dsLoai.value.find((l) => l.id === form.value?.loaiNghiPhepId)?.donViToiThieu ?? null)
const thaoTac = useThaoTacDon()

const duDuLieu = computed(() => !!form.value && duDeXemTruoc(form.value, donVi.value) && (!donHo.value || form.value.nhanVienId != null))
const { xemTruoc, dangTinh } = useXemTruocDonNghi(() => (duDuLieu.value && form.value ? sangInputXemTruoc(form.value, donVi.value) : null))
const khoaGui = computed(() => !duDuLieu.value || dangTinh.value || (xemTruoc.value?.loi.length ?? 0) > 0)
const hoiTo = computed(() => !!form.value?.tuNgay && form.value.tuNgay < homNay)
const canhBao = computed(() => (xemTruoc.value?.canhBao ?? []).filter(laCanhBaoDon).map((ma) => t(`thongBao.${ma}`)))
const loiChung = ref('')
const moXacNhan = ref(false)

function luu(): void {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraDonNghi(f, (k) => t(`donTu.truong.${k}`), { donVi: donVi.value, canNhanVien: donHo.value, homNay })
  if (Object.keys(loiTruong.value).length || khoaGui.value) return
  if (canhBao.value.length) moXacNhan.value = true
  else void gui()
}

async function gui(): Promise<void> {
  const f = form.value
  if (!f) return
  try {
    const kq = await thaoTac.guiAsync(sangInputGui(f, donVi.value, tep.value[0] ?? null))
    moXacNhan.value = false
    daLuu()
    boQua()
    const d = kq.don
    thongBao.thanhCong(t('thongBao.N7001', { loai: d.loaiNghiPhep.ten, tu: dinhDangNgay(d.tuNgay), den: dinhDangNgay(d.denNgay) }))
    for (const ma of kq.canhBao.filter((m) => m === 'W7007')) thongBao.canhBao(t(`thongBao.${ma}`))
    void router.push(donHo.value ? { name: 'don-tu.nghi-phep.chi-tiet', params: { id: d.id } } : veTruoc.value)
  } catch (e) {
    moXacNhan.value = false
    const l = chuanHoaLoi(e)
    const truong = MA_LOI_THEO_TRUONG[l.ma]
    if (truong && l.maThongBao) loiTruong.value = { [truong]: { ma: l.maThongBao } }
    else loiChung.value = l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="donHo ? t('donTu.form.tieuDeHo') : t('donTu.form.tieuDe')"
    :mo-ta="donHo ? t('donTu.form.moTaHo') : t('donTu.form.moTa')" :ve-truoc="veTruoc" :nhan-quay-lai="t('donTu.chiTiet.quayLai')"
    :dang-tai="!form" :dang-luu="thaoTac.dangLuu.value" :loi-chung="loiChung" :nhan-luu="t('donTu.form.gui')" :khoa-luu="khoaGui"
    @luu="luu" @roi-trang="roiTrang"
  >
    <WinCard v-if="form">
      <KhoiFormDonNghi v-model:form="form" v-model:tep="tep" :ds-loai="dsLoai" :don-ho="donHo" :loi="loi" :hoi-to="hoiTo" />
    </WinCard>
    <XemTruocDonNghi :xem-truoc="xemTruoc" :dang-tinh="dangTinh" :du-du-lieu="duDuLieu" />
    <template #tom-tat>
      <p v-if="form && duDuLieu" class="text-sm text-fg">{{ khoang(form) }}</p>
      <p v-if="xemTruoc && !xemTruoc.loi.length" class="text-sm font-semibold tabular-nums text-fg">
        {{ t('donTu.xemTruoc.tong', { n: xemTruoc.tongGio != null ? t('donTu.donViSo.gio', { n: dinhDangSo(xemTruoc.tongGio) }) : t('donTu.donViSo.ngay', { n: dinhDangSo(xemTruoc.tongNgay) }) }) }}
      </p>
      <p class="text-sm text-fg-muted">{{ t('donTu.form.goiYGiayTo') }}</p>
    </template>
  </TrangFormCauHinh>

  <WinDialog
    v-model:open="moXacNhan" :title="t('donTu.form.tieuDe')" :message="t('thongBao.Q7001', { canhBao: canhBao.join(' ') })"
    :confirm-text="t('donTu.form.gui')" :cancel-text="t('chung.huy')" :loading="thaoTac.dangLuu.value" @confirm="gui"
  />
</template>
