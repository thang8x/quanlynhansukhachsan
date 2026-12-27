import type {
  CaFieldsFragment,
  KipFieldsFragment,
  MauXoayVongFieldsFragment,
  TaoCaInput,
  TaoKipInput,
  TaoMauXoayVongInput,
} from '@/graphql/generated/graphql'
import { docSoThapPhan } from '@/utils/kiemTraForm'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'
import { kiemTraDoanGio, type DoanGio } from '@/utils/gioCa'

/**
 * Form danh mục ca – đợt 5A (module-5/01 §5.1–5.3). Model giữ chuỗi cho ô số / giờ; kiểm tra trả mã thông báo
 * `{ ma, thamSo }` để dịch ở component. Backend vẫn kiểm lại (GioCa, CHECK, service).
 */

type TenTruong = (k: string) => string

const MA_CA = /^[A-Z0-9_]{1,10}$/
const MA_MAU = /^[A-Z0-9_-]{2,20}$/
const MA_KIP = /^[A-Z0-9_-]{1,20}$/
const MAU_HEX = /^#[0-9A-Fa-f]{6}$/
export const CHU_KY_TOI_DA = 56
/** Bảng màu gợi ý cho ca (đủ tương phản với chữ trắng). */
export const BANG_MAU_CA: readonly string[] = ['#0067C0', '#2E7D32', '#8E24AA', '#C62828', '#D97706', '#00838F', '#5D4037', '#455A64']

const soThanhChuoi = (v: number | null | undefined) => (v == null ? '' : String(v))
const bat = (ten: TenTruong, k: string) => ({ ma: 'E0010', thamSo: { truong: ten(k) } })
/** `HH:mm:ss` → `HH:mm` (WinTimePicker), ngược lại khi gửi. */
const gioNgan = (g: string) => g.slice(0, 5)
const gioDay = (g: string) => (g.length === 5 ? `${g}:00` : g)

// ── Ca ──
export interface FormCa {
  ma: string; ten: string; boPhanId: number | null; laCaNghi: boolean; laCaHanhChinh: boolean; soCongQuyDoi: string
  doanGio: DoanGio[]; phutNghiGiuaCa: string; nghiGiuaCaTinhCong: boolean
  dungSaiDiMuonPhut: string; dungSaiVeSomPhut: string; mauHienThi: string
}
export type TruongCa = 'ma' | 'ten' | 'soCongQuyDoi' | 'doanGio' | 'phutNghiGiuaCa' | 'dungSaiDiMuonPhut'
  | 'dungSaiVeSomPhut' | 'mauHienThi'

export const formCaRong = (boPhanId: number | null = null): FormCa => ({
  ma: '', ten: '', boPhanId, laCaNghi: false, laCaHanhChinh: false, soCongQuyDoi: '1', doanGio: [{ gioBatDau: '06:00', gioKetThuc: '14:00' }],
  phutNghiGiuaCa: '0', nghiGiuaCaTinhCong: true, dungSaiDiMuonPhut: '5', dungSaiVeSomPhut: '5', mauHienThi: BANG_MAU_CA[0]!,
})

export const formTuCa = (x: CaFieldsFragment): FormCa => ({
  ma: x.ma, ten: x.ten, boPhanId: x.boPhanId ?? null, laCaNghi: x.laCaNghi, laCaHanhChinh: x.laCaHanhChinh, soCongQuyDoi: soThanhChuoi(x.soCongQuyDoi),
  doanGio: x.doanGio.map((d) => ({ gioBatDau: gioNgan(d.gioBatDau), gioKetThuc: gioNgan(d.gioKetThuc) })),
  phutNghiGiuaCa: String(x.phutNghiGiuaCa), nghiGiuaCaTinhCong: x.nghiGiuaCaTinhCong,
  dungSaiDiMuonPhut: String(x.dungSaiDiMuonPhut), dungSaiVeSomPhut: String(x.dungSaiVeSomPhut), mauHienThi: x.mauHienThi ?? '',
})

const soNguyenTrongKhoang = (s: string, toiDa: number) => /^\d{1,4}$/.test(s.trim()) && Number(s) <= toiDa

