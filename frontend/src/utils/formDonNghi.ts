import type { BuoiNghi, DonViNghi, GuiDonNghiPhepInput, TinhSoNgayNghiInput } from '@/graphql/generated/graphql'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'

/**
 * Form gửi / đổi thời gian đơn nghỉ (đợt 4C – module-4/02 §4.2, 05 §3.2). Model giữ chuỗi; backend kiểm lại toàn bộ
 * (đơn vị, trùng ngày, số dư, kỳ chốt…). Phía client chỉ kiểm phần chắc chắn sai để phản hồi nhanh.
 */

export interface FormDonNghi {
  nhanVienId: number | null
  loaiNghiPhepId: number | null
  tuNgay: string
  denNgay: string
  buoiBatDau: BuoiNghi
  buoiKetThuc: BuoiNghi
  soGio: string
  lyDo: string
}
export type TruongDonNghi = 'nhanVienId' | 'loaiNghiPhepId' | 'tuNgay' | 'denNgay' | 'buoiBatDau' | 'buoiKetThuc' | 'soGio' | 'lyDo'

export const formDonNghiRong = (ngay: string, nhanVienId: number | null = null): FormDonNghi => ({
  nhanVienId, loaiNghiPhepId: null, tuNgay: ngay, denNgay: ngay, buoiBatDau: 'CA_NGAY', buoiKetThuc: 'CA_NGAY', soGio: '', lyDo: '',
})

/** Buổi được chọn ở đầu / cuối theo đơn vị loại nghỉ (BR đơn vị – 02 §4.2 bước 3). */
export function buoiChoPhep(donVi: DonViNghi | null | undefined, motNgay: boolean, dau: boolean): BuoiNghi[] {
  if (donVi !== 'NUA_NGAY') return ['CA_NGAY']
  if (motNgay) return ['CA_NGAY', 'SANG', 'CHIEU']
  return dau ? ['CA_NGAY', 'CHIEU'] : ['CA_NGAY', 'SANG']
}

/** Chỉnh buổi về giá trị hợp lệ khi đổi loại / ngày (một ngày nửa buổi ⇒ cuối = đầu). */
export function chuanHoaBuoi(f: FormDonNghi, donVi: DonViNghi | null | undefined): Pick<FormDonNghi, 'buoiBatDau' | 'buoiKetThuc'> {
  const motNgay = f.tuNgay !== '' && f.tuNgay === f.denNgay
  const dau = buoiChoPhep(donVi, motNgay, true).includes(f.buoiBatDau) ? f.buoiBatDau : 'CA_NGAY'
  if (motNgay && donVi === 'NUA_NGAY') return { buoiBatDau: dau, buoiKetThuc: dau }
  const cuoi = buoiChoPhep(donVi, motNgay, false).includes(f.buoiKetThuc) ? f.buoiKetThuc : 'CA_NGAY'
  return { buoiBatDau: dau, buoiKetThuc: cuoi }
}

/** Số giờ > 0, bội số 0,5 (chuỗi chuẩn của WinNumberBox "4.5"). */
export function docSoGio(chuoi: string): number | null {
  const s = chuoi.trim()
  if (!/^\d{1,3}(\.\d)?$/.test(s)) return null
  const so = Number(s)
  return so > 0 && (so * 2) % 1 === 0 ? so : null
}

export interface TuyChonKiemTra {
  donVi: DonViNghi | null | undefined
  canNhanVien: boolean
  /** Ngày bắt đầu trước hôm nay ⇒ lý do bắt buộc (E7026, 02 §4.2 bước 8). */
  homNay: string
}

export function kiemTraDonNghi(f: FormDonNghi, ten: (k: string) => string, tc: TuyChonKiemTra): LoiTruong<TruongDonNghi> {
  const loi: LoiTruong<TruongDonNghi> = {}
  const batBuoc = (k: TruongDonNghi) => ({ ma: 'E0010', thamSo: { truong: ten(k) } })
  if (tc.canNhanVien && f.nhanVienId == null) loi.nhanVienId = batBuoc('nhanVienId')
  if (f.loaiNghiPhepId == null) loi.loaiNghiPhepId = batBuoc('loaiNghiPhepId')
  if (!f.tuNgay) loi.tuNgay = batBuoc('tuNgay')
  if (!f.denNgay) loi.denNgay = batBuoc('denNgay')
  else if (f.tuNgay && f.denNgay < f.tuNgay) loi.denNgay = { ma: 'E0011' }
  if (tc.donVi === 'GIO') {
    if (!f.soGio.trim()) loi.soGio = batBuoc('soGio')
    else if (docSoGio(f.soGio) === null) loi.soGio = { ma: 'E7009' }
  }
  if (f.tuNgay && f.tuNgay < tc.homNay && !f.lyDo.trim()) loi.lyDo = { ma: 'E7026' }
  return loi
}

/** Đủ dữ liệu để gọi xem trước (không cần lý do). */
export function duDeXemTruoc(f: FormDonNghi, donVi: DonViNghi | null | undefined): boolean {
  if (f.loaiNghiPhepId == null || !f.tuNgay || !f.denNgay || f.denNgay < f.tuNgay) return false
  return donVi !== 'GIO' || docSoGio(f.soGio) !== null
}

export function sangInputXemTruoc(f: FormDonNghi, donVi: DonViNghi | null | undefined, donTuId: number | null = null): TinhSoNgayNghiInput {
  return {
    donTuId,
    nhanVienId: f.nhanVienId,
    loaiNghiPhepId: f.loaiNghiPhepId ?? 0,
    tuNgay: f.tuNgay,
    denNgay: f.denNgay,
    buoiBatDau: f.buoiBatDau,
    buoiKetThuc: f.buoiKetThuc,
    soGio: donVi === 'GIO' ? docSoGio(f.soGio) : null,
  }
}

export function sangInputGui(f: FormDonNghi, donVi: DonViNghi | null | undefined, taiLieu: File | null): GuiDonNghiPhepInput {
  const { donTuId: _bo, ...xt } = sangInputXemTruoc(f, donVi)
  return { ...xt, lyDo: f.lyDo.trim() || null, taiLieu }
}
