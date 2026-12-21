import type {
  CapNhatQuyetDinhInput,
  LoaiQuyetDinh,
  NhomLaoDong,
  QuyetDinhFieldsFragment,
  TaoQuyetDinhInput,
} from '@/graphql/generated/graphql'

/**
 * Trạng thái form quyết định (tạo / sửa nháp) – khớp `TaoQuyetDinhInput` / `CapNhatQuyetDinhInput` (04 §13).
 * Trường theo loại (backend KiemTraQuyetDinh): công tác = TIEP_NHAN/DIEU_CHUYEN, chức vụ = BO_NHIEM/MIEN_NHIEM,
 * thôi việc = THOI_VIEC, khen thưởng/kỷ luật = nội dung + số tiền.
 */
export interface FormQuyetDinh {
  loai: LoaiQuyetDinh | null
  nhanVienId: number | null
  ngayHieuLuc: string
  ngayHetHieuLuc: string
  soQuyetDinh: string
  noiDung: string
  boPhanMoiId: number | null
  chucDanhMoiId: number | null
  capBacMoiId: number | null
  nhomLaoDongMoi: NhomLaoDong | null
  chucVuId: number | null
  boPhanChucVuId: number | null
  laKiemNhiem: boolean
  lyDoNghiViecId: number | null
  soTien: string
}

export type TruongLoi = 'loai' | 'nhanVienId' | 'ngayHieuLuc' | 'ngayHetHieuLuc' | 'noiDung' | 'boPhanMoiId'
  | 'chucDanhMoiId' | 'chucVuId' | 'boPhanChucVuId' | 'lyDoNghiViecId' | 'soTien'
/** Lỗi theo trường: mã thông báo + tham số (dịch ở component để đổi ngôn ngữ vẫn đúng). */
export type LoiFormQuyetDinh = Partial<Record<TruongLoi, { ma: string; thamSo?: Record<string, string> }>>

export const DO_DAI_QD = { soQuyetDinh: 50, noiDung: 2000, lyDo: 1000, nguoiKy: 200 } as const

export type NhomTruong = 'congTac' | 'chucVu' | 'thoiViec' | 'tien' | 'khac'
export function nhomTruong(loai: LoaiQuyetDinh | null): NhomTruong {
  switch (loai) {
    case 'TIEP_NHAN':
    case 'DIEU_CHUYEN':
      return 'congTac'
    case 'BO_NHIEM':
    case 'MIEN_NHIEM':
      return 'chucVu'
    case 'THOI_VIEC':
      return 'thoiViec'
    case 'KHEN_THUONG':
    case 'KY_LUAT':
      return 'tien'
    default:
      return 'khac'
  }
}

export function formRong(): FormQuyetDinh {
  return {
    loai: null, nhanVienId: null, ngayHieuLuc: '', ngayHetHieuLuc: '', soQuyetDinh: '', noiDung: '',
    boPhanMoiId: null, chucDanhMoiId: null, capBacMoiId: null, nhomLaoDongMoi: null,
    chucVuId: null, boPhanChucVuId: null, laKiemNhiem: false, lyDoNghiViecId: null, soTien: '',
  }
}

export function formTuQuyetDinh(qd: QuyetDinhFieldsFragment): FormQuyetDinh {
  return {
    loai: qd.loai,
    nhanVienId: qd.nhanVienId,
    ngayHieuLuc: qd.ngayHieuLuc,
    ngayHetHieuLuc: qd.ngayHetHieuLuc ?? '',
    soQuyetDinh: qd.soQuyetDinh ?? '',
    noiDung: qd.noiDung ?? '',
    boPhanMoiId: qd.boPhanMoiId ?? null,
    chucDanhMoiId: qd.chucDanhMoiId ?? null,
    capBacMoiId: qd.capBacMoiId ?? null,
    nhomLaoDongMoi: qd.nhomLaoDongMoi ?? null,
    chucVuId: qd.chucVuId ?? null,
    boPhanChucVuId: qd.boPhanChucVuId ?? null,
    laKiemNhiem: qd.laKiemNhiem,
    lyDoNghiViecId: qd.lyDoNghiViecId ?? null,
    soTien: qd.soTien == null ? '' : String(qd.soTien),
  }
}

/** Số tiền nhập tự do ("1.500.000" hoặc "1500000") → số; rỗng ⇒ null; sai ⇒ NaN. */
export function docSoTien(chuoi: string): number | null {
  const gon = chuoi.replace(/[.\s,_]/g, '')
  if (!gon) return null
  return /^\d+$/.test(gon) ? Number(gon) : Number.NaN
}

