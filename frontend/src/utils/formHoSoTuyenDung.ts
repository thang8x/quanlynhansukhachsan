import type {
  ChungChiUngVienInput,
  GioiTinh,
  LoaiChungChi,
  LoaiHinhLamViec,
  NhomLaoDong,
  TaoDeNghiTuyenDungInput,
  TinhTrangHonNhan,
} from '@/graphql/generated/graphql'
import { docSoTien } from '@/utils/formQuyetDinh'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'

/** Form hồ sơ ứng viên, thông tin nhận việc, đề nghị (module-2/01 §5.3; 02 §8.2–8.3). Trùng quy tắc backend. */

export const RE_SDT = /^(0\d{9,10}|\+84\d{9,10})$/
export const RE_EMAIL = /^[^@\s]+@[^@\s]+\.[^@\s]+$/
export const RE_CCCD = /^\d{12}$/
export const TUOI_TOI_THIEU = 15
/** Lương thử việc tối thiểu 85% lương chính thức (BLLĐ 2019 Điều 26). */
export const TY_LE_LUONG_THU_VIEC = 0.85

export const chuanSdt = (s: string) => s.replace(/[\s.-]/g, '')

export function tuoi(ngaySinh: string, ngay: string): number {
  const [ys, ms, ds] = ngaySinh.split('-').map(Number) as [number, number, number]
  const [y, m, d] = ngay.split('-').map(Number) as [number, number, number]
  return y - ys - (m < ms || (m === ms && d < ds) ? 1 : 0)
}

export interface DongChungChi {
  loai: LoaiChungChi
  ten: string
  ngayCap: string
  ngayHetHan: string
}

export interface FormHoSo {
  phieuNhuCauTuyenDungId: number | null
  nguonUngTuyenId: number | null
  nguoiGioiThieuId: number | null
  ngayNop: string
  luongMongMuon: string
  ngayCoTheDiLam: string
  dongYXuLyDuLieu: boolean
  hoTen: string
  gioiTinh: GioiTinh | null
  ngaySinh: string
  noiSinhTinhThanhId: number | null
  quocTichId: number | null
  soDienThoai: string
  email: string
  diaChiLienHe: string
  trinhDoHocVanId: number | null
  chuyenNganh: string
  kinhNghiem: string
  ngoaiNgu: string
  soCCCD: string
  chungChi: DongChungChi[]
}

export type TruongHoSo = 'phieuNhuCauTuyenDungId' | 'nguonUngTuyenId' | 'nguoiGioiThieuId' | 'ngayNop' | 'dongYXuLyDuLieu'
  | 'hoTen' | 'ngaySinh' | 'soDienThoai' | 'email' | 'soCCCD' | 'luongMongMuon' | 'chungChi'

export function formHoSoRong(homNay: string): FormHoSo {
  return {
    phieuNhuCauTuyenDungId: null, nguonUngTuyenId: null, nguoiGioiThieuId: null, ngayNop: homNay, luongMongMuon: '',
    ngayCoTheDiLam: '', dongYXuLyDuLieu: false, hoTen: '', gioiTinh: null, ngaySinh: '', noiSinhTinhThanhId: null,
    quocTichId: null, soDienThoai: '', email: '', diaChiLienHe: '', trinhDoHocVanId: null, chuyenNganh: '',
    kinhNghiem: '', ngoaiNgu: '', soCCCD: '', chungChi: [],
  }
}

/** `laGioiThieu` = nguồn đang chọn là "Giới thiệu nội bộ" (mã hệ thống GIOI_THIEU_NOI_BO). */
export function kiemTraHoSo(f: FormHoSo, nhan: (t: string) => string, homNay: string, laGioiThieu: boolean): LoiTruong<TruongHoSo> {
  const loi: LoiTruong<TruongHoSo> = {}
  const batBuoc = (k: TruongHoSo, ok: boolean) => {
    if (!ok) loi[k] = { ma: 'E0010', thamSo: { truong: nhan(k) } }
  }
  batBuoc('phieuNhuCauTuyenDungId', f.phieuNhuCauTuyenDungId !== null)
  batBuoc('nguonUngTuyenId', f.nguonUngTuyenId !== null)
  batBuoc('ngayNop', !!f.ngayNop)
  batBuoc('hoTen', !!f.hoTen.trim())
  batBuoc('ngaySinh', !!f.ngaySinh)
  batBuoc('soDienThoai', !!f.soDienThoai.trim())
  if (laGioiThieu) batBuoc('nguoiGioiThieuId', f.nguoiGioiThieuId !== null)
  if (!f.dongYXuLyDuLieu) loi.dongYXuLyDuLieu = { ma: 'E5007' }
  if (f.ngayNop > homNay) loi.ngayNop = { ma: 'E5105' }
  if (f.ngaySinh && tuoi(f.ngaySinh, homNay) < TUOI_TOI_THIEU) loi.ngaySinh = { ma: 'E5106', thamSo: { tuoi: TUOI_TOI_THIEU } }
  if (f.soDienThoai.trim() && !RE_SDT.test(chuanSdt(f.soDienThoai))) loi.soDienThoai = { ma: 'E5107' }
  if (f.email.trim() && !RE_EMAIL.test(f.email.trim())) loi.email = { ma: 'E5108' }
  if (f.soCCCD.trim() && !RE_CCCD.test(f.soCCCD.trim())) loi.soCCCD = { ma: 'E5109' }
  const luong = docSoTien(f.luongMongMuon)
  if (luong !== null && Number.isNaN(luong)) loi.luongMongMuon = { ma: 'E5102' }
  if (f.chungChi.some((c) => !c.ten.trim() || !c.ngayCap)) loi.chungChi = { ma: 'E5110' }
  else if (f.chungChi.some((c) => c.ngayHetHan && c.ngayHetHan < c.ngayCap)) loi.chungChi = { ma: 'E0011' }
  return loi
}

