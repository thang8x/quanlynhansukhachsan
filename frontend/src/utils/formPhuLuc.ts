import type {
  CapNhatPhuLucHopDongInput,
  LuongApDungFieldsFragment,
  PhuLucChiTietFieldsFragment,
  TaoPhuLucHopDongInput,
} from '@/graphql/generated/graphql'
import { docSoTien } from '@/utils/formQuyetDinh'
import type { DongPhuCap, TraLoaiPhuCap } from '@/utils/formHopDong'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'
import { docSoThapPhan } from '@/utils/kiemTraForm'

/**
 * Form lập / sửa phụ lục (F3D.1 – module-3/05 §3.11, analyze/phu-luc-hop-dong). Model giữ chuỗi; ô lương để trống
 * = giữ mức đang áp dụng. Phụ cấp: chỉ dòng thay đổi; mức 0 = bỏ phụ cấp đó (Q-3D-04). Không có ô chức danh (Q-3D-07).
 * Kiểm tra sớm phía client – backend kiểm lại toàn bộ (E6019…E6021, E6040, LTTV).
 */
export interface FormPhuLuc {
  ngayKy: string
  ngayHieuLuc: string
  luongCoBanMoi: string
  luongHieuQuaMoi: string
  luongDongBaoHiemMoi: string
  phuCap: DongPhuCap[]
  noiDung: string
}
export type TruongPhuLuc = keyof Omit<FormPhuLuc, 'phuCap'> | 'phuCap' | 'chung'

export const DO_DAI_PHU_LUC = { noiDung: 4000 } as const

const chuoiSo = (v: number | null | undefined) => (v === null || v === undefined ? '' : String(v))

export function formPhuLucRong(homNay: string): FormPhuLuc {
  return { ngayKy: homNay, ngayHieuLuc: homNay, luongCoBanMoi: '', luongHieuQuaMoi: '', luongDongBaoHiemMoi: '', phuCap: [], noiDung: '' }
}

export function formTuPhuLuc(pl: PhuLucChiTietFieldsFragment): FormPhuLuc {
  return {
    ngayKy: pl.ngayKy,
    ngayHieuLuc: pl.ngayHieuLuc,
    luongCoBanMoi: chuoiSo(pl.luongCoBanMoi),
    luongHieuQuaMoi: chuoiSo(pl.luongHieuQuaMoi),
    luongDongBaoHiemMoi: chuoiSo(pl.luongDongBaoHiemMoi),
    phuCap: pl.phuCapDeXuat.map((p) => ({
      loaiPhuCapId: p.loaiPhuCapId, giaTri: chuoiSo(p.donViTinh === 'TY_LE' ? p.tyLeMoi : p.soTienMoi),
    })),
    noiDung: pl.noiDung ?? '',
  }
}

const laTyLe = (p: DongPhuCap, traLoai: TraLoaiPhuCap) => p.loaiPhuCapId !== null && traLoai(p.loaiPhuCapId)?.donViTinh === 'TY_LE'

/** Mức mới (ô trống ⇒ giữ mức đang áp dụng) – dùng cho cột "Mới" và lương thỏa thuận mới. */
export function luongSauPhuLuc(f: FormPhuLuc, apDung: Pick<LuongApDungFieldsFragment, 'luongCoBan' | 'luongHieuQua' | 'luongDongBaoHiem'> | null) {
  const moi = (s: string, cu: number | undefined) => {
    const v = docSoTien(s)
    return v === null || Number.isNaN(v) ? (cu ?? 0) : v
  }
  const coBan = moi(f.luongCoBanMoi, apDung?.luongCoBan)
  const hieuQua = moi(f.luongHieuQuaMoi, apDung?.luongHieuQua)
  return { coBan, hieuQua, thoaThuan: coBan + hieuQua, baoHiem: moi(f.luongDongBaoHiemMoi, apDung?.luongDongBaoHiem) }
}

