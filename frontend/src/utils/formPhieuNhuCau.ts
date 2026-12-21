import type {
  LoaiHinhLamViec,
  LyDoTuyenDung,
  NhomLaoDong,
  PhieuNhuCauFieldsFragment,
  TaoPhieuNhuCauTuyenDungInput,
} from '@/graphql/generated/graphql'
import { docSoTien } from '@/utils/formQuyetDinh'

/** Lỗi theo trường: mã thông báo + tham số – dịch ở component (đổi ngôn ngữ vẫn đúng). */
export type LoiTruong<K extends string> = Partial<Record<K, { ma: string; thamSo?: Record<string, string | number> }>>

/** Form phiếu nhu cầu (module-2/01 §5.2) – khớp `Tao/CapNhatPhieuNhuCauTuyenDungInput`. */
export interface FormPhieuNhuCau {
  boPhanId: number | null
  chucDanhId: number | null
  capBacId: number | null
  soLuong: string
  loaiHinhLamViec: LoaiHinhLamViec
  nhomLaoDong: NhomLaoDong | null
  lyDo: LyDoTuyenDung | null
  nhanVienThayTheId: number | null
  thoiVuTuNgay: string
  thoiVuDenNgay: string
  moTaCongViec: string
  trinhDoToiThieuId: number | null
  yeuCauKinhNghiem: string
  yeuCauNgoaiNgu: string
  yeuCauChungChi: string
  luongDuKienTu: string
  luongDuKienDen: string
  ngayCanCo: string
}

export type TruongPhieu = 'boPhanId' | 'chucDanhId' | 'soLuong' | 'nhomLaoDong' | 'lyDo' | 'nhanVienThayTheId'
  | 'thoiVu' | 'moTaCongViec' | 'luongDuKien' | 'ngayCanCo'

export const SO_LUONG_TOI_DA = 50
export const DO_DAI_PHIEU = { moTa: 4000, yeuCau: 500, yKien: 1000 } as const

export function formPhieuRong(): FormPhieuNhuCau {
  return {
    boPhanId: null, chucDanhId: null, capBacId: null, soLuong: '1', loaiHinhLamViec: 'TOAN_THOI_GIAN', nhomLaoDong: null,
    lyDo: null, nhanVienThayTheId: null, thoiVuTuNgay: '', thoiVuDenNgay: '', moTaCongViec: '', trinhDoToiThieuId: null,
    yeuCauKinhNghiem: '', yeuCauNgoaiNgu: '', yeuCauChungChi: '', luongDuKienTu: '', luongDuKienDen: '', ngayCanCo: '',
  }
}

export function formTuPhieu(p: PhieuNhuCauFieldsFragment): FormPhieuNhuCau {
  const so = (v: number | null | undefined) => (v == null ? '' : String(v))
  return {
    boPhanId: p.boPhanId, chucDanhId: p.chucDanhId, capBacId: p.capBacId ?? null, soLuong: String(p.soLuong),
    loaiHinhLamViec: p.loaiHinhLamViec, nhomLaoDong: p.nhomLaoDong, lyDo: p.lyDo, nhanVienThayTheId: p.nhanVienThayTheId ?? null,
    thoiVuTuNgay: p.thoiVuTuNgay ?? '', thoiVuDenNgay: p.thoiVuDenNgay ?? '', moTaCongViec: p.moTaCongViec,
    trinhDoToiThieuId: p.trinhDoToiThieuId ?? null, yeuCauKinhNghiem: p.yeuCauKinhNghiem ?? '',
    yeuCauNgoaiNgu: p.yeuCauNgoaiNgu ?? '', yeuCauChungChi: p.yeuCauChungChi ?? '',
    luongDuKienTu: so(p.luongDuKienTu), luongDuKienDen: so(p.luongDuKienDen), ngayCanCo: p.ngayCanCo,
  }
}

const rongThanhNull = (s: string) => (s.trim() ? s.trim() : null)