const nn = (s: string) => (s.trim() ? s.trim() : null)

export function chungChiInput(ds: readonly DongChungChi[]): ChungChiUngVienInput[] {
  return ds.map((c) => ({ loai: c.loai, ten: c.ten.trim(), ngayCap: c.ngayCap, ngayHetHan: nn(c.ngayHetHan) }))
}

/** Phần chung của input tạo / sửa hồ sơ (không gồm phiếu & id). */
export function thongTinUngVien(f: FormHoSo, laGioiThieu: boolean) {
  return {
    nguonUngTuyenId: f.nguonUngTuyenId as number, nguoiGioiThieuId: laGioiThieu ? f.nguoiGioiThieuId : null,
    ngayNop: f.ngayNop, luongMongMuon: docSoTien(f.luongMongMuon), ngayCoTheDiLam: nn(f.ngayCoTheDiLam),
    dongYXuLyDuLieu: f.dongYXuLyDuLieu, hoTen: f.hoTen.trim(), gioiTinh: f.gioiTinh, ngaySinh: f.ngaySinh,
    noiSinhTinhThanhId: f.noiSinhTinhThanhId, quocTichId: f.quocTichId, soDienThoai: chuanSdt(f.soDienThoai),
    email: nn(f.email), diaChiLienHe: nn(f.diaChiLienHe), trinhDoHocVanId: f.trinhDoHocVanId,
    chuyenNganh: nn(f.chuyenNganh), kinhNghiem: nn(f.kinhNghiem), ngoaiNgu: nn(f.ngoaiNgu), soCCCD: nn(f.soCCCD),
    chungChi: chungChiInput(f.chungChi),
  }
}

/** Thông tin nhận việc – CCCD / MST / BHXH / SĐT theo định dạng backend. */
export interface FormNhanViec {
  soCCCD: string
  ngayCapCCCD: string
  noiCapCCCD: string
  danTocId: number | null
  tonGiaoId: number | null
  tinhTrangHonNhan: TinhTrangHonNhan | null
  diaChiThuongTru: string
  diaChiTamTru: string
  maSoThue: string
  maSoBHXH: string
  nganHangId: number | null
  chiNhanhNganHang: string
  soTaiKhoan: string
  chuTaiKhoan: string
  lienHeKhanCapTen: string
  lienHeKhanCapSdt: string
}
export type TruongNhanViec = 'soCCCD' | 'ngayCapCCCD' | 'maSoThue' | 'maSoBHXH' | 'nganHangId' | 'lienHeKhanCapSdt'

export function kiemTraNhanViec(f: FormNhanViec, homNay: string): LoiTruong<TruongNhanViec> {
  const loi: LoiTruong<TruongNhanViec> = {}
  if (f.soCCCD.trim() && !RE_CCCD.test(f.soCCCD.trim())) loi.soCCCD = { ma: 'E5109' }
  if (f.ngayCapCCCD && f.ngayCapCCCD > homNay) loi.ngayCapCCCD = { ma: 'E5105' }
  if (f.maSoThue.trim() && !/^(\d{10}|\d{12})$/.test(f.maSoThue.trim())) loi.maSoThue = { ma: 'E5111' }
  if (f.maSoBHXH.trim() && !/^\d{10}$/.test(f.maSoBHXH.trim())) loi.maSoBHXH = { ma: 'E5112' }
  if (f.soTaiKhoan.trim() && f.nganHangId === null) loi.nganHangId = { ma: 'E5113' }
  if (f.lienHeKhanCapSdt.trim() && !RE_SDT.test(chuanSdt(f.lienHeKhanCapSdt))) loi.lienHeKhanCapSdt = { ma: 'E5107' }
  return loi
}

