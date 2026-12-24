import type {
  CachTinhPhuCap,
  CoSoTinhPhuCap,
  DonViTinhPhuCap,
  LoaiPhuCapFieldsFragment,
  LuongToiThieuVungFieldsFragment,
  NguoiKyDaiDienFieldsFragment,
  TaoLoaiPhuCapInput,
  TaoNguoiKyDaiDienInput,
  ThemLuongToiThieuVungInput,
  ThongTinDonViFieldsFragment,
  VungLuongToiThieu,
} from '@/graphql/generated/graphql'
import { docSoThapPhan } from '@/utils/kiemTraForm'
import { docSoTien } from '@/utils/formQuyetDinh'
import type { LoiTruong } from '@/utils/formPhieuNhuCau'

/**
 * Form cấu hình nền tảng hợp đồng (đợt 3A – FR-PC, FR-KY, FR-DV, BR-36). Model giữ chuỗi; kiểm tra trả mã thông báo
 * (`{ ma, thamSo }`) để dịch ở component. Backend vẫn kiểm lại.
 */

const rongThanhNull = (s: string) => (s.trim() ? s.trim() : null)
type TenTruong = (k: string) => string

function batBuoc<K extends string>(loi: LoiTruong<K>, k: K, giaTri: string, ten: TenTruong): void {
  if (!giaTri.trim()) loi[k] = { ma: 'E0010', thamSo: { truong: ten(k) } }
}

/** Tiền / mức: rỗng ⇒ bỏ qua (trường tùy chọn), sai ⇒ E5102, ≤ 0 khi bắt buộc dương ⇒ E6033. */
function kiemSo<K extends string>(loi: LoiTruong<K>, k: K, so: number | null, duong: boolean): void {
  if (so === null) return
  if (Number.isNaN(so) || so < 0) loi[k] = { ma: 'E5102' }
  else if (duong && so <= 0) loi[k] = { ma: 'E6033' }
}

// ── Loại phụ cấp ──
export interface FormLoaiPhuCap {
  ma: string; ten: string; chiuThue: boolean; tinhBaoHiem: boolean; cachTinh: CachTinhPhuCap; mucMienThue: string
  /** Số tiền hay tỷ lệ % (analyze/dieu-chinh-lap-hop-dong P3); tỷ lệ bắt buộc chọn cơ sở tính. */
  donViTinh: DonViTinhPhuCap; coSoTinh: CoSoTinhPhuCap
}
export type TruongLoaiPhuCap = 'ma' | 'ten' | 'mucMienThue'

export const formLoaiPhuCapRong = (): FormLoaiPhuCap =>
  ({
    ma: '', ten: '', chiuThue: true, tinhBaoHiem: false, cachTinh: 'THEO_THANG', mucMienThue: '',
    donViTinh: 'SO_TIEN', coSoTinh: 'LUONG_CO_BAN',
  })

export const formTuLoaiPhuCap = (x: LoaiPhuCapFieldsFragment): FormLoaiPhuCap => ({
  ma: x.ma, ten: x.ten, chiuThue: x.chiuThue, tinhBaoHiem: x.tinhBaoHiem, cachTinh: x.cachTinh,
  mucMienThue: x.mucMienThue == null ? '' : String(x.mucMienThue),
  donViTinh: x.donViTinh, coSoTinh: x.coSoTinh ?? 'LUONG_CO_BAN',
})

export function kiemTraLoaiPhuCap(f: FormLoaiPhuCap, ten: TenTruong): LoiTruong<TruongLoaiPhuCap> {
  const loi: LoiTruong<TruongLoaiPhuCap> = {}
  batBuoc(loi, 'ma', f.ma, ten)
  batBuoc(loi, 'ten', f.ten, ten)
  kiemSo(loi, 'mucMienThue', docSoTien(f.mucMienThue), false)
  return loi
}