/** Input gửi backend – trường không thuộc lý do bị bỏ (backend cũng tự xóa). */
export function sangInputPhieu(f: FormPhieuNhuCau): TaoPhieuNhuCauTuyenDungInput {
  return {
    boPhanId: f.boPhanId as number, chucDanhId: f.chucDanhId as number, capBacId: f.capBacId,
    soLuong: Number(f.soLuong), loaiHinhLamViec: f.loaiHinhLamViec, nhomLaoDong: f.nhomLaoDong as NhomLaoDong,
    lyDo: f.lyDo as LyDoTuyenDung,
    nhanVienThayTheId: f.lyDo === 'THAY_THE' ? f.nhanVienThayTheId : null,
    thoiVuTuNgay: f.lyDo === 'THOI_VU' ? rongThanhNull(f.thoiVuTuNgay) : null,
    thoiVuDenNgay: f.lyDo === 'THOI_VU' ? rongThanhNull(f.thoiVuDenNgay) : null,
    moTaCongViec: f.moTaCongViec.trim(), trinhDoToiThieuId: f.trinhDoToiThieuId,
    yeuCauKinhNghiem: rongThanhNull(f.yeuCauKinhNghiem), yeuCauNgoaiNgu: rongThanhNull(f.yeuCauNgoaiNgu),
    yeuCauChungChi: rongThanhNull(f.yeuCauChungChi),
    luongDuKienTu: docSoTien(f.luongDuKienTu), luongDuKienDen: docSoTien(f.luongDuKienDen), ngayCanCo: f.ngayCanCo,
  }
}

/** BR-19 phía client (backend kiểm lại). `nhan(truong)` dịch tên trường cho E0010; `ngayLap` = hôm nay khi lập mới. */
export function kiemTraPhieu(f: FormPhieuNhuCau, nhan: (truong: string) => string, ngayLap: string): LoiTruong<TruongPhieu> {
  const loi: LoiTruong<TruongPhieu> = {}
  const batBuoc = (k: TruongPhieu, coGiaTri: boolean) => {
    if (!coGiaTri) loi[k] = { ma: 'E0010', thamSo: { truong: nhan(k) } }
  }
  batBuoc('boPhanId', f.boPhanId !== null)
  batBuoc('chucDanhId', f.chucDanhId !== null)
  batBuoc('nhomLaoDong', f.nhomLaoDong !== null)
  batBuoc('lyDo', f.lyDo !== null)
  batBuoc('moTaCongViec', !!f.moTaCongViec.trim())
  batBuoc('ngayCanCo', !!f.ngayCanCo)
  const sl = Number(f.soLuong)
  if (!/^\d+$/.test(f.soLuong.trim()) || sl < 1 || sl > SO_LUONG_TOI_DA) loi.soLuong = { ma: 'E5101', thamSo: { toiDa: SO_LUONG_TOI_DA } }
  if (f.lyDo === 'THAY_THE') batBuoc('nhanVienThayTheId', f.nhanVienThayTheId !== null)
  if (f.lyDo === 'THOI_VU') {
    if (!f.thoiVuTuNgay || !f.thoiVuDenNgay) loi.thoiVu = { ma: 'E0010', thamSo: { truong: nhan('thoiVu') } }
    else if (f.thoiVuDenNgay < f.thoiVuTuNgay) loi.thoiVu = { ma: 'E0011' }
  }
  const tu = docSoTien(f.luongDuKienTu)
  const den = docSoTien(f.luongDuKienDen)
  if ((tu !== null && Number.isNaN(tu)) || (den !== null && Number.isNaN(den))) loi.luongDuKien = { ma: 'E5102' }
  else if (tu !== null && den !== null && tu > den) loi.luongDuKien = { ma: 'E5103' }
  if (f.ngayCanCo && f.ngayCanCo < ngayLap) loi.ngayCanCo = { ma: 'E5104' }
  return loi
}