export function sangInputNhanViec(f: FormNhanViec) {
  return {
    soCCCD: nn(f.soCCCD), ngayCapCCCD: nn(f.ngayCapCCCD), noiCapCCCD: nn(f.noiCapCCCD), danTocId: f.danTocId,
    tonGiaoId: f.tonGiaoId, tinhTrangHonNhan: f.tinhTrangHonNhan, diaChiThuongTru: nn(f.diaChiThuongTru),
    diaChiTamTru: nn(f.diaChiTamTru), maSoThue: nn(f.maSoThue), maSoBHXH: nn(f.maSoBHXH), nganHangId: f.nganHangId,
    chiNhanhNganHang: nn(f.chiNhanhNganHang), soTaiKhoan: nn(f.soTaiKhoan), chuTaiKhoan: nn(f.chuTaiKhoan),
    lienHeKhanCapTen: nn(f.lienHeKhanCapTen), lienHeKhanCapSdt: f.lienHeKhanCapSdt.trim() ? chuanSdt(f.lienHeKhanCapSdt) : null,
  }
}

/** Đề nghị tuyển dụng (FR-TD-08, BR-23). */
export interface FormDeNghi {
  boPhanId: number | null
  chucDanhId: number | null
  capBacId: number | null
  loaiHinhLamViec: LoaiHinhLamViec
  nhomLaoDong: NhomLaoDong | null
  luongThuViec: string
  luongChinhThuc: string
  soNgayThuViec: string
  ngayVaoLamDuKien: string
  hanPhanHoi: string
  ghiChu: string
}
export type TruongDeNghi = 'boPhanId' | 'chucDanhId' | 'nhomLaoDong' | 'luongThuViec' | 'luongChinhThuc' | 'soNgayThuViec'
  | 'ngayVaoLamDuKien' | 'hanPhanHoi'

/** `soNgayThuViecToiDa` theo trình độ chức danh đã chọn (60 / 30 / 6) – null khi chưa biết. */
export function kiemTraDeNghi(f: FormDeNghi, nhan: (t: string) => string, homNay: string, soNgayThuViecToiDa: number | null): LoiTruong<TruongDeNghi> {
  const loi: LoiTruong<TruongDeNghi> = {}
  const batBuoc = (k: TruongDeNghi, ok: boolean) => {
    if (!ok) loi[k] = { ma: 'E0010', thamSo: { truong: nhan(k) } }
  }
  batBuoc('boPhanId', f.boPhanId !== null)
  batBuoc('chucDanhId', f.chucDanhId !== null)
  batBuoc('nhomLaoDong', f.nhomLaoDong !== null)
  batBuoc('ngayVaoLamDuKien', !!f.ngayVaoLamDuKien)
  batBuoc('hanPhanHoi', !!f.hanPhanHoi)
  const tv = docSoTien(f.luongThuViec)
  const ct = docSoTien(f.luongChinhThuc)
  if (ct === null || Number.isNaN(ct) || ct <= 0) loi.luongChinhThuc = { ma: 'E5102' }
  if (tv === null || Number.isNaN(tv)) loi.luongThuViec = { ma: 'E5102' }
  const ngay = Number(f.soNgayThuViec)
  if (!/^\d+$/.test(f.soNgayThuViec.trim())) loi.soNgayThuViec = { ma: 'E5102' }
  else if (soNgayThuViecToiDa !== null && ngay > soNgayThuViecToiDa) loi.soNgayThuViec = { ma: 'E5010' }
  if (!loi.luongThuViec && !loi.luongChinhThuc && tv !== null && ct !== null) {
    if (tv > ct) loi.luongThuViec = { ma: 'E5114' }
    else if (ngay > 0 && tv < ct * TY_LE_LUONG_THU_VIEC) loi.luongThuViec = { ma: 'E5011' }
  }
  if (f.ngayVaoLamDuKien && f.ngayVaoLamDuKien < homNay) loi.ngayVaoLamDuKien = { ma: 'E5104' }
  if (f.hanPhanHoi && f.hanPhanHoi < homNay) loi.hanPhanHoi = { ma: 'E5104' }
  return loi
}

export function thongTinDeNghi(f: FormDeNghi): Omit<TaoDeNghiTuyenDungInput, 'hoSoTuyenDungId'> {
  return {
    boPhanId: f.boPhanId as number, chucDanhId: f.chucDanhId as number, capBacId: f.capBacId,
    loaiHinhLamViec: f.loaiHinhLamViec, nhomLaoDong: f.nhomLaoDong as NhomLaoDong,
    luongThuViec: docSoTien(f.luongThuViec) as number, luongChinhThuc: docSoTien(f.luongChinhThuc) as number,
    soNgayThuViec: Number(f.soNgayThuViec), ngayVaoLamDuKien: f.ngayVaoLamDuKien, hanPhanHoi: f.hanPhanHoi, ghiChu: nn(f.ghiChu),
  }
}

/** Số ngày thử việc tối đa theo trình độ yêu cầu của chức danh (BLLĐ 2019 Điều 25). */
export const THU_VIEC_TOI_DA: Readonly<Record<string, number>> = { CAO_DANG_TRO_LEN: 60, TRUNG_CAP: 30, PHO_THONG: 6 }
