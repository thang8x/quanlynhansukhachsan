import type { LoaiHopDong } from '@/graphql/generated/graphql'
import { chuyenThanhNgay, sangLocalDate } from '@/utils/dinhDang'

/** Logic thuần đợt 3C (mẫu văn bản, in trình ký, xác nhận ký) – không phụ thuộc Vue/Apollo. */

/** Thứ tự nhóm trường trộn như danh mục backend (`DanhMucTruongTron`). */
export const DS_NHOM_TRUONG = ['DonVi', 'NguoiKy', 'NLD', 'HD', 'PhuCap', 'HeThong'] as const

/** Đuôi tệp mẫu được tải lên (backend chỉ nhận .docx – E6022). */
export const DUOI_MAU_VAN_BAN = ['docx']
/** Dung lượng tối đa tệp mẫu phía client (MB) – backend vẫn kiểm (E2102). */
export const DUNG_LUONG_MAU_TOI_DA_MB = 10

interface CoNhom { ma: string; nhom: string }

/** Gom trường theo nhóm, giữ thứ tự nhóm chuẩn rồi tới nhóm lạ (nếu backend thêm). */
export function nhomTruongTron<T extends CoNhom>(ds: readonly T[]): { nhom: string; truong: T[] }[] {
  const theoNhom = new Map<string, T[]>()
  for (const x of ds) {
    const nhom = theoNhom.get(x.nhom)
    if (nhom) nhom.push(x)
    else theoNhom.set(x.nhom, [x])
  }
  const thuTu = (n: string) => {
    const i = (DS_NHOM_TRUONG as readonly string[]).indexOf(n)
    return i < 0 ? DS_NHOM_TRUONG.length : i
  }
  return [...theoNhom.entries()].sort((a, b) => thuTu(a[0]) - thuTu(b[0])).map(([nhom, truong]) => ({ nhom, truong }))
}

/** Cú pháp chèn vào Word để sao chép: trường lặp dùng tên ngắn trong khối `{{#Vong}}…{{/Vong}}`. */
export function cuPhapTruong(truong: { ma: string; vongLap?: string | null }): string {
  const ten = truong.vongLap && truong.ma.startsWith(`${truong.vongLap}.`) ? truong.ma.slice(truong.vongLap.length + 1) : truong.ma
  return `{{${ten}}}`
}

/** Lần in mặc định khi xác nhận ký: lần mới nhất còn hiệu lực (khớp backend khi không chọn). */
export function lanInMacDinh<T extends { id: number; lanIn: number; conHieuLuc: boolean }>(ds: readonly T[]): T | null {
  return ds.filter((x) => x.conHieuLuc).reduce<T | null>((moi, x) => (!moi || x.lanIn > moi.lanIn ? x : moi), null)
}

/** Ngày ký thực tế hợp lệ: từ ngày duyệt (giờ máy) tới hôm nay – backend kiểm lại (E6014). */
export function khoangNgayKy(ngayDuyet: string | null | undefined, homNay: string): { min?: string; max: string } {
  const duyet = chuyenThanhNgay(ngayDuyet ?? null)
  return { min: duyet ? sangLocalDate(duyet) : undefined, max: homNay }
}

export type ThongBaoKy =
  | { kieu: 'hieuLuc'; ma: 'N6008' }
  | { kieu: 'choHieuLuc'; ma: 'N6009' }
  | { kieu: 'loiKichHoat'; ma: 'W6011'; maLoi: string }

/**
 * Thông báo sau xác nhận ký. `canhBao` có thể chứa W6010 (`KY_SAU_NGAY_HIEU_LUC`) và/hoặc mã lỗi kích hoạt
 * (Q-3C-07: HĐ giữ "Đã ký") – mã lỗi = phần tử không phải cảnh báo ký trễ.
 */
export function thongBaoSauKy(kq: { daKichHoat: boolean; canhBao: readonly string[] }, ngayHieuLuc: string, homNay: string): ThongBaoKy {
  if (kq.daKichHoat) return { kieu: 'hieuLuc', ma: 'N6008' }
  const maLoi = kq.canhBao.find((m) => m !== MA_KY_SAU_NGAY_HIEU_LUC)
  if (maLoi && ngayHieuLuc <= homNay) return { kieu: 'loiKichHoat', ma: 'W6011', maLoi }
  return { kieu: 'choHieuLuc', ma: 'N6009' }
}

export const MA_KY_SAU_NGAY_HIEU_LUC = 'KY_SAU_NGAY_HIEU_LUC'

/** Mẫu áp dụng cho loại HĐ: đúng loại hoặc mẫu chung (loại null). */
export const mauApDungCho = (mau: { loaiHopDong?: LoaiHopDong | null }, loai: LoaiHopDong): boolean =>
  !mau.loaiHopDong || mau.loaiHopDong === loai

/** Ví dụ cú pháp hiển thị trong hướng dẫn (đặt ở script – chuỗi `}}` trong template Vue bị hiểu là đóng mustache). */
export const VI_DU_TRUONG = { vd: '{{HD.So}}', mo: '{{#PhuCap}}', dong: '{{/PhuCap}}' } as const
