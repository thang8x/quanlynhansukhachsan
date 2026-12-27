import type {
  ChiSoDan,
  DinhMucNangSuatFieldsFragment,
  DongKeHoachInput,
  LuuDinhMucNangSuatInput,
  MuaKinhDoanhFieldsFragment,
  TaoMuaKinhDoanhInput,
} from '@/graphql/generated/graphql'
import { docSoThapPhan } from '@/utils/kiemTraForm'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'

/**
 * Định biên theo mùa – đợt 5F.1 (M5-AN-05). Model form giữ chuỗi; kiểm tra trả `{ ma, thamSo }`.
 * Backend vẫn kiểm lại (E8060 / E8061, CHECK, service).
 */

type TenTruong = (k: string) => string
const bat = (ten: TenTruong, k: string) => ({ ma: 'E0010', thamSo: { truong: ten(k) } })
const MA_MUA = /^[A-Z0-9_]{1,20}$/
const SO_NGUYEN = /^\d{1,7}$/
export const GIA_TRI_TOI_DA = 1_000_000
export const BANG_MAU_MUA: readonly string[] = ['#D97706', '#0067C0', '#2E7D32', '#8E24AA', '#C62828', '#00838F']
export const CHI_SO_DAN: readonly ChiSoDan[] = ['PHONG_BAN', 'PHONG_TRA', 'KHACH', 'SUAT_AN']

// ── Mùa kinh doanh ──
export interface FormMua { ma: string; ten: string; tuNgay: string; denNgay: string; uuTien: string; lapHangNam: boolean; mauHienThi: string }
export type TruongMua = 'ma' | 'ten' | 'tuNgay' | 'denNgay' | 'uuTien'

export const formMuaRong = (nam: number): FormMua => ({
  ma: '', ten: '', tuNgay: `${nam}-06-01`, denNgay: `${nam}-08-31`, uuTien: '1', lapHangNam: true, mauHienThi: BANG_MAU_MUA[0]!,
})

export const formTuMua = (x: MuaKinhDoanhFieldsFragment): FormMua => ({
  ma: x.ma, ten: x.ten, tuNgay: x.tuNgay, denNgay: x.denNgay, uuTien: String(x.uuTien), lapHangNam: x.lapHangNam,
  mauHienThi: x.mauHienThi ?? '',
})

export function kiemTraMua(f: FormMua, ten: TenTruong): LoiTruong<TruongMua> {
  const loi: LoiTruong<TruongMua> = {}
  if (!f.ma.trim()) loi.ma = bat(ten, 'ma')
  else if (!MA_MUA.test(f.ma.trim().toUpperCase())) loi.ma = { ma: 'E8028', thamSo: { toiDa: 20 } }
  if (!f.ten.trim()) loi.ten = bat(ten, 'ten')
  if (!f.tuNgay) loi.tuNgay = bat(ten, 'tuNgay')
  if (!f.denNgay) loi.denNgay = bat(ten, 'denNgay')
  else if (!f.lapHangNam && f.tuNgay && f.denNgay < f.tuNgay) loi.denNgay = { ma: 'E0011' }
  if (!/^\d{1,2}$/.test(f.uuTien.trim())) loi.uuTien = { ma: 'E5102' }
  return loi
}

export const sangInputMua = (f: FormMua): TaoMuaKinhDoanhInput => ({
  ma: f.ma.trim().toUpperCase(), ten: f.ten.trim(), tuNgay: f.tuNgay, denNgay: f.denNgay, uuTien: Number(f.uuTien),
  lapHangNam: f.lapHangNam, mauHienThi: f.mauHienThi || null,
})

const maNgay = (iso: string) => Number(iso.slice(5, 7)) * 100 + Number(iso.slice(8, 10))

/** Mùa chứa ngày (cùng quy tắc `MuaTra.Chua` ở backend): lặp hằng năm so (tháng, ngày), cho phép vắt qua năm. */
export function muaChua(m: Pick<MuaKinhDoanhFieldsFragment, 'tuNgay' | 'denNgay' | 'lapHangNam'>, ngay: string): boolean {
  if (!m.lapHangNam) return ngay >= m.tuNgay && ngay <= m.denNgay
  const [tu, den, x] = [maNgay(m.tuNgay), maNgay(m.denNgay), maNgay(ngay)]
  return tu <= den ? x >= tu && x <= den : x >= tu || x <= den
}

