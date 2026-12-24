import type { KhaiBaoNgayNghiTuanMucInput, LoaiNgayLich } from '@/graphql/generated/graphql'
import { congNgay } from '@/utils/formNghiPhep'

/**
 * Lưới Lịch nghỉ tuần (module-4/05 §3.3): thay đổi chưa lưu giữ trong `Map<khoa, laNgayNghi>`;
 * ô lễ / ngoài thời gian làm việc / kỳ đã chốt bị khóa. Bấm lại về giá trị gốc ⇒ bỏ thay đổi đó.
 */
export interface ONgay { ngay: string; loai: LoaiNgayLich; daKhaiBao: boolean; daChot: boolean }
export type ThayDoiNghiTuan = Map<string, boolean>

export const SO_NGAY_LUOI = 14

export const khoaO = (nhanVienId: number, ngay: string): string => `${nhanVienId}|${ngay}`

export const dsNgayTu = (dau: string, soNgay = SO_NGAY_LUOI): string[] =>
  Array.from({ length: soNgay }, (_, i) => congNgay(dau, i))

export const oBiKhoa = (o: ONgay): boolean => o.daChot || o.loai === 'LE' || o.loai === 'KHONG_THUOC_NHAN_SU'

/** Loại hiển thị của ô sau khi áp thay đổi chưa lưu. */
export function loaiHienThi(nhanVienId: number, o: ONgay, thayDoi: ThayDoiNghiTuan): LoaiNgayLich {
  const moi = thayDoi.get(khoaO(nhanVienId, o.ngay))
  if (moi === undefined) return o.loai
  return moi ? 'NGHI_TUAN' : 'LAM_VIEC'
}

/** Đổi ô làm ⇄ nghỉ tuần; trả Map mới (không sửa Map cũ). Ô khóa ⇒ trả nguyên Map. */
export function doiO(nhanVienId: number, o: ONgay, thayDoi: ThayDoiNghiTuan): ThayDoiNghiTuan {
  if (oBiKhoa(o)) return thayDoi
  const khoa = khoaO(nhanVienId, o.ngay)
  const nghiMoi = loaiHienThi(nhanVienId, o, thayDoi) !== 'NGHI_TUAN'
  const ketQua = new Map(thayDoi)
  if (nghiMoi === (o.loai === 'NGHI_TUAN')) ketQua.delete(khoa)
  else ketQua.set(khoa, nghiMoi)
  return ketQua
}

/** Gom thay đổi theo nhân viên để gửi `khaiBaoNgayNghiTuan` (mỗi NV một lần, ngày tăng dần). */
export function gomThayDoi(thayDoi: ThayDoiNghiTuan): { nhanVienId: number; dsNgay: KhaiBaoNgayNghiTuanMucInput[] }[] {
  const theoNv = new Map<number, KhaiBaoNgayNghiTuanMucInput[]>()
  for (const [khoa, laNgayNghi] of thayDoi) {
    const [id, ngay = ''] = khoa.split('|')
    const nhanVienId = Number(id)
    const ds = theoNv.get(nhanVienId) ?? []
    ds.push({ ngay, laNgayNghi })
    theoNv.set(nhanVienId, ds)
  }
  return [...theoNv.entries()]
    .sort(([a], [b]) => a - b)
    .map(([nhanVienId, dsNgay]) => ({ nhanVienId, dsNgay: dsNgay.sort((a, b) => a.ngay.localeCompare(b.ngay)) }))
}
