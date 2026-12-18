import type { LuaChon, NutCay } from '@/types/ui'

/** Tối thiểu để dựng cây – khớp `BoPhanFieldsFragment`. */
export interface BoPhanPhang {
  id: number
  ma: string
  ten: string
  boPhanChaId?: number | null
  dangHoatDong: boolean
  soNhanVienDangLam: number
}

function nhomTheoCha<T extends BoPhanPhang>(ds: readonly T[]): Map<number | null, T[]> {
  const ids = new Set(ds.map((b) => b.id))
  const theoCha = new Map<number | null, T[]>()
  for (const b of ds) {
    // Cha không có trong danh sách (VD: đã ngừng và đang ẩn) → coi như gốc để không mất nút
    const cha = b.boPhanChaId != null && ids.has(b.boPhanChaId) ? b.boPhanChaId : null
    const nhom = theoCha.get(cha) ?? []
    nhom.push(b)
    theoCha.set(cha, nhom)
  }
  return theoCha
}

/**
 * Cây cho `WinTreeView`. Backend trả số NV trực tiếp của từng bộ phận;
 * số hiển thị trên nút là tổng gồm mọi bộ phận con (module-2/05 §3.1).
 */
export function taoCayBoPhan(ds: readonly BoPhanPhang[]): NutCay[] {
  const theoCha = nhomTheoCha(ds)
  const dung = (chaId: number | null): { nut: NutCay[]; tong: number } => {
    let tong = 0
    const nut = (theoCha.get(chaId) ?? []).map((b) => {
      const con = dung(b.id)
      const soNv = b.soNhanVienDangLam + con.tong
      tong += soNv
      return { id: b.id, label: b.ten, phu: soNv, mo: !b.dangHoatDong, children: con.nut.length ? con.nut : undefined }
    })
    return { nut, tong }
  }
  return dung(null).nut
}

/** Tổng NV đang làm của một bộ phận gồm cả cấp con. */
export function tongNhanVien(ds: readonly BoPhanPhang[], id: number): number {
  const theoCha = nhomTheoCha(ds)
  const dem = (bpId: number): number =>
    (ds.find((b) => b.id === bpId)?.soNhanVienDangLam ?? 0) + (theoCha.get(bpId) ?? []).reduce((s, c) => s + dem(c.id), 0)
  return dem(id)
}

/** Id của bộ phận và mọi hậu duệ – loại khỏi ô chọn "bộ phận cha" để tránh vòng lặp. */
export function hauDueVaChinhNo(ds: readonly BoPhanPhang[], id: number): Set<number> {
  const theoCha = nhomTheoCha(ds)
  const kq = new Set<number>()
  const duyet = (bpId: number): void => {
    kq.add(bpId)
    for (const c of theoCha.get(bpId) ?? []) duyet(c.id)
  }
  duyet(id)
  return kq
}

/** Lựa chọn bộ phận theo thứ tự cây; nhãn kèm đường dẫn cha để phân biệt (VD "Tiền sảnh › Lễ tân"). */
export function luaChonBoPhan(ds: readonly BoPhanPhang[], boQua: ReadonlySet<number> = new Set()): LuaChon<number>[] {
  const theoCha = nhomTheoCha(ds)
  const kq: LuaChon<number>[] = []
  const duyet = (chaId: number | null, tienTo: string): void => {
    for (const b of theoCha.get(chaId) ?? []) {
      const nhan = tienTo ? `${tienTo} › ${b.ten}` : b.ten
      if (!boQua.has(b.id)) kq.push({ value: b.id, label: nhan, moTa: b.ma, disabled: !b.dangHoatDong })
      duyet(b.id, nhan)
    }
  }
  duyet(null, '')
  return kq
}
