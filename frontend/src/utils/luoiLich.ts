import type { MucRangBuoc, NhomLaoDong, OLichInput } from '@/graphql/generated/graphql'

/**
 * Logic thuần của lưới lịch NV × ngày (module-5/05 §3.5): khoảng tháng, bản nháp phía FE, chọn vùng, điều hướng
 * bằng bàn phím. Không phụ thuộc Vue để test riêng.
 */

/** Bản nháp: khóa `nhanVienId|yyyy-MM-dd` → caId (null = xóa ca). */
export type BanNhap = Readonly<Record<string, number | null>>

export interface ViTri {
  hang: number
  cot: number
}

export type Huong = 'len' | 'xuong' | 'trai' | 'phai'

const pad = (n: number) => String(n).padStart(2, '0')

/** `yyyy-MM` → ngày đầu / cuối tháng (`yyyy-MM-dd`). */
export function khoangThang(thang: string): { tu: string; den: string } {
  const [y, m] = thang.split('-').map(Number) as [number, number]
  const cuoi = new Date(Date.UTC(y, m, 0)).getUTCDate()
  return { tu: `${y}-${pad(m)}-01`, den: `${y}-${pad(m)}-${pad(cuoi)}` }
}

/** Tháng kế trước / sau (`yyyy-MM`). */
export function thangKe(thang: string, buoc: number): string {
  const [y, m] = thang.split('-').map(Number) as [number, number]
  const d = new Date(Date.UTC(y, m - 1 + buoc, 1))
  return `${d.getUTCFullYear()}-${pad(d.getUTCMonth() + 1)}`
}

/** Danh sách ngày `yyyy-MM-dd` trong [tu, den]. */
export function danhSachNgay(tu: string, den: string): string[] {
  const kq: string[] = []
  const [y1, m1, d1] = tu.split('-').map(Number) as [number, number, number]
  const [y2, m2, d2] = den.split('-').map(Number) as [number, number, number]
  for (let t = Date.UTC(y1, m1 - 1, d1); t <= Date.UTC(y2, m2 - 1, d2); t += 86_400_000) {
    const d = new Date(t)
    kq.push(`${d.getUTCFullYear()}-${pad(d.getUTCMonth() + 1)}-${pad(d.getUTCDate())}`)
  }
  return kq
}

/** Thứ trong tuần của ngày (0 = CN … 6 = T7), theo UTC để không lệch múi giờ. */
export function thuTrongTuan(ngay: string): number {
  const [y, m, d] = ngay.split('-').map(Number) as [number, number, number]
  return new Date(Date.UTC(y, m - 1, d)).getUTCDay()
}

export const khoaO = (nhanVienId: number, ngay: string) => `${nhanVienId}|${ngay}`

/** Ca đang hiển thị của ô: bản nháp (kể cả xóa) ưu tiên hơn dữ liệu đã lưu. */
export function caHienThi(banNhap: BanNhap, nhanVienId: number, ngay: string, caDaLuu: number | null | undefined): number | null {
  const k = khoaO(nhanVienId, ngay)
  return k in banNhap ? banNhap[k]! : (caDaLuu ?? null)
}

/** Gán ca cho các ô; ô có ca giống dữ liệu đã lưu thì bỏ khỏi bản nháp. */
export function ganBanNhap(banNhap: BanNhap, o: readonly { nhanVienId: number; ngay: string; caDaLuu: number | null }[],
  caId: number | null): Record<string, number | null> {
  const kq: Record<string, number | null> = { ...banNhap }
  for (const x of o) {
    const k = khoaO(x.nhanVienId, x.ngay)
    if (caId === x.caDaLuu) delete kq[k]
    else kq[k] = caId
  }
  return kq
}

/** Bản nháp → input `phanCaNhanVien`. */
export function sangInput(banNhap: BanNhap): OLichInput[] {
  return Object.entries(banNhap).map(([k, caId]) => {
    const [nv, ngay] = k.split('|') as [string, string]
    return { nhanVienId: Number(nv), ngay, caId }
  })
}

/** Mức nặng nhất của danh sách vi phạm. */
export function mucNangNhat(viPham: readonly { muc: MucRangBuoc }[]): MucRangBuoc | null {
  if (viPham.some((v) => v.muc === 'CHAN')) return 'CHAN'
  return viPham.length ? 'CANH_BAO' : null
}

/** Các ô trong hình chữ nhật giữa hai vị trí (gồm hai đầu). */
export function vung(a: ViTri, b: ViTri): ViTri[] {
  const kq: ViTri[] = []
  for (let h = Math.min(a.hang, b.hang); h <= Math.max(a.hang, b.hang); h++)
    for (let c = Math.min(a.cot, b.cot); c <= Math.max(a.cot, b.cot); c++) kq.push({ hang: h, cot: c })
  return kq
}

/** Di chuyển ô đang chọn, chặn ở biên lưới. */
export function diChuyen(v: ViTri, huong: Huong, soHang: number, soCot: number): ViTri {
  const kep = (x: number, max: number) => Math.min(Math.max(x, 0), Math.max(max - 1, 0))
  switch (huong) {
    case 'len': return { hang: kep(v.hang - 1, soHang), cot: v.cot }
    case 'xuong': return { hang: kep(v.hang + 1, soHang), cot: v.cot }
    case 'trai': return { hang: v.hang, cot: kep(v.cot - 1, soCot) }
    default: return { hang: v.hang, cot: kep(v.cot + 1, soCot) }
  }
}

const PHIM_HUONG: Readonly<Record<string, Huong>> = { ArrowUp: 'len', ArrowDown: 'xuong', ArrowLeft: 'trai', ArrowRight: 'phai' }
export const huongTuPhim = (phim: string): Huong | null => PHIM_HUONG[phim] ?? null

/** Lưới tháng cho lịch cá nhân: các tuần (T2 → CN), ô ngoài tháng là null. */
export function tuanCuaThang(thang: string): (string | null)[][] {
  const { tu, den } = khoangThang(thang)
  const ngay = danhSachNgay(tu, den)
  const dau = (thuTrongTuan(tu) + 6) % 7
  const o: (string | null)[] = [...Array<null>(dau).fill(null), ...ngay]
  while (o.length % 7) o.push(null)
  return Array.from({ length: o.length / 7 }, (_, i) => o.slice(i * 7, i * 7 + 7))
}

export interface CaTheoNhom { laCaNghi: boolean; laCaHanhChinh?: boolean | null }

/**
 * RB-12 (D-M5-16) – khớp `RangBuocLich.SaiNhom` phía BE: khối hành chính chỉ nhận HC hoặc OFF (ngày lễ chỉ OFF),
 * nhân viên xoay ca không nhận ca HC.
 */
export function caHopNhom(ca: CaTheoNhom, nhom: NhomLaoDong, laNgayLe = false): boolean {
  const hc = !!ca.laCaHanhChinh
  return nhom === 'BO' ? ca.laCaNghi || (hc && !laNgayLe) : !hc
}

/** Ca dùng được cho mọi nhóm trong vùng chọn (giao) – vùng lẫn BO và xoay ca chỉ còn ca nghỉ. */
export function caChoNhom<T extends CaTheoNhom>(ds: readonly T[], nhom: readonly NhomLaoDong[]): T[] {
  const tap = [...new Set(nhom)]
  return ds.filter((c) => tap.every((n) => caHopNhom(c, n)))
}