export function kiemTraCa(f: FormCa, ten: TenTruong, laSua: boolean): LoiTruong<TruongCa> {
  const loi: LoiTruong<TruongCa> = {}
  if (!laSua) {
    if (!f.ma.trim()) loi.ma = bat(ten, 'ma')
    else if (!MA_CA.test(f.ma.trim().toUpperCase())) loi.ma = { ma: 'E8028', thamSo: { toiDa: 10 } }
  }
  if (!f.ten.trim()) loi.ten = bat(ten, 'ten')
  const cong = docSoThapPhan(f.soCongQuyDoi)
  if (cong === null || cong > 3) loi.soCongQuyDoi = { ma: 'E5102' }
  const loiDoan = kiemTraDoanGio(f.laCaNghi ? [] : f.doanGio, f.laCaNghi)
  if (loiDoan) loi.doanGio = { ma: loiDoan }
  if (!soNguyenTrongKhoang(f.phutNghiGiuaCa, 240)) loi.phutNghiGiuaCa = { ma: 'E5102' }
  if (!soNguyenTrongKhoang(f.dungSaiDiMuonPhut, 120)) loi.dungSaiDiMuonPhut = { ma: 'E5102' }
  if (!soNguyenTrongKhoang(f.dungSaiVeSomPhut, 120)) loi.dungSaiVeSomPhut = { ma: 'E5102' }
  if (f.mauHienThi && !MAU_HEX.test(f.mauHienThi)) loi.mauHienThi = { ma: 'E5102' }
  return loi
}

export const inputCa = (f: FormCa): TaoCaInput => ({
  ma: f.ma.trim().toUpperCase(),
  ten: f.ten.trim(),
  boPhanId: f.boPhanId,
  laCaNghi: f.laCaNghi,
  laCaHanhChinh: !f.laCaNghi && f.laCaHanhChinh,
  soCongQuyDoi: docSoThapPhan(f.soCongQuyDoi) ?? 0,
  doanGio: f.laCaNghi ? [] : f.doanGio.map((d) => ({ gioBatDau: gioDay(d.gioBatDau), gioKetThuc: gioDay(d.gioKetThuc) })),
  phutNghiGiuaCa: f.laCaNghi ? 0 : Number(f.phutNghiGiuaCa),
  nghiGiuaCaTinhCong: f.nghiGiuaCaTinhCong,
  dungSaiDiMuonPhut: Number(f.dungSaiDiMuonPhut),
  dungSaiVeSomPhut: Number(f.dungSaiVeSomPhut),
  mauHienThi: f.mauHienThi || null,
})

// ── Mẫu xoay vòng ──
export interface FormMau {
  ma: string; ten: string; boPhanId: number | null; soNgayChuKy: string; chiTiet: (number | null)[]; moTa: string
}
export type TruongMau = 'ma' | 'ten' | 'soNgayChuKy' | 'chiTiet' | 'moTa'

export const formMauRong = (boPhanId: number | null = null): FormMau => ({
  ma: '', ten: '', boPhanId, soNgayChuKy: '8', chiTiet: Array<number | null>(8).fill(null), moTa: '',
})

export const formTuMau = (x: MauXoayVongFieldsFragment): FormMau => ({
  ma: x.ma, ten: x.ten, boPhanId: x.boPhanId ?? null, soNgayChuKy: String(x.soNgayChuKy),
  chiTiet: Array.from({ length: x.soNgayChuKy }, (_, i) => x.chiTiet.find((c) => c.ngayThu === i + 1)?.ca.id ?? null),
  moTa: x.moTa ?? '',
})

/** Đổi độ dài chu kỳ: giữ ca các ngày đầu, thêm ô trống / bỏ ô thừa. */
export function doiChuKy(chiTiet: readonly (number | null)[], soNgay: number): (number | null)[] {
  if (!Number.isInteger(soNgay) || soNgay < 1 || soNgay > CHU_KY_TOI_DA) return [...chiTiet]
  return Array.from({ length: soNgay }, (_, i) => chiTiet[i] ?? null)
}

export function kiemTraMau(f: FormMau, ten: TenTruong, laSua: boolean): LoiTruong<TruongMau> {
  const loi: LoiTruong<TruongMau> = {}
  if (!laSua) {
    if (!f.ma.trim()) loi.ma = bat(ten, 'ma')
    else if (!MA_MAU.test(f.ma.trim().toUpperCase())) loi.ma = { ma: 'E8028', thamSo: { toiDa: 20 } }
  }
  if (!f.ten.trim()) loi.ten = bat(ten, 'ten')
  const n = Number(f.soNgayChuKy)
  if (!/^\d{1,2}$/.test(f.soNgayChuKy.trim()) || n < 1 || n > CHU_KY_TOI_DA) loi.soNgayChuKy = { ma: 'E8029', thamSo: { toiDa: CHU_KY_TOI_DA } }
  else if (f.chiTiet.length !== n || f.chiTiet.some((c) => c === null)) loi.chiTiet = { ma: 'E8005' }
  if (f.moTa.length > 500) loi.moTa = { ma: 'E5102' }
  return loi
}

