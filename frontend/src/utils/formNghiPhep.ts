import type {
  CachDemNgayNghi,
  DonViNghi,
  LoaiNghi,
  LoaiNghiPhepFieldsFragment,
  LoaiNgayLe,
  LoaiQuyNghi,
  NgayLeFieldsFragment,
  TaoLoaiNghiInput,
  TraLuongNghi,
} from '@/graphql/generated/graphql'
import { docSoThapPhan } from '@/utils/kiemTraForm'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'

/**
 * Form cấu hình nghỉ phép (đợt 4A – FR-NP-01, FR-CH-01, module-4/03 §3.1). Model giữ chuỗi cho ô số; kiểm tra trả
 * mã thông báo (`{ ma, thamSo }`) để dịch ở component. Backend vẫn kiểm lại (CHECK + service).
 */

type TenTruong = (k: string) => string

export const DS_NHOM_NGHI: readonly LoaiNghi[] = [
  'PHEP_NAM', 'NGHI_BU', 'VIEC_RIENG_CO_LUONG', 'OM_DAU', 'THAI_SAN', 'KHONG_LUONG', 'NGHI_LE',
]
export const DS_TRA_LUONG: readonly TraLuongNghi[] = ['DOANH_NGHIEP', 'BAO_HIEM_XA_HOI', 'KHONG_LUONG']
export const DS_DON_VI_NGHI: readonly DonViNghi[] = ['NUA_NGAY', 'NGAY', 'GIO']
export const DS_CACH_DEM: readonly CachDemNgayNghi[] = ['NGAY_LAM_VIEC', 'NGAY_LICH']
export const DS_LOAI_NGAY_LE: readonly LoaiNgayLe[] = ['THEO_LUAT', 'NGHI_BU_LE', 'CONG_TY']

/** Quỹ phù hợp với nhóm: chỉ nhóm phép năm / nghỉ bù trừ quỹ cùng tên. */
export function quyTheoNhom(nhom: LoaiNghi): LoaiQuyNghi | null {
  if (nhom === 'PHEP_NAM') return 'PHEP_NAM'
  if (nhom === 'NGHI_BU') return 'NGHI_BU'
  return null
}

/** Đơn vị được chọn: giờ chỉ với quỹ nghỉ bù. */
export const donViChoPhep = (truQuy: boolean, nhom: LoaiNghi): DonViNghi[] =>
  DS_DON_VI_NGHI.filter((d) => d !== 'GIO' || (truQuy && nhom === 'NGHI_BU'))

// ── Loại nghỉ ──
export interface FormLoaiNghi {
  ma: string; ten: string; nhom: LoaiNghi; traLuong: TraLuongNghi; truQuy: boolean; donViToiThieu: DonViNghi
  gioiHanNgay: string; cachDemNgay: CachDemNgayNghi; canGiayTo: boolean; nguongCap2Ngay: string; thuTu: string
}
export type TruongLoaiNghi = 'ma' | 'ten' | 'gioiHanNgay' | 'nguongCap2Ngay' | 'thuTu' | 'donViToiThieu'

export const formLoaiNghiRong = (): FormLoaiNghi => ({
  ma: '', ten: '', nhom: 'VIEC_RIENG_CO_LUONG', traLuong: 'DOANH_NGHIEP', truQuy: false, donViToiThieu: 'NGAY',
  gioiHanNgay: '', cachDemNgay: 'NGAY_LAM_VIEC', canGiayTo: false, nguongCap2Ngay: '', thuTu: '100',
})

const soThanhChuoi = (v: number | null) => (v == null ? '' : String(v)) // chuỗi chuẩn của WinNumberBox

export const formTuLoaiNghi = (x: LoaiNghiPhepFieldsFragment): FormLoaiNghi => ({
  ma: x.ma, ten: x.ten, nhom: x.nhom, traLuong: x.traLuong, truQuy: x.quyTru != null, donViToiThieu: x.donViToiThieu,
  gioiHanNgay: soThanhChuoi(x.gioiHanNgay), cachDemNgay: x.cachDemNgay, canGiayTo: x.canGiayTo,
  nguongCap2Ngay: soThanhChuoi(x.nguongCap2Ngay), thuTu: String(x.thuTu),
})

const MA_LOAI_NGHI = /^[A-Z0-9_]{2,30}$/