/** Mùa áp cho ngày: ưu tiên cao nhất, cùng ưu tiên lấy id nhỏ; chỉ xét mùa đang dùng. */
export function muaCuaNgay<T extends MuaKinhDoanhFieldsFragment>(ds: readonly T[], ngay: string): T | null {
  return [...ds].filter((m) => m.dangHoatDong && muaChua(m, ngay))
    .sort((a, b) => b.uuTien - a.uuTien || a.id - b.id)[0] ?? null
}

// ── Kế hoạch công suất ──
export interface ONhapKeHoach { soPhongBan: string; soPhongTra: string; soKhach: string; soSuatAn: string }
export type BangNhapKeHoach = Record<string, ONhapKeHoach>
export const COT_KE_HOACH: readonly (keyof ONhapKeHoach)[] = ['soPhongBan', 'soPhongTra', 'soKhach', 'soSuatAn']

interface DongKeHoach { ngay: string; laThucTe: boolean; soPhongBan: number; soPhongTra?: number | null; soKhach?: number | null; soSuatAn?: number | null }

export const khoaKeHoach = (ngay: string, laThucTe: boolean) => `${ngay}|${laThucTe ? 'TT' : 'KH'}`
const chuoi = (v: number | null | undefined) => (v == null ? '' : String(v))

/** Các ngày (`yyyy-MM-dd`) của tháng. */
export function ngayTrongThang(nam: number, thang: number): string[] {
  const soNgay = new Date(Date.UTC(nam, thang, 0)).getUTCDate()
  return Array.from({ length: soNgay }, (_, i) => `${nam}-${String(thang).padStart(2, '0')}-${String(i + 1).padStart(2, '0')}`)
}

export function bangTuKeHoach(ds: readonly DongKeHoach[]): BangNhapKeHoach {
  return Object.fromEntries(ds.map((d) => [khoaKeHoach(d.ngay, d.laThucTe),
    { soPhongBan: chuoi(d.soPhongBan), soPhongTra: chuoi(d.soPhongTra), soKhach: chuoi(d.soKhach), soSuatAn: chuoi(d.soSuatAn) }]))
}

const soHopLe = (s: string) => s.trim() === '' || (SO_NGUYEN.test(s.trim()) && Number(s) <= GIA_TRI_TOI_DA)
export const oKeHoachSai = (o: ONhapKeHoach) => COT_KE_HOACH.some((c) => !soHopLe(o[c])) || (o.soPhongBan.trim() === ''
  && COT_KE_HOACH.some((c) => o[c].trim() !== ''))

/** Dòng đã đổi và hợp lệ để gửi `luuKeHoachCongSuat`; dòng trống hoàn toàn bị bỏ qua (BE không xóa). */
export function dongThayDoi(nhap: BangNhapKeHoach, goc: BangNhapKeHoach): DongKeHoachInput[] {
  const so = (s: string) => (s.trim() === '' ? null : Number(s))
  return Object.entries(nhap).flatMap(([k, o]) => {
    if (JSON.stringify(o) === JSON.stringify(goc[k] ?? null) || oKeHoachSai(o) || o.soPhongBan.trim() === '') return []
    const [ngay, loai] = k.split('|') as [string, string]
    return [{ ngay, laThucTe: loai === 'TT', soPhongBan: Number(o.soPhongBan), soPhongTra: so(o.soPhongTra),
      soKhach: so(o.soKhach), soSuatAn: so(o.soSuatAn) }]
  })
}

export interface DiemBieuDo { ngay: string; keHoach: number | null; thucTe: number | null }

export function chuoiBieuDo(ngays: readonly string[], ds: readonly DongKeHoach[]): DiemBieuDo[] {
  const tra = new Map(ds.map((d) => [khoaKeHoach(d.ngay, d.laThucTe), d.soPhongBan]))
  return ngays.map((ngay) => ({ ngay, keHoach: tra.get(khoaKeHoach(ngay, false)) ?? null, thucTe: tra.get(khoaKeHoach(ngay, true)) ?? null }))
}

