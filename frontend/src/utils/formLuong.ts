import type {
  BacThueInput, CapNhatKhoanLuongInput, KhoanLuongFieldsFragment, LoaiKhoanLuong, NhapBienDongLuongInput, TaoKhoanLuongInput,
} from '@/graphql/generated/graphql'
import { docSoThapPhan } from '@/utils/kiemTraForm'
import { docSoTien } from '@/utils/formQuyetDinh'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'

/**
 * Form Module 6 – đợt 6A (module-6/05 §5): khoản lương, biểu thuế, biến động, hệ số hiệu quả, giá trị tham số.
 * Model giữ chuỗi; kiểm tra trả mã thông báo `{ ma, thamSo }` để dịch ở component. Backend vẫn kiểm lại.
 */

type TenTruong = (k: string) => string
const rongThanhNull = (s: string) => (s.trim() ? s.trim() : null)

export const MA_KHOAN_RE = /^[A-Z0-9_]{2,30}$/
export const DO_DAI_TEN_KHOAN = 200
export const DO_DAI_GHI_CHU = 500
export const SO_TIEN_TOI_DA = 1_000_000_000
export const SO_BAC_THUE_TOI_DA = 10
/** Khoản bắt buộc kỳ gốc (BR-BD – trùng `KiemTraBienDong.KhoanCanKyGoc` ở backend). */
export const KHOAN_CAN_KY_GOC: readonly string[] = ['TRUY_THU', 'TRUY_LINH']

// ── Khoản lương ──
export interface FormKhoanLuong {
  ma: string; ten: string; loai: LoaiKhoanLuong; chiuThue: boolean; tinhBaoHiem: boolean; thuTuHienThi: string; dangHoatDong: boolean
}
export type TruongKhoanLuong = 'ma' | 'ten' | 'thuTuHienThi'

export const formKhoanLuongRong = (): FormKhoanLuong =>
  ({ ma: '', ten: '', loai: 'THU_NHAP', chiuThue: true, tinhBaoHiem: false, thuTuHienThi: '100', dangHoatDong: true })

export const formTuKhoanLuong = (x: KhoanLuongFieldsFragment): FormKhoanLuong => ({
  ma: x.ma, ten: x.ten, loai: x.loai, chiuThue: x.chiuThue, tinhBaoHiem: x.tinhBaoHiem,
  thuTuHienThi: String(x.thuTuHienThi), dangHoatDong: x.dangHoatDong,
})

export function kiemTraKhoanLuong(f: FormKhoanLuong, laSua: boolean, ten: TenTruong): LoiTruong<TruongKhoanLuong> {
  const loi: LoiTruong<TruongKhoanLuong> = {}
  const ma = f.ma.trim().toUpperCase()
  if (!laSua) {
    if (!ma) loi.ma = { ma: 'E0010', thamSo: { truong: ten('ma') } }
    else if (!MA_KHOAN_RE.test(ma)) loi.ma = { ma: 'E9003' }
  }
  if (!f.ten.trim()) loi.ten = { ma: 'E0010', thamSo: { truong: ten('ten') } }
  else if (f.ten.trim().length > DO_DAI_TEN_KHOAN) loi.ten = { ma: 'E9009', thamSo: { toiDa: DO_DAI_TEN_KHOAN } }
  if (!/^\d{1,4}$/.test(f.thuTuHienThi.trim())) loi.thuTuHienThi = { ma: 'E5102' }
  return loi
}

/** Khoản khấu trừ không chịu thuế (BR – khoản khấu trừ chỉ giảm thực lĩnh). */
const chiuThue = (f: FormKhoanLuong) => f.loai === 'THU_NHAP' && f.chiuThue

export const inputTaoKhoanLuong = (f: FormKhoanLuong): TaoKhoanLuongInput => ({
  ma: f.ma.trim().toUpperCase(), loai: f.loai, ten: f.ten.trim(), chiuThue: chiuThue(f), tinhBaoHiem: f.tinhBaoHiem,
  thuTuHienThi: Number(f.thuTuHienThi.trim()),
})

export const inputSuaKhoanLuong = (f: FormKhoanLuong, x: KhoanLuongFieldsFragment): CapNhatKhoanLuongInput => ({
  id: x.id, rowVersion: x.rowVersion, ten: f.ten.trim(), chiuThue: chiuThue(f), tinhBaoHiem: f.tinhBaoHiem,
  thuTuHienThi: Number(f.thuTuHienThi.trim()), dangHoatDong: f.dangHoatDong,
})

// ── Biểu thuế: người dùng nhập "đến" + thuế suất; "từ" của bậc sau = "đến" của bậc trước, bậc cuối không trần ──
export interface DongBacThue { thuNhapDen: string; thueSuat: string }

export const laNgayDauThang = (ngay: string) => /^\d{4}-\d{2}-01$/.test(ngay)

/** Trả mã lỗi đầu tiên (E0010 / E9005 / E9004) hoặc null. */
export function kiemTraBieuThue(ngayHieuLuc: string, dong: readonly DongBacThue[]): string | null {
  if (!ngayHieuLuc) return 'E0010'
  if (!laNgayDauThang(ngayHieuLuc)) return 'E9005'
  if (dong.length === 0 || dong.length > SO_BAC_THUE_TOI_DA) return 'E9004'
  let tu = 0
  for (let i = 0; i < dong.length; i++) {
    const d = dong[i]!
    const ts = docSoThapPhan(d.thueSuat)
    if (ts === null || ts > 100) return 'E9004'
    if (i === dong.length - 1) break
    const den = docSoTien(d.thuNhapDen)
    if (den === null || Number.isNaN(den) || den <= tu) return 'E9004'
    tu = den
  }
  return null
}