/** Số ngày tùy chọn: > 0 (E6033), bội số 0,5 (E5102). */
function kiemSoNgay(loi: LoiTruong<TruongLoaiNghi>, k: TruongLoaiNghi, chuoi: string): void {
  if (!chuoi.trim()) return
  const so = docSoThapPhan(chuoi)
  if (so === null || so * 2 !== Math.trunc(so * 2)) loi[k] = { ma: 'E5102' }
  else if (so <= 0) loi[k] = { ma: 'E6033' }
}

export function kiemTraLoaiNghi(f: FormLoaiNghi, ten: TenTruong, laSua: boolean): LoiTruong<TruongLoaiNghi> {
  const loi: LoiTruong<TruongLoaiNghi> = {}
  if (!laSua) {
    if (!f.ma.trim()) loi.ma = { ma: 'E0010', thamSo: { truong: ten('ma') } }
    else if (!MA_LOAI_NGHI.test(f.ma.trim().toUpperCase())) loi.ma = { ma: 'E7027' }
  }
  if (!f.ten.trim()) loi.ten = { ma: 'E0010', thamSo: { truong: ten('ten') } }
  kiemSoNgay(loi, 'gioiHanNgay', f.gioiHanNgay)
  kiemSoNgay(loi, 'nguongCap2Ngay', f.nguongCap2Ngay)
  if (!/^\d{1,6}$/.test(f.thuTu.trim())) loi.thuTu = { ma: 'E5102' }
  if (!donViChoPhep(f.truQuy && quyTheoNhom(f.nhom) !== null, f.nhom).includes(f.donViToiThieu))
    loi.donViToiThieu = { ma: 'E7028' }
  return loi
}

export const inputLoaiNghi = (f: FormLoaiNghi): TaoLoaiNghiInput => ({
  ma: f.ma.trim().toUpperCase(),
  ten: f.ten.trim(),
  nhom: f.nhom,
  traLuong: f.traLuong,
  quyTru: f.truQuy ? quyTheoNhom(f.nhom) : null,
  donViToiThieu: f.donViToiThieu,
  gioiHanNgay: docSoThapPhan(f.gioiHanNgay),
  cachDemNgay: f.cachDemNgay,
  canGiayTo: f.canGiayTo,
  nguongCap2Ngay: docSoThapPhan(f.nguongCap2Ngay),
  thuTu: Number(f.thuTu.trim()),
})

// ── Ngày lễ ──
export interface FormNgayLe { ngay: string; ten: string; loai: LoaiNgayLe }
export type TruongNgayLe = 'ngay' | 'ten'

export const formNgayLeRong = (ngay = ''): FormNgayLe => ({ ngay, ten: '', loai: 'THEO_LUAT' })
export const formTuNgayLe = (x: NgayLeFieldsFragment): FormNgayLe => ({ ngay: x.ngay, ten: x.ten, loai: x.loai })

export function kiemTraNgayLe(f: FormNgayLe, ten: TenTruong): LoiTruong<TruongNgayLe> {
  const loi: LoiTruong<TruongNgayLe> = {}
  if (!/^\d{4}-\d{2}-\d{2}$/.test(f.ngay)) loi.ngay = { ma: 'E0010', thamSo: { truong: ten('ngay') } }
  if (!f.ten.trim()) loi.ten = { ma: 'E0010', thamSo: { truong: ten('ten') } }
  return loi
}

/** Thứ trong tuần của `yyyy-MM-dd` (0 = CN) – tính theo UTC để không lệch múi giờ. */
export function thuCuaNgay(ngay: string): number {
  const [y, m, d] = ngay.split('-').map(Number)
  return new Date(Date.UTC(y ?? 1970, (m ?? 1) - 1, d ?? 1)).getUTCDay()
}

/** Cộng ngày cho `yyyy-MM-dd`. */
export function congNgay(ngay: string, soNgay: number): string {
  const [y, m, d] = ngay.split('-').map(Number)
  return new Date(Date.UTC(y ?? 1970, (m ?? 1) - 1, (d ?? 1) + soNgay)).toISOString().slice(0, 10)
}

/** Thứ Hai của tuần chứa `ngay`. */
export const dauTuan = (ngay: string): string => congNgay(ngay, -((thuCuaNgay(ngay) + 6) % 7))
