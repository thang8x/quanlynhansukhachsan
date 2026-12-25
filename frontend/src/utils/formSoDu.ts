import type {
  DieuChinhSoDuNghiInput,
  LoaiButToanNghi,
  LoaiQuyNghi,
  SoDuNghiFieldsFragment,
  TrangThaiKyPhep,
} from '@/graphql/generated/graphql'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'

/**
 * Logic thuần đợt 4B: form điều chỉnh số dư, đọc lỗi nhập đầu kỳ, thao tác được phép theo trạng thái kỳ phép năm
 * (module-4/02 §3.1, §9; 05 §3.6, §3.10). Backend vẫn kiểm lại toàn bộ.
 */

type TenTruong = (k: string) => string

export const DS_LOAI_QUY: readonly LoaiQuyNghi[] = ['PHEP_NAM', 'NGHI_BU']

/** Bút toán làm giảm số dư (hiển thị dấu âm). Số lượng từ backend đã mang dấu – dùng để tô màu. */
export const laButToanGiam = (loai: LoaiButToanNghi, soLuong: number): boolean =>
  soLuong < 0 || loai === 'TAM_GIU' || loai === 'TRU'

// ── Điều chỉnh số dư ──
export interface FormDieuChinh {
  nhanVienId: number | null
  loaiQuy: LoaiQuyNghi
  soLuong: string
  namPhep: string
  ngayHieuLuc: string
  ngayHetHan: string
  lyDo: string
}
export type TruongDieuChinh = 'nhanVienId' | 'soLuong' | 'namPhep' | 'ngayHieuLuc' | 'ngayHetHan' | 'lyDo'

export const formDieuChinhRong = (homNay: string, nhanVienId: number | null = null): FormDieuChinh => ({
  nhanVienId, loaiQuy: 'PHEP_NAM', soLuong: '', namPhep: homNay.slice(0, 4), ngayHieuLuc: homNay, ngayHetHan: '', lyDo: '',
})

/** Số khác 0, tối đa 2 chữ số thập phân (chuỗi chuẩn của WinNumberBox: "-1.5"). */
export function docSoLuong(chuoi: string): number | null {
  const s = chuoi.trim()
  if (!/^-?\d{1,6}(\.\d{1,2})?$/.test(s)) return null
  const so = Number(s)
  return so === 0 ? null : so
}

export function kiemTraDieuChinh(f: FormDieuChinh, ten: TenTruong): LoiTruong<TruongDieuChinh> {
  const loi: LoiTruong<TruongDieuChinh> = {}
  const batBuoc = (k: TruongDieuChinh) => ({ ma: 'E0010', thamSo: { truong: ten(k) } })
  if (f.nhanVienId == null) loi.nhanVienId = batBuoc('nhanVienId')
  if (!f.soLuong.trim()) loi.soLuong = batBuoc('soLuong')
  else if (docSoLuong(f.soLuong) === null) loi.soLuong = { ma: 'E5102' }
  if (f.loaiQuy === 'PHEP_NAM') {
    if (!f.namPhep.trim()) loi.namPhep = batBuoc('namPhep')
    else if (!/^(19|20)\d{2}$/.test(f.namPhep.trim())) loi.namPhep = { ma: 'E5102' }
  }
  if (!f.ngayHieuLuc) loi.ngayHieuLuc = batBuoc('ngayHieuLuc')
  if (f.loaiQuy === 'NGHI_BU' && f.ngayHetHan && f.ngayHieuLuc && f.ngayHetHan < f.ngayHieuLuc) loi.ngayHetHan = { ma: 'E0011' }
  if (!f.lyDo.trim()) loi.lyDo = { ma: 'E7026' }
  return loi
}

export function inputDieuChinh(f: FormDieuChinh): DieuChinhSoDuNghiInput {
  const laPhep = f.loaiQuy === 'PHEP_NAM'
  return {
    nhanVienId: f.nhanVienId ?? 0,
    loaiQuy: f.loaiQuy,
    soLuong: docSoLuong(f.soLuong) ?? 0,
    namPhep: laPhep ? Number(f.namPhep.trim()) : null,
    ngayHieuLuc: f.ngayHieuLuc,
    ngayHetHan: !laPhep && f.ngayHetHan ? f.ngayHetHan : null,
    lyDo: f.lyDo.trim(),
  }
}

/** Số dư quỹ đang điều chỉnh trước / sau (để xem trước trong form); null khi chưa có số liệu. */
export function soDuTruocSau(soDu: SoDuNghiFieldsFragment | null, f: FormDieuChinh): { truoc: number; sau: number | null } | null {
  if (!soDu) return null
  const truoc = f.loaiQuy === 'PHEP_NAM' ? soDu.conLai : soDu.nghiBuConLai
  const so = docSoLuong(f.soLuong)
  return { truoc, sau: so === null ? null : Math.round((truoc + so) * 100) / 100 }
}

// ── Nhập đầu kỳ ──
export interface DongLoiNhap { dong: number; ma: string }

/** Đọc `chiTiet` của E7024 ("dòng: MÃ"); dòng 0 = lỗi cấp tệp. Mục không đúng dạng bị bỏ qua. */
export function docLoiNhap(chiTiet: readonly string[]): DongLoiNhap[] {
  const kq: DongLoiNhap[] = []
  for (const muc of chiTiet) {
    const m = /^(\d+):\s*([A-Z_]+)$/.exec(muc.trim())
    if (m?.[1] && m[2]) kq.push({ dong: Number(m[1]), ma: m[2] })
  }
  return kq
}

// ── Kỳ phép năm ──
export interface KyPhepToiThieu { nam: number; trangThai: TrangThaiKyPhep; hanTon: string }
export interface ThaoTacKyPhep { chotNam: boolean; chotTon: boolean; moLai: boolean; suaHanTon: boolean }

/**
 * Nút được bật theo trạng thái + ngày (backend vẫn chặn: E7029, E7032, E7005):
 * chốt năm sau 31/12/N khi Mở; chốt tồn sau hạn tồn khi Đã chốt năm; mở lại khi đã chốt; sửa hạn khi chưa chốt tồn.
 */
export function thaoTacKyPhep(ky: KyPhepToiThieu, homNay: string): ThaoTacKyPhep {
  return {
    chotNam: ky.trangThai === 'MO' && homNay > `${String(ky.nam)}-12-31`,
    chotTon: ky.trangThai === 'DA_CHOT_NAM' && homNay > ky.hanTon,
    moLai: ky.trangThai !== 'MO',
    suaHanTon: ky.trangThai !== 'DA_CHOT_TON',
  }
}

/** Hạn tồn mới hợp lệ: sau 31/12/N. Trả mã lỗi hoặc undefined. */
export function loiHanTon(nam: number, hanTon: string): string | undefined {
  if (!hanTon) return 'E0010'
  return hanTon > `${String(nam)}-12-31` ? undefined : 'E7033'
}

/** Kỳ phép đang chọn trong `?buoc=` của trang chốt. */
export const buocTuQuery = (q: unknown): 'CHOT_NAM' | 'CHOT_TON' => (q === 'chot-ton' ? 'CHOT_TON' : 'CHOT_NAM')
