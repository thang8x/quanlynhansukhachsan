import type { PhamViDuLieu, QuyenCuaVaiTroFieldsFragment, QuyenVaiTroInput } from '@/graphql/generated/graphql'
import type { LuaChon } from '@/types/ui'

/** Trạng thái một quyền trong bản nháp ma trận (module-2/05 §3.8). */
export interface OQuyen {
  duocCap: boolean
  phamVi: PhamViDuLieu | null
}

/** Bản nháp: quyenId → trạng thái. */
export type BanNhapQuyen = Record<number, OQuyen>

export interface NhomPhanHe {
  phanHe: string
  dong: QuyenCuaVaiTroFieldsFragment[]
}

export const LUA_CHON_PHAM_VI: LuaChon<PhamViDuLieu>[] = [
  { value: 'CA_NHAN', label: 'Cá nhân' },
  { value: 'BO_PHAN', label: 'Bộ phận' },
  { value: 'TOAN_KHACH_SAN', label: 'Toàn khách sạn' },
]

/** Quyền không có phạm vi luôn lưu TOAN_KHACH_SAN (BR backend PHAM_VI_KHONG_HOP_LE). */
const PHAM_VI_KHONG_PHAN_CAP: PhamViDuLieu = 'TOAN_KHACH_SAN'
/** Bật mới một quyền có phạm vi → mặc định hẹp nhất (đặc quyền tối thiểu). */
export const PHAM_VI_MAC_DINH: PhamViDuLieu = 'CA_NHAN'

export function taoBanNhap(dong: readonly QuyenCuaVaiTroFieldsFragment[]): BanNhapQuyen {
  const nhap: BanNhapQuyen = {}
  for (const d of dong) nhap[d.quyen.id] = { duocCap: d.duocCap, phamVi: d.duocCap ? d.phamVi : null }
  return nhap
}

/** Gom theo phân hệ, giữ thứ tự xuất hiện từ backend. */
export function nhomTheoPhanHe(dong: readonly QuyenCuaVaiTroFieldsFragment[]): NhomPhanHe[] {
  const nhom = new Map<string, QuyenCuaVaiTroFieldsFragment[]>()
  for (const d of dong) {
    const ds = nhom.get(d.quyen.phanHe)
    if (ds) ds.push(d)
    else nhom.set(d.quyen.phanHe, [d])
  }
  return [...nhom].map(([phanHe, ds]) => ({ phanHe, dong: ds }))
}

/** Bật/tắt một quyền trong bản nháp (trả bản mới – không sửa tại chỗ). */
export function datQuyen(nhap: BanNhapQuyen, d: QuyenCuaVaiTroFieldsFragment, duocCap: boolean): BanNhapQuyen {
  const phamVi = !duocCap ? null : d.quyen.coPhamVi ? (nhap[d.quyen.id]?.phamVi ?? PHAM_VI_MAC_DINH) : PHAM_VI_KHONG_PHAN_CAP
  return { ...nhap, [d.quyen.id]: { duocCap, phamVi } }
}

export function datPhamVi(nhap: BanNhapQuyen, quyenId: number, phamVi: PhamViDuLieu): BanNhapQuyen {
  return { ...nhap, [quyenId]: { duocCap: true, phamVi } }
}

const khac = (a: OQuyen | undefined, b: OQuyen | undefined): boolean =>
  (a?.duocCap ?? false) !== (b?.duocCap ?? false) || (Boolean(a?.duocCap) && a?.phamVi !== b?.phamVi)

/** Một quyền có khác bản gốc không (tô nền dòng đã đổi). */
export function quyenDaDoi(goc: BanNhapQuyen, nhap: BanNhapQuyen, quyenId: number): boolean {
  return khac(goc[quyenId], nhap[quyenId])
}

/** Số quyền khác bản gốc ("Đã đổi N quyền"). */
export function demThayDoi(goc: BanNhapQuyen, nhap: BanNhapQuyen): number {
  const ids = new Set([...Object.keys(goc), ...Object.keys(nhap)].map(Number))
  let n = 0
  for (const id of ids) if (khac(goc[id], nhap[id])) n++
  return n
}

/** Bản nháp → input `capNhatQuyenVaiTro` (danh sách đầy đủ quyền được cấp). */
export function sangInputQuyen(dong: readonly QuyenCuaVaiTroFieldsFragment[], nhap: BanNhapQuyen): QuyenVaiTroInput[] {
  return dong
    .filter((d) => nhap[d.quyen.id]?.duocCap)
    .map((d) => ({
      quyenId: d.quyen.id,
      phamVi: d.quyen.coPhamVi ? (nhap[d.quyen.id]?.phamVi ?? PHAM_VI_MAC_DINH) : PHAM_VI_KHONG_PHAN_CAP,
    }))
}