export const inputLoaiPhuCap = (f: FormLoaiPhuCap): TaoLoaiPhuCapInput => ({
  ma: f.ma.trim().toUpperCase(), ten: f.ten.trim(), chiuThue: f.chiuThue, tinhBaoHiem: f.tinhBaoHiem, cachTinh: f.cachTinh,
  mucMienThue: docSoTien(f.mucMienThue),
  donViTinh: f.donViTinh, coSoTinh: f.donViTinh === 'TY_LE' ? f.coSoTinh : null,
})

// ── Người ký đại diện ──
export interface FormNguoiKy {
  hoTen: string; chucVu: string; nhanVienId: number | null; laDaiDienPhapLuat: boolean; soGiayUyQuyen: string
  ngayUyQuyen: string; hieuLucTu: string; hieuLucDen: string
}
export type TruongNguoiKy = 'hoTen' | 'chucVu' | 'soGiayUyQuyen' | 'hieuLucTu' | 'hieuLucDen'

export const formNguoiKyRong = (homNay: string): FormNguoiKy => ({
  hoTen: '', chucVu: '', nhanVienId: null, laDaiDienPhapLuat: true, soGiayUyQuyen: '', ngayUyQuyen: '', hieuLucTu: homNay, hieuLucDen: '',
})

export const formTuNguoiKy = (x: NguoiKyDaiDienFieldsFragment): FormNguoiKy => ({
  hoTen: x.hoTen, chucVu: x.chucVu, nhanVienId: x.nhanVien?.id ?? null, laDaiDienPhapLuat: x.laDaiDienPhapLuat,
  soGiayUyQuyen: x.soGiayUyQuyen ?? '', ngayUyQuyen: x.ngayUyQuyen ?? '', hieuLucTu: x.hieuLucTu, hieuLucDen: x.hieuLucDen ?? '',
})

export function kiemTraNguoiKy(f: FormNguoiKy, ten: TenTruong): LoiTruong<TruongNguoiKy> {
  const loi: LoiTruong<TruongNguoiKy> = {}
  batBuoc(loi, 'hoTen', f.hoTen, ten)
  batBuoc(loi, 'chucVu', f.chucVu, ten)
  batBuoc(loi, 'hieuLucTu', f.hieuLucTu, ten)
  // BR-41 / TC-KY-03: không phải đại diện theo pháp luật ⇒ bắt buộc giấy ủy quyền.
  if (!f.laDaiDienPhapLuat && !f.soGiayUyQuyen.trim()) loi.soGiayUyQuyen = { ma: 'E6029' }
  if (f.hieuLucTu && f.hieuLucDen && f.hieuLucDen < f.hieuLucTu) loi.hieuLucDen = { ma: 'E0011' }
  return loi
}

export const inputNguoiKy = (f: FormNguoiKy): TaoNguoiKyDaiDienInput => ({
  hoTen: f.hoTen.trim(), chucVu: f.chucVu.trim(), nhanVienId: f.nhanVienId, laDaiDienPhapLuat: f.laDaiDienPhapLuat,
  soGiayUyQuyen: f.laDaiDienPhapLuat ? null : rongThanhNull(f.soGiayUyQuyen),
  ngayUyQuyen: f.laDaiDienPhapLuat ? null : rongThanhNull(f.ngayUyQuyen),
  hieuLucTu: f.hieuLucTu, hieuLucDen: rongThanhNull(f.hieuLucDen),
})

// ── Thông tin đơn vị ──
export type FormThongTinDonVi = Omit<{ [K in keyof ThongTinDonViFieldsFragment]: string }, 'vung' | 'rowVersion' | '__typename'> & {
  vung: VungLuongToiThieu
}
export type TruongThongTinDonVi = 'tenPhapNhan' | 'email'

