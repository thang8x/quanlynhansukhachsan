import type { RouteLocationRaw } from 'vue-router'
import type {
  DongBangCongFieldsFragment, TrangThaiBangCong, TrangThaiBangCongKyFieldsFragment, TrangThaiKyLuong,
} from '@/graphql/generated/graphql'
import type { StatusVariant } from '@/types/ui'
import { dinhDangSo } from '@/utils/dinhDang'
import type { Ky } from '@/utils/kyDonTu'

/** Logic thuần của màn hình Bảng công tháng (module-5/05 §3.10). */

export type DieuKien = TrangThaiBangCongKyFieldsFragment['dieuKienChot'][number]
type CotSo = { [K in keyof DongBangCongFieldsFragment]: DongBangCongFieldsFragment[K] extends number ? K : never }[keyof DongBangCongFieldsFragment]

export interface NhomCot { khoa: 'cong' | 'gio' | 'ot'; cot: readonly CotSo[] }

/** Nhóm cột bảng chi tiết: "Công" / "Giờ" / "OT" (thứ tự 05 §3.10). */
export const NHOM_COT: readonly NhomCot[] = [
  {
    khoa: 'cong',
    cot: ['congChuan', 'congThucTe', 'congPhepNam', 'congNghiBu', 'congNghiLe', 'congViecRiengCoLuong', 'congKhongLuong',
      'congOmDauThaiSan', 'congVangKhongPhep'],
  },
  { khoa: 'gio', cot: ['tongPhutDiMuon', 'tongPhutVeSom', 'gioLamThucTe', 'gioDem'] },
  { khoa: 'ot', cot: ['gioOT150', 'gioOT200', 'gioOT300', 'gioOTDem', 'gioOTPhatSinhChuaPhieu'] },
]

export const BIEN_THE_KY: Readonly<Record<TrangThaiKyLuong, StatusVariant>> = { MO: 'info', DA_CHOT_CONG: 'success', DA_KHOA: 'neutral' }
export const BIEN_THE_DONG: Readonly<Record<TrangThaiBangCong, StatusVariant>> = { NHAP: 'neutral', DA_XAC_NHAN: 'info', DA_CHOT: 'success' }

/** Số 0 hiện "·" cho dễ quét bảng. */
export function soHoacCham(v: number): string {
  return v === 0 ? '·' : dinhDangSo(v)
}

/** Điều kiện chưa đạt và chặn chốt. */
export function dieuKienChan(ds: readonly DieuKien[]): DieuKien[] {
  return ds.filter((x) => !x.dat && x.chan)
}

/** Điều kiện chưa đạt nhưng chỉ là cảnh báo (cần xác nhận Q8002 khi chốt). */
export function dieuKienCanhBao(ds: readonly DieuKien[]): DieuKien[] {
  return ds.filter((x) => !x.dat && !x.chan)
}

/** Quá hạn xác nhận mà còn bộ phận chưa xác nhận ⇒ chốt phải có lý do (E7026). */
export function canLyDoChot(k: TrangThaiBangCongKyFieldsFragment | null, homNay: string): boolean {
  if (!k?.hanXacNhan || homNay <= k.hanXacNhan) return false
  return k.boPhan.some((b) => !b.daXacNhan)
}

/** Khóa i18n cho mã điều kiện / đối soát (`DS-01` ⇒ `DS01`). */
export function khoaMa(ma: string): string {
  return ma.replace('-', '')
}

/** Tách `chiTiet` của E8054 dạng `DS-0x:n`. Sai dạng ⇒ null. */
export function tachChiTietDoiSoat(s: string): { ma: string; soLuong: number } | null {
  const m = /^(DS-\d{2}):(\d+)$/.exec(s)
  return m ? { ma: m[1]!, soLuong: Number(m[2]) } : null
}

/** Nơi xử lý một điều kiện chốt; `'doi-soat'` = chuyển tab đối soát, null = xử lý ngay trên trang. */
export function noiXuLyDieuKien(ma: string): RouteLocationRaw | 'doi-soat' | null {
  if (ma.startsWith('DS-')) return 'doi-soat'
  switch (ma) {
    case 'E7021': return { name: 'don-tu.duyet' }
    case 'E8050': return { name: 'don-tu.duyet', query: { loai: 'doi-ca' } }
    case 'W8055': return { name: 'don-tu.tang-ca' }
    case 'W7004': return { name: 'don-tu.nghi-phep' }
    default: return null
  }
}

/** Kỳ của mục hàng chờ bảng công: `ngayGui` = ngày cuối kỳ (ISO). */
export function kyTuNgay(ngay: string): Ky | null {
  const m = /^(\d{4})-(\d{2})/.exec(ngay)
  return m ? { nam: Number(m[1]), thang: Number(m[2]) } : null
}
