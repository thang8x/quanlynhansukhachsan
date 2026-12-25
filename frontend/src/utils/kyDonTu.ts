import type { DongTongHopThangFieldsFragment, LoaiOt } from '@/graphql/generated/graphql'

/** Logic thuần của màn hình chốt kỳ & tổng hợp tháng (module-4/05 §3.8). */

export type Ky = { nam: number; thang: number }
/** Cột OT động: một (loại ngày × đêm) có phát sinh trong tháng. */
export interface CotOT { khoa: string; loaiNgay: LoaiOt; laDem: boolean }

const THU_TU_LOAI: Record<LoaiOt, number> = { NGAY_THUONG: 0, NGAY_NGHI_TUAN: 1, NGAY_LE: 2 }

/** Kỳ lệch `delta` tháng (qua năm khi cần). */
export function kyKe(ky: Ky, delta: number): Ky {
  const tong = ky.nam * 12 + (ky.thang - 1) + delta
  return { nam: Math.floor(tong / 12), thang: (tong % 12) + 1 }
}

/** Đọc `?nam=&thang=` từ query; sai / thiếu ⇒ tháng trước của hôm nay (kỳ thường chốt đầu tháng sau). */
export function kyTuQuery(nam: unknown, thang: unknown, homNay: string): Ky {
  const n = Number(nam)
  const t = Number(thang)
  if (Number.isInteger(n) && n >= 2000 && n <= 2100 && Number.isInteger(t) && t >= 1 && t <= 12) return { nam: n, thang: t }
  const [y, m] = homNay.split('-').map(Number)
  return kyKe({ nam: y ?? 2000, thang: m ?? 1 }, -1)
}

/** Mã loại nghỉ xuất hiện trong tháng (sắp theo mã) – cột "ngày nghỉ theo loại". */
export function cotNghi(ds: readonly DongTongHopThangFieldsFragment[]): string[] {
  return [...new Set(ds.flatMap((d) => d.ngayNghiTheoLoai.map((x) => x.ma)))].sort()
}

export function cotOT(ds: readonly DongTongHopThangFieldsFragment[]): CotOT[] {
  const theoKhoa = new Map<string, CotOT>()
  for (const d of ds) for (const g of d.gioOT) {
    const khoa = `${g.loaiNgay}:${g.laDem ? 'dem' : 'ngay'}`
    theoKhoa.set(khoa, { khoa, loaiNgay: g.loaiNgay, laDem: g.laDem })
  }
  return [...theoKhoa.values()].sort((a, b) => THU_TU_LOAI[a.loaiNgay] - THU_TU_LOAI[b.loaiNgay] || Number(a.laDem) - Number(b.laDem))
}

export function soNgayNghi(d: DongTongHopThangFieldsFragment, ma: string): number {
  return d.ngayNghiTheoLoai.filter((x) => x.ma === ma).reduce((s, x) => s + x.soLuong, 0)
}

export function gioOT(d: DongTongHopThangFieldsFragment, cot: CotOT): number {
  return d.gioOT.filter((g) => g.loaiNgay === cot.loaiNgay && g.laDem === cot.laDem).reduce((s, g) => s + g.soGio, 0)
}

export function tongGioQuyDoi(d: DongTongHopThangFieldsFragment): number {
  return Math.round(d.gioOT.reduce((s, g) => s + g.gioQuyDoi, 0) * 100) / 100
}

/** Kỳ còn việc dở chặn chốt (E7021). */
export function conViecDo(ky: { donChoDuyet: number; phieuChuaXacNhan: number }): boolean {
  return ky.donChoDuyet > 0 || ky.phieuChuaXacNhan > 0
}
