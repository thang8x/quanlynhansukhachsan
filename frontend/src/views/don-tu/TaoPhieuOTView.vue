<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter, useRoute } from 'vue-router'
import { WinCard } from '@/components/ui'
import TrangFormCauHinh from '@/components/hop-dong/cau-hinh/TrangFormCauHinh.vue'
import KhoiFormPhieuOT from '@/components/don-tu/tang-ca/FormPhieuOT.vue'
import XemTruocPhieuOT from '@/components/don-tu/tang-ca/XemTruocPhieuOT.vue'
import { useBanNhapForm } from '@/composables/useBanNhapForm'
import { useHoiKhiRoiTrang } from '@/composables/useHoiKhiRoiTrang'
import { useThaoTacPhieuOT, useXemTruocPhieuOT } from '@/composables/usePhieuOT'
import { useThongBaoStore } from '@/stores/useThongBaoStore'
import { useXacThucStore } from '@/stores/useXacThucStore'
import { dinhDangSo, sangLocalDate } from '@/utils/dinhDang'
import {
  duDeXemTruocOT, formPhieuOTRong, kiemTraPhieuOT, sangInputTaoOT, sangInputXemTruocOT, soGioKhoang, type FormPhieuOT,
  type TruongPhieuOT,
} from '@/utils/formPhieuOT'
import { chuanHoaLoi } from '@/utils/loi'
import { laCanhBaoOT } from '@/utils/phieuOT'

/**
 * Lập phiếu tăng ca (F4D.1 – module-4/05 §3.4). Hai route dùng chung: `don-tu.tang-ca.tao` (TBP / HR lập cho nhiều NV
 * trong phạm vi `DON.TAO`) và `ca-nhan.don.tang-ca.tao` (NV tự đăng ký – NV khóa là chính mình).
 * Xem trước gọi `xemTruocPhieuOT` (300 ms); còn NV lỗi ⇒ khóa nút. Backend kiểm lại và không lưu phiếu nào nếu có lỗi.
 */
const MA_LOI_THEO_TRUONG: Record<string, TruongPhieuOT> = {
  PHIEU_OT_QUA_HAN_LAP: 'ngayOT', KY_DON_TU_DA_CHOT: 'ngayOT', KHOANG_OT_KHONG_HOP_LE: 'gioKetThuc', OT_VUOT_TRAN_NGAY: 'gioKetThuc',
}
const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const thongBao = useThongBaoStore()
const xacThuc = useXacThucStore()
const caNhan = computed(() => route.name === 'ca-nhan.don.tang-ca.tao')
const banThan = xacThuc.nguoiDung?.nhanVienId ?? null
const veTruoc = computed(() => (caNhan.value ? { name: 'ca-nhan.don', query: { tab: 'tang-ca' } } : { name: 'don-tu.tang-ca' }))

const { form, daDoi, loiTruong, loi, daLuu } = useBanNhapForm<FormPhieuOT, TruongPhieuOT>(() =>
  formPhieuOTRong(sangLocalDate(new Date()), caNhan.value && banThan ? [banThan] : []))
const { moRoiTrang, roiTrang, boQua } = useHoiKhiRoiTrang(daDoi)
const tenNhanVien = ref<Record<number, string>>(banThan && xacThuc.nguoiDung ? { [banThan]: xacThuc.nguoiDung.hoTen } : {})
const thaoTac = useThaoTacPhieuOT()

const duDuLieu = computed(() => !!form.value && duDeXemTruocOT(form.value))
const { xemTruoc, dangTinh } = useXemTruocPhieuOT(() => (duDuLieu.value && form.value ? sangInputXemTruocOT(form.value) : null))
const coLoiXemTruoc = computed(() => xemTruoc.value.some((x) => x.loi.length > 0))
const khoaGui = computed(() => !duDuLieu.value || dangTinh.value || coLoiXemTruoc.value)
const loiChung = ref('')

async function luu(): Promise<void> {
  const f = form.value
  if (!f) return
  loiChung.value = ''
  loiTruong.value = kiemTraPhieuOT(f, (k) => t(`tangCa.truong.${k}`), { canNhanVien: true })
  if (Object.keys(loiTruong.value).length || khoaGui.value) return
  try {
    const kq = await thaoTac.taoAsync(sangInputTaoOT(f))
    daLuu()
    boQua()
    thongBao.thanhCong(t('thongBao.N7007', { n: kq.phieu.length }))
    for (const ma of new Set(kq.canhBao.filter(laCanhBaoOT))) thongBao.canhBao(t(`thongBao.${ma}`))
    const motPhieu = kq.phieu.length === 1 ? kq.phieu[0] : undefined
    void router.push(!caNhan.value && motPhieu ? { name: 'don-tu.tang-ca.chi-tiet', params: { id: motPhieu.id } } : veTruoc.value)
  } catch (e) {
    const l = chuanHoaLoi(e)
    const truong = MA_LOI_THEO_TRUONG[l.ma]
    if (truong && l.maThongBao && !l.chiTiet.length) loiTruong.value = { [truong]: { ma: l.maThongBao } }
    else loiChung.value = l.chiTiet.length ? `${l.message} (${l.chiTiet.join(', ')})` : l.message
  }
}
</script>

<template>
  <TrangFormCauHinh
    v-model:mo-roi-trang="moRoiTrang" :tieu-de="caNhan ? t('tangCa.form.tieuDeCaNhan') : t('tangCa.form.tieuDe')"
    :mo-ta="caNhan ? t('tangCa.form.moTaCaNhan') : t('tangCa.form.moTa')" :ve-truoc="veTruoc" :nhan-quay-lai="t('donTu.chiTiet.quayLai')"
    :dang-tai="!form" :dang-luu="thaoTac.dangLuu.value" :loi-chung="loiChung"
    :nhan-luu="caNhan ? t('tangCa.form.dangKy') : t('tangCa.form.lap')" :khoa-luu="khoaGui" @luu="luu" @roi-trang="roiTrang"
  >
    <WinCard v-if="form">
      <KhoiFormPhieuOT v-model:form="form" v-model:ten-nhan-vien="tenNhanVien" :ca-nhan="caNhan" :loi="loi" />
    </WinCard>
    <XemTruocPhieuOT
      v-if="form" :xem-truoc="xemTruoc" :dang-tinh="dangTinh" :du-du-lieu="duDuLieu" :ten-nhan-vien="tenNhanVien" :ngay-o-t="form.ngayOT"
    />
    <template #tom-tat>
      <template v-if="form">
        <p class="text-sm text-fg">{{ t('tangCa.form.daChon', { n: form.nhanVienIds.length }) }}</p>
        <p v-if="soGioKhoang(form.gioBatDau, form.gioKetThuc)" class="text-sm font-semibold tabular-nums text-fg">
          {{ t('tangCa.form.doDai', { n: dinhDangSo(soGioKhoang(form.gioBatDau, form.gioKetThuc)) }) }}
        </p>
        <p class="text-sm text-fg-muted">{{ t(`tangCa.hinhThucBu.${form.hinhThucBu}`) }}</p>
      </template>
    </template>
  </TrangFormCauHinh>
</template>
