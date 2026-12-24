import { computed, ref, toValue, watch, type MaybeRefOrGetter } from 'vue'
import { useI18n } from 'vue-i18n'
import { useLuaChonDanhMuc, useQuocTichVietNam } from '@/composables/useDanhMuc'
import { useGhiHoSo } from '@/composables/useHoSoTuyenDung'
import type { ChiTietHoSoQuery } from '@/graphql/generated/graphql'
import { sangLocalDate } from '@/utils/dinhDang'
import { formHoSoRong, kiemTraHoSo, thongTinUngVien, type FormHoSo, type TruongHoSo } from '@/utils/formHoSoTuyenDung'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'

export type HoSoChiTiet = NonNullable<ChiTietHoSoQuery['chiTietHoSoTuyenDung']>

/** Chuyển hồ sơ đã có sang form sửa (CCCD chỉ có khi người xem là HR – thông tin nhận việc). */
export function formTuHoSo(h: HoSoChiTiet): FormHoSo {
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

/**
 * Trạng thái + lưu form hồ sơ ứng viên (trang tạo / sửa – F2E.2). `hoSo` null ⇒ tạo mới (phiếu mặc định từ URL).
 * `daDoi` so với bản chụp lúc mở – dùng để hỏi trước khi rời trang.
 */
export function useFormHoSo(
  hoSo: MaybeRefOrGetter<HoSoChiTiet | null>, phieuMacDinh: MaybeRefOrGetter<number | null>, laSua: MaybeRefOrGetter<boolean>,
) {
  const { t } = useI18n()
  const { dangLuu, taoAsync, capNhatAsync } = useGhiHoSo()
  const homNay = sangLocalDate(new Date())
  const { danhSach: dsNguon } = useLuaChonDanhMuc('NGUON_TUYEN_DUNG')
  const { id: vietNam } = useQuocTichVietNam()

  const form = ref<FormHoSo>(formHoSoRong(homNay))
  const banGoc = ref('')
  const loiTruong = ref<LoiTruong<TruongHoSo>>({})
  const daKhoiTao = ref(false)
  const daDoi = computed(() => daKhoiTao.value && JSON.stringify(form.value) !== banGoc.value)

  /** Khởi tạo một lần khi dữ liệu nguồn sẵn sàng (sửa: hồ sơ tải xong; tạo: ngay, phiếu mặc định từ URL). */
  watch(() => toValue(hoSo), (h) => {
    if (daKhoiTao.value) return
    if (h) form.value = formTuHoSo(h)
    else if (toValue(laSua)) return
    else {
      form.value = formHoSoRong(homNay)
      form.value.phieuNhuCauTuyenDungId = toValue(phieuMacDinh)
    }
    banGoc.value = JSON.stringify(form.value)
    daKhoiTao.value = true
  }, { immediate: true })

  /** Tạo mới: quốc tịch mặc định Việt Nam khi danh mục tải xong (không tính là "đã sửa"). */
  watch([vietNam, daKhoiTao], ([vn, xong]) => {
    if (!xong || toValue(laSua) || vn === null || form.value.quocTichId !== null) return
    const chuaSua = !daDoi.value
    form.value.quocTichId = vn
    if (chuaSua) banGoc.value = JSON.stringify(form.value)
  }, { immediate: true })

  /** Nguồn "Giới thiệu nội bộ" (mã hệ thống) bắt buộc chọn người giới thiệu. */
  const laGioiThieu = computed(() => dsNguon.value.find((d) => d.id === form.value.nguonUngTuyenId)?.ma === 'GIOI_THIEU_NOI_BO')
  const loi = computed(() => {
    const kq: Partial<Record<TruongHoSo, string>> = {}
    for (const [k, v] of Object.entries(loiTruong.value)) if (v) kq[k as TruongHoSo] = t(`thongBao.${v.ma}` as never, v.thamSo ?? {})
    return kq
  })

  /** Kiểm tra rồi lưu; trả `{ id, maHoSo }` (sửa ⇒ mã cũ) hoặc null khi form còn lỗi. Lỗi backend ném `LoiUngDung`. */
  async function luuAsync(): Promise<{ id: number; maHoSo: string } | null> {
    loiTruong.value = kiemTraHoSo(form.value, (k) => t(`tuyenDung.hoSo.truong.${k}` as never), homNay, laGioiThieu.value)
    if (Object.keys(loiTruong.value).length > 0) return null
    const h = toValue(hoSo)
    const thongTin = thongTinUngVien(form.value, laGioiThieu.value)
    const kq = h
      ? { ...(await capNhatAsync({ ...thongTin, id: h.id, rowVersion: h.rowVersion })), maHoSo: h.maHoSo }
      : await taoAsync({ ...thongTin, phieuNhuCauTuyenDungId: form.value.phieuNhuCauTuyenDungId as number })
    banGoc.value = JSON.stringify(form.value)
    return { id: kq.id, maHoSo: kq.maHoSo }
  }

  return { form, loi, laGioiThieu, daDoi, dangLuu, homNay, luuAsync }
}