export function sangInputBacThue(dong: readonly DongBacThue[]): BacThueInput[] {
  let tu = 0
  return dong.map((d, i) => {
    const cuoi = i === dong.length - 1
    const den = cuoi ? null : (docSoTien(d.thuNhapDen) ?? 0)
    const bac: BacThueInput = { bac: i + 1, thuNhapTu: tu, thuNhapDen: den, thueSuat: docSoThapPhan(d.thueSuat) ?? 0 }
    tu = den ?? tu
    return bac
  })
}

// ── Biến động ──
export interface FormBienDong {
  nhanVienId: number | null; khoanLuongId: number | null; soTien: string; kyGocId: number | null; ghiChu: string
}
export type TruongBienDong = 'nhanVienId' | 'khoanLuongId' | 'soTien' | 'kyGocId' | 'ghiChu'

export const formBienDongRong = (): FormBienDong => ({ nhanVienId: null, khoanLuongId: null, soTien: '', kyGocId: null, ghiChu: '' })

export function kiemTraBienDong(f: FormBienDong, maKhoan: string | null, ten: TenTruong): LoiTruong<TruongBienDong> {
  const loi: LoiTruong<TruongBienDong> = {}
  if (f.nhanVienId === null) loi.nhanVienId = { ma: 'E0010', thamSo: { truong: ten('nhanVienId') } }
  if (f.khoanLuongId === null) loi.khoanLuongId = { ma: 'E0010', thamSo: { truong: ten('khoanLuongId') } }
  const so = docSoTien(f.soTien)
  if (so === null) loi.soTien = { ma: 'E0010', thamSo: { truong: ten('soTien') } }
  else if (Number.isNaN(so) || so <= 0 || so > SO_TIEN_TOI_DA) loi.soTien = { ma: 'E9014' }
  if (maKhoan && KHOAN_CAN_KY_GOC.includes(maKhoan) && f.kyGocId === null) loi.kyGocId = { ma: 'E9013' }
  if (f.ghiChu.trim().length > DO_DAI_GHI_CHU) loi.ghiChu = { ma: 'E9009', thamSo: { toiDa: DO_DAI_GHI_CHU } }
  return loi
}

export function sangInputBienDong(f: FormBienDong, kyLuongId: number, maKhoan: string | null, sua?: { id: number; rowVersion: string })
  : NhapBienDongLuongInput {
  return {
    id: sua?.id ?? null, rowVersion: sua?.rowVersion ?? null, kyLuongId, nhanVienId: f.nhanVienId ?? 0, khoanLuongId: f.khoanLuongId ?? 0,
    soTien: docSoTien(f.soTien) ?? 0, kyGocId: maKhoan && KHOAN_CAN_KY_GOC.includes(maKhoan) ? f.kyGocId : null,
    ghiChu: rongThanhNull(f.ghiChu),
  }
}

// ── Quỹ service charge của kỳ: số nguyên đồng 0 – 100 tỷ (FR-BD-05; lỗi E9028) ──
export const QUY_SVC_TOI_DA = 100_000_000_000

/** Ô trống = 0; trả null khi sai (không phải số nguyên đồng hoặc ngoài 0 – 100 tỷ). */
export function docQuySvc(chuoi: string): number | null {
  const so = docSoTien(chuoi) ?? 0
  return Number.isNaN(so) || so < 0 || so > QUY_SVC_TOI_DA ? null : so
}

// ── Hệ số hiệu quả: 0–2, bước 0,05 (FR-BD-06) ──
export function heSoHopLe(heSo: number): boolean {
  if (!Number.isFinite(heSo) || heSo < 0 || heSo > 2) return false
  return Math.abs(Math.round(heSo * 20) - heSo * 20) < 1e-9
}

/** Đọc hệ số từ ô nhập / ô dán ("1,25" hoặc "1.25"); null khi sai. */
export function docHeSo(s: string): number | null {
  const v = docSoThapPhan(s)
  return v !== null && heSoHopLe(v) ? v : null
}

/** Dán một cột từ Excel: mỗi dòng một giá trị (bỏ dòng trống cuối). */
export function tachCotDan(vanBan: string): string[] {
  const dong = vanBan.replace(/\r/g, '').split('\n').map((s) => s.split('\t')[0]!.trim())
  while (dong.length && !dong[dong.length - 1]) dong.pop()
  return dong
}

// ── Giá trị tham số theo kiểu (khớp `ThamSoLuongDinhNghia.ChuanHoa`) ──
export function kiemTraGiaTriThamSo(kieu: string, giaTri: string, toiThieu: number | null, toiDa: number | null): boolean {
  const v = giaTri.trim()
  if (kieu === 'BOOL') return v === 'true' || v === 'false'
  if (kieu === 'LUA_CHON') return v.length > 0
  const so = kieu === 'TIEN' || kieu === 'SO_NGUYEN' ? docSoTien(v) : docSoThapPhan(v)
  if (so === null || Number.isNaN(so)) return false
  return (toiThieu === null || so >= toiThieu) && (toiDa === null || so <= toiDa)
}

/** Chuẩn hóa gửi backend: số dạng invariant ("8.5"), còn lại giữ nguyên. */
export function sangGiaTriThamSo(kieu: string, giaTri: string): string {
  const v = giaTri.trim()
  if (kieu === 'TIEN' || kieu === 'SO_NGUYEN') return String(docSoTien(v) ?? v)
  if (kieu === 'SO' || kieu === 'PHAN_TRAM') return String(docSoThapPhan(v) ?? v)
  return v
}
