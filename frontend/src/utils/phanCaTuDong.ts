/** Logic thuần cho hộp thoại phân ca tự động (5F.2 – M5-AN-06): chênh lệch công bằng và gom ô thiếu. */

export interface ChiSoCongBang {
  nhanVienId: number
  soCaDem: number
  soNgayCuoiTuan: number
  tongGio: number
}

export interface ChenhLech {
  dem: number
  cuoiTuan: number
  gio: number
}

/** Chênh lệch max − min của từng chỉ số; danh sách rỗng ⇒ 0. */
export function chenhLech(ds: readonly ChiSoCongBang[]): ChenhLech {
  if (!ds.length) return { dem: 0, cuoiTuan: 0, gio: 0 }
  const kc = (f: (x: ChiSoCongBang) => number): number => Math.max(...ds.map(f)) - Math.min(...ds.map(f))
  return { dem: kc((x) => x.soCaDem), cuoiTuan: kc((x) => x.soNgayCuoiTuan), gio: Math.round(kc((x) => x.tongGio) * 10) / 10 }
}

/** Sắp NV theo ca đêm giảm dần rồi cuối tuần, tổng giờ – người gánh nhiều nhất lên đầu. */
export function sapCongBang<T extends ChiSoCongBang>(ds: readonly T[]): T[] {
  return [...ds].sort((a, b) => b.soCaDem - a.soCaDem || b.soNgayCuoiTuan - a.soNgayCuoiTuan || b.tongGio - a.tongGio || a.nhanVienId - b.nhanVienId)
}

/** Tổng số người còn thiếu trên các ô định biên. */
export function tongThieu(ds: readonly { can: number; co: number }[]): number {
  return ds.reduce((s, x) => s + Math.max(0, x.can - x.co), 0)
}

/** Khoảng hợp lệ: đủ hai ngày và từ ≤ đến (chuỗi `yyyy-MM-dd` so sánh được theo thứ tự từ điển). */
export function khoangHopLe(tu: string, den: string): boolean {
  return /^\d{4}-\d{2}-\d{2}$/.test(tu) && /^\d{4}-\d{2}-\d{2}$/.test(den) && tu <= den
}