const rongThanhNull = (s: string) => (s.trim() ? s.trim() : null)

/** Phần thông tin chung của 2 input – backend tự xóa trường không thuộc loại, client chỉ gửi đúng nhóm cho gọn. */
function thongTin(f: FormQuyetDinh) {
  const nhom = nhomTruong(f.loai)
  return {
    ngayHieuLuc: f.ngayHieuLuc,
    ngayHetHieuLuc: rongThanhNull(f.ngayHetHieuLuc),
    soQuyetDinh: rongThanhNull(f.soQuyetDinh),
    noiDung: rongThanhNull(f.noiDung),
    boPhanMoiId: nhom === 'congTac' ? f.boPhanMoiId : null,
    chucDanhMoiId: nhom === 'congTac' ? f.chucDanhMoiId : null,
    capBacMoiId: nhom === 'congTac' ? f.capBacMoiId : null,
    nhomLaoDongMoi: nhom === 'congTac' ? f.nhomLaoDongMoi : null,
    chucVuId: nhom === 'chucVu' ? f.chucVuId : null,
    boPhanChucVuId: nhom === 'chucVu' ? f.boPhanChucVuId : null,
    laKiemNhiem: f.loai === 'BO_NHIEM' ? f.laKiemNhiem : false,
    lyDoNghiViecId: nhom === 'thoiViec' ? f.lyDoNghiViecId : null,
    soTien: nhom === 'tien' ? docSoTien(f.soTien) : null,
  }
}

export function sangInputTao(f: FormQuyetDinh): TaoQuyetDinhInput {
  return { loai: f.loai as LoaiQuyetDinh, nhanVienId: f.nhanVienId as number, ...thongTin(f) }
}

export function sangInputCapNhat(f: FormQuyetDinh, id: number, rowVersion: string): CapNhatQuyetDinhInput {
  return { id, rowVersion, ...thongTin(f) }
}

/** Kiểm tra phía client (trùng quy tắc backend) – trả lỗi theo trường; rỗng = hợp lệ. `nhan(truong)` dịch tên trường. */
export function kiemTraForm(f: FormQuyetDinh, nhan: (truong: string) => string): LoiFormQuyetDinh {
  const loi: LoiFormQuyetDinh = {}
  const batBuoc = (k: TruongLoi, coGiaTri: boolean, tenTruong: string) => {
    if (!coGiaTri) loi[k] = { ma: 'E0010', thamSo: { truong: nhan(tenTruong) } }
  }
  batBuoc('loai', f.loai !== null, 'loai')
  batBuoc('nhanVienId', f.nhanVienId !== null, 'nhanVien')
  batBuoc('ngayHieuLuc', !!f.ngayHieuLuc, f.loai === 'THOI_VIEC' ? 'ngayNghiViec' : 'ngayHieuLuc')
  if (f.ngayHieuLuc && f.ngayHetHieuLuc && f.ngayHetHieuLuc < f.ngayHieuLuc) loi.ngayHetHieuLuc = { ma: 'E0011' }

  switch (nhomTruong(f.loai)) {
    case 'congTac':
      batBuoc('boPhanMoiId', f.boPhanMoiId !== null, 'boPhanMoi')
      batBuoc('chucDanhMoiId', f.chucDanhMoiId !== null, 'chucDanhMoi')
      break
    case 'chucVu':
      batBuoc('chucVuId', f.chucVuId !== null, 'chucVu')
      batBuoc('boPhanChucVuId', f.boPhanChucVuId !== null, 'boPhanChucVu')
      break
    case 'thoiViec':
      batBuoc('lyDoNghiViecId', f.lyDoNghiViecId !== null, 'lyDoNghiViec')
      break
    case 'tien': {
      batBuoc('noiDung', !!f.noiDung.trim(), 'noiDung')
      const tien = docSoTien(f.soTien)
      if (tien !== null && Number.isNaN(tien)) loi.soTien = { ma: 'E0010', thamSo: { truong: nhan('soTien') } }
      break
    }
  }
  return loi
}

/** Giá trị mở sẵn form tạo (lối tắt từ Tổ chức / hồ sơ NV). */
export interface GiaTriKhoiTaoQuyetDinh {
  loai: LoaiQuyetDinh
  nhanVienId: number | null
  /** Bộ phận gợi ý (bổ nhiệm: bộ phận của chức vụ; công tác: bộ phận mới). */
  boPhanId?: number | null
  nhanVien?: { id: number; hoTen: string; maNhanVien: string; tenBoPhan: string } | null
}
