import type { NhomGiaoDien, PhamViDuLieu } from '@/graphql/generated/graphql'

/** Điều kiện truy cập – dùng CHUNG cho menu, lối tắt Dashboard và route guard. */
export interface DieuKienTruyCap {
  /** Cần ÍT NHẤT MỘT mã quyền trong danh sách (OR). Bỏ trống = chỉ cần đăng nhập. */
  quyen?: readonly string[]
  /** Phạm vi tối thiểu của quyền thỏa mãn: CA_NHAN < BO_PHAN < TOAN_KHACH_SAN. */
  phamViToiThieu?: PhamViDuLieu
  /** Giới hạn theo nhóm giao diện (chỉ dùng cho mục quản trị thuần UI). */
  nhom?: readonly NhomGiaoDien[]
  /** Tài khoản phải liên kết hồ sơ nhân viên (nhóm "Cá nhân"). */
  canNhanVien?: boolean
}

/** Phần thông tin người dùng cần để xét quyền (khớp fragment `ThongTinNguoiDungFields`). */
export interface NguoiDungPhanQuyen {
  quyen: ReadonlyArray<{ ma: string; phamVi: PhamViDuLieu }>
  nhomGiaoDien: NhomGiaoDien
  nhanVienId: number | null
}

export const THU_TU_PHAM_VI: Readonly<Record<PhamViDuLieu, number>> = { CA_NHAN: 0, BO_PHAN: 1, TOAN_KHACH_SAN: 2 }

export const TEN_PHAM_VI: Readonly<Record<PhamViDuLieu, string>> = {
  CA_NHAN: 'Cá nhân',
  BO_PHAN: 'Bộ phận',
  TOAN_KHACH_SAN: 'Toàn khách sạn',
}

/** Phạm vi của một quyền; null = không có quyền. */
export function phamViCuaQuyen(nguoiDung: NguoiDungPhanQuyen | null, ma: string): PhamViDuLieu | null {
  return nguoiDung?.quyen.find((q) => q.ma === ma)?.phamVi ?? null
}

export function coQuyen(nguoiDung: NguoiDungPhanQuyen | null, ma: string, toiThieu: PhamViDuLieu = 'CA_NHAN'): boolean {
  const phamVi = phamViCuaQuyen(nguoiDung, ma)
  return phamVi !== null && THU_TU_PHAM_VI[phamVi] >= THU_TU_PHAM_VI[toiThieu]
}

/** Người dùng thỏa điều kiện truy cập: OR các mã quyền (phạm vi rộng nhất ≥ tối thiểu) AND nhóm AND liên kết NV. */
export function thoaMan(dieuKien: DieuKienTruyCap | undefined, nguoiDung: NguoiDungPhanQuyen | null): boolean {
  if (!nguoiDung) return false
  if (!dieuKien) return true
  if (dieuKien.canNhanVien && nguoiDung.nhanVienId === null) return false
  if (dieuKien.nhom && !dieuKien.nhom.includes(nguoiDung.nhomGiaoDien)) return false
  if (dieuKien.quyen && dieuKien.quyen.length > 0) {
    const toiThieu = dieuKien.phamViToiThieu ?? 'CA_NHAN'
    return dieuKien.quyen.some((ma) => coQuyen(nguoiDung, ma, toiThieu))
  }
  return true
}

/**
 * Chống open redirect: chỉ nhận đường dẫn nội bộ – bắt đầu bằng `/`, không phải `//` hay `/\`
 * (trình duyệt hiểu là URL khác domain).
 */
export function laDuongDanNoiBo(giaTri: unknown): giaTri is string {
  return typeof giaTri === 'string' && giaTri.startsWith('/') && !giaTri.startsWith('//') && !giaTri.startsWith('/\\')
}

/** `query.quayLai` hợp lệ hoặc `/`. */
export function duongDanQuayLai(giaTri: unknown): string {
  const dauTien: unknown = Array.isArray(giaTri) ? giaTri[0] : giaTri
  return laDuongDanNoiBo(dauTien) ? dauTien : '/'
}
