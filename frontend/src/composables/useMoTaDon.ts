import { useI18n } from 'vue-i18n'
import type { BuoiNghi } from '@/graphql/generated/graphql'
import { dinhDangNgay, dinhDangSo } from '@/utils/dinhDang'
import { coBuoi, thuCuaNgay } from '@/utils/donNghi'

/** Chuỗi mô tả đơn dùng chung (khoảng ngày + buổi, số lượng ngày / giờ) – dịch theo ngôn ngữ hiện tại. */

interface KhoangCoBuoi {
  tuNgay: string
  denNgay: string
  buoiBatDau: BuoiNghi
  buoiKetThuc: BuoiNghi
}

export function useMoTaDon() {
  const { t } = useI18n()

  const ngayCoThu = (ngay: string) => `${t(`nghiPhep.thu.${thuCuaNgay(ngay)}` as never)} ${dinhDangNgay(ngay).slice(0, 5)}`
  const buoi = (b: BuoiNghi) => (coBuoi(b) ? ` (${t(`donTu.buoiNgan.${b}` as never)})` : '')

  /** "T2 08/03 (chiều) – T4 10/03" hoặc "T2 08/03 (sáng)" khi một ngày. */
  function khoang(d: KhoangCoBuoi): string {
    if (d.tuNgay === d.denNgay) return `${ngayCoThu(d.tuNgay)}${buoi(d.buoiBatDau)}`
    return `${ngayCoThu(d.tuNgay)}${buoi(d.buoiBatDau)} – ${ngayCoThu(d.denNgay)}${buoi(d.buoiKetThuc)}`
  }

  /** Số ngày, kèm số giờ khi là nghỉ bù. */
  function soLuong(d: { soNgay: number; soGio?: number | null }): string {
    return d.soGio != null ? t('donTu.donViSo.gio', { n: dinhDangSo(d.soGio) }) : t('donTu.donViSo.ngay', { n: dinhDangSo(d.soNgay) })
  }

  return { khoang, soLuong, ngayCoThu }
}