export const inputMau = (f: FormMau): TaoMauXoayVongInput => ({
  ma: f.ma.trim().toUpperCase(),
  ten: f.ten.trim(),
  boPhanId: f.boPhanId,
  soNgayChuKy: Number(f.soNgayChuKy),
  chiTiet: f.chiTiet.map((caId, i) => ({ ngayThu: i + 1, caId: caId ?? 0 })),
  moTa: f.moTa.trim() || null,
})

/**
 * Xem trước lịch của các kíp dùng mẫu: ngày thứ `i` (0-based kể từ `ngayGoc`) của kíp có pha `lechNgay` nhận ca
 * ở vị trí mod(i + lechNgay, N) – cùng công thức sinh lịch 02 §3.2 (lech = ngayGoc − ngày bắt đầu chu kỳ của kíp).
 */
export function xemTruocKip<T>(chiTiet: readonly T[], lechNgay: number, soNgay: number): T[] {
  const n = chiTiet.length
  if (n === 0) return []
  return Array.from({ length: soNgay }, (_, i) => chiTiet[(((i + lechNgay) % n) + n) % n]!)
}

// ── Kíp ──
export interface FormKip {
  ma: string; ten: string; boPhanId: number | null; mauXoayVongId: number | null; ngayBatDauChuKy: string
  nhanVienIds: number[]
}
export type TruongKip = 'ma' | 'ten' | 'boPhanId' | 'mauXoayVongId' | 'ngayBatDauChuKy'

export const formKipRong = (boPhanId: number | null = null, homNay = ''): FormKip => ({
  ma: '', ten: '', boPhanId, mauXoayVongId: null, ngayBatDauChuKy: homNay, nhanVienIds: [],
})

export const formTuKip = (x: KipFieldsFragment): FormKip => ({
  ma: x.ma, ten: x.ten, boPhanId: x.boPhanId, mauXoayVongId: x.mauXoayVongId, ngayBatDauChuKy: x.ngayBatDauChuKy,
  nhanVienIds: x.nhanVien.map((n) => n.id),
})

export function kiemTraKip(f: FormKip, ten: TenTruong, laSua: boolean): LoiTruong<TruongKip> {
  const loi: LoiTruong<TruongKip> = {}
  if (!laSua) {
    if (!f.ma.trim()) loi.ma = bat(ten, 'ma')
    else if (!MA_KIP.test(f.ma.trim().toUpperCase())) loi.ma = { ma: 'E8028', thamSo: { toiDa: 20 } }
    if (f.boPhanId === null) loi.boPhanId = bat(ten, 'boPhanId')
  }
  if (!f.ten.trim()) loi.ten = bat(ten, 'ten')
  if (f.mauXoayVongId === null) loi.mauXoayVongId = bat(ten, 'mauXoayVongId')
  if (!/^\d{4}-\d{2}-\d{2}$/.test(f.ngayBatDauChuKy)) loi.ngayBatDauChuKy = bat(ten, 'ngayBatDauChuKy')
  return loi
}

export const inputKip = (f: FormKip): TaoKipInput => ({
  ma: f.ma.trim().toUpperCase(),
  ten: f.ten.trim(),
  boPhanId: f.boPhanId ?? 0,
  mauXoayVongId: f.mauXoayVongId ?? 0,
  ngayBatDauChuKy: f.ngayBatDauChuKy,
})

/** Số ngày từ `tu` đến `den` (`yyyy-MM-dd`, theo UTC để không lệch múi giờ). Sai định dạng ⇒ 0. */
export function soNgayGiua(tu: string, den: string): number {
  const doc = (s: string) => {
    const m = /^(\d{4})-(\d{2})-(\d{2})$/.exec(s)
    return m ? Date.UTC(Number(m[1]), Number(m[2]) - 1, Number(m[3])) : NaN
  }
  const kq = Math.round((doc(den) - doc(tu)) / 86_400_000)
  return Number.isFinite(kq) ? kq : 0
}