/** Thang đo trục y "đẹp": bước 1/2/5 × 10ⁿ, ~4 vạch. */
export function vachTrucY(lonNhat: number): number[] {
  if (lonNhat <= 0) return [0, 1]
  const tho = lonNhat / 4
  const mu = 10 ** Math.floor(Math.log10(tho))
  const buoc = ([1, 2, 5, 10].find((b) => b * mu >= tho) ?? 10) * mu
  return Array.from({ length: Math.ceil(lonNhat / buoc) + 1 }, (_, i) => i * buoc)
}

// ── Định mức năng suất ──
export interface OCaDinhMuc { caId: number; tyLe: string; san: string }
export interface FormDinhMuc { chiSoDan: ChiSoDan; nangSuat: string; hieuLucTu: string; ghiChu: string; ca: OCaDinhMuc[] }
export type TruongDinhMuc = 'nangSuat' | 'hieuLucTu' | 'ca' | 'tongTyLe'

export function formTuDinhMuc(x: DinhMucNangSuatFieldsFragment | null, caIds: readonly number[], homNay: string): FormDinhMuc {
  const theoCa = new Map((x?.ca ?? []).map((c) => [c.ca.id, c]))
  return {
    chiSoDan: x?.chiSoDan ?? 'PHONG_BAN', nangSuat: chuoi(x?.nangSuatMoiNguoiCa), hieuLucTu: x?.hieuLucTu ?? homNay,
    ghiChu: x?.ghiChu ?? '',
    ca: caIds.map((caId) => ({ caId, tyLe: chuoi(theoCa.get(caId)?.tyLePhanBo ?? 0), san: chuoi(theoCa.get(caId)?.sanToiThieu ?? 0) })),
  }
}

export const tongTyLe = (f: FormDinhMuc) => f.ca.reduce((s, c) => s + (docSoThapPhan(c.tyLe) ?? 0), 0)

export function kiemTraDinhMuc(f: FormDinhMuc, ten: TenTruong): LoiTruong<TruongDinhMuc> {
  const loi: LoiTruong<TruongDinhMuc> = {}
  const ns = docSoThapPhan(f.nangSuat)
  if (!f.nangSuat.trim()) loi.nangSuat = bat(ten, 'nangSuat')
  else if (ns === null || ns <= 0 || ns > 9999) loi.nangSuat = { ma: 'E5102' }
  if (!f.hieuLucTu) loi.hieuLucTu = bat(ten, 'hieuLucTu')
  if (f.ca.some((c) => { const v = docSoThapPhan(c.tyLe); return v === null || v > 100 || !/^\d{1,3}$/.test(c.san.trim()) }))
    loi.ca = { ma: 'E5102' }
  else if (Math.abs(tongTyLe(f) - 100) > 0.001) loi.tongTyLe = { ma: 'E8061' }
  return loi
}

/** Chỉ gửi ca có tỉ lệ > 0 hoặc sàn > 0 (ca 0 % / sàn 0 không cần khai). */
export const sangInputDinhMuc = (f: FormDinhMuc, boPhanId: number): LuuDinhMucNangSuatInput => ({
  boPhanId, chiSoDan: f.chiSoDan, nangSuatMoiNguoiCa: docSoThapPhan(f.nangSuat) ?? 0, hieuLucTu: f.hieuLucTu,
  ghiChu: f.ghiChu.trim() || null,
  ca: f.ca.filter((c) => (docSoThapPhan(c.tyLe) ?? 0) > 0 || Number(c.san) > 0)
    .map((c) => ({ caId: c.caId, tyLePhanBo: docSoThapPhan(c.tyLe) ?? 0, sanToiThieu: Number(c.san) })),
})

/** Hình dạng tối thiểu của ca để hiển thị chip (dùng chung cho đề xuất / hiệu chỉnh). */
export interface CaGon { id: number; ma: string; ten: string; mauHienThi?: string | null }