export function kiemTraPhuLuc(f: FormPhuLuc, ten: (k: string) => string, traLoai: TraLoaiPhuCap): LoiTruong<TruongPhuLuc> {
  const loi: LoiTruong<TruongPhuLuc> = {}
  const batBuoc = (k: TruongPhuLuc, rong: boolean) => { if (rong) loi[k] = { ma: 'E0010', thamSo: { truong: ten(k) } } }
  batBuoc('ngayKy', !f.ngayKy)
  batBuoc('ngayHieuLuc', !f.ngayHieuLuc)

  const kiemTien = (k: 'luongCoBanMoi' | 'luongHieuQuaMoi' | 'luongDongBaoHiemMoi', duong: boolean) => {
    const v = docSoTien(f[k])
    if (v === null) return
    if (Number.isNaN(v)) loi[k] = { ma: 'E5102' }
    else if (duong && v <= 0) loi[k] = { ma: 'E6033' }
  }
  kiemTien('luongCoBanMoi', true)
  kiemTien('luongHieuQuaMoi', false)
  kiemTien('luongDongBaoHiemMoi', true)

  const dsLoai = f.phuCap.map((p) => p.loaiPhuCapId)
  const giaTriSai = (p: DongPhuCap) => {
    const v = laTyLe(p, traLoai) ? docSoThapPhan(p.giaTri) : docSoTien(p.giaTri)
    return v === null || Number.isNaN(v) || v < 0
  }
  if (dsLoai.some((id) => id === null) || new Set(dsLoai).size !== dsLoai.length || f.phuCap.some(giaTriSai))
    loi.phuCap = { ma: 'E6036' }

  const khongDoi = [f.luongCoBanMoi, f.luongHieuQuaMoi, f.luongDongBaoHiemMoi, f.noiDung].every((s) => !s.trim())
    && f.phuCap.length === 0
  if (khongDoi) loi.chung = { ma: 'E6021' }
  return loi
}

function thongTin(f: FormPhuLuc, traLoai: TraLoaiPhuCap) {
  const tien = (s: string) => {
    const v = docSoTien(s)
    return v === null || Number.isNaN(v) ? null : v
  }
  return {
    ngayKy: f.ngayKy,
    ngayHieuLuc: f.ngayHieuLuc,
    luongCoBanMoi: tien(f.luongCoBanMoi),
    luongHieuQuaMoi: tien(f.luongHieuQuaMoi),
    luongDongBaoHiemMoi: tien(f.luongDongBaoHiemMoi),
    phuCap: f.phuCap.map((p) => {
      const tyLe = laTyLe(p, traLoai)
      return { loaiPhuCapId: p.loaiPhuCapId ?? 0, soTien: tyLe ? null : tien(p.giaTri), tyLe: tyLe ? docSoThapPhan(p.giaTri) : null }
    }),
    noiDung: f.noiDung.trim() ? f.noiDung.trim() : null,
  }
}

export const inputTaoPhuLuc = (f: FormPhuLuc, traLoai: TraLoaiPhuCap, hopDongId: number): TaoPhuLucHopDongInput =>
  ({ ...thongTin(f, traLoai), hopDongId })
export const inputCapNhatPhuLuc = (f: FormPhuLuc, traLoai: TraLoaiPhuCap, id: number, rowVersion: string): CapNhatPhuLucHopDongInput =>
  ({ ...thongTin(f, traLoai), id, rowVersion })

/** Mã lỗi backend gắn về ô form; còn lại hiện ở InfoBar đầu form (E6021, E6040, E6041). */
export const MA_LOI_THEO_TRUONG_PHU_LUC: Readonly<Record<string, TruongPhuLuc>> = {
  PHU_LUC_NGOAI_THOI_HAN_HD: 'ngayHieuLuc',
  PHU_LUC_TRUNG_NGAY_HIEU_LUC: 'ngayHieuLuc',
  LUONG_DONG_BH_DUOI_TOI_THIEU_VUNG: 'luongDongBaoHiemMoi',
  PHU_CAP_SAI_DON_VI_TINH: 'phuCap',
}

/** Ngày trước một ngày `yyyy-MM-dd` (cột "Đang áp dụng" = lương tại ngày hiệu lực − 1). */
export function ngayTruoc(ngay: string): string {
  const [y = 0, m = 1, d = 1] = ngay.split('-').map(Number)
  const t = new Date(Date.UTC(y, m - 1, d) - 86_400_000)
  return t.toISOString().slice(0, 10)
}

/**
 * Khoảng xem "lương áp dụng" trên chi tiết HĐ: tối đa 365 ngày gần nhất trong thời hạn HĐ, không vượt hôm nay
 * (backend giới hạn 366 ngày). HĐ chưa bắt đầu ⇒ null.
 */
export function khoangLuongApDung(
  hd: { ngayHieuLuc: string; ngayHetHan?: string | null; ngayChamDut?: string | null }, homNay: string,
): { tuNgay: string; denNgay: string } | null {
  const ketThuc = [hd.ngayChamDut, hd.ngayHetHan, homNay].filter((x): x is string => !!x).sort()[0] ?? homNay
  if (ketThuc < hd.ngayHieuLuc) return null
  let tu = ketThuc
  for (let i = 0; i < 365 && tu > hd.ngayHieuLuc; i++) tu = ngayTruoc(tu)
  return { tuNgay: tu, denNgay: ketThuc }
}