export const formTuThongTinDonVi = (x: ThongTinDonViFieldsFragment): FormThongTinDonVi => ({
  tenPhapNhan: x.tenPhapNhan, tenVietTat: x.tenVietTat ?? '', maSoThue: x.maSoThue ?? '', diaChi: x.diaChi ?? '',
  dienThoai: x.dienThoai ?? '', email: x.email ?? '', soTaiKhoan: x.soTaiKhoan ?? '', nganHang: x.nganHang ?? '', vung: x.vung,
  diaDiemLamViecMacDinh: x.diaDiemLamViecMacDinh ?? '',
  thoiGioLamViecBo: x.thoiGioLamViecBo ?? '', thoiGioLamViecXoayCa: x.thoiGioLamViecXoayCa ?? '',
})

export function kiemTraThongTinDonVi(f: FormThongTinDonVi, ten: TenTruong): LoiTruong<TruongThongTinDonVi> {
  const loi: LoiTruong<TruongThongTinDonVi> = {}
  batBuoc(loi, 'tenPhapNhan', f.tenPhapNhan, ten)
  if (f.email.trim() && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(f.email.trim())) loi.email = { ma: 'E6034' }
  return loi
}

export const inputThongTinDonVi = (f: FormThongTinDonVi) => ({
  tenPhapNhan: f.tenPhapNhan.trim(), tenVietTat: rongThanhNull(f.tenVietTat), maSoThue: rongThanhNull(f.maSoThue),
  diaChi: rongThanhNull(f.diaChi), dienThoai: rongThanhNull(f.dienThoai), email: rongThanhNull(f.email),
  soTaiKhoan: rongThanhNull(f.soTaiKhoan), nganHang: rongThanhNull(f.nganHang), vung: f.vung,
  diaDiemLamViecMacDinh: rongThanhNull(f.diaDiemLamViecMacDinh),
  thoiGioLamViecBo: rongThanhNull(f.thoiGioLamViecBo), thoiGioLamViecXoayCa: rongThanhNull(f.thoiGioLamViecXoayCa),
})

// ── Lương tối thiểu vùng ──
export interface FormLuongToiThieuVung { vung: VungLuongToiThieu; mucThang: string; mucGio: string; ngayHieuLuc: string; canCu: string }
export type TruongLuongToiThieuVung = 'mucThang' | 'mucGio' | 'ngayHieuLuc'

export const formLuongToiThieuVungRong = (vung: VungLuongToiThieu): FormLuongToiThieuVung =>
  ({ vung, mucThang: '', mucGio: '', ngayHieuLuc: '', canCu: '' })

export const formTuLuongToiThieuVung = (x: LuongToiThieuVungFieldsFragment): FormLuongToiThieuVung => ({
  vung: x.vung, mucThang: String(x.mucThang), mucGio: String(x.mucGio), ngayHieuLuc: x.ngayHieuLuc, canCu: x.canCu ?? '',
})

export function kiemTraLuongToiThieuVung(f: FormLuongToiThieuVung, ten: TenTruong): LoiTruong<TruongLuongToiThieuVung> {
  const loi: LoiTruong<TruongLuongToiThieuVung> = {}
  batBuoc(loi, 'mucThang', f.mucThang, ten)
  batBuoc(loi, 'mucGio', f.mucGio, ten)
  batBuoc(loi, 'ngayHieuLuc', f.ngayHieuLuc, ten)
  if (!loi.mucThang) kiemSo(loi, 'mucThang', docSoTien(f.mucThang), true)
  if (!loi.mucGio) kiemSo(loi, 'mucGio', docSoThapPhan(f.mucGio) ?? Number.NaN, true)
  return loi
}

export const inputLuongToiThieuVung = (f: FormLuongToiThieuVung): ThemLuongToiThieuVungInput => ({
  vung: f.vung, mucThang: docSoTien(f.mucThang) ?? 0, mucGio: docSoThapPhan(f.mucGio) ?? 0, ngayHieuLuc: f.ngayHieuLuc,
  canCu: rongThanhNull(f.canCu),
})
