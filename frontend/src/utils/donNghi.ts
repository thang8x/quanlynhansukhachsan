import type { BuoiNghi, TrangThaiDon } from '@/graphql/generated/graphql'
import type { StatusVariant } from '@/types/ui'

/** Tiện ích thuần cho đơn nghỉ (đợt 4C – module-4/05 §3, §4). Ngày dạng `yyyy-MM-dd`, tính theo UTC để không lệch múi giờ. */

export const BIEN_THE_TRANG_THAI_DON: Record<TrangThaiDon, StatusVariant> = {
  CHO_DUYET: 'warning',
  TBP_DA_DUYET: 'warning',
  CHO_GM_DUYET: 'brass',
  DA_DUYET: 'success',
  TU_CHOI: 'danger',
  DA_HUY: 'neutral',
}

/** Trạng thái còn hiệu lực trên lịch (mặc định của lịch nghỉ phép – 05 §3.11). */
export const TRANG_THAI_HIEU_LUC: TrangThaiDon[] = ['CHO_DUYET', 'CHO_GM_DUYET', 'DA_DUYET']
export const TRANG_THAI_CHO: TrangThaiDon[] = ['CHO_DUYET', 'TBP_DA_DUYET', 'CHO_GM_DUYET']

export const laChoDuyet = (tt: TrangThaiDon): boolean => TRANG_THAI_CHO.includes(tt)
export const laDaDong = (tt: TrangThaiDon): boolean => tt === 'TU_CHOI' || tt === 'DA_HUY'

function sangUtc(ngay: string): number {
  const [y, m, d] = ngay.split('-').map(Number)
  return Date.UTC(y!, m! - 1, d!)
}

function tuUtc(ms: number): string {
  return new Date(ms).toISOString().slice(0, 10)
}

const MOT_NGAY = 86_400_000

export function congNgay(ngay: string, soNgay: number): string {
  return tuUtc(sangUtc(ngay) + soNgay * MOT_NGAY)
}

/** Số ngày giữa hai ngày (b − a). */
export function khoangNgay(a: string, b: string): number {
  return Math.round((sangUtc(b) - sangUtc(a)) / MOT_NGAY)
}

/** Thứ trong tuần: 0 = CN … 6 = T7. */
export function thuCuaNgay(ngay: string): number {
  return new Date(sangUtc(ngay)).getUTCDay()
}

/** Danh sách ngày trong [tu, den] (tính cả hai đầu). */
export function cacNgay(tu: string, den: string): string[] {
  const n = khoangNgay(tu, den)
  return n < 0 ? [] : Array.from({ length: n + 1 }, (_, i) => congNgay(tu, i))
}

/** Thứ Hai của tuần chứa ngày. */
export function dauTuan(ngay: string): string {
  const thu = thuCuaNgay(ngay)
  return congNgay(ngay, thu === 0 ? -6 : 1 - thu)
}

export function dauThang(ngay: string): string {
  return `${ngay.slice(0, 7)}-01`
}

export function cuoiThang(ngay: string): string {
  const [y, m] = ngay.split('-').map(Number)
  return tuUtc(Date.UTC(y!, m!, 0))
}

/** Khoảng hiển thị theo kiểu tuần / tháng / quý tính từ một ngày neo. */
export type KieuKhoang = 'tuan' | 'thang' | 'quy'
export function khoangTheoKieu(neo: string, kieu: KieuKhoang): { tu: string; den: string } {
  if (kieu === 'tuan') {
    const tu = dauTuan(neo)
    return { tu, den: congNgay(tu, 6) }
  }
  if (kieu === 'thang') return { tu: dauThang(neo), den: cuoiThang(neo) }
  const [y, m] = neo.split('-').map(Number)
  const thangDau = Math.floor((m! - 1) / 3) * 3 + 1
  const tu = `${y}-${String(thangDau).padStart(2, '0')}-01`
  return { tu, den: cuoiThang(`${y}-${String(thangDau + 2).padStart(2, '0')}-01`) }
}

/** Dời khoảng sang kỳ trước / sau theo kiểu. */
export function doiKhoang(neo: string, kieu: KieuKhoang, huong: 1 | -1): string {
  if (kieu === 'tuan') return congNgay(neo, 7 * huong)
  const [y, m] = neo.split('-').map(Number)
  const buoc = kieu === 'thang' ? 1 : 3
  const t = (m! - 1) + buoc * huong
  const nam = y! + Math.floor(t / 12)
  const thang = ((t % 12) + 12) % 12 + 1
  return `${nam}-${String(thang).padStart(2, '0')}-01`
}

/** Nhóm phần tử theo tuần của ngày bắt đầu (chế độ danh sách – 05 §3.11), sắp theo ngày rồi khóa phụ. */
export function nhomTheoTuan<T>(ds: readonly T[], tuNgay: (x: T) => string, khoaPhu: (x: T) => string): { tuan: string; muc: T[] }[] {
  const sap = [...ds].sort((a, b) => tuNgay(a).localeCompare(tuNgay(b)) || khoaPhu(a).localeCompare(khoaPhu(b), 'vi'))
  const nhom = new Map<string, T[]>()
  for (const x of sap) {
    const k = dauTuan(tuNgay(x))
    nhom.set(k, [...(nhom.get(k) ?? []), x])
  }
  return [...nhom.entries()].map(([tuan, muc]) => ({ tuan, muc }))
}

/** Mô tả buổi ở đầu / cuối khoảng: chỉ ghi khi không phải cả ngày. */
export function coBuoi(buoi: BuoiNghi): boolean {
  return buoi !== 'CA_NGAY'
}

/** Mã cảnh báo backend (`W7xxx`) có bản dịch hay không – mã lạ bỏ qua. */
export const CANH_BAO_DON = ['W7002', 'W7005', 'W7007', 'W7009'] as const
export function laCanhBaoDon(ma: string): ma is (typeof CANH_BAO_DON)[number] {
  return (CANH_BAO_DON as readonly string[]).includes(ma)
}
